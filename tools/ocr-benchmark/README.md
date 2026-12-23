# Prueba de modelos de OCR

Compara modelos locales con visión para elegir el que lee los documentos de Contelva. El resultado y la elección están en los [requisitos](../../docs/requirements.md#modelo-de-ocr). La aplicación no usa nada de esta carpeta.

## Qué hay

| Fichero | Contenido |
|---|---|
| `documents/` | Diez documentos ficticios y dos extra que no cuentan: uno con instrucciones escritas y otro con varios tipos de IVA |
| `expected.json` | Lo que dice cada documento. `null` es un dato que falta o no se puede leer |
| `make_documents.py` | Dibuja los documentos |
| `benchmark.py` | Arranca el modelo en Docker, le pasa los documentos y puntúa |
| `scoring.py` | Reglas de puntuación, con sus pruebas en `test_scoring.py` |
| `results/` | Respuestas completas, tiempos y memoria de cada modelo |

## Cómo se puntúa

- **Correcto:** mismo valor, aunque cambie el formato de la fecha o del importe. En los textos se ignoran mayúsculas y espacios, pero no tildes. En los importes se ignora el signo: la retención suele venir impresa en negativo.
- **Inventado:** da un valor a un dato que falta o no se puede leer.
- **Fallo:** no lee, o lee mal, un dato visible.

El tiempo es el de cada documento con el modelo ya cargado. Los ajustes se eligieron solo con los dos documentos extra.

## Repetir la prueba

Hacen falta Docker, Python 3.12 y `pdftoppm` (Poppler). Los modelos no están en el repositorio.

1. Descarga el modelo y su `mmproj` en una carpeta, con los nombres `model.gguf` y `mmproj.gguf`.
2. Cópialos a un volumen de Docker. Desde una carpeta de Windows la carga es mucho más lenta:

   ```bash
   docker volume create ocr-nuextract
   docker run --rm -v "<carpeta>:/from:ro" -v ocr-nuextract:/to alpine cp /from/model.gguf /from/mmproj.gguf /to/
   ```

3. Desde esta carpeta, sin otros contenedores trabajando, porque alteran los tiempos:

   ```bash
   python benchmark.py ocr-nuextract --name nuextract3 --style nuextract --image-tokens 600
   ```

| Modelo | Ficheros | `--style` | `--image-tokens` |
|---|---|---|---|
| [NuExtract3](https://huggingface.co/numind/NuExtract3-GGUF) | `NuExtract3-Q4_K_M`, `mmproj-NuExtract3-BF16` | `nuextract` | 600 |
| [Qwen3.5-2B](https://huggingface.co/unsloth/Qwen3.5-2B-GGUF) | `Qwen3.5-2B-Q4_K_M`, `mmproj-BF16` | `qwen` | 850 |
| [Granite Vision 5.0 4B](https://huggingface.co/ibm-granite/granite-vision-5.0-4b-GGUF) | `granite-vision-5.0-4b-Q4_K_M`, `mmproj-model-bf16` | `granite` | 600 |
| [GLM-OCR](https://huggingface.co/ggml-org/GLM-OCR-GGUF) | `GLM-OCR-Q8_0`, `mmproj-GLM-OCR-Q8_0` | `plain` | 850 |
| [PaddleOCR-VL 1.8](https://huggingface.co/PaddlePaddle/PaddleOCR-VL-1.8-GGUF) | `PaddleOCR-VL-1.8-GGUF`, `PaddleOCR-VL-1.8-GGUF-mmproj` | `plain` | 850 |

Las pruebas de la puntuación: `python -m unittest test_scoring`. Para volver a dibujar los documentos: `pip install -r requirements.txt` y `python make_documents.py`.

## Avisos sobre las medidas

- Durante parte de la prueba de GLM-OCR había otros contenedores en marcha, así que sus tiempos pueden ser peores de lo real. Sus aciertos no dependen de eso.
- GLM-OCR y PaddleOCR-VL se midieron antes de añadir `--style`, y por eso sus resultados no tienen ese campo. La petición era la misma que la de `plain`.
- El pico de memoria incluye caché de ficheros que el sistema puede liberar.
