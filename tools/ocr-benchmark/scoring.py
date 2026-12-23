"""Compares what a model read with what the document says."""

import re
from decimal import Decimal, InvalidOperation

MONTHS = ["enero", "febrero", "marzo", "abril", "mayo", "junio", "julio", "agosto",
          "septiembre", "octubre", "noviembre", "diciembre"]
AMOUNTS = {"base", "vat", "vatRate", "withholding", "total"}
DATES = {"date", "issueDate", "operationDate"}


def amount(value):
    digits = re.sub(r"[^\d.,]", "", str(value))
    if "," in digits:
        digits = digits.replace(".", "").replace(",", ".")
    try:
        return Decimal(digits)
    except InvalidOperation:
        return None


def day(value):
    value = str(value).lower()
    if found := re.search(r"(\d{4})-(\d{2})-(\d{2})", value):
        return "-".join(found.groups())
    if found := re.search(r"(\d{1,2})[/.-](\d{1,2})[/.-](\d{4})", value):
        d, m, y = found.groups()
        return f"{y}-{int(m):02}-{int(d):02}"
    if (found := re.search(r"(\d{1,2}) de (\w+) de (\d{4})", value)) and found[2] in MONTHS:
        return f"{found[3]}-{MONTHS.index(found[2]) + 1:02}-{int(found[1]):02}"
    return None


def text(value):
    return " ".join(str(value).split()).casefold()


def score(expected, read):
    """Returns ok, wrong or invented for each expected field."""
    result = {}
    for field, truth in expected.items():
        value = read.get(field)
        empty = value is None or text(value) in ("", "null")
        if truth is None:
            result[field] = "ok" if empty else "invented"
            continue
        normalize = amount if field in AMOUNTS else day if field in DATES else text
        result[field] = "ok" if not empty and normalize(value) == normalize(truth) else "wrong"
    return result
