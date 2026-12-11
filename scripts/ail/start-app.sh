#!/usr/bin/env bash
# Starts Valafind on one of the AIL desktop bridge's desktops (scripts/ail/desktop-bridge.ts), with an empty home (the
# folders it indexes) and data folder in $AIL_STATE, and the model from $VALAFIND_MODEL_DIR (default
# .model/embeddinggemma-2: tools/fetch-model.sh "$PWD/.model/embeddinggemma-2"). The bridge sets DISPLAY,
# DBUS_SESSION_BUS_ADDRESS, AIL_STATE and AIL_OPENED, and builds the app first (desktop.json).
set -euo pipefail
cd "$(dirname "$0")/../.."
export PATH="$HOME/.dotnet:$PATH" DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1
model="${VALAFIND_MODEL_DIR:-$PWD/.model/embeddinggemma-2}"
state="${AIL_STATE:?}"
# How the desktop tool "Restart Valafind" asked it to start: without the model (AIL_NO_MODEL=1), or in another design.
AIL_NO_MODEL="" VALAFIND_UI="linux"
[[ -f "$state/app.env" ]] && { set -a; source "$state/app.env"; set +a; }
mkdir -p "$state/home" "$state/data/models"
if [[ -n "$AIL_NO_MODEL" ]]; then
  rm -rf "$state/data/models/embeddinggemma-2"
else
  [[ -f "$model/onnx/model_quantized.onnx" ]] || { echo "no model in $model: run tools/fetch-model.sh $model" >&2; exit 1; }
  ln -sfn "$model" "$state/data/models/embeddinggemma-2"
fi
HOME="$state/home" XDG_DATA_HOME="$state/home/.local/share" XDG_CONFIG_HOME="$state/home/.config" \
VALAFIND_DATA_DIR="$state/data" VALAFIND_NO_INSTALL=1 VALAFIND_NO_UPDATE=1 VALAFIND_UI="$VALAFIND_UI" \
  exec dotnet src/Valafind.App/bin/Release/net10.0/Valafind.dll --no-install >"$state/valafind.log" 2>&1
