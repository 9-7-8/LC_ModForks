# SPDX-License-Identifier: GPL-3.0-or-later
"""python -I tools/slim_bundle.py <original sellbodies bundle> <output bundle>

Makes the Sell Bodies v81 Fork's lighter copy of SellBodiesFixed 1.14.1's asset bundle `sellbodies`:
- every 2048x2048 texture becomes 1024x1024. Textures with a mip chain just lose their top level (the data of the
  1024 level and below is copied byte for byte, nothing is re-encoded); the one 2048 texture without mips
  (BaboonHawkBodyBase) is resized and re-encoded in its own format (DXT5).
- the one uncompressed texture (StingrayBodyNormal, RGBA32 874x893, 4.2 MB) becomes DXT5 512x512 with a full mip
  chain, like the other bodies' normal maps.
- the texture data file inside the bundle (.resS) is rebuilt with only the data the textures use, plus every mesh's vertex data, copied unchanged.
- the bundle is written with LZ4HC chunk compression (128 KB chunks, as Unity writes them) instead of LZMA, so Unity reads it from disk in small chunks
  instead of unpacking all of it into memory.
Every other object (meshes, materials, prefabs, Items, sounds, videos, shaders) is copied unchanged.
Needs UnityPy (1.25.x), Pillow and etcpak.
"""
import sys
import lz4.block
import UnityPy
from UnityPy.helpers import CompressionHelper
from PIL import Image
from UnityPy.enums import TextureFormat as TF
from UnityPy.export import Texture2DConverter
from UnityPy.streams import EndianBinaryReader

BLOCK_BYTES = {TF.DXT1: 8, TF.DXT5: 16, TF.BC7: 16}
TARGET = 1024          # largest texture side kept
CHUNK = 128 * 1024    # Unity's LZ4 chunk size
NORMAL_TARGET = 512    # the uncompressed normal map's new size (the other bodies' normal maps are 256-1024)


def level_size(fmt, w, h):
    return ((w + 3) // 4) * ((h + 3) // 4) * BLOCK_BYTES[fmt]


def chain_size(fmt, w, h, mips):
    total = 0
    for _ in range(mips):
        total += level_size(fmt, w, h)
        w, h = max(1, w // 2), max(1, h // 2)
    return total


def encode_chain(img, fmt, mips):
    """Encodes img (top level first) with `mips` levels, each level resized from the full image, down to 1x1.
    Levels smaller than a 4x4 block are encoded from a 4x4 image (one block, as Unity stores them)."""
    out = b""
    w, h = img.width, img.height
    for _ in range(mips):
        level = img.resize((max(4, w), max(4, h)), Image.Resampling.LANCZOS) if (w, h) != img.size else img
        data, got = Texture2DConverter.image_to_texture2d(level, fmt)
        assert got == fmt and len(data) == level_size(fmt, w, h), (got, len(data), w, h)
        out += data
        w, h = max(1, w // 2), max(1, h // 2)
    return out


def unity_style_chunks(data, block_info_flag):
    """LZ4HC in 128 KB chunks, every chunk compressed (even when that makes it a little bigger), flag 3, like Unity."""
    assert block_info_flag == 3
    out, info = bytearray(), []
    for p in range(0, len(data), CHUNK):
        part = bytes(data[p:p + CHUNK])
        packed = lz4.block.compress(part, mode="high_compression", compression=9, store_size=False)
        assert lz4.block.decompress(packed, uncompressed_size=len(part)) == part
        out += packed
        info.append((len(part), len(packed), 3))
    return bytes(out), info


def full_mips(w, h):
    n = 1
    while w > 1 or h > 1:
        w, h = max(1, w // 2), max(1, h // 2); n += 1
    return n


def main(src, dst):
    env = UnityPy.load(src)
    bundle = list(env.files.values())[0]
    ress_name = next(n for n in bundle.files if n.endswith(".resS"))
    new_ress = bytearray()
    report = []
    for obj in env.objects:
        if obj.type.name != "Texture2D":
            continue
        tex = obj.read()
        fmt = TF(tex.m_TextureFormat)
        data = bytes(tex.get_image_data())
        before = (tex.m_Width, tex.m_Height, fmt.name, tex.m_MipCount, len(data))
        assert tex.m_ImageCount == 1 and not tex.m_IsReadable, tex.m_Name
        if fmt in BLOCK_BYTES:
            assert len(data) == chain_size(fmt, tex.m_Width, tex.m_Height, tex.m_MipCount), tex.m_Name
        if max(tex.m_Width, tex.m_Height) > TARGET and fmt in BLOCK_BYTES and tex.m_MipCount > 1:
            # drop the top mip level: what's left is exactly the texture at half size, with its own mips
            data = data[level_size(fmt, tex.m_Width, tex.m_Height):]
            tex.m_Width //= 2; tex.m_Height //= 2; tex.m_MipCount -= 1
            assert len(data) == chain_size(fmt, tex.m_Width, tex.m_Height, tex.m_MipCount)
        elif max(tex.m_Width, tex.m_Height) > TARGET and fmt in BLOCK_BYTES:
            # no mips to drop: resize and re-encode in the same format, still without mips
            img = tex.image.resize((tex.m_Width // 2, tex.m_Height // 2), Image.Resampling.LANCZOS)
            data = encode_chain(img, fmt, 1)
            tex.m_Width, tex.m_Height = img.size
        elif fmt == TF.RGBA32:
            # uncompressed: DXT5 (as the other bodies' normal maps), square, with a full mip chain
            img = tex.image.resize((NORMAL_TARGET, NORMAL_TARGET), Image.Resampling.LANCZOS)
            mips = full_mips(NORMAL_TARGET, NORMAL_TARGET) if tex.m_MipCount > 1 else 1
            data = encode_chain(img, TF.DXT5, mips)
            tex.m_Width = tex.m_Height = NORMAL_TARGET; tex.m_MipCount = mips; tex.m_TextureFormat = TF.DXT5
        elif fmt not in BLOCK_BYTES:
            sys.exit(f"unexpected texture format {fmt.name} in {tex.m_Name}")
        # every texture's data goes into the rebuilt .resS, 16-byte aligned like Unity's
        new_ress += b"\0" * (-len(new_ress) % 16)
        tex.image_data = b""
        tex.m_StreamData.path = tex.m_StreamData.path or f"archive:/{obj.assets_file.name}/{ress_name}"
        tex.m_StreamData.offset = len(new_ress)
        tex.m_StreamData.size = len(data)
        tex.m_CompleteImageSize = len(data)
        new_ress += data
        tex.save()
        after = (tex.m_Width, tex.m_Height, TF(tex.m_TextureFormat).name, tex.m_MipCount, len(data))
        if after != before:
            report.append(f"{tex.m_Name}: {before[0]}x{before[1]} {before[2]} mips {before[3]} {before[4]/1e6:.2f} MB"
                          f" -> {after[0]}x{after[1]} {after[2]} mips {after[3]} {after[4]/1e6:.2f} MB")
    old = bundle.files[ress_name]
    # Meshes keep their vertex data in the same .resS (26 in this bundle). Copy each one's bytes unchanged into the
    # rebuilt file and point it at the new offset; without this they read texture bytes as vertices (81.0.0 bug:
    # broken normals on the Gameboy's body drew big black planes on screen, 2026-12-04).
    old_bytes = bytes(old.bytes)
    meshes = 0
    for obj in env.objects:
        if obj.type.name != "Mesh":
            continue
        mesh = obj.read()
        sd = mesh.m_StreamData
        if not sd.size:
            continue
        assert sd.path.endswith(ress_name), (mesh.m_Name, sd.path)
        data = old_bytes[sd.offset:sd.offset + sd.size]
        assert len(data) == sd.size, mesh.m_Name
        new_ress += b"\0" * (-len(new_ress) % 16)
        sd.offset = len(new_ress)
        new_ress += data
        mesh.save()
        meshes += 1
    report.append(f"{meshes} meshes' vertex data copied unchanged")
    reader = EndianBinaryReader(bytes(new_ress))
    reader.flags = old.flags
    bundle.files[ress_name] = reader
    # 0x243 = LZ4HC directory + combined block/directory info + 16-byte padding (the original's layout flags);
    # data in LZ4HC chunks of 128 KB, every one compressed and flagged 3, exactly as Unity's own LZ4HC bundles are
    # (checked against several in a real pack). UnityPy would store a chunk LZ4 can't shrink as is, flagged 0 (or 0x40):
    # Unity 2022 refused such a bundle ("Failed to decompress data for the AssetBundle", game run 2026-12-04).
    CompressionHelper.chunk_based_compress = unity_style_chunks
    out = bundle.save(packer=(0x243, 3))
    open(dst, "wb").write(out)
    print("\n".join(report))
    print(f"changed {len(report)} textures; texture data {old.Length/1e6:.1f} MB -> {len(new_ress)/1e6:.1f} MB;"
          f" bundle {len(out)/1e6:.1f} MB")


if __name__ == "__main__":
    main(sys.argv[1], sys.argv[2])
