#!/usr/bin/env bash
set -euo pipefail

REPO_ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
PROJECT="$REPO_ROOT/src/AnyConvert.App/AnyConvert.App.csproj"
WATCH=0
NO_RESTORE=0
APP_ARGS=()

while [[ $# -gt 0 ]]; do
  case "$1" in
    --watch)
      WATCH=1
      shift
      ;;
    --no-restore)
      NO_RESTORE=1
      shift
      ;;
    --cli)
      PROJECT="$REPO_ROOT/src/AnyConvert.Cli/AnyConvert.Cli.csproj"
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

if ! command -v dotnet >/dev/null 2>&1; then
  echo "Error: .NET SDK (dotnet) not found on PATH. Install .NET 10 SDK first." >&2
  exit 1
fi

export DOTNET_ENVIRONMENT="Development"
export ANYCONVERT_ENV="development"

CMD=(dotnet)
if [[ "$WATCH" -eq 1 ]]; then
  CMD+=(watch)
fi
CMD+=(run --project "$PROJECT" -c Debug)
if [[ "$NO_RESTORE" -eq 1 ]]; then
  CMD+=(--no-restore)
fi
if [[ ${#APP_ARGS[@]} -gt 0 ]]; then
  CMD+=(-- "${APP_ARGS[@]}")
fi

echo "Starting AnyConvert in DEV mode..."
cd "$REPO_ROOT"
exec "${CMD[@]}"
