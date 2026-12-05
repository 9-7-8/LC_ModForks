"""Makes two small test profiles for the CustomSounds fork vs. a bundled old CustomSounds.dll (SCP-087-B Death Music):
MB-CS087-Old (fork 81.1.0, no preloader) and MB-CS087-New (fork 81.2.0 + preloader). Both: BepInExPack, FixPluginTypesSerialization,
LCSoundTool v81 Fork 81.1.0, SCP-087-B Death Music Replacement 1.1.0. Usage: python -I make_cs087_profiles.py <087B package folder>"""
import os, shutil, sys, zipfile

APPDATA = os.environ["APPDATA"]
LC = os.path.join(APPDATA, "Thunderstore Mod Manager", "DataFolder", "LethalCompany")
CACHE, PROFILES = os.path.join(LC, "cache"), os.path.join(LC, "profiles")
FORKS = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))


def unzip_fork(zpath, dest, folder):
    """Lays a fork zip out like the mod manager: BepInEx/plugins/* -> plugins/<folder>/, BepInEx/patchers/* -> patchers/<folder>/."""
    with zipfile.ZipFile(zpath) as z:
        for n in z.namelist():
            if n.endswith("/"):
                continue
            parts = n.split("/")
            if parts[:2] == ["BepInEx", "patchers"]:
                out = os.path.join(dest, "BepInEx", "patchers", folder, *parts[2:])
            elif parts[:2] == ["BepInEx", "plugins"]:
                out = os.path.join(dest, "BepInEx", "plugins", folder, *parts[2:])
            else:
                out = os.path.join(dest, "BepInEx", "plugins", folder, *parts)
            os.makedirs(os.path.dirname(out), exist_ok=True)
            with z.open(n) as src, open(out, "wb") as dst:
                shutil.copyfileobj(src, dst)


def make(name, cs_zip, pkg087):
    dest = os.path.join(PROFILES, name)
    assert name.startswith("MB-")
    shutil.rmtree(dest, ignore_errors=True)
    shutil.copytree(os.path.join(CACHE, "BepInEx-BepInExPack", "5.4.2305", "BepInExPack"), dest)
    fpts = os.path.join(CACHE, "Evaisa-FixPluginTypesSerialization", "1.1.4", "BepInEx")
    shutil.copytree(os.path.join(fpts, "patchers"), os.path.join(dest, "BepInEx", "patchers", "Evaisa-FixPluginTypesSerialization"))
    shutil.copytree(os.path.join(fpts, "config"), os.path.join(dest, "BepInEx", "config"), dirs_exist_ok=True)
    unzip_fork(os.path.join(FORKS, "LCSoundTool", "dist", "LCSoundTool_v81_Fork-81.1.0.zip"), dest, "9_7_8-LCSoundTool_v81_Fork")
    unzip_fork(os.path.join(FORKS, "CustomSounds", "dist", cs_zip), dest, "9_7_8-CustomSounds_v81_Fork")
    shutil.copytree(os.path.join(pkg087, "BepInEx", "plugins"), os.path.join(dest, "BepInEx", "plugins", "Inculta-SCP087B_Death_Music_Replacement"))
    print("made", name)


make("MB-CS087-Old", "CustomSounds_v81_Fork-81.1.0.zip", sys.argv[1])
make("MB-CS087-New", "CustomSounds_v81_Fork-81.2.0.zip", sys.argv[1])
