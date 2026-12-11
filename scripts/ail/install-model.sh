#!/usr/bin/env bash
# The desktop tool "Install the model while Valafind runs": puts the EmbeddingGemma 2 model into the data folder's
# models/embeddinggemma-2, as tools/fetch-model.sh does, without restarting Valafind (the folder the launcher names when
# the model is missing). The model comes from $VALAFIND_MODEL_DIR (default .model/embeddinggemma-2), as in start-app.sh.
set -euo pipefail
cd "$(dirname "$0")/../.."
model="${VALAFIND_MODEL_DIR:-$PWD/.model/embeddinggemma-2}"
dest="${AIL_STATE:?}/data/models/embeddinggemma-2"
[[ -f "$model/onnx/model_quantized.onnx" ]] || { echo "no model in $model: run tools/fetch-model.sh $model" >&2; exit 1; }
mkdir -p "$(dirname "$dest")"
rm -rf "$dest.tmp" && ln -s "$model" "$dest.tmp" && mv -T "$dest.tmp" "$dest"
echo "installed the model in ${dest#"$AIL_STATE"/} of Valafind's data folder; Valafind was not restarted"
