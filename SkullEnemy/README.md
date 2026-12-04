> **This isn't our mod.** All credit goes to **Mikusch**, who made [Skull Enemy](https://thunderstore.io/c/lethal-company/p/Mikusch/SkullEnemy/). Please support the creator there.
>
> We only updated it for Lethal Company **v81**, because the original hasn't been updated since 2024. It exists only so the mod keeps working. **We'll take this fork down straight away if Mikusch asks.**
>
> **Original mod:** [Skull Enemy on Thunderstore](https://thunderstore.io/c/lethal-company/p/Mikusch/SkullEnemy/) · [source code](https://github.com/Mikusch/LethalSkullEnemy)
>
> *What this fork changes:* rebuilt from the original's source against v81's game code (on v81 the Skull threw an error instead of killing the player it reached). Same features and the same settings, now also in LethalConfig; with Coroner installed, a death from the Skull gets its own line on the performance report.

# SkullEnemy v81 Fork (developer README)

Mikusch's **Skull Enemy 1.2.0**, rebuilt from its public source for Lethal Company **v81**. This page is for modders and reviewers: what the fork changes and why, every game method it patches, how it's built and how it has been tested.

- **Store README** (the player page: disclaimer box, then the original README): [`thunderstore/README.md`](thunderstore/README.md); the original README on its own: [`thunderstore/ORIGINAL-README.md`](thunderstore/ORIGINAL-README.md).
- **Original:** [Skull Enemy on Thunderstore](https://thunderstore.io/c/lethal-company/p/Mikusch/SkullEnemy/) 1.2.0, last updated 2024-03-30. Source: [Mikusch/LethalSkullEnemy](https://github.com/Mikusch/LethalSkullEnemy), GPL-3.0. The fork starts from commit `766ce17` ("Fix CHANGELOG typos"), the repo's last commit and the 1.2.0 release.
- **Full fork, not a patch:** the source is public under GPL-3.0, which allows a rebuilt copy (our rule: a full fork when the source is public and the licence allows it).
- **Thunderstore or GitHub only:** the original hasn't been updated since v81 came out (2026-04-08), so under our rules this fork may go on Thunderstore. Nothing is released yet.
- **Plugin:** GUID `SkullEnemy` (the original's), version **81.0.0**, DLL `SkullEnemy.dll` (the original's assembly name: the asset bundle's `SkullEnemyAI` script is bound to it). If both the fork and the original are installed, BepInEx loads the fork and skips the original. Hard dependency on LethalLib; soft dependencies on LethalConfig and Coroner. A small preloader patcher ships with it (below).
- **Licence:** GPL-3.0, the original's and ours ([`LICENSE-GPL-3.0`](LICENSE-GPL-3.0)). The asset bundle `skullassets` (the Skull's model, its sounds and its terminal entry) isn't kept in this repo: `build.sh` takes it from the original 1.2.0 package and checks its SHA-256 (the same file is in the source repo's `UnityProject/AssetBundles`).

## What it does (the original mod, unchanged)
Adds one indoor enemy, the Skull: a floating skull that can't be killed. It picks the closest player who is inside, turns towards their head and floats straight at them (2 m/s by default, through walls), laughing every 6 to 7 seconds. When it touches its target, that player dies. By default it only collides with its target and passes through everyone else. It spawns on Rend, Titan, Dine and modded moons (rarity 66), nowhere else by default. See the original README below the box on the store page.

## What the fork changes, and why
Every change from the 1.2.0 source is listed here (`git diff` against the original files shows the same).

| Change | Why v81 broke it | Fix | Where |
|---|---|---|---|
| Rebuilt against v81 | 1.2.0 was compiled against an older game. v81 gave `PlayerControllerB.KillPlayer(Vector3, bool, CauseOfDeath, int)` two more optional parameters (`positionOffset = default`, `setOverrideDropItems = false`), and C# bakes optional parameters into the caller, so the old DLL asks for a signature that no longer exists. On v81 the Skull threw a `MissingMethodException` in `OnCollideWithPlayer` on every physics frame while it touched its target, and the player never died | The same call, compiled against v81, gets v81's defaults, which do what the old method did (`KillPlayer(Vector3.zero, true, Unknown, 1, default, false)`) | `SkullEnemyAI.OnCollideWithPlayer` (no source change) |
| NetcodePatcher 4.5.0 | The original was prepared by NetcodePatcher 3. The Skull has no RPCs, but its `NetworkBehaviour` boilerplate now matches v81's Netcode 1.12 | `Evaisa.NetcodePatcher.MSBuild` 4.5.0 for Netcode 1.12 | `SkullEnemy.csproj` |
| Loads after LethalLib | The original had no `BepInDependency` on LethalLib and relied on load order | `[BepInDependency("evaisa.lethallib")]` | `Plugin.cs` |
| LethalConfig (soft dependency) | (our standard) | Every setting registered with its own name, section, default and description. The three `[General]` settings are read when a Skull spawns, so a change applies to the next Skull; the `[Spawning]` rarities need a restart (they're handed to LethalLib at startup) | `src/Compat/LethalConfigSupport.cs`, called from `Awake` |
| Only the fork's Skull loads when the original is installed too | BepInEx skips the original's plugin (same GUID, lower version), but FixPluginTypesSerialization (in many packs) hands Unity every DLL in `BepInEx/plugins`, so Unity also loaded the original `SkullEnemy.dll`, and the asset bundle bound its `SkullEnemyAI` script to the original's class: the old code ran (and threw on v81) and found no settings, because its plugin never started (seen in test run 3) | A small BepInEx preloader patcher, `BepInEx/patchers/SkullEnemyV81Fork/SkullEnemyV81Fork.Preloader.dll`: when the fork (assembly version 81+) is installed, it removes every older `SkullEnemy.dll` from FPTS's `PluginPaths` list (at startup, when FPTS loads, and in `Finish`). It changes no file and does nothing without FPTS or the original | `preloader/Preloader.cs` |
| Coroner (soft dependency) | (our standard: the Skull kills) | Cause `DeathEnemySkull`, registered in `Awake`, set on the dying player's own game right before `KillPlayer` (the game's cause stays `Unknown`, as in the original). Lines in `coroner/Strings_en-us_skullenemy.xml` (shipped to `BepInEx/config/EliteMasterEric-Coroner/`) | `src/Compat/CoronerSupport.cs`, one line in `SkullEnemyAI.OnCollideWithPlayer` |

Unchanged on purpose (loyal to the original): every setting's name, section, default and description; the asset bundle; the GUID, plugin name and assembly name; the movement (every player's game moves the Skull itself each frame, as in 1.2.0); the death animation.

### Settings (all the original's)
| Section | Setting | Default | Needs a restart |
|---|---|---|---|
| General | MovementSpeed | 2 | no (next Skull) |
| General | RotationSpeed | 2 | no (next Skull) |
| General | CanOnlyCollideWithTargetPlayer | true | no (next Skull) |
| Spawning | `<moon>Rarity`, one per LethalLib level type (`ExperimentationLevel` … `ModdedRarity`) | 66 on Rend, Titan, Dine and Modded; 0 elsewhere | yes |

The `[Spawning]` keys come from LethalLib's `Levels.LevelTypes`, as in the original, so with LethalLib 1.2.0 there are as many as that version has moons.

## Patched methods
None. Skull Enemy has no Harmony patches, and the fork adds none (its preloader only edits FixPluginTypesSerialization's list of paths). It overrides `EnemyAI.Start`, `Update` and `OnCollideWithPlayer` in its own `SkullEnemyAI`, as the original does.

`ilpatch check` (in `../Diversity/patcher/`) against the v81 game and LethalLib 1.2.0: the 1.2.0 DLL uses 1 member missing on v81 (`KillPlayer`, above); the fork's DLL: **0 missing**.

## Building
`sh build.sh` (needs the .NET SDK, a Lethal Company profile with LethalLib, LethalConfig and Coroner for the references, and internet the first time). It downloads the original 1.2.0 package once into `original/` (not in git) for its asset bundle and checks the bundle's SHA-256, builds `SkullEnemy.csproj` with NetcodePatcher 4.5.0, and builds `preloader/SkullEnemyV81Fork.Preloader.csproj`, and packs `dist/SkullEnemy_v81_Fork-81.0.0.zip` with `../tools/package_fork.py`: the DLL and `skullassets` in `BepInEx/plugins/SkullEnemy/`, the preloader in `BepInEx/patchers/SkullEnemyV81Fork/`, the Coroner language file in `BepInEx/config/EliteMasterEric-Coroner/`, plus the store README, CHANGELOG, icon, manifest and licence. No test code (the packager refuses a DLL that looks like test code).

## Testing
Automated runs on v81, 2026-12-04, one PC (details and every run in [`TESTING.md`](TESTING.md), logs in [`test-logs/`](test-logs/)):
- **Original alone:** the Skull reached the player and threw 1,905 `MissingMethodException`s (`KillPlayer`); the player didn't die.
- **Fork alone:** 0 errors; the Skull killed the player it touched.
- **Fork and original together, with Coroner, LethalConfig and FixPluginTypesSerialization:** BepInEx skips the original; with the fork's preloader only the fork's Skull loads (without it, FPTS made the Skull run the original's code). 0 errors; all 15 settings in LethalConfig; the Skull killed the player and Coroner's report gave **DeathEnemySkull**.
- **Two clients over LAN** (one PC): both sides load the fork with no error from it; the host's Skull targeted and chased the host player.
- Not yet: any human play, or two real players; passing through a player who isn't its target.
