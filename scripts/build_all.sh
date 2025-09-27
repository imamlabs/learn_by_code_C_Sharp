#!/usr/bin/env bash
set -euo pipefail

ROOT_DIR="${1:-.}"
BUILD_DIR="${2:-./build}"

mkdir -p "$BUILD_DIR"

mapfile -t FILES < <(find "$ROOT_DIR" -type f -name "*.cs" \
  -not -path "*/build/*" -not -path "*/bin/*" -not -path "*/obj/*" | sort)

if [[ ${#FILES[@]} -eq 0 ]]; then
  echo "::warning::No .cs files found under $ROOT_DIR"
  exit 0
fi

echo "Compiling ${#FILES[@]} C# files into standalone executables (one-by-one)..."

fail=0
idx=0
for f in "${FILES[@]}"; do
  rel="${f#$ROOT_DIR/}"
  base="${rel//\//_}"
  out="$BUILD_DIR/${base%.cs}.dll"

  echo "==> Building: $f -> $out"
  # Use dotnet to compile each file as a tiny console app (single file per compile).
  # We create a minimal csproj in a temp dir to ensure references resolve.
  tmpdir="$(mktemp -d)"
  cat > "$tmpdir/App.csproj" <<'EOF'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <Optimize>true</Optimize>
  </PropertyGroup>
</Project>
EOF
  mkdir -p "$tmpdir/src"
  cp "$f" "$tmpdir/src/Program.cs"
  pushd "$tmpdir" >/dev/null
  dotnet build -c Release -o out >/dev/null || fail=1
  popd >/dev/null
  cp "$tmpdir/out/App.dll" "$out" || true
done

exit $fail
