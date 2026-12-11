#!/usr/bin/env bash
# The desktop tool "Run Valafind from a terminal": runs Valafind as the user would from a terminal on this desktop,
# with the options in $INPUT1 (such as --toggle), as the copy that already runs sees it (same home and data folder),
# and shows what it printed and its exit code.
cd "$(dirname "$0")/../.."
export PATH="$HOME/.dotnet:$PATH" DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1
state="${AIL_STATE:?}"
read -r -a opts <<<"${INPUT1:-}"
data="$state/data" env=()
# Display "none" ($INPUT2): a terminal with no graphical session, where no copy runs (a data folder of its own).
if [[ "${INPUT2:-}" == *none* || "${INPUT2:-}" == *no* ]]; then
  env=(-u DISPLAY -u WAYLAND_DISPLAY); data="$(mktemp -d)"
fi
out=$(env "${env[@]}" HOME="$state/home" XDG_DATA_HOME="$state/home/.local/share" XDG_CONFIG_HOME="$state/home/.config" \
  VALAFIND_DATA_DIR="$data" VALAFIND_NO_INSTALL=1 VALAFIND_NO_UPDATE=1 VALAFIND_UI=linux \
  timeout 60 dotnet src/Valafind.App/bin/Release/net10.0/Valafind.dll "${opts[@]}" 2>&1 </dev/null)
code=$?
out=$(printf '%s' "$out" | tr -s '\n ' ' ')
# Long output (a stack trace): its start and its end, where the messages for the user are.
(( ${#out} > 700 )) && out="${out:0:250} … ${out: -450}"
[[ "$data" != "$state/data" ]] && rm -rf "$data"
echo "valafind ${INPUT1:-}${INPUT2:+ (display: $INPUT2)}: exit code $code${out:+, printed: $out}"
