"""Generate the embedded search table from the pinned Unihan 17.0.0 data."""

from hashlib import sha256
from pathlib import Path
import re
from unicodedata import normalize
from zipfile import ZipFile


project = Path(__file__).resolve().parents[1]
archive = project / "sources" / "pinyin" / "Unihan-17.0.0.zip"
archive_hash = "f7a48b2b545acfaa77b2d607ae28747404ce02baefee16396c5d2d7a8ef34b5e"
if sha256(archive.read_bytes()).hexdigest() != archive_hash:
    raise ValueError("Expected the official Unicode 17.0.0 Unihan archive")

readings = {}
with ZipFile(archive) as data:
    for row in data.read("Unihan_Readings.txt").decode("utf-8").splitlines():
        if not row.startswith("U+") or "\tkMandarin\t" not in row:
            continue
        code, _, values = row.split("\t")
        # When Unihan lists both regional readings, use its first (PRC) reading.
        pinyin = normalize("NFD", values.split()[0].lower()).replace("u\u0308", "v")
        pinyin = re.sub(r"[^a-z]", "", pinyin)
        if not pinyin:
            raise ValueError(f"Unexpected reading for {code}")
        readings[int(code[2:], 16)] = pinyin

output = project / "src" / "Pinyin.tsv"
output.write_bytes("".join(f"{code:X}\t{value}\n" for code, value in sorted(readings.items())).encode("ascii"))
print(f"Generated {len(readings):,} readings")
