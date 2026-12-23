#!/usr/bin/env bash
# RNF-07: only the API reaches the OCR service. Checks the settings, because CI does not start the model.
set -euo pipefail

docker compose --profile ocr config --format json | jq -e '
  (.services.ocr.ports // []) == []
  and .networks.ocr.internal
  and (.services.ocr.networks | keys) == ["ocr"]
  and ([.services | to_entries[] | select(.value.networks | has("ocr")) | .key] | sort) == ["api", "ocr"]
' > /dev/null || { echo "The ocr service must be reachable only from the API" >&2; exit 1; }
