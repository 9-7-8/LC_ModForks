# SPDX-License-Identifier: GPL-3.0-or-later
"""python -I tools/verify_bundle.py <original bundle> <slim bundle> [<folder for comparison pictures>]

Checks the slim bundle against the original: same files, same objects (path IDs and types), every non-texture object
byte for byte the same, the same container paths, the sounds and videos (.resource) unchanged, every texture decodes
and its data is exactly as long as its size and format need. Prints the bundle's compression. With a folder, saves
side-by-side pictures (original | slim, shown at the same size) of a few textures."""
import os, sys
import UnityPy
from UnityPy.enums import TextureFormat as TF

BLOCK = {TF.DXT1: 8, TF.DXT5: 16, TF.BC7: 16}
PICTURES = ["HoarderingBugBodyBase", "NutcrackerBodyBase", "Gameboy_Low_Poly_5_Main_BaseColor", "GirlBodyLabelBase",
            "StingrayBodyNormal", "BaboonHawkBodyBase"]


def chain(fmt, w, h, mips):
    n = 0
    for _ in range(mips):
        n += ((w + 3) // 4) * ((h + 3) // 4) * BLOCK[fmt]
        w, h = max(1, w // 2), max(1, h // 2)
    return n


a, b = UnityPy.load(sys.argv[1]), UnityPy.load(sys.argv[2])
fa, fb = list(a.files.values())[0], list(b.files.values())[0]
problems = []
print("original flags", fa.dataflags, "blocks", set(i.flags & 0x3F for i in fa._m_BlocksInfo) if hasattr(fa, "_m_BlocksInfo") else "")
print("slim flags", fb.dataflags)
if list(fa.files) != list(fb.files):
    problems.append(f"files differ: {list(fa.files)} vs {list(fb.files)}")
res = next(n for n in fa.files if n.endswith(".resource"))
if bytes(fa.files[res].bytes) != bytes(fb.files[res].bytes):
    problems.append(".resource (sounds, videos) differs")
oa = {o.path_id: o for o in a.objects}
ob = {o.path_id: o for o in b.objects}
if set(oa) != set(ob):
    problems.append(f"object sets differ: {len(oa)} vs {len(ob)}")
if {k: v.path_id for k, v in a.container.items()} != {k: v.path_id for k, v in b.container.items()}:
    problems.append("container paths differ")
same = textures = 0
for pid, o in oa.items():
    n = ob.get(pid)
    if n is None or n.type != o.type:
        problems.append(f"{pid} missing or different type"); continue
    if o.type.name == "Texture2D":
        t = n.read(); textures += 1
        data = t.get_image_data()
        fmt = TF(t.m_TextureFormat)
        if len(data) != chain(fmt, t.m_Width, t.m_Height, t.m_MipCount) or t.m_CompleteImageSize != len(data):
            problems.append(f"{t.m_Name}: data size {len(data)} doesn't fit {fmt.name} {t.m_Width}x{t.m_Height} mips {t.m_MipCount}")
        img = t.image
        if img.size != (t.m_Width, t.m_Height):
            problems.append(f"{t.m_Name} decodes to {img.size}")
        if len(sys.argv) > 3 and t.m_Name in PICTURES:
            from PIL import Image
            old = o.read().image
            side = max(old.width, old.height)
            pic = Image.new("RGBA", (side * 2 + 16, side), (0, 0, 0, 255))
            pic.paste(old.resize((side, side)), (0, 0))
            pic.paste(img.resize((side, side)), (side + 16, 0))
            os.makedirs(sys.argv[3], exist_ok=True)
            pic.convert("RGB").resize((1040, 512)).save(os.path.join(sys.argv[3], f"{t.m_Name}.png"))
    elif o.type.name == "Mesh":
        # a mesh's vertex data may sit in the .resS (its offset there changes): compare the mesh itself
        ma, mb = o.read(), n.read()
        if ma.export() != mb.export():
            problems.append(f"Mesh {ma.m_Name} ({pid}): vertex data differs")
        else:
            same += 1
    elif o.get_raw_data() == n.get_raw_data():
        same += 1
    else:
        problems.append(f"{o.type.name} {pid} changed")
print(f"{same} non-texture objects the same (meshes compared by their vertex data), {textures} textures checked")
print("PROBLEMS:\n  " + "\n  ".join(problems) if problems else "OK: no problems")
sys.exit(1 if problems else 0)
