#!/usr/bin/env bash
# Fails on moderate or worse vulnerabilities in the runtime dependencies of each folder.
set -uo pipefail

failed=0
for folder in "$@"; do
  echo "== $folder"
  yarn --cwd "$folder" audit --groups dependencies --level moderate
  code=$?
  # Yarn returns a sum: 1 info, 2 low, 4 moderate, 8 high, 16 critical. It also returns 1 when the audit itself fails.
  if [ "$code" -ne 0 ] && [ "$code" -ne 2 ]; then
    failed=1
  fi
done
exit "$failed"
