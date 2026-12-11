#!/usr/bin/env bash
# The desktop tool "List folders in Valafind's settings": sets the folders Valafind indexes ($INPUT1, one per line or
# separated by commas, each a path in the home folder such as "." for the home folder itself or "../Shelf" for one
# next to it), as "Add folder…" and Save in Settings would, in its settings.json; the bridge then starts it again (the
# tool has restart: true), keeping its index and the home folder.
set -euo pipefail
state="${AIL_STATE:?}" home="${AIL_STATE}/home"
mkdir -p "$state/data"
INPUT1="${INPUT1:-}" HOME_DIR="$home" SETTINGS="$state/data/settings.json" python3 - <<'PY'
import json, os
home, path = os.environ["HOME_DIR"], os.environ["SETTINGS"]
folders = [f.strip() for f in os.environ["INPUT1"].replace(",", "\n").splitlines() if f.strip()]
roots = []
for f in folders:
    f = f[2:] if f.startswith("~/") else ("." if f == "~" else f)
    p = os.path.normpath(f if os.path.isabs(f) else os.path.join(home, f))
    os.makedirs(p, exist_ok=True)
    roots.append(p)
s = json.load(open(path)) if os.path.exists(path) else {}
s["Roots"] = roots
tmp = path + ".tmp"
json.dump(s, open(tmp, "w"), indent=2); os.chmod(tmp, 0o600); os.replace(tmp, path)
shown = [("~" + r[len(home):]) if r == home or r.startswith(home + "/") else "~/" + os.path.relpath(r, home) for r in roots]
print("Valafind now indexes " + (", ".join(shown) if shown else "the home folder (no folder listed)") + "; restarting it")
PY
