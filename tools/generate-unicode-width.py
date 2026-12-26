"""Run python3 tools/generate-unicode-width.py to refresh the checked-in Unicode 16 table."""

from hashlib import sha256
from pathlib import Path
from urllib.request import urlopen


def ranges(filename, digest, properties):
    with urlopen("https://www.unicode.org/Public/16.0.0/ucd/" + filename) as response:
        data = response.read()
    if sha256(data).hexdigest() != digest:
        raise ValueError(f"Unexpected Unicode data in {filename}")
    for line in data.decode().splitlines():
        record = line.partition("#")[0].strip()
        if record:
            interval, prop = map(str.strip, record.split(";"))
            if prop in properties:
                bounds = interval.split("..")
                yield int(bounds[0], 16), int(bounds[-1], 16) + 1


wide = ranges("EastAsianWidth.txt",
              "43adc76c0686a42cb370764eb8cfe2b2a45b10b855e5572a2db4a0eecce15d5b",
              {"W", "F"})
emoji = ranges("emoji/emoji-data.txt",
               "f1365a5173eee18e1f98b240cdc492e84a25f1ce7e0c9d1094eb29c41a22696a",
               {"Emoji_Presentation"})

merged = []
for start, end in sorted([*wide, *emoji]):
    if merged and start <= merged[-1][1]:
        merged[-1] = (merged[-1][0], max(end, merged[-1][1]))
    else:
        merged.append((start, end))

target = Path(__file__).resolve().parents[1] / "source/timewarp-terminal/widgets/unicode-width.cs"
source = target.read_text()
first = source.index("\n", source.index("  private static ReadOnlySpan<int> WideBoundaries => [")) + 1
last = source.index("  ];", first)
rows = "".join(f"    0x{start:04X}, 0x{end:04X},\n" for start, end in merged)
target.write_text(source[:first] + rows + source[last:])
