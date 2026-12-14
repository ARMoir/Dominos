import re
from pathlib import Path
from fontTools.ttLib import TTFont

root = Path(__file__).resolve().parents[1] / "Dominos"
source = (root / "MainActivity.cs").read_text(encoding="utf-8-sig")
codes = {name: int(cp, 16) for name, cp in re.findall(r'public string (HL\dR\d|VT\dB\d|VBACK|Back) = "\\U([0-9A-Fa-f]{8})";', source)}
for a in range(7):
    for b in range(7):
        assert codes[f"HL{a}R{b}"] == 0x1F031 + a * 7 + b
        assert codes[f"VT{a}B{b}"] == 0x1F063 + a * 7 + b
assert codes["VBACK"] == 0x1F062
assert len(re.findall(r'\{ "\d+", "\d\|\d" \}', source)) == 28
with TTFont(root / "Assets" / "NotoSansSymbols2-Regular.ttf") as font:
    cmap = font.getBestCmap()
    missing = [f"U+{cp:04X}" for cp in codes.values() if cp not in cmap or cmap[cp] == ".notdef"]
    assert not missing, missing
print("All domino mappings and font coverage verified")
