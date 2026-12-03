> **This isn't our mod.** All credit goes to **jockie**, who made [LethalExpansionCore](https://thunderstore.io/c/lethal-company/p/jockie/LethalExpansionCore/). It is itself a fork of [LethalExpansion](https://thunderstore.io/c/lethal-company/p/HolographicWings/LethalExpansion/) by HolographicWings.
>
> We only updated it for Lethal Company **v81**, because the original hasn't been updated for v81. It exists only so the mod keeps working. **We'll take this fork down straight away if jockie asks.**
>
> **Original mod:** [LethalExpansionCore on Thunderstore](https://thunderstore.io/c/lethal-company/p/jockie/LethalExpansionCore/) · [source code](https://github.com/LethalMods/LethalExpansionCore)
>
> *What this fork changes:* rebuilt against v81's game code (it failed to load on v81), with LethalSDK without its editor tools, and moons can be landed on again. Like the original, it adds nothing on its own.

# LethalExpansionCore v81 Fork (developer README)

jockie's LethalExpansionCore 1.3.15, rebuilt for Lethal Company **v81**, so the scrap and moon mods that need it (PlushiesPlus, AlltheScrapsMod, MikuScrap and others) load again. Like the original, it adds nothing on its own: it only loads LethalSDK modules. This page is for modders and reviewers: what the fork changes, how it works, every method it patches and how it has been tested.

- **Store README** (the player page, the disclaimer box and the original README): [`thunderstore/README.md`](thunderstore/README.md); the original README on its own: [`thunderstore/ORIGINAL-README.md`](thunderstore/ORIGINAL-README.md), and collapsed at the end of this page.
- **Original:** [LethalMods/LethalExpansionCore](https://github.com/LethalMods/LethalExpansionCore) by jockie (MIT), [Thunderstore page](https://thunderstore.io/c/lethal-company/p/jockie/LethalExpansionCore/); itself a fork of HolographicWings' [LethalExpansion](https://github.com/HolographicWings/LethalExpansion).
- **Built from the same folder as** the [LethalExpansion v81 Fork](../README.md), sharing its LethalSDK.dll and `../shared/` code. Why two packages: [One fork, two packages](../README.md#installing-and-the-original-next-to-it).
- **Distribution:** GitHub release only (`LethalExpansionCore_v81_Fork-81.0.0.zip`), not on Thunderstore.
- **Licence:** the original code stays MIT (`LICENSE`); this fork's changes are GPL-3.0 (`LICENSE-GPL-3.0`).

## What the mod does
Loads LethalSDK modules (`.lem` asset bundles): their scrap goes into the game's item list and the moons' loot tables, their moons into the terminal, and their scenes are built from LethalSDK components. Nothing else in the game changes. If LethalExpansion is installed too, Core switches it off (or the other way round with `UseOriginalLethalExpansion`).

### Settings (7, `BepInEx/config/com.github.lethalmods.lethalexpansioncore.cfg`)
From the `Bind` calls in `src/LethalExpansion.cs` (`Settings.Bind`). All apply on the next start; all are registered with **LethalConfig** when it is installed (soft dependency).

| Section | Setting | Default | What it does |
|---|---|---|---|
| Core | IgnoreRequiredBundles | true | Load a bundle even if its required bundles are missing |
| Core | UseOriginalLethalExpansion | false | With both installed, run LethalExpansion and switch Core off instead |
| Core | LoadDefaultBundles | false | With both installed, also load LethalExpansion's default bundles |
| Moons & Scrap | ExcludedMoons | `hidden` | Comma-separated LethalSDK moons to leave out; `hidden` removes all hidden moons (better LethalLevelLoader compatibility) |
| Moons & Scrap | ExcludedScrap | (empty) | Comma-separated LethalSDK scrap to leave out |
| Main Menu | ShowVersionNumberOnMainMenu | true | Add "LE(core)v81.0.0" to the main menu's version text |
| Debug | DebugLogs | false | More logging (an original player option, not test code) |

## What this fork changes for v81, and how
Everything else is jockie's 1.3.15 source from GitHub (no decompiler). Changes are marked `v81 fork` in the source.

| Change | Why v81 broke it | Fix | Code touched |
|---|---|---|---|
| Built against v81 | v80 moved DunGen into `DunGen.dll`; the original failed with `TypeLoadException: DunGen.RuntimeDungeon` (about 6,800 exceptions per session, with the SoftMask errors) | References `DunGen.dll`; interiors through `IndoorMapType` (`dungeonFlowTypes[0].dungeonFlow`); v81 constructors | whole plugin, `src/LethalExpansion.cs` |
| LethalSDK without its editor tools, shared | The game's SoftMask menu code scans every assembly; LethalSDK's editor types need `UnityEditor` | One runtime-only LethalSDK (`../LethalSDK/`) for both forks, with Core's `interfaceType` on `SI_NetworkPrefabInstancier`; Core sets `SI_NetworkPrefabInstancier.UseNetworkDataComponent = false` to keep its own way of spawning network prefabs. Entrance data from `SI_NetworkDataInterfacing` is now applied on clients too | `../LethalSDK/`, `LethalExpansion.Awake` |
| Our LethalSDK.dll wins | The original packages ship LethalSDK.dll too and Thunderstore installs them next to the fork | Static constructor loads the LethalSDK.dll next to the plugin first; `IsForkSdk` logs a plain error and stops if an old one got in | `../shared/SdkCheck.cs` |
| Moons can be landed on | v81 spawns indoor hazards from `SelectableLevel.indoorMapHazards`, which LethalSDK moons lack | Each moon gets that list built from its old one | `../shared/MapHazards.cs`, `Terminal_Patch` (`AddMoons`), `Utils/VanillaAssetGatherer.cs`, `RoundManager.SpawnMapObjects` prefix |
| Switching off the right LethalExpansion | With the LethalExpansion v81 Fork installed, Thunderstore installs the original next to it; loading "LethalExpansion" by name could pick the original (which can't even be patched on v81), and both ran | `LoadLethalExpansion` loads the newest `LethalExpansion.dll` in the plugins folder (the one BepInEx is about to run) and patches its `Awake`; a pre-v81 build that can't be patched only gets a warning | `src/LethalExpansion.cs` |
| Fire exits | The fire exit fix threw on interiors without a fire exit prop, and when no round was running | Both cases are left alone | `Patches/DungeonGenerator_Patch.cs` |
| Drop ships on LethalSDK moons | v81's drop ship reads `ropes[0]` every frame | One hidden, unused rope | `../LethalSDK/Component/ScriptImporter.cs` |
| Empty asset-bank entries | One empty entry stopped the rest of a module's sounds and planet models | Skipped | `Patches/Terminal_Patch.cs` |
| Version and plugin ID | | GUID `com.github.lethalmods.lethalexpansioncore` unchanged, version 81.0.0, so BepInEx skips the original | `src/LethalExpansion.cs` |
| LethalConfig, polish | | Every setting registered; no compiler warnings | `../shared/LethalConfigSupport.cs` (shared with the LethalExpansion fork) |

## How it works
**Plugin:** `LethalExpansionCore.LethalExpansion` (`src/LethalExpansion.cs`). `Awake`: binds the settings, checks the LethalSDK build, finds LethalExpansion (if present) and either stops (with `UseOriginalLethalExpansion`) or patches LethalExpansion's `Awake` to do nothing, loads every `.lem` bundle (`Utils/AssetBundlesManager.cs`), hooks scene loading, applies the Harmony patch classes and turns on HDRP water support.

**Flow:** `GameNetworkManager.Start` (prefix) registers the network prefabs and scrap items of every module (each prefab used by one scrap only; non-whitelisted components removed, `Utils/ComponentWhitelist.cs`). `StartOfRound.Awake` (postfix) gathers the game's assets and adds module scrap and moons (`Terminal_Patch.AddContent`); `Terminal.Start` (prefix) adds the terminal keywords and routes. A modded moon's scene is loaded additively by `StartOfRound.StartGame`; `DungeonGenerator.Generate` gives a custom moon as many fire exits as it has entrances (and renumbers entrance ids) and restores the interior's own count afterwards.

**Networking:** no settings sync and no packets of its own. Every player needs the same modules, because moons and items are added locally in the same order; network prefabs are registered with Netcode's prefab handler (`Netcode/InactiveNetworkPrefabInstanceHandler.cs`, `MonoBehaviours/InactiveNetworkPrefabInstancier.cs`). A client whose `levelID` is beyond the moon list is put on moon 0 with an error (`StartOfRound.ChangeLevel`).

**Other files:** `Utils/VanillaItemInstancier.cs` and `Utils/VanillaAssetGatherer.cs` (the game's own items, audio and hazards that modules refer to by name), `Utils/AssetGather.cs`, `MonoBehaviours/AutoScrollText.cs`.

## Patched methods
Source: the shipped DLL in `dist/LethalExpansionCore_v81_Fork-81.0.0.zip` (LethalExpansionCore.dll), read with Mono.Cecil on 2026-12-02 (Harmony attributes), plus one manual patch found in the source (`Harmony.Patch` on a method looked up by reflection, which the attribute scan can't see). **19 patches on 18 methods** (17 game methods and LethalExpansion's `Awake`). No transpilers, no MonoMod hooks, no preloader patching.

| Type::Method | Patch kind | Can skip original? | Changed by our fork? | Why |
|---|---|---|---|---|
| AudioReverbTrigger::ChangeAudioReverbForPlayer | Postfix | | No | Hides a modded moon's water surface where the trigger disables weather |
| DunGen.DungeonGenerator::Generate | Prefix | | **Yes**: safe with no round running and with no fire exit prop | Custom moons: renumber entrances, fire exit count = entrances - 1 |
| DunGen.DungeonGenerator::Generate | Postfix | | No | Restores the interior's own fire exit count |
| EntranceTeleport::SetAudioPreset | Prefix | Yes: no `AudioReverbPresets` on the moon, or the preset index is out of range (plays the teleport audio itself) | No | Modded moons without reverb presets threw |
| EntranceTeleport::TeleportPlayer | Postfix | | No | Mutes the water surface's audio inside the building |
| GameNetworkManager::Start | Prefix | | Rebuilt for v81 | Registers module network prefabs and scrap |
| InteractTrigger::Start | Postfix | | No | Adds an "on stop interact" extension used by LethalSDK triggers |
| MenuManager::Awake | Postfix | | No | `ShowVersionNumberOnMainMenu` |
| RoundManager::SpawnMapObjects | Prefix | Yes: no `spawnableMapObjects` or no `indoorMapHazards` | **Yes**: also checks v81's `indoorMapHazards` | Moons with missing data threw |
| RoundManager::PlotOutEnemiesForNextHour | Prefix | Yes: no `enemySpawnChanceThroughoutDay` | No | Same |
| RoundManager::SpawnEnemiesOutside | Prefix | Yes: no `outsideEnemySpawnChanceThroughDay` | No | Same |
| RoundManager::SpawnDaytimeEnemiesOutside | Prefix | Yes: no `daytimeEnemySpawnChanceThroughDay` | No | Same |
| StartOfRound::StartGame | Postfix | | No | Loads a modded moon's scene additively |
| StartOfRound::SetMapScreenInfoToCurrentLevel | Postfix | | No | Restarts the auto-scrolling moon description |
| StartOfRound::ChangeLevel | Prefix (void; rewrites `levelID`) | No | No | Out-of-range moon id becomes 0 |
| StartOfRound::Awake | Postfix (in `Terminal_Patch`) | | Helpers changed (v81 hazard list, empty asset-bank entries) | Adds module scrap and moons |
| Terminal::Start | Prefix (in `Terminal_Patch`) | | No | Adds terminal keywords and routes for the moons |
| Terminal::TextPostProcess | Postfix | | No | Removes `[hidden]` lines (hidden moons) |
| LethalExpansion.LethalExpansion::Awake (in LethalExpansion.dll, if installed) | Prefix (manual `Harmony.Patch`) | **Always skips** | **Yes**: now targets the newest LethalExpansion.dll | Switches LethalExpansion off while Core runs |

## Building
From the folder above: `sh build.sh` builds LethalSDK and both loaders in **Release** and packages this one to `Core/dist/LethalExpansionCore_v81_Fork-<version>.zip` with `../../tools/package_fork.py` (LethalExpansionCore.dll, the shared LethalSDK.dll, Core's `lethalexpansion.lem`, `thunderstore/` files, CHANGELOG, licences). Needs .NET SDK, the game (`GameDir`) and LethalConfig.dll (`LethalConfigDll`; neither is shipped). Debug and Release compile the same code: the fork has no test code (our game checks drive it from outside). `package_fork.py` decompiles the DLL with ilspycmd and refuses to package it if its type names or code look like test code.

## Testing
All automated, all on 2026-12-02, Lethal Company v81. **Nobody has played this fork by hand or in multiplayer yet.** There is no `TESTING.md` for this fork; the record is the checks table below (single-player smoke runs, `../../tools/test_lethalexpansion_forks.sh`) and the two-client logs in [`test-logs/`](test-logs/). How a human two-player test should go: [HOW-TO-TEST.html](https://9-7-8.github.io/LC_ModForks/LethalExpansion/Core/test-logs/HOW-TO-TEST.html).

- **Single-player smoke run:** a test plugin plays by itself in a clean test profile (main menu, new save, land, die, ship takes off, alive again in orbit); the whole BepInEx log is read afterwards. The Springfield runs used the final 81.0.0 build; the alone and with-original runs used the build just before its last two fixes (Core switching off the right LethalExpansion, and the drop ship's rope), which those runs don't reach.
- **Automated two-client LAN check:** two copies of the game on one PC over LAN, driven by the Modpack Builder smoke-test plugin (host lands, carries scrap to the ship, takes off; client joins, dies, is alive again in orbit; both compare what they saw). Not human play.
- The one exception in every run is the game's own (`IngamePlayerSettings.waitToLoadSettings`, in vanilla too).

<details><summary>Every test run</summary>

Single-player smoke runs (the table as recorded on 2026-12-02):

| Check | Result |
|---|---|
| Original LethalExpansionCore 1.3.15 alone (before the fork) | Fails: `TypeLoadException` for `DunGen.RuntimeDungeon` plus SoftMask errors, about 6,800 exceptions in one session |
| Fork alone | 6/6 steps, no exceptions from the mod |
| Fork and original installed together | Original skipped by BepInEx ("a newer version exists"), fork loads, 6/6 steps, no exceptions from the mod |
| Fork with PlushiesPlus, AlltheScrapsMod and MikuScrap (originals installed too) | 98 of 98 scrap items registered and added, 6/6 steps, no errors |
| Both forks and both originals, with Springfield and the LethalExpansion scrap mods (AllTheScrap, Druggie, Trophy) | Originals skipped; Core switches LethalExpansion off, as the original did, and loads every module; landed on Springfield, 7/7 steps, no exceptions from the mods |

Automated two-client LAN checks (from the `summary.md` in each [`test-logs/`](test-logs/) folder):

| Date | Version | Mods | Result |
|---|---|---|---|
| 2026-12-02 | 81.0.0 | LethalExpansionCore v81 Fork 81.0.0, original LethalExpansionCore 1.3.15, AlltheScrapsMod 1.1.7, PlushiesPlus 3.6.0, MikuScrap 1.3.1 ([log](test-logs/2026-12-02-automated-2client-lan/)) | PASS: client joined, every step OK on both sides, host and client facts identical; 1 exception and 1 error on each side (most likely the game's own) |
| 2026-12-02 | 81.0.0 | Combined pack: all our mods and forks, 37 packages ([log](test-logs/2026-12-02-automated-2client-lan-combined-pack/)) | Failed: the client could not join. Cause: the Diversity v81 Patch 81.1.0, not this fork; fixed in Diversity v81 Patch 81.1.1, the combined pack not run again yet |

</details>

Springfield's moon asks for 5 scrap items no installed mod provides (battery, cannedfood, matchbox, pills, tape); Core warns about each and leaves them out. The other warnings in the log appear without any mods too.

## Installing, and the original next to it
Download `LethalExpansionCore_v81_Fork-81.0.0.zip` from this repository's releases and import it in r2modman / Thunderstore Mod Manager (Settings, "Import local mod"), or unzip its `BepInEx` folder into the game or profile folder. The fork keeps the original's plugin ID and file names with a higher version (81.x), so BepInEx loads the fork and skips the original; mods that depend on the original keep working.

## Known limits
- No human play and no human multiplayer yet; only the automated checks above.
- Every player needs the same modules (no sync or version check of its own).
- Modules that nest network objects in their prefabs log a Netcode warning; that's in the module's files.

## Licence and credits
- **LethalExpansionCore** is jockie's fork of HolographicWings' LethalExpansion, under the **MIT licence** (`LICENSE`, kept as is); LethalSDK is HolographicWings' (MIT).
- **This fork's changes** are **GPL-3.0** (`LICENSE-GPL-3.0`).
- Removed straight away if jockie asks.

---

<details><summary>The original README (as published by the original author)</summary>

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

</details>
