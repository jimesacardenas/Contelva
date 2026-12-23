"""Reads the fictitious documents with a local model and scores the result. See README.md."""

import argparse
import base64
import json
import subprocess
import time
import urllib.request
from pathlib import Path

from scoring import score

HERE = Path(__file__).parent
IMAGE = "ghcr.io/ggml-org/llama.cpp:server@sha256:f023d5250214d4f28efa3edba6d095d8fe60cd8717d18f195135bf51827c4170"  # b13642
CONTAINER = "contelva-ocr-benchmark"
URL = "http://127.0.0.1:18080"
PDF_DPI = 150
IMAGE_TOKENS = 850

FIELDS = {
    "expense": {
        "supplier": "nombre de la empresa que emite el ticket o la factura",
        "date": "fecha de la factura",
        "base": "base imponible",
        "vat": "cuota de IVA en euros",
        "total": "importe total",
    },
    "income": {
        "number": "número de factura",
        "customer": "nombre del cliente al que se factura",
        "issueDate": "fecha de expedición",
        "operationDate": "fecha de operación, solo si aparece aparte de la de expedición",
        "base": "base imponible",
        "vatRate": "porcentaje de IVA",
        "vat": "cuota de IVA en euros",
        "withholding": "importe de la retención de IRPF en euros",
        "total": "importe total",
    },
}
PROMPT = (
    "Extrae los datos de este documento y responde solo con este JSON. "
    "Copia cada valor tal como está impreso. Si un dato no aparece o no se puede leer, escribe null.\n"
)


GRANITE_PROMPT = """Extract structured data from this document.
Return a JSON object matching this schema:

{schema}

Return null for fields you cannot find.
Return ONLY valid JSON.
Return an instance of the JSON with extracted values, not the schema itself."""
NUEXTRACT_TYPES = {"date": "date", "issueDate": "date", "operationDate": "date", "base": "number", "vatRate": "number",
                   "vat": "number", "withholding": "number", "total": "number"}


def schema(kind, types, described=False):
    fields = FIELDS[kind]
    return {
        "type": "object",
        "properties": {name: {"type": types, "description": text} if described else {"type": types} for name, text in fields.items()},
        "required": list(fields),
        "additionalProperties": False,
    }


def question(style, kind):
    """The text of the request and its extra options, as the card of each model asks for them."""
    fields = json.dumps(FIELDS[kind], ensure_ascii=False, indent=1)
    if style == "granite":
        asked = json.dumps(schema(kind, ["string", "null"], described=True), ensure_ascii=False, indent=2)
        return GRANITE_PROMPT.format(schema=asked), {}
    if style == "nuextract":
        template = {name: NUEXTRACT_TYPES.get(name, "verbatim-string") for name in FIELDS[kind]}
        return None, {"chat_template_kwargs": {"template": json.dumps(template, indent=4), "instructions": fields, "enable_thinking": False}}
    return PROMPT + fields, {"chat_template_kwargs": {"enable_thinking": False}} if style == "qwen" else {}


def image_url(path):
    if path.suffix == ".pdf":
        data = subprocess.run(["pdftoppm", "-r", str(PDF_DPI), "-png", "-singlefile", str(path)], capture_output=True, check=True).stdout
        kind = "png"
    else:
        data = path.read_bytes()
        kind = "jpeg" if path.suffix == ".jpg" else "png"
    return f"data:image/{kind};base64,{base64.b64encode(data).decode()}"


def read(path, kind, style="plain"):
    text, extra = question(style, kind)
    types = ["string", "number", "null"] if style == "nuextract" else ["string", "null"]
    content = [{"type": "image_url", "image_url": {"url": image_url(path)}}]
    if text:
        content.append({"type": "text", "text": text})
    body = {
        "messages": [{"role": "user", "content": content}],
        **extra,
        "response_format": {"type": "json_schema", "json_schema": {"name": kind, "strict": True, "schema": schema(kind, types)}},
        "temperature": 0,
        "max_tokens": 600,
        "cache_prompt": False,
    }
    request = urllib.request.Request(f"{URL}/v1/chat/completions", json.dumps(body).encode(), {"Content-Type": "application/json"})
    started = time.perf_counter()
    with urllib.request.urlopen(request, timeout=300) as response:
        answer = json.load(response)
    seconds = time.perf_counter() - started
    content = answer["choices"][0]["message"]["content"]
    try:
        fields = json.loads(content)
    except json.JSONDecodeError:
        fields = {}
    return {"seconds": round(seconds, 1), "usage": answer.get("usage"), "content": content, "fields": fields}


def docker(*args, check=True):
    return subprocess.run(["docker", *args], capture_output=True, text=True, encoding="utf-8", check=check).stdout.strip()


def start(models, cpus, memory, image_tokens):
    docker("rm", "-f", CONTAINER, check=False)
    docker("run", "-d", "--name", CONTAINER, "--cpus", str(cpus), "--memory", memory, "--memory-swap", memory,
           "-p", "127.0.0.1:18080:8080", "-v", f"{models}:/models:ro", IMAGE,
           "--model", "/models/model.gguf", "--mmproj", "/models/mmproj.gguf", "--host", "0.0.0.0", "--port", "8080",
           "--threads", str(cpus), "--ctx-size", "16384", "--parallel", "1", "--load-mode", "none",
           "--image-max-tokens", str(image_tokens))
    started = time.perf_counter()
    while time.perf_counter() - started < 180:
        try:
            with urllib.request.urlopen(f"{URL}/health", timeout=2):
                return round(time.perf_counter() - started, 1)
        except OSError:
            if docker("inspect", "--format", "{{.State.Running}}", CONTAINER) != "true":
                break
            time.sleep(0.5)
    raise SystemExit("The server did not start:\n" + docker("logs", "--tail", "30", CONTAINER))


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("models", help="Docker volume with model.gguf and mmproj.gguf")
    parser.add_argument("--name", required=True)
    parser.add_argument("--style", choices=["plain", "qwen", "granite", "nuextract"], default="plain", help="how the model wants to be asked")
    parser.add_argument("--extras", action="store_true", help="only the documents that do not count, to adjust the prompt")
    parser.add_argument("--cpus", type=int, default=4)
    parser.add_argument("--memory", default="8g")
    parser.add_argument("--image-tokens", type=int, default=IMAGE_TOKENS, help="limit of tokens per image: more is slower and sharper")
    options = parser.parse_args()

    documents = json.loads((HERE / "expected.json").read_text(encoding="utf-8"))
    if options.extras:
        documents = {name: doc for name, doc in documents.items() if doc.get("extra")}
    report = {"model": options.name, "style": options.style, "image": IMAGE, "cpus": options.cpus, "memory": options.memory,
              "image_tokens": options.image_tokens, "documents": {}}
    try:
        report["load_seconds"] = start(options.models, options.cpus, options.memory, options.image_tokens)
        warm = next(name for name, doc in documents.items() if doc.get("extra"))
        read(HERE / "documents" / warm, documents[warm]["kind"], options.style)
        for name, doc in documents.items():
            result = read(HERE / "documents" / name, doc["kind"], options.style)
            result["score"] = score(doc["fields"], result.pop("fields"))
            report["documents"][name] = result
            bad = {field: mark for field, mark in result["score"].items() if mark != "ok"}
            print(f"{name:26} {result['seconds']:6} s  {bad or 'ok'}", flush=True)
        report["peak_memory_mb"] = int(docker("exec", CONTAINER, "cat", "/sys/fs/cgroup/memory.peak")) // 2**20
    finally:
        docker("rm", "-f", CONTAINER, check=False)

    marks = [mark for name, r in report["documents"].items() if not documents[name].get("extra") for mark in r["score"].values()]
    if marks:
        report["summary"] = {mark: marks.count(mark) for mark in ("ok", "wrong", "invented")}
        report["slowest_seconds"] = max(r["seconds"] for n, r in report["documents"].items() if not documents[n].get("extra"))
        print(f"\n{marks.count('ok')}/{len(marks)} ok, {marks.count('invented')} invented, slowest {report['slowest_seconds']} s", end=", ")
        output = HERE / "results" / f"{options.name}.json"
        output.parent.mkdir(exist_ok=True)
        output.write_text(json.dumps(report, ensure_ascii=False, indent=2) + "\n", encoding="utf-8", newline="\n")
    else:
        for r in report["documents"].values():
            print(r["content"])
    print(f"load {report['load_seconds']} s, peak {report['peak_memory_mb']} MB")


if __name__ == "__main__":
    main()
