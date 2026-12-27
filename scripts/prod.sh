#!/usr/bin/env bash
set -euo pipefail

REPO_ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
PROJECT="$REPO_ROOT/src/AnyConvert.App/AnyConvert.App.csproj"

OS_NAME="$(uname -s)"
ARCH_NAME="$(uname -m)"
case "$OS_NAME" in
  Darwin) RID_OS="osx" ;;
  Linux)  RID_OS="linux" ;;
  *)      RID_OS="linux" ;;
esac
case "$ARCH_NAME" in
  x86_64|amd64) RID_ARCH="x64" ;;
  arm64|aarch64) RID_ARCH="arm64" ;;
  *) RID_ARCH="x64" ;;
esac
RUNTIME="${RID_OS}-${RID_ARCH}"
SELF_CONTAINED="false"
BUILD_ONLY=0
NO_BUILD=0
APP_ARGS=()

while [[ $# -gt 0 ]]; do
  case "$1" in
    --runtime|-r)
      RUNTIME="$2"
      shift 2
      ;;
    --self-contained)
      SELF_CONTAINED="true"
      shift
      ;;
    --build-only)
      BUILD_ONLY=1
      shift
      ;;
    --no-build)
      NO_BUILD=1
      shift
      ;;
    --)
      shift
      APP_ARGS=("$@")
      break
      ;;
    *)
      APP_ARGS+=("$1")
      shift
      ;;
  esac
done

OUT_DIR="$REPO_ROOT/publish/prod/$RUNTIME"
BIN_PATH="$OUT_DIR/AnyConvert"

if [[ "$NO_BUILD" -eq 0 ]]; then
  if ! command -v dotnet >/dev/null 2>&1; then
    echo "Error: .NET SDK (dotnet) not found on PATH. Install .NET 10 SDK first." >&2
    exit 1
  fi

  echo "Publishing AnyConvert in PRODUCTION mode ($RUNTIME)..."
  cd "$REPO_ROOT"
  dotnet publish "$PROJECT" \
    -c Release \
    -r "$RUNTIME" \
    -o "$OUT_DIR" \
    --self-contained "$SELF_CONTAINED" \
    -p:PublishReadyToRun=true
  echo "Published to: $OUT_DIR"
fi

if [[ "$BUILD_ONLY" -eq 1 ]]; then
  exit 0
fi

if [[ ! -x "$BIN_PATH" ]]; then
  echo "Error: Production binary not found at $BIN_PATH" >&2
  exit 1
fi

export DOTNET_ENVIRONMENT="Production"
export ANYCONVERT_ENV="production"

echo "Launching AnyConvert production build..."
exec "$BIN_PATH" "${APP_ARGS[@]}"
