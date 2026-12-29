# The desktop tool "Save an encoded or binary file": $INPUT1 the path in the home folder, $INPUT2 the encoding (utf-16le,
# utf-16be, utf-16 with BOM, latin-1, utf-8 with BOM, or "random bytes"), $INPUT3 the text (or, for random bytes, how many).
import os
import sys

home, path, kind, text = sys.argv[1], sys.argv[2], sys.argv[3].strip().lower(), sys.argv[4]
out = os.path.join(home, path)
os.makedirs(os.path.dirname(out), exist_ok=True)
if "random" in kind:
    n = int("".join(c for c in text if c.isdigit()) or "4096")
    data = os.urandom(n)
    what = f"{n} random bytes"
else:
    bom = "bom" in kind and "without" not in kind and "no bom" not in kind
    body = text + "\n"
    if "16" in kind:
        enc = "utf-16-be" if "be" in kind.replace("bom", "") else "utf-16-le"
        data = ((b"\xfe\xff" if enc.endswith("be") else b"\xff\xfe") if bom else b"") + body.encode(enc)
        what = f"{'UTF-16BE' if enc.endswith('be') else 'UTF-16LE'}{' with' if bom else ' without'} a byte order mark"
    elif "latin" in kind or "8859" in kind:
        data, what = body.encode("latin-1", "replace"), "Latin-1"
    else:
        data = (b"\xef\xbb\xbf" if bom else b"") + body.encode("utf-8")
        what = f"UTF-8{' with a byte order mark' if bom else ''}"
# As "Save a text file" does: Valafind reads a Thunderbird mail folder only next to the summary Thunderbird keeps for it.
folders = path.split("/")[:-1]
if "thunderbird" in path.lower() and ("Mail" in folders or "ImapMail" in folders) and "." not in os.path.basename(path):
    if not os.path.exists(out + ".msf"):
        open(out + ".msf", "w").write('// <!-- <mdb:mork:z v="1.4"/> -->\n')
    what += ", with the .msf summary Thunderbird keeps next to a mail folder"
open(out, "wb").write(data)
print(f"saved ~/{path} ({what}, {len(data)} bytes)")
