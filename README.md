> **Every fork here will be taken down immediately if its creator asks.** They exist only so amazing mods keep working on newer versions of Lethal Company. All credit for each mod goes to its creator. When an official update comes out, use that instead.

# Lethal Company mod forks

Other creators' Lethal Company mods, fixed to run on the current game version (v81). Each folder is one mod. Its `README.md` is the developer document: what our fork changes and how, every game method the shipped DLL patches, how it is built and every test run. Its `thunderstore/README.md` is the store page (disclaimer box, then the original README unchanged).

## Index

| Folder | Original | Creator | Current fork version | What our fork changes | Patched methods in the shipped DLL | Store README | Original licence |
|---|---|---|---|---|---|---|---|
| [`Diversity/`](Diversity/) | [Diversity: Remastered](https://thunderstore.io/c/lethal-company/p/IntegrityChaos/Diversity/) 3.1.0 | IntegrityChaos | Diversity v81 Patch 81.1.1 (a patch on top of the original) | A preloader patcher that fixes a cached copy of Diversity 3.1.0: rewrites its old `KillPlayer`, `HasLineOfSightToPosition`, `SpawnableEnemyWithRarity` and `DropAllHeldItemsServerRpc` calls, finds `DiversityDungeonGen.dll`, points FixPluginTypesSerialization at the copy, stops Diversity's save hook from skipping the game's save on quit, and keeps never-spawned poster network objects from being sent to joining players | 15 (4 run-time Harmony patches, 11 Diversity methods rewritten with Mono.Cecil; no game method rewritten) | [store](Diversity/thunderstore/README.md) | CC BY-NC-SA 4.0 |
| [`loaforcsSoundAPI_LethalCompany/`](loaforcsSoundAPI_LethalCompany/) | [loaforcsSoundAPI_LethalCompany](https://thunderstore.io/c/lethal-company/p/loaforc/loaforcsSoundAPI_LethalCompany/) 1.0.2 | loaforc | 81.1.0 | Rebuilt against v81 and LethalLevelLoader 1.7 (1.0.2 threw `TypeLoadException` at every landing); its LethalLevelLoader patches are applied by name (no warning without it); no errors thrown while sounds play; explicit player-context postfix; apparatus state resets on a new save | 7 | [store](loaforcsSoundAPI_LethalCompany/thunderstore/README.md) | GPL-3.0 |
| [`LCSoundTool/`](LCSoundTool/) | [LCSoundTool](https://thunderstore.io/c/lethal-company/p/no00ob/LCSoundTool/) 1.5.1 (deprecated) | no00ob | LCSoundTool v81 Fork 81.1.0 | Rebuilt for v81 (DunGen in its own assembly, NetcodePatcher 4.5.0 for Netcode 1.12); crash fixes, faster clip lookup on every sound played, file paths with special characters load, text handling that doesn't depend on the system language | 9 | [store](LCSoundTool/thunderstore/README.md) | MIT |
| [`CustomSounds/`](CustomSounds/) | [CustomSounds](https://thunderstore.io/c/lethal-company/p/Clementinise/CustomSounds/) 2.3.2 (deprecated) | Clementinise | CustomSounds v81 Fork 81.1.0 | The 2.3.2 code rebuilt from its released DLL (public source stops at 2.2.0) against v81 and the LCSoundTool v81 Fork; fixes a folder-listing bug; one bad sound file no longer stops the reload; cleaner logging; null-safe | 5 (only 2 are ever applied, as in 2.3.2) | [store](CustomSounds/thunderstore/README.md) | GPL-3.0 |
| [`LethalExpansion/`](LethalExpansion/) | [LethalExpansion](https://thunderstore.io/c/lethal-company/p/HolographicWings/LethalExpansion/) 1.3.45 (deprecated) | HolographicWings | LethalExpansion v81 Fork 81.0.0 (GitHub release only) | Rebuilt from the 1.3.46 source against v81's DunGen and interior types, with a LethalSDK that has no editor tools and loads ahead of the original's; LethalSDK moons get v81's indoor hazard list so they can be landed on; patches that replaced whole game methods now let the game's own code run; drop ships get the rope v81 expects; all 48 settings kept, plus LethalConfig | 42 patches on 38 game methods | [store](LethalExpansion/thunderstore/README.md) | MIT |
| [`LethalExpansion/Core/`](LethalExpansion/Core/) | [LethalExpansionCore](https://thunderstore.io/c/lethal-company/p/jockie/LethalExpansionCore/) 1.3.15 (deprecated) | jockie | LethalExpansionCore v81 Fork 81.0.0 (GitHub release only) | The 1.3.15 source rebuilt for v81 the same way, sharing that LethalSDK; switches off the newest LethalExpansion.dll; null-safe fire-exit fix | 19 patches on 18 methods | [store](LethalExpansion/Core/thunderstore/README.md) | MIT |
| [`VoodooEnemy/`](VoodooEnemy/) | [VoodooEnemy](https://thunderstore.io/c/lethal-company/p/Cantan/VoodooEnemy/) 2.1.0 | Cantan | VoodooEnemy v81 Patch 81.0.0 (a patch on top of the original; not released yet) | A preloader patcher that fixes a cached copy of VoodooEnemy 2.1.0: rewrites its old `TargetClosestPlayer`, `HasLineOfSightToPosition`, `PlayRandomClip` and `DropAllHeldItemsAndSync` calls (on v81 its AI threw every frame and the ghost never moved), points FixPluginTypesSerialization at the copy, and gives deaths from the ghost a Coroner line | 6 (5 call fixes in 3 VoodooEnemy methods rewritten with Mono.Cecil; Harmony: `Assembly.LoadFile`/`LoadFrom`, `VoodooEnemyAI.TeleportPlayerToRandomPos`, `PlayerControllerB.KillPlayer`) | [store](VoodooEnemy/thunderstore/README.md) | none (no licence, no public source) |
| [`VileVendingMachine/`](VileVendingMachine/) | [Vile Vending Machine](https://thunderstore.io/c/lethal-company/p/MeatBallDemon/VileVendingMachine/) 1.1.2 | MeatBallDemon, Louis Silva | Vile Vending Machine v81 Fork 81.0.0 (not released yet) | Rebuilt from the 1.1.2 source against v81 (its `EnableEnemyMesh`, `KillPlayer`, `HasLineOfSightToPosition` calls and the removed `EntranceTeleport.exitPoint`) and NetcodePatcher 4.5.0 (v81's Netcode never ran the old DLL's RPCs); all 22 settings in LethalConfig; Coroner line for being ground into a cola | 4 (the original's, unchanged) | [store](VileVendingMachine/thunderstore/README.md) | MIT |
| [`SkullEnemy/`](SkullEnemy/) | [Skull Enemy](https://thunderstore.io/c/lethal-company/p/Mikusch/SkullEnemy/) 1.2.0 | Mikusch | SkullEnemy v81 Fork 81.0.0 (not released yet) | Rebuilt from the 1.2.0 source against v81 (its `KillPlayer` call: on v81 the Skull threw an error every frame it touched a player and never killed them) and NetcodePatcher 4.5.0; loads after LethalLib; all its settings in LethalConfig; Coroner line for being caught by the Skull | 0 (no Harmony patches, as the original) | [store](SkullEnemy/thunderstore/README.md) | GPL-3.0 |
| [`HoarderBugUseItems/`](HoarderBugUseItems/) | [HoarderBugUseItems](https://thunderstore.io/c/lethal-company/p/mattplays/HoarderBugUseItems/) 1.0.3 | mattplays | HoarderBugUseItems v81 Patch 81.0.0 (a patch on top of the original; not released yet) | A preloader patcher that fixes a cached copy of HoarderBugUseItems 1.0.3: rewrites its old `PlayRandomClip` call (on v81 a hoarding bug holding a walkie-talkie threw an error every frame), skips the shotgun use when the bug watches nobody (the original threw every frame then), points FixPluginTypesSerialization at the copy, and gives being shot by a hoarding bug a Coroner line | 5 (1 call fix in 1 HoarderBugUseItems method rewritten with Mono.Cecil; Harmony: `Assembly.LoadFile`/`LoadFrom`, `HoarderBugUseItemPatch.ActivateShotgunItem` (2 prefixes + finalizer), `PlayerControllerB.KillPlayer`) | [store](HoarderBugUseItems/thunderstore/README.md) | none (no licence, no public source) |

The patched-method counts were generated on 2026-12-02 from the DLL inside each folder's latest `dist/` zip, using a Mono.Cecil scan for Harmony attributes, manual `Harmony.Patch` calls and MonoMod hooks, then cross-checked against the source. Each folder's README has the full table.

## How they work with the originals
A full fork keeps the original's BepInEx plugin ID with a higher version (81.x): if someone has both installed, BepInEx loads the fork and skips the original. Where a full re-upload isn't welcome on Thunderstore (Diversity), the fix is a patch that needs the original installed and changes nothing in its files: a BepInEx preloader patcher writes a fixed copy into the BepInEx cache and loads that instead.


## Deprecated

Moved into [Modpack Harmonizer](https://github.com/9-7-8/LC_ModpackHarmonizer/releases/tag/v0.1.2) 0.1.2, which carries both fixes; use that instead. The folders are kept in [`deprecated/`](deprecated/) for reference, and their releases stay up but get no updates.

| Folder | Original | What it fixed |
|---|---|---|
| [`deprecated/MirrorDecor/`](deprecated/MirrorDecor/) | [MirrorDecor](https://thunderstore.io/c/lethal-company/p/quackandcheese/MirrorDecor/) 1.3.3 | "Releasing render texture that is set as Camera.targetTexture!" after going back to the main menu |
| [`deprecated/MemeSoundboard/`](deprecated/MemeSoundboard/) | [MemeSoundboard](https://thunderstore.io/c/lethal-company/p/Flof/MemeSoundboard/) 1.1.2 | Its empty terminal info page made DawnLib throw on every host |

Retired 2026-12-10: the **Sell Bodies v81 Fork** (Entity378's SellBodiesFixed 1.14.1, made lighter). Our own [Extermination Crew](https://github.com/9-7-8/LC_ExterminationCrew/releases/tag/v0.2.0) 0.2.0 now leaves a body for every kill, made from the monster's own model; for Sell Bodies itself, use the maintained original. Kept in [`deprecated/SellBodiesFixed/`](deprecated/SellBodiesFixed/); its releases stay up but get no updates.

## Repository layout

| Path | What it is |
|---|---|
| `<fork>/README.md` | Developer document for that fork |
| `<fork>/thunderstore/` | Store README (disclaimer box + the original README), `ORIGINAL-README.md` (verbatim copy with its source), `manifest.json`, `icon.png` |
| `<fork>/CHANGELOG.md`, `TESTING.md`, `test-logs/` | What changed in each version; every test run; the logs of those runs |
| `<fork>/build.sh` | Builds the fork (dotnet; game and mod references come from a mod-manager profile) |
| `<fork>/dist/` | Release zips |
| `tools/package_fork.py` | Makes a Thunderstore zip from a fork folder and a built DLL; refuses a private word or a DLL that looks like test code (type names and decompiled code checked with ilspycmd). `--check <dll>` runs only the test-code check, for the build scripts that make their own zip (Diversity, SoundAPI) |
| `tools/fork_icon.py` | Puts the "v81 FORK" / "v81 PATCH" band on the original mod's icon |
| `tools/test_*.sh` | The automated one-player game tests (Modpack Builder smoke test: menu, new save, land, die, ship leaves, orbit) for each fork; `test_diversity_hook.sh` is the old test of an abandoned approach |

## Building
Each fork builds with `sh <fork>/build.sh`; see that folder's README for its requirements. Release builds carry no test code: the forks contain none of ours (the game checks drive them from outside through the Modpack Builder smoke test, its own DLL), and the originals' own debug settings and keys are player features. `tools/package_fork.py` refuses to package a DLL that looks otherwise.

## Testing
Every fork has its own Testing section and a table of every run, copied from its `TESTING.md` (LethalExpansion has its checks table and test logs instead). In short: each fork was tested by automated one-player runs (alone, with the original installed to show the fork wins, and in a large pack), and each also had automated two-client LAN checks on 2026-12-02 (alone and in a combined pack; results in each folder's `test-logs/*2client*/summary.md` and README). None has had a human two-player play yet, so their GitHub releases stay pre-releases until then.

## Licences
- **The original creators' code and files stay under their own licences**, named in each folder (`LICENSE-…` files) and in the table above.
- **Everything written for these forks** (patch tools, build scripts, fixes) is released under **GPL-3.0** (`LICENSE` in this folder), as far as each original's licence allows.
- Where an original's licence requires changed versions to keep that licence, a changed copy keeps it. The Diversity patch ships none of Diversity (it changes a copy on the player's own computer), so the patch itself is GPL-3.0; Diversity stays CC BY-NC-SA 4.0.
