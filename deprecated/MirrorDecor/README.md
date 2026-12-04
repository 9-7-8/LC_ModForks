> **Deprecated (2026-12-04).** This fix is moving into [Modpack Harmonizer](https://github.com/9-7-8/LC_ModpackHarmonizer) 0.1.2. Use that instead once it is released; this patch gets no more updates. If both are installed, the harmonizer skips its copy of the fix.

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
On v81, with MirrorDecor and MoreCompany (with cosmetics) installed, Unity logs this once after going back to the main menu, right after MoreCompany's `LANMenu startLAN Patched` line, even when no mirror was ever bought:

```
[Error  : Unity Log] Releasing render texture that is set as Camera.targetTexture!
```

MirrorDecor alone, and MoreCompany with cosmetics but without MirrorDecor, are clean. In the 125-mod test pack the error stayed with 81.0.0 of this patch (which only fixed `Resize`, below), so `Resize` is not the cause of this one.

What MirrorDecor's asset bundle (`mirror.assets`, read with UnityPy on 2026-12-04) holds:
- `Mirror` (the unlockable's prefab, a `NetworkObject` with `AutoParentToShip`, `PlaceableShipObject` and MirrorDecor's empty `MirrorScript`) has a child `Camera` object whose `Camera.m_TargetTexture` is the render texture `Mirror` (`Assets/Mirror/Materials/Mirror.renderTexture`, 2000 x 2000 in the bundle; MirrorDecor resizes it to its `MirrorResolution` setting, 512 by default).
- The `Mirror` material on the mirror's glass shows the same texture.

So the mirror texture is "set as Camera.targetTexture" for the whole session, through the prefab asset's camera, whether or not a mirror exists. Our reading (not yet proven in game): when the menu scene is rebuilt, Unity releases the texture (when unused assets are cleaned up, or through MirrorDecor's own `Resize`, below) while that camera still names it as its target, and logs the error.

A second, related path: MirrorDecor's static `MirrorDecor.Plugin.Resize(RenderTexture renderTexture, int width, int height)`, used by `UpdateMirrorRes` (from MirrorDecor's `Awake` and from its LethalSettings resolution slider's `OnInitialize` and `OnValueChanged`, when LethalSettings is installed):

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

It releases the texture every time, even when the size is unchanged, while cameras (the prefab's, and a live mirror's) still target it. LethalSettings builds the slider each time the main menu is built, and dragging the slider with a mirror in the ship goes through it too.

## The fix
1. **Only live mirrors hold the texture.** In `Plugin.Awake` (after MirrorDecor's own `Awake`, which loaded its bundle and registered the mirror), the patch reads MirrorDecor's `Plugin.Bundle`, loads the mirror texture by its path, and for every camera in the bundle's prefabs whose `targetTexture` is that texture: sets `targetTexture = null` and adds our `MirrorCameraTarget` component. That component (no serialized data, so it clones cleanly with the prefab) gives the camera the texture in `OnEnable`, but only on an instance in a scene (`gameObject.scene.IsValid()`; the prefab asset has none), and takes it away in `OnDisable` and `OnDestroy`. A placed mirror works as before; when the ship's scene unloads (back to the menu, quit), each mirror hands the texture back before anything is destroyed, and with no mirror nothing targets it at all.
2. **`Resize` never releases a targeted texture.** A Harmony prefix replaces `MirrorDecor.Plugin.Resize` (always returns `false`):
   1. A null texture: nothing to do (as in the original).
   2. Already `width` x `height` (the usual case when the menu is rebuilt): nothing is released.
   3. Otherwise (the slider was moved): every `Camera` whose `targetTexture` is that texture (`Resources.FindObjectsOfTypeAll<Camera>()`, so inactive ones count too) gets `targetTexture = null`; the texture is released and resized; then those cameras get it back (in a `finally`). Unity creates the texture again at the new size when it next renders.

MirrorDecor's own `Awake` calls `UpdateMirrorRes` once before this patch loads (BepInEx loads the dependency first); that one call is not changed, and no mirror is in a scene at that point.

Nothing else in MirrorDecor changes: the mirror, its price and store settings, its player-model and MoreCompany cosmetic patches, and its four config options (`Mirror` section: `MirrorEnabled`, `MirrorPrice`, `AlwaysAvailable`, `MirrorResolution`) are exactly as released. Adding a plain `MonoBehaviour` (not a `NetworkBehaviour`) to the network prefab doesn't change its network identity, so players without the patch can still play with players who have it.

### Settings
The patch has **no settings of its own**, so there's nothing to register with LethalConfig. MirrorDecor's settings stay MirrorDecor's (in `BepInEx/config/quackandcheese.mirrordecor.cfg` and its LethalSettings slider). **Coroner:** not applicable; the patch adds no ways to die.

## Patched methods and changed assets
Harmony ID `nine78.mirrordecor_v81_patch`. One Harmony patch, applied in `Plugin.Awake` with `Harmony.Patch` on the method looked up by name (`AccessTools.Method("MirrorDecor.Plugin:Resize", RenderTexture, int, int)`), so the patch DLL doesn't reference MirrorDecor's DLL. If a future MirrorDecor lacks the method, its bundle field or the texture, the patch logs an error and leaves that part alone.

| Type::Method | Patch kind | Skips original? | Why |
|---|---|---|---|
| `MirrorDecor.Plugin::Resize(RenderTexture, int, int)` (static, MirrorDecor 1.3.3) | Prefix (`ResizeFix.Prefix`) | Yes, always (replaces it) | Never release the render texture while a camera targets it; skip the release when the size is unchanged |

| Asset (MirrorDecor's bundle) | Change at load |
|---|---|
| Every prefab camera whose `targetTexture` is `Assets/Mirror/Materials/Mirror.renderTexture` (in 1.3.3: the `Camera` child of the `Mirror` prefab) | `targetTexture` cleared; `MirrorCameraTarget` added (gives the texture to live instances only) |

No game (Assembly-CSharp) methods are patched. No transpilers, no MonoMod hooks, no networking.

## How it works
- `src/Plugin.cs`: the BepInEx plugin. GUID `nine78.mirrordecor_v81_patch`, name "MirrorDecor v81 Patch", version 81.0.0. Hard `BepInDependency` on MirrorDecor's GUID `quackandcheese.mirrordecor`, so it loads after MirrorDecor and BepInEx skips it if MirrorDecor is missing. `Awake` runs `DetachPrefabCameras` (fix 1) and `PatchResize` (fix 2), and logs one line for each.
- `src/MirrorCameraTarget.cs`: the component on the mirror's camera.
- `src/ResizeFix.cs`: the replacement for `Resize`.
- The plugin has a different GUID from the original on purpose: both must load (this is a patch on top, not a replacement).

## Building
`sh build.sh` builds `bin/Release/netstandard2.1/MirrorDecorV81Patch.dll` (dotnet SDK, `netstandard2.1`, 0 warnings; warnings are errors), checks it for test code (`tools/package_fork.py --check`) and packs `dist/MirrorDecor_v81_Patch-81.0.0.zip` with `tools/package_fork.py`. References (not shipped): `BepInEx.dll` and `0Harmony.dll` (HarmonyX) from a mod-manager profile's `BepInEx/core` (`Core=...` to change it); `UnityEngine.dll`, `UnityEngine.CoreModule.dll` and `UnityEngine.AssetBundleModule.dll` from the game's `Lethal Company_Data/Managed` (`GameManaged=...`).

The zip holds only: `BepInEx/plugins/MirrorDecorV81Patch/MirrorDecorV81Patch.dll`, `manifest.json`, `icon.png`, `README.md` (the store README), `CHANGELOG.md` and `LICENSE-GPL-3.0`.

## Testing
The bug was traced by decompiling MirrorDecor 1.3.3's DLL and reading its asset bundle; the build has 0 warnings and its DLL passes the test-code check.

- 2026-12-04, v81, one player, 125-mod pack, with the first build (fix 2 only): the patch loaded ("Patched MirrorDecor.Plugin:Resize"), but the error still showed once after going back to the main menu, with no mirror bought. It reproduces with only MirrorDecor + MoreCompany (+ SimpleHats); MirrorDecor alone and MoreCompany + cosmetics alone are clean. This led to fix 1.
- 2026-12-04, v81, one player, the same 125-mod pack with the current build: the patch logged "Mirror prefab: 1 camera(s) now take the mirror texture only while a mirror is in the ship", and the whole run (menu, new save, land, die, ship leaves, orbit, quit) had 0 errors and 0 exceptions. No mirror was bought in this run.

To do (the GitHub release stays a pre-release until the two-client test):
1. New save, buy and place the mirror: it still shows a picture; the LethalSettings slider still changes its sharpness; land, die, ship leaves, back in orbit; back to the menu with the mirror placed: no error.
2. A second player (with and without the patch) sees the mirror work.
