#!/usr/bin/env bash
# The desktop tool "Run Valafind from a terminal": runs Valafind as the user would from a terminal on this desktop,
# with the options in $INPUT1 (such as --toggle), as the copy that already runs sees it (same home and data folder),
# and shows what it printed and its exit code.
cd "$(dirname "$0")/../.."
export PATH="$HOME/.dotnet:$PATH" DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1
state="${AIL_STATE:?}"
read -r -a opts <<<"${INPUT1:-}"
out=$(HOME="$state/home" XDG_DATA_HOME="$state/home/.local/share" XDG_CONFIG_HOME="$state/home/.config" \
  VALAFIND_DATA_DIR="$state/data" VALAFIND_NO_INSTALL=1 VALAFIND_NO_UPDATE=1 VALAFIND_UI=linux \
  timeout 60 dotnet src/Valafind.App/bin/Release/net10.0/Valafind.dll "${opts[@]}" 2>&1 </dev/null)
code=$?
out=$(printf '%s' "$out" | tr '\n' ' ' | cut -c1-200)
echo "valafind ${INPUT1:-}: exit code $code${out:+, printed: $out}"
