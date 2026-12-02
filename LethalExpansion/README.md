> **Original mod: [LethalExpansion by HolographicWings](https://thunderstore.io/c/lethal-company/p/HolographicWings/LethalExpansion/)** ([source](https://github.com/HolographicWings/LethalExpansion), [LethalSDK source](https://github.com/HolographicWings/LethalSDK)). Please support the creator there.
>
> **This fork will be taken down immediately if HolographicWings asks.** It exists only so an amazing mod keeps working on newer versions of Lethal Company. All credit for LethalExpansion and LethalSDK goes to HolographicWings. If an official update comes out, use that instead.

# LethalExpansion v81 Fork

LethalExpansion, rebuilt for Lethal Company **v81**. The original is deprecated on Thunderstore and fails to load on v81, so every moon and scrap mod made with LethalSDK stopped working with it (Springfield, AllTheScrap, Druggie, Trophy and others). This brings them back. Everything below the line is the original README.

## What was broken on v81
- **The game moved DunGen** (its interior generator) out of its main assembly in v80. LethalExpansion and LethalSDK still looked for it in the old place, so the plugin failed to load (`TypeLoadException: ... DunGen.RuntimeDungeon`), and then failed again over 5,000 times while the game ran.
- **LethalSDK.dll contained its Unity editor tools.** The game's menu code (SoftMask) scans every loaded assembly; reading those editor types needs `UnityEditor`, which the game doesn't have, and it ended in more than 6,800 `SoftMask.UpdateMaskParameters` NullReferenceExceptions. Menus with soft masks broke too.
- Several game functions it patched or called changed: interiors are now chosen through `IndoorMapType`, the clock no longer returns its text, the whoopie cushion's trigger became a general one, a few constructors gained parameters.

## What this fork changes
- **Built against v81**: DunGen from its new place, the new interior and constructor shapes, `GrabbableObjectPhysicsTrigger` for whoopie-cushion scrap.
- **LethalSDK without the editor tools.** Same assembly name and version (`LethalSDK` 1.0.0.0), and every runtime class, field and method that modules use is still there (checked against both original LethalSDK builds; only the Unity editor windows and inspectors are gone). `TerrainChecker` is kept, as a plain component.
- **One LethalSDK for both loaders**: jockie's LethalExpansionCore shipped its own slightly different LethalSDK build. This fork's LethalSDK has both: the extra fields of HolographicWings' newest build (scrap cooldowns, planet lore, spawn blacklists) and Core's `interfaceType` on `SI_NetworkPrefabInstancier`.
- **Patches that copied whole game functions now let the game's own function run** and add only LethalExpansion's part, so v81's newer code isn't skipped:
  - interior generation: the per-moon fire exit amount is set just before the interior is built, and put back afterwards (the original left it changed for the next moons)
  - end-of-round despawn: `PreventScrapWipeWhenAllPlayersDie` now tells the game's own cleanup that not everyone died
  - the 24-hour clock replaces the game's clock only when that option is on
- **Source**: HolographicWings' newest source (1.3.46, the "Updated to V50" commit; Thunderstore stopped at 1.3.45), so nothing from a decompiler.
- **All 48 settings kept**, same names, sections and defaults, and **all of them are in LethalConfig's menu** if you have LethalConfig (optional). LethalExpansion's own settings menu (main menu, or O) still works too.
- **Polish**: no per-grab "Item Grabbed." log line, the mod list at start-up prints one line per mod LethalExpansion knows about instead of three for every mod, no compiler warnings, safer null checks.
- If an original LethalSDK.dll ever gets loaded instead of the fork's, the log says so plainly instead of failing later.

## One fork, two packages
LethalExpansion and jockie's LethalExpansionCore are the same mod at heart (Core is a slimmed-down fork of LethalExpansion that only loads LethalSDK modules), and both ship LethalSDK.dll. Mods depend on one or the other, so this folder builds **two Thunderstore packages from one source**:

| Package | Replaces | Plugin ID (same as the original) | Contains |
|---|---|---|---|
| **LethalExpansion v81 Fork** (this folder) | HolographicWings-LethalExpansion | `LethalExpansion` | LethalExpansion.dll, LethalSDK.dll, lethalexpansion.lem |
| **LethalExpansionCore v81 Fork** ([`Core/`](Core/)) | jockie-LethalExpansionCore | `com.github.lethalmods.lethalexpansioncore` | LethalExpansionCore.dll, the same LethalSDK.dll, Core's lethalexpansion.lem |

Why two and not one: each package has to keep its original's plugin ID so BepInEx skips that original, and the two originals behave differently (LethalExpansion also changes time, quota, scrap value and dungeon size; Core changes nothing on its own). Players who picked Core to avoid those changes keep that choice. Both packages share one LethalSDK build, so modules see the same classes either way. If both forks are installed, Core takes over and switches LethalExpansion off, exactly as the originals did (Core's `UseOriginalLethalExpansion` setting still flips that).

## If you have the original installed too
This fork keeps the original's plugin ID (`LethalExpansion`) and file names, with a higher version (81.x). BepInEx loads the fork and skips the original, and every mod that depends on the original keeps working. Thunderstore will still install the original as a dependency of those mods; that's fine.

## Tested
TESTS_GO_HERE

## Building
`sh build.sh` builds LethalSDK, both loaders and both Thunderstore zips (`dist/` and `Core/dist/`). Needs Lethal Company installed; set `GameDir` if it's not in the default Steam folder. LethalConfig is referenced from a test profile (set `LethalConfigDll` if yours is elsewhere); it isn't shipped.

## Licence
LethalExpansion and LethalSDK are HolographicWings' (DENIEL-VALERO Ewan), under the **MIT licence** (`LICENSE`, kept as is); LethalExpansionCore is jockie's fork of it under the same licence. This fork's changes are **GPL-3.0** (`LICENSE-GPL-3.0`).

---

ORIGINAL_README_GOES_HERE
