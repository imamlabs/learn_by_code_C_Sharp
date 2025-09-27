#!/usr/bin/env bash
set -euo pipefail

BUILD_DIR="${1:-./build}"
if [[ ! -d "$BUILD_DIR" ]]; then
  echo "::warning::Build dir not found: $BUILD_DIR"
  exit 0
fi

shopt -s nullglob
bins=("$BUILD_DIR"/*.dll)
if (( ${#bins[@]} == 0 )); then
  echo "::warning::No assemblies in $BUILD_DIR"
  exit 0
fi

echo "Running ${#bins[@]} .NET assemblies with 3s timeout each..."
for bin in "${bins[@]}"; do
  echo "=== $bin ==="
  if command -v timeout >/dev/null 2>&1; then
    timeout 3s dotnet "$bin" || true
  else
    dotnet "$bin" || true
  fi
done
