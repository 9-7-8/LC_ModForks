"""python -I tools/fork_icon.py <original icon.png> <out icon.png> [label]
Her rule (2026-12-01): a fork or patch of ONE mod uses that mod's own icon with a band at the bottom
("v81 FORK" by default, "v81 PATCH" for patches). Same layout as the SoundAPI fork's icon."""
import sys
from PIL import Image, ImageDraw, ImageFont
src, out = sys.argv[1], sys.argv[2]
label = sys.argv[3] if len(sys.argv) > 3 else "v81 FORK"
im = Image.open(src).convert("RGBA").resize((256, 256))
d = ImageDraw.Draw(im)
f = ImageFont.truetype("arialbd.ttf", 34)
d.rectangle([0, 200, 256, 256], fill=(0, 0, 0, 215))
w = d.textlength(label, font=f)
d.text(((256 - w) / 2, 208), label, font=f, fill=(255, 255, 255, 255))
im.save(out)
print("saved", out)
