#!/usr/bin/env bash
# The desktop tool "Restart Valafind": saves how Valafind starts next ($INPUT1: as normal, without the model, with the
# Windows, Mac or Linux design, with the system language (Arabic, or a code such as de-AT), and/or as on its first
# start) in $AIL_STATE/app.env, which scripts/ail/start-app.sh
# reads; the bridge then starts it again (the tool has restart: true), keeping the home folder.
set -euo pipefail
state="${AIL_STATE:?}"
how="$(printf '%s' "${INPUT1:-as normal}" | tr '[:upper:]' '[:lower:]')"
{
  case "$how" in *without*model*|*no*model*) echo "AIL_NO_MODEL=1";; esac
  case "$how" in *windows*) echo "VALAFIND_UI=windows";; *mac*) echo "VALAFIND_UI=mac";; *linux*) echo "VALAFIND_UI=linux";; esac
  # The system's language: a code (ar, de-AT, pt-BR) after "language", or a name.
  lang=""
  case "$how" in *austrian*) lang=de_AT;; *arabic*) lang=ar_SA;; *german*) lang=de_DE;; *danish*) lang=da_DK;; *english*) lang=en_US;; esac
  code="$(grep -oE 'language "?[a-z]{2}([-_][a-z]{2})?("|\b)' <<<"$how" | grep -oE '[a-z]{2}([-_][a-z]{2})?"?$' | tr -d '"' || true)"
  [[ -n "$code" ]] && lang="$(sed -E 's/^([a-z]+)[-_]([a-z]{2})$/\1_\U\2/' <<<"$code")"
  [[ -n "$lang" ]] && echo "LANG=$lang.UTF-8" && echo "LANGUAGE=${lang%%_*}" && echo "LC_ALL=$lang.UTF-8"
} >"$state/app.env"
case "$how" in *first*) rm -rf "$state/data";; esac
said="$(tr '\n' ' ' <"$state/app.env")"
echo "restarting Valafind ${said:-as normal}$(case "$how" in *first*) echo ", as on its first start";; esac)"
