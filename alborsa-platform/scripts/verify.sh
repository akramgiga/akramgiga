#!/usr/bin/env bash
set -euo pipefail
ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
export DOTNET_ROOT="${DOTNET_ROOT:-$HOME/.dotnet}"
export PATH="$DOTNET_ROOT:$HOME/.dotnet/tools:$HOME/flutter/bin:$PATH"

dotnet build "$ROOT/backend/Alborsa.slnx"
dotnet test "$ROOT/backend/Alborsa.slnx" --no-build

pushd "$ROOT/frontend" >/dev/null
flutter analyze
flutter test
flutter build web --release --no-tree-shake-icons
popd >/dev/null
