> **This isn't our mod.** All credit goes to **quackandcheese**, who made [MirrorDecor](https://thunderstore.io/c/lethal-company/p/quackandcheese/MirrorDecor/). Please support the creator there.
>
> We only made this patch so MirrorDecor works cleanly on Lethal Company **v81**, because the original hasn't been updated for v81. It exists only so the mod keeps working. **We'll take this patch down straight away if quackandcheese asks.**
>
> **Original mod:** [MirrorDecor on Thunderstore](https://thunderstore.io/c/lethal-company/p/quackandcheese/MirrorDecor/) ([source](https://github.com/quackandcheese/MirrorDecor))
>
> *What this patch changes:* a small patch on top of the original, which you need installed: it contains none of MirrorDecor's files. It only stops MirrorDecor freeing the mirror's picture while the mirror camera is still drawing into it.

# MirrorDecor v81 Patch (developer README)

A small BepInEx plugin that fixes one error in quackandcheese's **MirrorDecor 1.3.3** on Lethal Company **v81**. It ships none of MirrorDecor's files: the original must be installed next to it (the mod manager does this, it's a dependency). This page is for modders and reviewers: what the patch changes, how, the method it patches, and how it has been tested.

- **Store README** (the player page: disclaimer box, then MirrorDecor's original README): [`thunderstore/README.md`](thunderstore/README.md); the original README on its own: [`thunderstore/ORIGINAL-README.md`](thunderstore/ORIGINAL-README.md) (copied verbatim from the installed 1.3.3 package).
- **Original:** [MirrorDecor on Thunderstore](https://thunderstore.io/c/lethal-company/p/quackandcheese/MirrorDecor/), source at [github.com/quackandcheese/MirrorDecor](https://github.com/quackandcheese/MirrorDecor). The repository has **no licence**, so this is a patch on top of the original (it depends on it and ships only our code), not a rebuilt fork.
- **Version:** 81.0.0, not released yet.
- **Thunderstore or GitHub only:** MirrorDecor's last update (1.3.3) is older than v81 (2026-04-08) and nobody is working on it, so by our rule this patch may go on Thunderstore. If the original is updated for v81, this patch becomes a GitHub release only (or is taken down if it's no longer needed).
- **Licence:** this patch's own code is GPL-3.0 ([`LICENSE-GPL-3.0`](LICENSE-GPL-3.0)). MirrorDecor and its icon (used in our icon with a "v81 PATCH" band) stay quackandcheese's.

## The bug
MirrorDecor registers a resolution slider with LethalSettings (when LethalSettings is installed). The slider's `OnInitialize` calls `UpdateMirrorRes(Config.resolution.Value)`, which loads the mirror's render texture (`Assets/Mirror/Materials/Mirror.renderTexture`) from MirrorDecor's asset bundle and calls the static `MirrorDecor.Plugin.Resize(RenderTexture renderTexture, int width, int height)`:

```csharp
public static void Resize(RenderTexture renderTexture, int width, int height)
{
    if (renderTexture)
    {
        renderTexture.Release();
        renderTexture.width = width;
        renderTexture.height = height;
    }
}
```

It releases the texture unconditionally, even when the size is unchanged, while the mirror's camera still has that texture as its `Camera.targetTexture`. Unity then logs:

```
[Error  : Unity Log] Releasing render texture that is set as Camera.targetTexture!
```

LethalSettings builds the slider every time the main menu is built, so the error comes back after returning to the menu and on quit (seen with MoreCompany installed, which rebuilds the menu). The slider's `OnValueChanged` uses the same path, so dragging the slider while a mirror is in the ship logged it too.

## The fix
A Harmony prefix on `MirrorDecor.Plugin.Resize(RenderTexture, int, int)` that replaces the original (always returns `false`):

1. A null texture: nothing to do (as in the original).
2. The texture is already `width` x `height` (the usual case when the menu is rebuilt): nothing is released at all.
3. Otherwise: every `Camera` whose `targetTexture` is that texture (found with `Resources.FindObjectsOfTypeAll<Camera>()`, so inactive cameras and the mirror prefab's camera count too) gets `targetTexture = null`; the texture is released and resized; then each of those cameras gets the texture back (in a `finally`, so a camera is never left without it). Unity creates the texture again at the new size when it next renders.

Nothing else in MirrorDecor changes: the mirror, its price and store settings, its player-model and MoreCompany cosmetic patches, and its four config options (`Mirror` section: `MirrorEnabled`, `MirrorPrice`, `AlwaysAvailable`, `MirrorResolution`) are exactly as released.

MirrorDecor's own `Awake` also calls `UpdateMirrorRes` once, before this patch loads (BepInEx loads the dependency first). That call is not changed; no mirror has been placed in a scene at that point, and the error was not seen there.

### Settings
The patch has **no settings of its own**, so there's nothing to register with LethalConfig. MirrorDecor's settings stay MirrorDecor's (in `BepInEx/config/quackandcheese.mirrordecor.cfg` and its LethalSettings slider). **Coroner:** not applicable; the patch adds no ways to die.

## Patched methods
Harmony ID `nine78.mirrordecor_v81_patch`. One patch, applied in `Plugin.Awake` with `Harmony.Patch` on the method looked up by name (`AccessTools.Method("MirrorDecor.Plugin:Resize", RenderTexture, int, int)`), so the patch DLL doesn't reference MirrorDecor's DLL. If a future MirrorDecor doesn't have that method, the patch logs an error and patches nothing.

| Type::Method | Patch kind | Skips original? | Why |
|---|---|---|---|
| `MirrorDecor.Plugin::Resize(RenderTexture, int, int)` (static, MirrorDecor 1.3.3) | Prefix (`ResizeFix.Prefix`) | Yes, always (replaces it) | Never release the render texture while a camera targets it; skip the release when the size is unchanged |

No game (Assembly-CSharp) methods are patched. No transpilers, no MonoMod hooks, no networking.

## How it works
- `src/Plugin.cs`: the BepInEx plugin. GUID `nine78.mirrordecor_v81_patch`, name "MirrorDecor v81 Patch", version 81.0.0. Hard `BepInDependency` on MirrorDecor's GUID `quackandcheese.mirrordecor`, so it loads after MirrorDecor and BepInEx skips it if MirrorDecor is missing.
- `src/ResizeFix.cs`: the replacement for `Resize`.
- The plugin has a different GUID from the original on purpose: both must load (this is a patch on top, not a replacement).

## Building
`sh build.sh` builds `bin/Release/netstandard2.1/MirrorDecorV81Patch.dll` (dotnet SDK, `netstandard2.1`, 0 warnings; warnings are errors), checks it for test code (`tools/package_fork.py --check`) and packs `dist/MirrorDecor_v81_Patch-81.0.0.zip` with `tools/package_fork.py`. References (not shipped): `BepInEx.dll` and `0Harmony.dll` (HarmonyX) from a mod-manager profile's `BepInEx/core` (`Core=...` to change it), `UnityEngine.dll` and `UnityEngine.CoreModule.dll` from the game's `Lethal Company_Data/Managed` (`GameManaged=...`).

The zip holds only: `BepInEx/plugins/MirrorDecorV81Patch/MirrorDecorV81Patch.dll`, `manifest.json`, `icon.png`, `README.md` (the store README), `CHANGELOG.md` and `LICENSE-GPL-3.0`.

## Testing
**Not tested in game yet.** The patch is built (0 warnings) and its DLL passes the test-code check; the bug and the patched method were confirmed by decompiling MirrorDecor 1.3.3's DLL.

Planned (one player on v81, then the two-client multiplayer test before any release):
1. MirrorDecor alone with LethalSettings and MoreCompany: the error shows when returning to the menu and on quit (for comparison).
2. MirrorDecor + this patch, same steps: no error; the mirror still shows a picture in the ship; the resolution slider still changes its sharpness.
3. New save, buy and place the mirror, land, die, ship leaves, back in orbit.

What was not tested: everything in game.
