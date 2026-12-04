> **This isn't our mod.** All credit goes to **MeatBallDemon** (3D modelling, textures, animation, sound) and **Louis Silva** (programming), who made [Vile Vending Machine](https://thunderstore.io/c/lethal-company/p/MeatBallDemon/VileVendingMachine/). Please support the creators there.
>
> We only updated it for Lethal Company **v81**, because the original hasn't been updated since 2024. It exists only so the mod keeps working. **We'll take this fork down straight away if the creators ask.**
>
> **Original mod:** [Vile Vending Machine on Thunderstore](https://thunderstore.io/c/lethal-company/p/MeatBallDemon/VileVendingMachine/) · [source code](https://github.com/LouisSilva/LethalCompanyVileVendingMachine)
>
> *What this fork changes:* rebuilt from the original's source against v81's game code and the current NetcodePatcher. Same features and the same 22 settings, now also in LethalConfig; with Coroner installed, being ground into a cola gets its own line on the performance report.

# Vile Vending Machine v81 Fork (developer README)

Louis Silva's and MeatBallDemon's **Vile Vending Machine 1.1.2**, rebuilt from its public source for Lethal Company **v81**. This page is for modders and reviewers: what the fork changes and why, every game method it patches, how it's built and how it has been tested.

- **Store README** (the player page: disclaimer box, then the original README): [`thunderstore/README.md`](thunderstore/README.md); the original README on its own: [`thunderstore/ORIGINAL-README.md`](thunderstore/ORIGINAL-README.md).
- **Original:** [Vile Vending Machine on Thunderstore](https://thunderstore.io/c/lethal-company/p/MeatBallDemon/VileVendingMachine/) 1.1.2, last updated 2024-09-19. Source: [LouisSilva/LethalCompanyVileVendingMachine](https://github.com/LouisSilva/LethalCompanyVileVendingMachine), MIT licence. The fork starts from commit `4b2987d` ("made compatible with v64", the 1.1.2 release). The repo's one later commit (`785f4a2`, 2025-06-11, "stuff") was never released and isn't included: it turns the vending machine registry into a weakly-held singleton and drops its reset when the ship leaves.
- **Full fork, not a patch:** the source is public under MIT, which allows a rebuilt copy (our rule: a full fork when the source is public and the licence allows it).
- **Thunderstore or GitHub only:** the original hasn't been updated since v81 came out (2026-04-08), so under our rules this fork may go on Thunderstore. Nothing is released yet.
- **Plugin:** GUID `LethalCompanyVileVendingMachine` (the original's), version **81.0.0**, DLL `LethalCompanyVileVendingMachine.dll` (the original's assembly name: the asset bundle's scripts are bound to it). If both the fork and the original are installed, BepInEx loads the fork and skips the original. Hard dependency on LethalLib; soft dependencies on LobbyCompatibility (as the original), LethalConfig and Coroner.
- **Licence:** Louis Silva's code stays MIT ([`LICENSE-VileVendingMachine-MIT.txt`](LICENSE-VileVendingMachine-MIT.txt)); our changes and the two files we added (`src/Compat/`) are GPL-3.0 ([`LICENSE-GPL-3.0`](LICENSE-GPL-3.0)). The asset bundle (MeatBallDemon's models, textures, animations and sounds) isn't kept in this repo: `build.sh` takes it from the original 1.1.2 package and checks its SHA-256.

## What it does (the original mod, unchanged)
A vending machine spawns beside the main entrance or a fire exit, outside or inside. It never moves or chases anyone. Give it a piece of scrap and it gives back a Company Cola (worth 60 to 90 by default), but each trade raises the chance (from 1%, times 4.64 per cheap item) that it grabs you instead, grinds you up and drops a Crushed Company Cola. An expensive item lowers the chance. Also adds a Vile Vending Machine plushie as scrap. See the original README below the box on the store page.

## What the fork changes, and why
Every change from the 1.1.2 source is listed here (`git diff` against the original files shows the same).

| Change | Why v81 broke it | Fix | Where |
|---|---|---|---|
| Rebuilt against v81 | 1.1.2 was compiled against v64. v81 gave three game methods an extra optional last parameter, and C# bakes optional parameters into the caller, so the old DLL asks for signatures that no longer exist: `EnemyAI.EnableEnemyMesh(bool, bool)` (now also `tamperWithMeshes = false`), `PlayerControllerB.KillPlayer(Vector3, bool, CauseOfDeath, int, Vector3)` (now also `setOverrideDropItems = false`) and `PlayerControllerB.HasLineOfSightToPosition(Vector3, float, int, float)` (now also `layerMask = -1`). On v81 the machine's `Start` threw a MissingMethodException at `EnableEnemyMesh(false)`, so it never placed itself, and the grab would have thrown at `KillPlayer` | The same calls, compiled against v81, so they get v81's defaults (which do what the old methods did) | `VileVendingMachineServer.Start`, `PlacementSuccess`; `VileVendingMachineClient.KillTargetPlayer`, `IncreaseFearLevelForArmGrab` (no source change) |
| The door's exit point | v81 removed the field `EntranceTeleport.exitPoint`. The old game set it in `FindExitPoint`, together with `exitScript`, to the other door's `entrancePoint` | A small helper returns `exitScript.entrancePoint` (null until the game has found the other door, as `exitPoint` was) | `VileVendingMachineServer.ExitPoint`, used in `GetDoorTeleports` and `PlaceVendingMachine` |
| Network calls arrive | The 1.1.2 DLL was prepared by an old NetcodePatcher, which registers RPC handlers in `NetworkManager.__rpc_func_table`. v81's Netcode (1.12) only looks them up per type in `NetworkBehaviour.__rpc_func_table` (filled by `__initializeRpcs`), so every RPC of the machine and the cola was dropped, even the host's own | Built with NetcodePatcher 4.5.0 for Netcode 1.12 (`Evaisa.NetcodePatcher.MSBuild`), which generates `__initializeRpcs`/`__registerRpc` | `LethalCompanyVileVendingMachine.csproj` |
| Version | | `ModVersion` now comes from the build (81.0.0) instead of a second hard-coded "1.1.2" | `Plugin.cs` |
| LethalConfig (soft dependency) | (our standard) | All 22 settings registered with their own names, sections, defaults and descriptions: checkboxes, number fields, a text field, a dropdown for the plushie's level types. Settings read when a machine spawns (the General and Audio sections, the placement switches, the cola values) apply to the next machine without a restart; the rest (whether it spawns, its spawn weights, max amount, the plushie) need one, because they're registered with LethalLib at startup | `src/Compat/LethalConfigSupport.cs`, called from `Awake` |
| Coroner (soft dependency) | (our standard: the machine kills) | Cause `DeathEnemyVileVendingMachine`, registered in `Awake`, set on the grabbed player's own game right before `KillPlayer`. Lines in `coroner/Strings_en-us_vilevendingmachine.xml` (shipped to `BepInEx/config/EliteMasterEric-Coroner/`) | `src/Compat/CoronerSupport.cs`, one line in `VileVendingMachineClient.KillTargetPlayer` |

Unchanged on purpose (loyal to the original): every setting's name, section, default and description; the asset bundle; the GUID and assembly name; the Harmony ID (`LCM_VileVendingMachine|<version>`); LobbyCompatibility registration; the BinaryFormatter config sync (which never runs, see below).

### Settings (22, all the original's)
| Section | Setting | Default | Needs a restart |
|---|---|---|---|
| Vending Machine Spawn Values | Vending Machine Enabled | true | yes |
| Vending Machine Spawn Values | Vending Machine Spawn Rarity | All:30 | yes |
| Vending Machine Spawn Values | Max Amount | 1 | yes |
| Vending Machine Spawn Values | Can Spawn at Main Entrance | true | no |
| Vending Machine Spawn Values | Can Spawn at Fire Exit | false | no |
| Vending Machine Spawn Values | Can Spawn Outside | true | no |
| Vending Machine Spawn Values | Can Spawn Inside | true | no |
| Vending Machine Spawn Values | Always Spawn At Main Entrance First | true | no |
| Vending Machine Spawn Values | Use Relaxed Collider if Needed | true | no |
| General | Initial Kill Probability | 0.01 | no |
| General | Kill Probability Growth Factor | 4.64 | no |
| General | Kill Probability Reduction Factor | 0.25 | no |
| General | Expensive Item Scrap Value | -1 | no |
| Item Spawn Values | Company Cola Minimum Value / Maximum Value | 60 / 90 | no |
| Item Spawn Values | Crushed Company Cola Minimum Value / Maximum Value | 1 / 5 | no |
| Item Spawn Values | Vile Vending Machine Plushie Minimum value / Maximum value | 30 / 75 | yes |
| Item Spawn Values | Vile Vending Machine Plushie Spawn Value | 5 | yes |
| Item Spawn Values | Vile Vending Machine Plushie Spawn Level | All | yes |
| Audio | Sound Effects Volume | 1 | no (next machine) |

## Patched methods
The fork adds no patches. The original's four Harmony postfixes are unchanged, and every target still exists on v81 (checked against the v81 `Assembly-CSharp.dll`, 2026-12-04):

| Type::Method | Patch | What it does |
|---|---|---|
| StartOfRound::ShipLeave | Postfix `VendingMachineRegistry.ResetRegistryOnRoundEnd` | Clears the list of placed machines |
| BeltBagItem::PutObjectInBagLocalClient | Postfix `CompanyColaBehaviour.TriggerHeldActions` | A cola put in the belt bag runs its "held" logic |
| PlayerControllerB::ConnectClientToPlayerObject | Postfix `SyncedInstance<T>.InitializeLocalPlayer` | Meant to sync the host's config to clients. **Never applied** (see below) |
| GameNetworkManager::StartDisconnect | Postfix `SyncedInstance<T>.PlayerLeave` | Meant to go back to the local config after leaving. **Never applied** |

**The config sync has never run, in 1.1.2 either.** Its two patches sit in the open generic class `SyncedInstance<T>`, which Harmony's `PatchAll()` doesn't apply: in the two-client LAN run neither "Config sync request received" (host) nor "Successfully synced config with host." (client) was logged. Even if they ran, `VileVendingMachineConfig` isn't `[Serializable]` and holds `ConfigEntry` objects, so the host's BinaryFormatter would throw. Left as it is: making it work would be a rewrite, not a v81 fix, and the game has been played this way since 1.1.2 (each player uses their own settings; the host's game decides spawning and the grab chance).

`ilpatch check` (in `../Diversity/patcher/`) on the built DLL against the v81 game: **0 members missing** (the 1.1.2 DLL: 6).

## Building
`sh build.sh` (needs the .NET SDK, a Lethal Company profile with LethalLib, LethalConfig and Coroner for the references, and internet the first time). It downloads the original 1.1.2 package once into `original/` (not in git) for its asset bundle and checks the bundle's SHA-256, builds `LethalCompanyVileVendingMachine.csproj` with NetcodePatcher 4.5.0, and packs `dist/VileVendingMachine_v81_Fork-81.0.0.zip` with `../tools/package_fork.py`: the DLL and the bundle in `BepInEx/plugins/VileVendingMachine/`, the Coroner language file in `BepInEx/config/EliteMasterEric-Coroner/`, plus the store README, CHANGELOG, icon, manifest and both licences. No test code (the packager refuses a DLL that looks like test code).

## Testing
Automated runs on v81, 2026-12-04, one PC (details and every run in [`TESTING.md`](TESTING.md), logs in [`test-logs/`](test-logs/)):
- **Original alone:** its `Start` threw a `MissingMethodException` (`EnableEnemyMesh`), so the machine never placed itself.
- **Fork alone:** 0 errors; it spawned inside and placed itself at the main entrance.
- **With VoodooEnemy's patch, Coroner, LethalConfig and FixPluginTypesSerialization:** 0 errors; all 22 settings in LethalConfig.
- **Two clients over LAN** (one PC): both sides load the fork, and the host's machine places itself at the main entrance, with no error from the fork on either side.
- Not yet: trading and the grab (the automated test can't hand it an item), so Coroner's line for the grab hasn't been seen; any human play, or two real players.
