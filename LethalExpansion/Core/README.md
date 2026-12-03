> **This isn't our mod.** All credit goes to **jockie**, who made [LethalExpansionCore](https://thunderstore.io/c/lethal-company/p/jockie/LethalExpansionCore/). It is itself a fork of [LethalExpansion](https://thunderstore.io/c/lethal-company/p/HolographicWings/LethalExpansion/) by HolographicWings.
>
> We only updated it for Lethal Company **v81**, because the original hasn't been updated for v81. It exists only so the mod keeps working. **We'll take this fork down straight away if jockie asks.**
>
> **Original mod:** [LethalExpansionCore on Thunderstore](https://thunderstore.io/c/lethal-company/p/jockie/LethalExpansionCore/) · [source code](https://github.com/LethalMods/LethalExpansionCore)
>
> *What this fork changes:* rebuilt against v81's game code (it failed to load on v81), with LethalSDK without its editor tools, and moons can be landed on again. Like the original, it adds nothing on its own.

# LethalExpansionCore v81 Fork

LethalExpansionCore 1.3.15, rebuilt for Lethal Company **v81**. The original is deprecated on Thunderstore and fails to load on v81, so the scrap and moon mods that need it stopped working (PlushiesPlus, AlltheScrapsMod, MikuScrap and others). This brings them back. Like the original, it adds nothing on its own: it only loads LethalSDK modules. Everything below the line is the original README.

## What was broken on v81
- **The game moved DunGen** (its interior generator) out of its main assembly in v80. The plugin and LethalSDK still looked for it in the old place, so the plugin failed to load (`TypeLoadException: ... DunGen.RuntimeDungeon`).
- **LethalSDK.dll contained its Unity editor tools**, and the game's menu code (SoftMask) scans every loaded assembly: that ended in about 6,800 `SoftMask.UpdateMaskParameters` NullReferenceExceptions per session, and broken menus.
- **Moons couldn't be landed on**: v81 spawns indoor hazards from a new list that LethalSDK moons don't have, so the game's hazard spawning threw and the landing never finished.
- A few game types it builds changed shape on v81 (interior types, constructors).

## What this fork changes
- **Built against v81** (DunGen from its new place, the new interior type and constructors).
- **LethalSDK without the editor tools**, shared with the [LethalExpansion v81 Fork](../): same assembly name and version, every runtime class, field and method modules use (checked against both original LethalSDK builds), and Core's `interfaceType` on `SI_NetworkPrefabInstancier` with Core's own way of spawning network prefabs.
- **Source**: jockie's 1.3.15 source from GitHub, so nothing from a decompiler.
- **All 7 settings kept**, same names, sections and defaults, and all of them in **LethalConfig's menu** if you have LethalConfig (optional; they apply on the next start, as before).
- **Moons get v81's indoor hazard list**, built from the moon's own list.
- **Polish**: the fire exit fix for custom moons no longer throws on interiors without a fire exit prop, and is safe when no round is running; empty entries in a module's asset bank (AllTheScrap has one) no longer stop the rest of that module's sounds and planet models; no compiler warnings.
- If an original LethalSDK.dll ever gets loaded instead of the fork's, the log says so plainly instead of failing later.

Why this is a separate package from the LethalExpansion v81 Fork, built from the same folder: see [One fork, two packages](../README.md#one-fork-two-packages). In short, each package keeps its original's plugin ID, and Core keeps doing nothing beyond loading modules.

## How to get it
This fork is a **GitHub release only**; it is not on Thunderstore. Download `LethalExpansionCore_v81_Fork-81.0.0.zip` from this repository's releases and import it in r2modman / Thunderstore Mod Manager (Settings, "Import local mod"), or unzip its `BepInEx` folder into your game or profile folder. Keep installing the scrap and moon mods from Thunderstore as usual.

## If you have the original installed too
This fork keeps the original's plugin ID (`com.github.lethalmods.lethalexpansioncore`) and file names, with a higher version (81.x). BepInEx loads the fork and skips the original, and every mod that depends on the original keeps working. If the LethalExpansion (v81 Fork or original) is installed as well, Core switches it off, as the original did; set `UseOriginalLethalExpansion` to `true` to do it the other way round.

## Our automated checks
**Help test it with two players:** [how to test](https://9-7-8.github.io/LC_ModForks/LethalExpansion/Core/test-logs/HOW-TO-TEST.html) gives the mods to install, who does what, and where to send the logs.

**Test logs:** [automated two-client LAN checks](https://github.com/9-7-8/LC_ModForks/tree/main/LethalExpansion/Core/test-logs): two copies of the game on one PC over LAN, driven by a test plugin. They catch basic multiplayer errors; they are our own automated checks, not human play.

These are our automated checks only: a scripted single-player run in a clean test profile (main menu, new save, land, die, ship takes off, alive again in orbit), with the whole BepInEx log read afterwards. **Nobody has played this fork by hand or in multiplayer yet.** If you do, please report what happens.

All on 2026-12-02, Lethal Company v81. The Springfield runs used the final 81.0.0 build; the alone and with-original runs used the build just before its last two fixes (Core switching off the right LethalExpansion, and the drop ship's rope), which those runs don't reach.

| Check | Result |
|---|---|
| Original LethalExpansionCore 1.3.15 alone (before the fork) | Fails: `TypeLoadException` for `DunGen.RuntimeDungeon` plus SoftMask errors, about 6,800 exceptions in one session |
| Fork alone | 6/6 steps, no exceptions from the mod |
| Fork and original installed together | Original skipped by BepInEx ("a newer version exists"), fork loads, 6/6 steps, no exceptions from the mod |
| Fork with PlushiesPlus, AlltheScrapsMod and MikuScrap (originals installed too) | 98 of 98 scrap items registered and added, 6/6 steps, no errors |
| Both forks and both originals, with Springfield and the LethalExpansion scrap mods (AllTheScrap, Druggie, Trophy) | Originals skipped; Core switches LethalExpansion off, as the original did, and loads every module; landed on Springfield, 7/7 steps, no exceptions from the mods |

The one exception in every run is the game's own (`IngamePlayerSettings.waitToLoadSettings`, in vanilla too). Springfield's moon asks for 5 scrap items no installed mod provides (battery, cannedfood, matchbox, pills, tape); Core warns about each and leaves them out. The other warnings in the log appear without any mods too.

## Building
From the folder above: `sh build.sh` builds both fork packages; this one goes to `Core/dist/`.

## Licence
LethalExpansionCore is jockie's fork of HolographicWings' LethalExpansion, under the **MIT licence** (`LICENSE`, kept as is). This fork's changes are **GPL-3.0** (`LICENSE-GPL-3.0`).

---

# LethalExpansionCore
This is a heavily de-bloated fork of [LethalExpansion](https://github.com/HolographicWings/LethalExpansion) down to the very core (adding scraps and moons with [LethalSDK](https://github.com/HolographicWings/LethalSDK-Unity-Project) modules). It acts as a simple library and does not add any features on its own\*. This is a drop in replacement for LethalExpansion and should be compatible with any mod relying on it. This is fully "compatible" with LethalExpansion, when both of the plugins are installed at the same time LethalExpansion will automatically be disabled unless the `UseOriginalLethalExpansion` setting is set to `true` in which case LethalExpansionCore will be disabled instead

\*There may still be some parts which are not required but the vast majority has been removed (I just haven't figured out what everything does yet)

The default modules from LethalExpansion are available in a separate package if you want or need them!  
[LethalExpansionCoreModules](https://thunderstore.io/c/lethal-company/p/jockie/LethalExpansionCoreModules)

## Features
- Support to load modules made with [LethalSDK](https://github.com/HolographicWings/LethalSDK-Unity-Project) to add new scraps and moons.

## Settings
* `IgnoreRequiredBundles`: Whether or not to allow a bundle to load without its required bundles, default `true`  
* `UseOriginalLethalExpansion`: Whether or not to use the original LethalExpansion instead of LethalExpansionCore when they are both loaded, default `false`  
* `LoadDefaultBundles`: Whether or not to load the default bundles from LethalExpansion when both LethalExpansion and LethalExpansionCore are present, default `false`  
* `ExcludedMoons`: Comma separated list of LethalExpansion based moons to exclude from the game, use `hidden` (without `) to remove all the hidden moons (for better LLL compatibility), default `hidden`  
* `ExcludedScrap`: Comma separated list of LethalExpansion based scrap to exclude from the game`  

## Changes
* 1.3.15
	* Fixed noisemaker (Thanks BuffMage)
	* Added a new setting `ShowVersionNumberOnMainMenu` (Thanks Masterscape)
* 1.3.14
	* Fixed fire exits not working properly on misconfigured moons
	* Fixed compatibility with LethalLevelLoader moons (for instance E Gypt)
	* Added the ability to exclude specific moons and scrap in the config
* 1.3.13
	* Fixed vanilla scrap not spawning on custom moons
* 1.3.12
	* Fixed an issue which resulted in a black screen when starting the game
* 1.3.11
	* Full support for the latest LethalSDK version
	* Fixed custom scrap not always spawning on custom moons
* 1.3.10
	* Fixed moons with misconfigured entrances not loading properly
	* Fixed entrance desync on moons with misconfigured entrances
* 1.3.9
	* LethalLevelLoader compatibility hotfix
* 1.3.8
	* Fixed dungeon desync in online mode which caused players to fall into the void or have a different dungeon layout than the host
	* Fixed fire exits not working properly when the map is misconfigured and has duplicate entrance ids, it will no longer generate fire exits for entrances which has an id of another entrance
	* Improved compatibility with other mods by adding moons and items earlier in the process
* 1.3.7
	* Fixed fire exits not working properly
	* Fixed entrance desync which caused
		* Mobs to ignore clients in the dungeon
		* Lightning strikes inside the dungeon
		* Probably a whole lot of other issues
* 1.3.6
	* Added "compatibility" with LethalExpansion, when both of the plugins are installed at the same time LethalExpansion will automatically be disabled unless the `UseOriginalLethalExpansion` setting is set to `true` in which case LethalExpansionCore will be disabled instead. This means you can now have both as dependencies without any issues!

## Credits
All credit goes to the original mod and its creator!  
https://github.com/HolographicWings/LethalExpansion  
https://thunderstore.io/c/lethal-company/p/HolographicWings/LethalExpansion
