> **This isn't our mod.** All credit goes to **HolographicWings**, who made [LethalExpansion](https://thunderstore.io/c/lethal-company/p/HolographicWings/LethalExpansion/).
>
> We only updated it for Lethal Company **v81**, because the original hasn't been updated for v81. It exists only so the mod keeps working. **We'll take this fork down straight away if HolographicWings asks.**
>
> **Original mod:** [LethalExpansion on Thunderstore](https://thunderstore.io/c/lethal-company/p/HolographicWings/LethalExpansion/) · [source code](https://github.com/HolographicWings/LethalExpansion)
>
> *What this fork changes:* rebuilt against v81's game code (it failed to load on v81), LethalSDK without its editor tools, and moons can be landed on again. All 48 settings kept.

# LethalExpansion v81 Fork (developer README)

HolographicWings' LethalExpansion (newest source, 1.3.46), rebuilt for Lethal Company **v81**, so the moon and scrap mods made with LethalSDK (Springfield, AllTheScrap, Druggie, Trophy and others) load again. This page is for modders and reviewers: what the fork changes, how the mod works, every game method it patches and how it has been tested.

- **Store README** (the player page, the disclaimer box and the original README): [`thunderstore/README.md`](thunderstore/README.md); the original README on its own: [`thunderstore/ORIGINAL-README.md`](thunderstore/ORIGINAL-README.md), and collapsed at the end of this page.
- **Original:** [HolographicWings/LethalExpansion](https://github.com/HolographicWings/LethalExpansion) (MIT) and its [Thunderstore page](https://thunderstore.io/c/lethal-company/p/HolographicWings/LethalExpansion/); LethalSDK from [HolographicWings/LethalSDK-Unity-Project](https://github.com/HolographicWings/LethalSDK-Unity-Project) (MIT).
- **Sister package:** the [LethalExpansionCore v81 Fork](Core/) (jockie's slimmed-down fork), built from this same folder.
- **Distribution:** GitHub release only (`LethalExpansion_v81_Fork-81.0.0.zip`), not on Thunderstore.
- **Licence:** the original code stays MIT (`LICENSE`); this fork's changes are GPL-3.0 (`LICENSE-GPL-3.0`).

## What the mod does
LethalExpansion is two things in one plugin:
1. **A loader for LethalSDK modules** (`.lem` asset bundles): it adds their scrap to the game's item list and to every moon's loot table, adds their moons to the terminal (routes, Moon Catalogue, prices, weather) and builds each modded moon's scene, entrances, drop ship, water and network objects from LethalSDK components.
2. **A set of game tweaks**: time speed and length of day, deadline, quota curve, starting credits and quota, scrap amount and value, interior size, route prices, ship item cap, a 24-hour clock, the clock inside the ship, weight in kilograms, landmines that ignore light dropped items, keeping scrap when everyone dies, an automatic deadline that grows with the quota, a light to see the orbited planet, and its own settings menu (main menu button, or **O**).

### Settings (48, `BepInEx/config/LethalExpansion.cfg`)
Defaults from the `ConfigItem` list in `src/LethalExpansion.cs` (`ConfigManager` binds each one). "Synced" = the host's value is sent to clients.

| Section | Setting | Default | Range | Synced | What it does |
|---|---|---|---|---|---|
| Time | GlobalTimeSpeedMultiplier | 1.4 | 0.1 to 3 | yes | Global time speed |
| Time | NumberOfHours | 18 | 6 to 20 | no | Length of a day in hours (starts at 6 AM; 18 = midnight) |
| Expeditions | DeadlineDaysAmount | 3 | 1 to 9 | yes | Days per quota |
| Expeditions | StartingCredits | 60 | 0 to 1000 | yes | Starting credits |
| Expeditions | StartingQuota | 130 | 0 to 1000 | yes (optional) | Starting quota |
| Expeditions | PreventScrapWipeWhenAllPlayersDie | false | | no | Keep the ship's scrap when everyone dies |
| Expeditions | AutomaticDeadline | false | | no | Add deadline days as the quota grows |
| Expeditions | AutomaticDeadlineStage | 300 | 100 to 3000 | no | One more day each time the quota passes this |
| Expeditions | MaxItemsInShip | 45 | 10 to 500 | no | Ship item cap |
| Expeditions | QuotaIncreaseSteepness | 16 | 0 to 32 | yes | Quota curve steepness |
| Expeditions | QuotaBaseIncrease | 100 | 0 to 300 | yes | Quota base increase |
| Expeditions | DisableSpaceLightInOrbit | false | | no | Turn off the planet light (automatic with SpaceSunShine) |
| Moons | MoonsRoutePricesMultiplier | 1 | 0 to 5 | no | Route price multiplier |
| Dungeons | ScrapAmountMultiplier | 1 | 0 to 10 | no | Scrap amount |
| Dungeons | ScrapValueMultiplier | 0.4 | 0 to 10 | no | Scrap value |
| Dungeons | MapSizeMultiplier | 1.5 | 0.8 to 10 | no | Interior size |
| Dungeons | PreventMineToExplodeWithItems | false | | no | Light items dropped on a mine don't set it off |
| Dungeons | MineActivationWeight | 0.15 | 0.01 to 5 | no | Weight that counts as "heavy" (0.15 = 16 lb, a player = 2.0) |
| HUD | WeightUnit | 0 | 0 to 2 | no | 0 = lb, 1 = kg, 2 = both |
| HUD | ConvertPoundsToKilograms | true | | no | Convert the number when WeightUnit = 1 |
| HUD | 24HoursClock | false | | no | 24-hour clock |
| HUD | ClockAlwaysVisible | false | | no | Clock visible inside the ship |
| HUD | ShowMoonWeatherInCatalogue | true | | yes | Weather in the Moon Catalogue |
| HUD | ShowMoonRankInCatalogue | false | | yes | Rank in the Moon Catalogue |
| HUD | ShowMoonPriceInCatalogue | false | | yes | Route price in the Moon Catalogue |
| HUD | HideModSettingsMenu | false | | no | Hide the main-menu button (O still opens it; restart) |
| HUD | HideVersionNumberInMainMenu | false | | no | Hide "LEv81.0.0" in the main menu (restart) |
| Modules | LoadModules | true | | no | Load LethalSDK modules (restart); off = play with vanilla players |
| Modules | LegacyMoonLoading | false | | yes | Load moons synchronously (old behaviour) |
| Lobby | KickPlayerWithoutMod | false | | yes | Kick players without LethalExpansion (always done when LoadModules is on) |
| Compatibility | BrutalCompanyPlusCompatibility | false | | yes | Leave quota settings to Brutal Company Plus |
| Compatibility | LethalAdjustmentsCompatibility | false | | yes | Leave interior settings to Lethal Adjustments |
| Compatibility | CoomfyDungeonCompatibility | false | | yes | Leave interior size and scrap to CoomfyDungeon |
| Compatibility | MoreMoneyStartCompatibility | false | | yes | Leave starting credits to MoreMoneyStart |
| Compatibility | ExtraDaysToDeadline | false | | yes | Leave deadline days to ExtraDaysToDeadline |
| Compatibility | AdvancedCompanyCompatibility | false | | yes | Leave some settings to AdvancedCompany |
| Compatibility Advanced | PatchGlobalTimeSpeedMultiplier, PatchNumberOfHours, PatchDeadlineDaysAmount, PatchStartingQuota, PatchStartingCredits, PatchBaseIncrease, PatchIncreaseSteepness, PatchScrapValueMultiplier, PatchScrapAmountMultiplier, PatchMapSizeMultiplier, PatchMaxShipItemCapacity (11 settings) | false | | yes | Each one turns off LethalExpansion's change to that value, for other mods |
| Debug | SettingsDebug | false | | no | Print every setting to the console (an original player feature, not test code) |

Every setting is also registered with **LethalConfig** when it is installed (soft dependency, `src/Utils/LethalConfigSupport.cs`); `LoadModules`, `HideModSettingsMenu` and `HideVersionNumberInMainMenu` are marked as needing a restart.

## What this fork changes for v81, and how
Everything else is HolographicWings' 1.3.46 source as published (no decompiler). Changes are marked `v81 fork` in the source.

| Change | Why v81 broke it | Fix | Code touched |
|---|---|---|---|
| Built against v81 | v80 moved DunGen out of `Assembly-CSharp` into `DunGen.dll`; the original failed with `TypeLoadException: DunGen.RuntimeDungeon` (about 17,600 exceptions per session) | References `DunGen.dll`; interiors through v81's `IndoorMapType` (`dungeonFlowTypes[i].dungeonFlow`); v81 constructors | whole plugin and LethalSDK (`LethalSDK/Component/ScriptImporter.cs`) |
| LethalSDK without its editor tools | The game's SoftMask menu code scans every loaded assembly; LethalSDK's editor types need `UnityEditor`, which the game lacks (6,800+ `SoftMask.UpdateMaskParameters` exceptions, broken menus) | `LethalSDK/` is the runtime part only: same assembly name and version 1.0.0.0, every runtime class, field and method modules use, checked against both original LethalSDK builds; Core's `interfaceType` on `SI_NetworkPrefabInstancier` merged in | `LethalSDK/` |
| Our LethalSDK.dll wins | The original packages also ship LethalSDK.dll and Thunderstore installs them next to the fork; BepInEx loaded whichever came first | The plugin's static constructor loads the LethalSDK.dll next to it before any LethalSDK type is touched; `IsForkSdk` logs a plain error and stops if an old one got in first | `shared/SdkCheck.cs`, `LethalExpansion..cctor`, `LethalExpansion.Awake` |
| Moons can be landed on | v81 spawns indoor hazards from the new `SelectableLevel.indoorMapHazards`; LethalSDK moons only fill `spawnableMapObjects`, so `RoundManager.SpawnMapObjects` threw and the landing never finished | Each modded moon gets an `indoorMapHazards` list built from its old one, reusing the game's own `IndoorMapHazardType` wherever the prefab matches | `shared/MapHazards.cs`, `Terminal_Patch.AddMoons` / `GatherAssets`, `RoundManager.SpawnMapObjects` prefix |
| End-of-round despawn | The original replaced `RoundManager.DespawnPropsAtEndOfRound` with its v45 copy (would skip v81's cruisers, belt bags and newer drop call) | The game's own method runs; with `PreventScrapWipeWhenAllPlayersDie` on, a prefix sets `allPlayersDead = false` for the call and a finalizer restores it | `RoundManager_Patch` |
| Interior generation | The original replaced `RoundManager.GenerateNewFloor` with its v45 copy (skipped v81's interior type, tile bounds, culling depth, ambience) | The game's method runs; a prefix keeps only the random-seed check, and a `RuntimeDungeon.Generate` prefix sets the moon's fire exit count just before generation and puts the interior's own count back afterwards (the original left it changed for later moons) | `RoundManager_Patch`, `RuntimeDungeon_Patch` |
| Clock | v81's `HUDManager.SetClock` no longer returns the text; the original's copy failed to patch | The game's clock runs unless `24HoursClock` is on; then the prefix writes the 24-hour text and skips the original | `HUDManager_Patch.SetClock_Prefix_Patch` |
| Whoopie-cushion scrap | v81 turned `WhoopieCushionTrigger` into the general `GrabbableObjectPhysicsTrigger` | Scrap from modules uses the new component | `GameNetworkManager_Patch.Start_Prefix` |
| Drop ships on LethalSDK moons | v81's `ItemDropship` reads `ropes[0]` every frame; modules made before v81 have none (an exception every frame) | The SDK drop ship gets one hidden, unused rope, a rope destination and a vehicle delivery point | `LethalSDK/Component/ScriptImporter.cs` (`SI_ItemDropship.Awake`) |
| Duplicate routes | The original's route cleanup removed one of the game's own words for Dine | A route counts as a duplicate only if both the word and the result match | `Terminal_Patch.Hotfix_DoubleRoutes` |
| Empty asset-bank entries | One empty entry (AllTheScrap has one) stopped the rest of a module's sounds and planet models from loading | Empty entries are skipped | `Terminal_Patch.GatherAssets` |
| Other copies of `lethalexpansion.lem` | The original packages ship their own copy next to the fork | Skipped quietly instead of warning | `Utils/AssetBundlesManager.cs` |
| Version and plugin ID | | Plugin GUID `LethalExpansion` and assembly name unchanged, version 81.0.0, so BepInEx loads the fork and skips the original; `CompatibleGameVersions = { 81 }` | `src/LethalExpansion.cs`, `LethalExpansion.csproj` |
| LethalConfig | | Every setting registered (soft dependency) | `src/Utils/LethalConfigSupport.cs` |
| Log polish | | One line per installed mod LethalExpansion has a compatibility note for (the original printed three, two blank, for every plugin); no "Item Grabbed." line on every pickup; no compiler warnings; safer null checks | `LethalExpansion.Awake` and others |

## How it works
**Plugin:** `LethalExpansion.LethalExpansion` (`src/LethalExpansion.cs`), GUID `LethalExpansion`. Soft dependencies (load order only): MoreCompany, MoonOfTheDay, LandmineFix, SpaceSunShine, Nie_SpaceShipDoor, LethalConfig.

**Start-up (`Awake`):** registers the 48 settings with `ConfigManager` and LethalConfig, checks the LethalSDK build (`SdkCheck.IsForkSdk`), loads every `.lem` bundle in the plugins folder (`Utils/AssetBundlesManager.cs`; checks each module's manifest and required bundles), hooks `SceneManager.sceneLoaded` / `sceneUnloaded`, applies the Harmony patch classes and the four manual monster patches, and turns on water support in the HDRP asset.

**Scenes (`OnSceneLoaded`):**
- `MainMenu`: resets the session flags, builds the settings menu (`Utils/HUD/SettingsMenu.cs`), shows a kick reason or compatibility popups.
- `SampleSceneRelay` (the ship): waits for the session (`waitForSession`). The host applies its settings and patches the terminal at once; a client first asks the host for its settings (`hostconfig`), then patches. `Terminal_Patch.MainPatch` gathers the game's assets (`Utils/AssetGather.cs`), adds module scrap (`AddScraps`, `AddScrapsRecursive`) and moons (`AddMoons`: a `SelectableLevel`, terminal keywords and nodes, route prices, the v81 hazard list), and updates the Moon Catalogue.
- A modded moon's scene (`Assets/Mods/...`) is loaded additively by `StartOfRound.StartGame`; its LethalSDK components (`SI_*` in `LethalSDK/Component/ScriptImporter.cs`) turn into the game's own components (entrances, drop ship, water, interact triggers, audio reverb, network prefab spawners). `RoundManager.LoadNewLevel` is held back until the moon's dungeon generator is ready (unless `LegacyMoonLoading`).

**Networking (host vs client):** LethalExpansion has no RPCs of its own for its sync. `Utils/NetworkPacketManager.cs` sends packets as chat messages through `HUDManager.AddTextToChatOnServer`, framed as `[sync]type|sender>destination|header=payload[sync]`; the `HUDManager.AddChatMessage` prefix hides them from the chat and hands them to `Utils/ChatMessageProcessor.cs`. Packets: `clientinfo` (the host asks each joining client for its LethalExpansion version and module list, and kicks it with a reason if they differ, or if it has no LethalExpansion while `LoadModules` or `KickPlayerWithoutMod` is on), `hostconfig` (synced settings), `hostweathers` (the host picks the weathers and sends them; clients skip `StartOfRound.SetPlanetsWeather` and ask for them), `networkobjectdata` (entrance ids and reverb presets of modded entrances, `EntranceTeleport_Extension`), `kickreason`. Players without LethalExpansion can join only with `LoadModules` off. A client joining a lobby that is orbiting a modded moon is first shown moon 0 (`StartOfRound.ChangeLevel` prefix) until the modded moons are added.

**Other files:** `src/Extenders/` (extra per-object data kept in `ConditionalWeakTable`s: fire exit overrides per level, landmine weight per item), `src/MonoBehaviours/` (settings menu UI, auto-scrolling level text, tooltips), `src/Utils/ComponentWhitelists.cs` (components a module's prefabs may keep; others are removed), `src/Utils/PopupManager.cs`.

## Patched methods
Source: the shipped DLL in `dist/LethalExpansion_v81_Fork-81.0.0.zip`, read with Mono.Cecil on 2026-12-02 (Harmony attributes and `AccessTools.Method` + `Harmony.Patch` calls), checked against the source. **42 patches on 38 game methods**: 38 from `[HarmonyPatch]` classes and 4 manual postfixes in `LethalExpansion.Awake`. No transpilers, no MonoMod hooks, no preloader patching.

"Can skip" = the prefix returns `bool` and returns `false` in some case (the game's method then doesn't run, and other mods' prefixes on it may be skipped too).

| Type::Method | Patch kind | Can skip original? | Changed by our fork? | Why |
|---|---|---|---|---|
| AudioReverbTrigger::ChangeAudioReverbForPlayer | Postfix | | No | Hides a modded moon's water surface where the trigger disables weather |
| EntranceTeleport::SetAudioPreset | Prefix | Yes: the moon has no `AudioReverbPresets`, or the preset index is out of range (plays the teleport audio itself) | No | Modded moons without reverb presets threw here |
| EntranceTeleport::TeleportPlayer | Postfix | | No | Mutes the water surface's audio inside the building, unmutes it outside |
| EntranceTeleport::Awake | Postfix | | No | Adds `EntranceTeleport_Extension` to modded entrances (entrance id and reverb preset from network data) |
| GameNetworkManager::Start | Prefix | | Yes: `GrabbableObjectPhysicsTrigger` | Game-version warning; registers LethalExpansion's and every module's network prefabs and scrap items, strips non-whitelisted components |
| GrabbableObject::GrabItem | Prefix | | No | Picking an item up off a landmine removes its weight from the mine |
| HUDManager::AddChatMessage | Prefix | Yes: the message is a `[sync]` packet (hidden and processed) | No | LethalExpansion's chat-based sync |
| HUDManager::Update | Postfix | | No | Weight in kg or both units (`WeightUnit`) |
| HUDManager::SetClock | Prefix | Yes: `24HoursClock` on | **Yes**: was a full replacement that failed to patch on v81; now only the 24-hour option replaces it | 24-hour clock |
| HUDManager::SetClockVisible | Postfix | | No | `ClockAlwaysVisible` |
| InteractTrigger::Start | Postfix | | No | Adds `InteractTrigger_Extension` (fires `onStopInteract` when a player leaves a touch trigger), used by LethalSDK triggers |
| Landmine::OnTriggerEnter | Prefix | Yes: `PreventMineToExplodeWithItems` on and the item is lighter than `MineActivationWeight` | No | Light items don't arm the mine |
| Landmine::OnTriggerEnter | Postfix | | No | Adds the weight of a player, body or item to the mine |
| Landmine::OnTriggerExit | Prefix | Yes: `PreventMineToExplodeWithItems` on and the weight still on the mine is at least `MineActivationWeight` | No | Removes weight; the mine only goes off when the weight is lifted |
| MenuManager::StartHosting | Postfix | | No | Marks this game as host and the session as started |
| MenuManager::StartAClient | Postfix | | No | Marks this game as a (LAN) client |
| MenuManager::Awake | Postfix | | No | Adds "LEv81.0.0" to the version text (`HideVersionNumberInMainMenu`) |
| MenuManager::ConfirmHostButton | Prefix | Yes: the Challenge Moon save (`saveFileNum == -1`) | No | Shows a popup instead; LethalExpansion can't run the Challenge Moon |
| MenuManager::Update | Prefix (named `Update_Postfix`) | | No | **O** opens and closes the settings menu in the main menu |
| RoundManager::DespawnPropsAtEndOfRound | Prefix | | **Yes**: was a full replacement (v45 copy) | `PreventScrapWipeWhenAllPlayersDie`: hides `allPlayersDead` from the game's cleanup |
| RoundManager::DespawnPropsAtEndOfRound | Finalizer | | **Yes** (new) | Puts `allPlayersDead` back, even if the method threw |
| RoundManager::SpawnMapObjects | Prefix | Yes: the level has no `spawnableMapObjects` or no `indoorMapHazards` | **Yes**: also checks v81's `indoorMapHazards` | Moons with missing data threw |
| RoundManager::PlotOutEnemiesForNextHour | Prefix | Yes: no `enemySpawnChanceThroughoutDay` curve | No | Moons with missing data threw |
| RoundManager::SpawnEnemiesOutside | Prefix | Yes: no `outsideEnemySpawnChanceThroughDay` curve | No | Same |
| RoundManager::SpawnDaytimeEnemiesOutside | Prefix | Yes: no `daytimeEnemySpawnChanceThroughDay` curve | No | Same |
| RoundManager::AdvanceHourAndSpawnNewBatchOfEnemies | Prefix | No (returns `bool`, always `true`) | No | A quota of 0 is set to 1 for the call (the game divides by it) |
| RoundManager::AdvanceHourAndSpawnNewBatchOfEnemies | Postfix | | No | Puts the quota back to 0 |
| RoundManager::LoadNewLevel | Prefix | Yes: the moon's dungeon generator isn't ready and `LegacyMoonLoading` is off (it waits up to 10 s, then calls `LoadNewLevel` again) | No | Asynchronous moon loading |
| RoundManager::GenerateNewFloor | Prefix | | **Yes**: was a full replacement (v45 copy); now only the seed check | Makes sure the level's random seed is set up |
| DunGen.RuntimeDungeon::Generate | Prefix | | **Yes** (new in the fork) | Per-moon fire exit count set just before the interior is generated, the interior's own count restored for other moons |
| StartOfRound::StartGame | Postfix | | No | Loads a modded moon's scene additively |
| StartOfRound::OnPlayerConnectedClientRpc | Postfix | | No | Client: marks the session as started. Host: asks the new client for its `clientinfo` |
| StartOfRound::SetMapScreenInfoToCurrentLevel | Postfix | | No | Restarts the auto-scrolling moon description |
| StartOfRound::SetPlanetsWeather | Prefix | Yes: on clients (they ask the host for its weathers) | No | Same weather on every player |
| StartOfRound::SetPlanetsWeather | Postfix | | No | Host: sends the weathers to clients |
| StartOfRound::ChangeLevel | Prefix | No (returns `bool`, always `true`; rewrites `levelID`) | No | A client joining a lobby on a modded moon starts on moon 0 until the moons are added |
| Terminal::TextPostProcess | Postfix | | No | Removes lines starting with `[hidden]` (hidden moons) |
| TimeOfDay::SyncNewProfitQuotaClientRpc | Postfix | | No | `AutomaticDeadline` |
| BaboonBirdAI::GrabScrap | Postfix (manual `Harmony.Patch`) | | No | An item taken off a landmine by a Baboon Hawk lifts its weight |
| HoarderBugAI::GrabItem | Postfix (manual) | | No | Same for Hoarding Bugs |
| HoarderBugAI::DropItem | Postfix (manual) | | No | Logs only ("Item Dropped by monster.") |
| HoarderBugAI::KillEnemy | Postfix (manual) | | No | Logs only ("Monster Killed.") |

LethalSDK.dll itself patches nothing; its `SI_*` components build game objects at run time.

## Building
- `sh build.sh` (from this folder) builds `LethalSDK/`, `src/LethalExpansion.csproj` and `Core/src/LethalExpansionCore.csproj` in **Release**, then `tools/package_fork.py` makes `dist/LethalExpansion_v81_Fork-<version>.zip` (LethalExpansion.dll, LethalSDK.dll, lethalexpansion.lem, `thunderstore/manifest.json`, `icon.png`, `README.md`, CHANGELOG and licences) and `Core/dist/LethalExpansionCore_v81_Fork-<version>.zip`.
- Needs .NET SDK, the game installed (`GameDir`, default the Steam folder; nothing from it is shipped) and LethalConfig.dll from any profile (`LethalConfigDll`, defaults to a test profile; not shipped). The Unity Netcode patcher (`Evaisa.NetcodePatcher.MSBuild` 4.5.0) runs as part of the build.
- **Configurations:** Debug and Release compile the same code; the fork has no test code of its own in either (our game checks drive it from outside, with the Modpack Builder smoke-test plugin). Only Release builds are packaged.
- **Test-code check:** `package_fork.py` decompiles each DLL with ilspycmd and refuses to package one whose type names or code look like test code (`Test`, `Harness`, `Smoke`, `Driver`, `--mb-`, `mb-smoke`, `GetCommandLineArgs`, `GetEnvironmentVariable` and similar). The original's own `SettingsDebug` option is a player feature, not test code. It also refuses a zip with a private word in it.

## Testing
All automated, all on 2026-12-02, Lethal Company v81. **Nobody has played this fork by hand or in multiplayer yet.** There is no `TESTING.md` for this fork; the record is the checks table below (single-player smoke runs, script `../tools/test_lethalexpansion_forks.sh`) and the two-client logs in [`test-logs/`](test-logs/). How a human two-player test should go: [HOW-TO-TEST.html](https://9-7-8.github.io/LC_ModForks/LethalExpansion/test-logs/HOW-TO-TEST.html).

- **Single-player smoke run:** a test plugin plays by itself in a clean test profile (main menu, new save, land, die, ship takes off, alive again in orbit) and the whole BepInEx log is read afterwards. The Springfield runs used the final 81.0.0 build; the alone and with-original runs used the build just before its last two fixes (Core switching off the right LethalExpansion, and the drop ship's rope), which those runs don't reach.
- **Automated two-client LAN check:** two copies of the game on one PC over LAN, driven by the Modpack Builder smoke-test plugin; the host lands, carries a scrap item to the ship and takes off, the client joins, dies and is alive again in orbit, and both compare what they saw. Not human play.
- The one exception in every run is the game's own (`IngamePlayerSettings.waitToLoadSettings`, in vanilla too).

<details><summary>Every test run</summary>

Single-player smoke runs (the table as recorded on 2026-12-02):

| Check | Result |
|---|---|
| Original LethalExpansion 1.3.45 alone (before the fork) | Fails: plugin can't load (`TypeLoadException` for `DunGen.RuntimeDungeon`), about 17,600 exceptions in one session |
| Fork alone | 6/6 steps, no exceptions from the mod |
| Fork and original installed together | Original skipped by BepInEx ("a newer version exists"), fork loads, 6/6 steps, no exceptions from the mod |
| Fork with Springfield, AllTheScrap, Druggie and Trophy (originals installed too, as Thunderstore would) | All 4 modules load; 21 scrap items added; **landed on Springfield** with its interior, 7/7 steps |
| Both forks and both originals, with Springfield and all the scrap mods above | Originals skipped; Core switches LethalExpansion off, as the original Core did, and loads every module itself; landed on Springfield, 7/7 steps, no exceptions from the mods |

Automated two-client LAN checks (from the `summary.md` in each [`test-logs/`](test-logs/) folder):

| Date | Version | Mods | Result |
|---|---|---|---|
| 2026-12-02 | 81.0.0 | LethalExpansion v81 Fork 81.0.0, original LethalExpansion 1.3.45, Druggie 1.2.0, Trophy 2.5.0 ([log](test-logs/2026-12-02-automated-2client-lan/)) | PASS: client joined, landed on Experimentation, every step OK on both sides, host and client facts identical; 1 exception and 1 error on each side, both also seen in a session with only BepInEx and Collider Fix (most likely the game's own) |
| 2026-12-02 | 81.0.0 | Combined pack: all our mods and forks, 37 packages ([log](test-logs/2026-12-02-automated-2client-lan-combined-pack/)) | Failed: the client could not join. Cause: the Diversity v81 Patch 81.1.0 (Diversity's never-spawned ship posters), not this fork; fixed in Diversity v81 Patch 81.1.1, the combined pack not run again yet |

</details>

<details><summary>Warnings still in the log, and why</summary>

- `Module AllTheScrap have no version number, this is unsafe!`: AllTheScrap's module really has no version; LethalExpansion's own warning, left showing.
- `The given key 'battery' (cannedfood, matchbox, pills, tape) was not present`: Springfield's moon lists 5 scrap items that no installed mod provides. Probably from LethalExpansion's old optional default-modules pack, not confirmed. Those 5 are left out of Springfield's loot; the rest of its loot is there.
- `Spawning NetworkObjects with nested NetworkObjects is only supported for scene objects` (twice, in one of the Springfield runs, right as scrap spawned): one of the modules' scrap models has a network object inside another. That's in the module's own files, not something the loader can fix.
- Game warnings that appear without any mods too (negative BoxCollider scale, audio spatializer, `damageTrigger is disabled`).
</details>

## Installing, and the original next to it
Download `LethalExpansion_v81_Fork-81.0.0.zip` from this repository's releases and import it in r2modman / Thunderstore Mod Manager (Settings, "Import local mod"), or unzip its `BepInEx` folder into the game or profile folder. The fork keeps the original's plugin ID (`LethalExpansion`) and file names with a higher version (81.x), so BepInEx loads the fork and skips the original; mods that depend on the original keep working, and the mod manager may still install the original as their dependency (it stays switched off).

**One fork, two packages.** LethalExpansion and jockie's LethalExpansionCore both ship LethalSDK.dll, and mods depend on one or the other, so this folder builds two zips from one source:

| Package | Replaces | Plugin ID (same as the original) | Contains |
|---|---|---|---|
| **LethalExpansion v81 Fork** (this folder) | HolographicWings-LethalExpansion | `LethalExpansion` | LethalExpansion.dll, LethalSDK.dll, lethalexpansion.lem |
| **LethalExpansionCore v81 Fork** ([`Core/`](Core/)) | jockie-LethalExpansionCore | `com.github.lethalmods.lethalexpansioncore` | LethalExpansionCore.dll, the same LethalSDK.dll, Core's lethalexpansion.lem |

Each keeps its original's plugin ID so BepInEx skips that original, and the two behave differently (LethalExpansion also changes time, quota, scrap value and interior size; Core changes nothing on its own). If both forks are installed, Core switches LethalExpansion off, as the originals did (Core's `UseOriginalLethalExpansion` flips that).

## Known limits
- No human play and no human multiplayer yet; only the automated checks above.
- LethalExpansion's default settings change the game (time speed 1.4, scrap value 0.4, interior size 1.5 and so on), as the original did; Core is the choice for modules without those changes.
- With `LoadModules` on (the default) every player needs LethalExpansion with the same modules; others are kicked with a reason.
- Not compatible with LethalLevelLoader moons in the same way as the original (its compatibility list marks LethalLevelLoader "bad").
- Modules whose prefabs nest network objects log a Netcode warning; that's in the module's files.
- Springfield asks for 5 scrap items no installed module provides; they're left out of its loot.

## Licence and credits
- **LethalExpansion and LethalSDK** are by HolographicWings (DENIEL-VALERO Ewan), under the **MIT licence** (`LICENSE`, kept as is). **LethalExpansionCore** is jockie's fork of it, under the same licence.
- **This fork's changes** (`shared/`, the `v81 fork` edits, `build.sh`) are **GPL-3.0** (`LICENSE-GPL-3.0`).
- Removed straight away if HolographicWings asks.

---

<details><summary>The original README (as published by the original author)</summary>

# LethalExpansion

 This mod is an expansion project to add several settings and features, it come with an SDK to add new Scraps and Moons yourself.  
 [Github repository](https://github.com/HolographicWings/LethalExpansion)

 Features :
 - A mod menu with 28 settings to customize your game.
 - A support to load modules made with [my SDK](https://thunderstore.io/c/lethal-company/p/HolographicWings/LethalSDK/) to add new Scraps and Moons. (More soon)
 - A new Moon Catalogue ready for modded moons.
 - A Landmine extension to finally allow players to drop heavy items on them to avoid explosion, based on the weight of the items. (Disabled by default)
 - An optional automatic deadline system that increase the lenght of the expedition as much as the quota increase. (Disabled by default)
 - Added a space light to see the orbited planet though the ship camera.
 - A network system to synchronize your settings with the host.
 - Compatible with vanilla players. (Follow the "Vanilla Compatibility" section)
 - Settings to display the clock in 24H format and carried weight in KG.

# Looking for a successor !

### Looking for a successor to keep LethalExpansion and LethalSDK alife.

Hello, making this mod was an awesome adventure, but today i want to work on other projects and explore some game concept ideas to see if i can make my own game.
But i want deprecating this mod to be the last resort.
It's why i'm looking for someone interesting into continuing this mod and make it in his name.
If you are ever interested, invite me on discord with my username HolographicWings or write an issue either on LE or LSDK repositories.

Thanks you for supporting me during this project, i hope the LC modding will become even greater.

## Download and description :

If you have any issue, please read the "Report a bug" section

![Mod Menu](https://raw.githubusercontent.com/HolographicWings/LethalExpansion/main/Screenshots/ModSettings.webp "Mod Menu")
Settings list :
- GlobalTimeSpeedMultiplier: Change the global time speed.
- LengthOfHours: Change amount of seconds in one hour.
- NumberOfHours: Max lenght of an Expedition in hours. (Begin at 6 AM | 18 = Midnight)
- DeadlineDaysAmount: Change amount of days for the Quota.
- StartingCredits: Change amount of starting Credit.
- MoonsRoutePricesMultiplier: Change the Cost of the Moon Routes.
- StartingQuota: Change the starting Quota.
- ScrapAmountMultiplier: Change the amount of Scraps in dungeons.
- ScrapValueMultiplier: Change the value of Scraps.
- MapSizeMultiplier: Change the size of the Dungeons. (Can crash when under 1.0)
- PreventMineToExplodeWithItems: Prevent Landmines to explode by dropping items on them.
- MineActivationWeight: Set the minimal weight to prevent Landmine's explosion (0.15 = 16 lb, Player = 2.0)
- WeightUnit: Change the carried Weight unit : 0 = Pounds (lb), 1 = Kilograms (kg) and 2 = Both
- ConvertPoundsToKilograms: Convert Pounds into Kilograms (16 lb = 7 kg) (Only effective if WeightUnit = 1)
- PreventScrapWipeWhenAllPlayersDie: Prevent the Scraps Wipe when all players die.
- 24HoursClock: Display a 24h clock instead of 12h.
- ClockAlwaysVisible: Display clock while inside of the Ship.
- AutomaticDeadline: Automatically increase the Deadline depending of the required quota.
- AutomaticDeadlineStage: Increase the quota deadline of one day each time the quota exceeds this value.
- LoadModules: Load SDK Modules that add new content to the game. Disable it to play with Vanilla players. (RESTART REQUIRED)
- MaxItemsInShip: Change the Items cap can be kept in the ship.
- ShowMoonWeatherInCatalogue: Display the current weather of Moons in the Terminal's Moon Catalogue.
- ShowMoonRankInCatalogue: Display the rank of Moons in the Terminal's Moon Catalogue.
- ShowMoonPriceInCatalogue: Display the route price of Moons in the Terminal's Moon Catalogue.
- QuotaIncreaseSteepness: Change the Quota Increase Steepness. (Highter = less steep exponential increase)
- QuotaBaseIncrease: Change the Quota Base Increase.
- KickPlayerWithoutMod: Kick the players without Lethal Expansion installer. (Will be kicked anyway if LoadModules is True)
- BrutalCompanyPlusCompatibility: Leave Brutal Company Plus control the Quota settings.

## Vanilla Compatibility :
To make the mod compatible with vanilla players, keep default every setting that have "Mod required by client: Yes" in their description. (Keep mouse on a setting to see it's description)
![Mod Menu 2](https://raw.githubusercontent.com/HolographicWings/LethalExpansion/main/Screenshots/ModSettings2.webp "Mod Menu 2")

## Recommended Mods :
[LandmineFix](https://thunderstore.io/c/lethal-company/p/TheBeeTeam/LandmineFix/) by TheBeeTeam is recommended in order to use the PreventMineToExplodeWithItems setting.

## Report a bug :
I will maybe open a Discord for support if the mod gets a lot of users, meanwhile you can use the [github's issue tab](https://github.com/HolographicWings/LethalExpansion/issues).
Please enable the fellowing settings in the "BepInEx.cfg" setting file from the "Lethal Company\BepInEx\config\" folder:  
  
[Logging]  
UnityLogListening = true  
[Logging.Console]  
Enabled = true  
[Logging.Disk]  
WriteUnityLog = true  
  
Then send the "LogOutput.log" file from the "Lethal Company\BepInEx\" folder in the bug report.  

## Known issues :
- Hoarding bug killed when grabbed an item from a mine don't drop the item that make it irrecoverable.
- When deadline remaining days is over 3 days, outside monsters spawns more.
- Landmines stills bip if a player walk on them when theres already an item placed on it.
- Landmine instand explode when a player walk on them (Vanilla bug) use [LandmineFix](https://thunderstore.io/c/lethal-company/p/TheBeeTeam/LandmineFix/) by TheBeeTeam.

## Changes :
<ul>
	<li>1.3.45
		<ul>
			<li>Removed useless 8 screen monitor patch.</li>
			<li>Added advanced settings to disable some patchs for compatibility with other mods.</li>
		</ul>
	</li>
	<li>1.3.44
		<ul>
			<li>Added a Compatibility setting for General Improvements by ShaosilGaming.</li>
		</ul>
	</li>
	<li>1.3.43
		<ul>
			<li>Tweaked the previous MeshFilter checkup to only apply when the scrap have MeshVariants.</li>
		</ul>
	</li>
	<li>1.3.42
		<ul>
			<li>Added some checkups to fix issues with custom scraps. (Missing NetworkObject, Missconfigured NetworkObject and Missing MeshFilter)</li>
		</ul>
	</li>
	<li>1.3.41
		<ul>
			<li>Added UseCooldown field to scraps. (Fix noisemaker spam issue)</li>
		</ul>
	</li>
	<li>1.3.40
		<ul>
			<li>Added a popup about incompatibility between LE and LLL 1.1.X.</li>
		</ul>
	</li>
	<li>1.3.39
		<ul>
			<li>Added a setting to hide the version number of LE in the main menu.</li>
			<li>Added spaces to settings entries in the settings menu.</li>
			<li>Added a compatibility with SpaceSunShine by CatsArmy.</li>
			<li>Added a compatibility rank for SpaceShipDoor by Wolf11221/Nie.</li>
			<li>Changed the compatibility rank for BiggerLobby by Bizzlemip.</li>
		</ul>
	</li>
	<li>1.3.38
		<ul>
			<li>Fixed a typo in Scrap fields.</li>
		</ul>
	</li>
	<li>1.3.37
		<ul>
			<li>Reversed terrain tweak of 1.3.26.</li>
		</ul>
	</li>
	<li>1.3.36
		<ul>
			<li>Added moon info. (by MegaPiggy)</li>
		</ul>
	</li>
	<li>1.3.35
		<ul>
			<li>Added a compatibility patch for AdvancedCompany.</li>
		</ul>
	</li>
	<li>1.3.34
		<ul>
			<li>Added more fields for compatibility. (for Item and Selectable Level classes)</li>
			<li>Added back the normal item dropship in SDK.</li>
		</ul>
	</li>
	<li>1.3.33
		<ul>
			<li>Added a field in Terminal Nodes for compatibility.</li>
		</ul>
	</li>
	<li>1.3.32
		<ul>
			<li>Fix a mistake in 1.3.31.</li>
		</ul>
	</li>
	<li>1.3.31
		<ul>
			<li>Compatibility patch on terminal Keyword cleaning.</li>
		</ul>
	</li>
	<li>1.3.30
		<ul>
			<li>Whitelisted a new terrain helper for the SDK.</li>
		</ul>
	</li>
	<li>1.3.29
		<ul>
			<li>Tiny hotfix for retro-compatibility with moons made with post-1.3.28 SDK.</li>
		</ul>
	</li>
	<li>1.3.28
		<ul>
			<li>Finally fixed the Coil-Head that don't attack clients.</li>
		</ul>
	</li>
	<li>1.3.27
		<ul>
			<li>Possibility to make a custom animation on the moon orbit prefabs.</li>
			<li>Test to fix the Coil head who don't attack non-host players without changing the entrances.</li>
		</ul>
	</li>
	<li>1.3.26
		<ul>
			<li>Added a Hide ModSettings Menu setting and press O to open the ModSettings menu in main menu.</li>
			<li>Tiny tweak in Terrains.</li>
			<li>Added a compatibility patch for ExtraDaysToDeadline by Ustaalon.</li>
			<li>Tweaks in the setting sync for compatibility with other mods.</li>
		</ul>
	</li>
	<li>1.3.25
		<ul>
			<li>Fixed README link to default modules.</li>
		</ul>
	</li>
	<li>1.3.24
		<ul>
			<li>Allow custom scripts from a DLL.</li>
			<li>Moved Wateridge and default scraps to an [independent mod](https://thunderstore.io/c/lethal-company/p/HolographicWings/LEDefaultModules/).</li>
		</ul>
	</li>
	<li>1.3.23
		<ul>
			<li>Fixed WhoopieCushion.</li>
		</ul>
	</li>
	<li>1.3.22
		<ul>
			<li>Fixed issue where Noisemakers wouldn't play for other players.</li>
			<li>Added a lot more support for contributing.</li>
		</ul>
	</li>
	<li>1.3.21
		<ul>
			<li>Fixed a missing field in custom Noisemakers scraps.</li>
		</ul>
	</li>
	<li>1.3.20
		<ul>
			<li>Added DamagePlayer and AudioOutputInterface to scrap components whitelist.</li>
		</ul>
	</li>
	<li>1.3.19
		<ul>
			<li>Added a blacklist field for custom scraps and moons. (Need testing)</li>
			<li>Added a security against embed modules overwriting.</li>
			<li>Fixed custom Whoopie Cushions.</li>
		</ul>
	</li>
	<li>1.3.18
		<ul>
			<li>Finally fixed shovels.</li>
		</ul>
	</li>
	<li>1.3.17
		<ul>
			<li>Added several experimental animations support for scraps made with SDK (may fix two handed animations).</li>
			<li>Fixed some issues with new Scrap types.</li>
			<li>Checked compatibility with v47.</li>
			<li>Added a locker to don't go on the Challenge moon with LethalExpansion which can be cheaty (Please do this gamemode on Vanilla to respect the Leaderboard).</li>
		</ul>
	</li>
	<li>1.3.16
		<ul>
			<li>Reversed networking change with Entrances that causing issues.</li>
		</ul>
	</li>
	<li>1.3.15
		<ul>
			<li>New experimental method to ensure the proper loading of the custom moons.</li>
			<li>Small networking fix with Entrances.</li>
			<li>Used the experimental recursive scrap patch to apply the template scraps to every moons (testing goal).</li>
			<li>Added very experimental Shovel support with SDK.</li>
			<li>Added very experimental Flashlight support with SDK.</li>
			<li>Added very experimental Noisemaker support with SDK.</li>
			<li>Added very experimental WhoopieCushion support with SDK.</li>
		</ul>
	</li>
	<li>1.3.14
		<ul>
			<li>Changed Boombox Controller compatibility note from critical to good.</li>
			<li>Added an experimental recursive scrap patch to add custom scraps on custom moons of other modules without dependency.</li>
		</ul>
	</li>
	<li>1.3.13
		<ul>
			<li>Fixed tiny issue with compatibility patches.</li>
		</ul>
	</li>
	<li>1.3.12
		<ul>
			<li>Added a compatibility patch for MoreMoneyStart.</li>
			<li>Removed Christmas village and moved it to an [independent mod](https://github.com/HolographicWings/ChristmasVillage_LethalCompany).</li>
			<li>Added a setting to roll back to Synchronous custom moon loading.</li>
		</ul>
	</li>
	<li>1.3.11
		<ul>
			<li>Fixed multiple firexists wasn't working since the moon loading became asynchronous.</li>
		</ul>
	</li>
	<li>1.3.10
		<ul>
			<li>Added incompatibility note about Boombox Controller Mod.</li>
			<li>Reduced spawn luck of Christmas Star in Christmas Village.</li>
		</ul>
	</li>
	<li>1.3.9
		<ul>
			<li>Attempt to fix a crash that happen on certain setups when loading a custom moon.</li>
			<li>Increased AutomaticDeadlineStage cap to 3000 (from 1000)</li>
			<li>Slighty improved Compatibility logging.</li>
		</ul>
	</li>
	<li>1.3.8
		<ul>
			<li>Fixed a critical bug with SDK's character validator.</li>
		</ul>
	</li>
	<li>1.3.7
		<ul>
			<li>Added Coomfy Dungeon Compatibility.</li>
		</ul>
	</li>
	<li>1.3.6
		<ul>
			<li>Added Lethal Adjustments Compatibility.</li>
		</ul>
	</li>
	<li>1.3.5
		<ul>
			<li>Fixed missing saplin star in Christmas Village. (This is extremely important right ? :P Thanks to MegaPiggy to noticed it was missing)</li>
		</ul>
	</li>
	<li>1.3.4
		<ul>
			<li>Tiny improvements and additions to Christmas Village.</li>
		</ul>
	</li>
	<li>1.3.3
		<ul>
			<li>Fixed Item Drop Ship dummy don't dispawn.</li>
			<li>Fixed mistake that concider the dungeons as outside.</li>
		</ul>
	</li>
	<li>1.3.2
		<ul>
			<li>Fixed new moon's Item Drop Ship doesn't unloads and keep it's position on the next moons.</li>
		</ul>
	</li>
	<li>1.3.1
		<ul>
			<li>Added Entrance ScanNode to Christmas village.</li>
		</ul>
	</li>
	<li>1.3.0
		<ul>
			<li>Fixed Item Drop Ship networking of new moons.</li>
			<li>Added Christmas Village Moon.</li>
			<li>Fixed clock doesn't showing when leaving dungeon.</li>
			<li>Fixed water sound don't stopping when entering dungeon.</li>
			<li>Fixed terrain crash with a lot of GPU Instanced details.</li>
			<li>Fixed terrain holes support.</li>
			<li>Improved water surface support.</li>
			<li>Fixed issue with host/client validation when no module are loaded.</li>
			<li>Fixed material issue with Eclipsed weather of new moons.</li>
			<li>Fixed error when looking at an opened Item Dropship.</li>
			<li>Fixed description error in QuotaSteepness setting.</li>
			<li>Added experimental Ladder support for new moons.</li>
		</ul>
	</li>
</ul>
<details>
  <summary>Old updates:</summary>
	<ul>
	    <li>1.2.16
	        <ul>
	            <li>Compatibility patch for MoonOfTheDay mod.</li>
	        </ul>
	    </li>
	    <li>1.2.15
	        <ul>
	            <li>Removed a debugging test I forgot that made the seed always same. (thanks to @MaxWasUnavailable to noticed it)</li>
	        </ul>
	    </li>
	    <li>1.2.14
	        <ul>
	            <li>Attempt to fix generation desync once and for all! (Thanks to Olskor to helped me with this issue)</li>
	        </ul>
	    </li>
	    <li>1.2.13
	        <ul>
	            <li>Attempt to fix issue preventing to join someone already orbiting a modded moon.</li>
	            <li>Temporarily disabled the Version checker popup that was appearing sometimes outside of the Main Menu.</li>
	        </ul>
	    </li>
	    <li>1.2.12
	        <ul>
	            <li>Attempt to fix Weather desync.</li>
	        </ul>
	    </li>
	    <li>1.2.11
	        <ul>
	            <li>Fixed inside monsters spawning outside in custom moons.</li>
	        </ul>
	    </li>
	    <li>1.2.10
	        <ul>
	            <li>Fixed broken quota settings from 1.2.7.</li>
	        </ul>
	    </li>
	    <li>1.2.9
	        <ul>
	            <li>Reworked the assetbundles loading (again).</li>
	            <li>Fixed audio file registered with another name don't register properly.</li>
	        </ul>
	    </li>
	    <li>1.2.8
	        <ul>
	            <li>Ajusted default spawn weight for new scraps.</li>
	            <li>Ajusted version checker.</li>
	        </ul>
	    </li>
	    <li>1.2.7
	        <ul>
	            <li>Overall micro optimizations of assets made with SDK.</li>
	            <li>Wateridge optimization first pass.</li>
	            <li>Added Brutal Company Plus Compatibility.</li>
	            <li>Several improvement in scrap and moon loaders.</li>
	            <li>Security against template module overwrite.</li>
	            <li>Added a timeout before kick clients who don't answer to network sync packets (Not working).</li>
	            <li>Improved Configurable Popups focus.</li>
	            <li>Fixed external scan nodes.</li>
	            <li>Fixed custom audio files importation issues.</li>
	        </ul>
	    </li>
	    <li>1.2.6
	        <ul>
	            <li>More retrocompatibility with outdated modules.</li>
	            <li>Fixing some exceptions when missing ScanNode on new scraps.</li>
	        </ul>
	    </li>
	    <li>1.2.5
	        <ul>
	            <li>Better sound loader for new scraps and SDK asset banks.</li>
	        </ul>
	    </li>
	    <li>1.2.4
	        <ul>
	            <li>Added two settings to configure the quota increment.</li>
	            <li>Finished the Workaround for moons made with old versions of the SDK.</li>
	        </ul>
	    </li>
	    <li>1.2.3
	        <ul>
	            <li>Added a Workaround to keep minimal compatibility with moons made with old versions of the SDK and avoid crashing.</li>
	        </ul>
	    </li>
	    <li>1.2.2
	        <ul>
	            <li>Forgot to change the version number, occurring to always tell the mod is outdated.</li>
	            <li>Added a second fire exit to Wateridge to test the Fire Exit Amount implementation of the SDK.</li>
	        </ul>
	    </li>
	    <li>1.2.1
	        <ul>
	            <li>Removed a debug message.</li>
	            <li>Nerfed Wateridge (less scraps, enemies spawn sooner).</li>
	        </ul>
	    </li>
	    <li>1.2.0
	        <ul>
	            <li>Network sync Rework (should fix the map generation desync).</li>
	            <li>Added a workaround when playing with HDLethalCompany and using new moons with a missing Volume Profile.</li>
	            <li>Added support for more Fire Exits in maps done with SDK.</li>
	            <li>Added Item Drop Ship support for moons done with SDK.</li>
	            <li>Fixed an issue that could break the new moons loading when missing modules.</li>
	            <li>Increased the mods setting menu size to be able to read the last settings' description.</li>
	            <li>Added settings to show or hide the Moons Current Weather, Dangeer Rank and Route Price.</li>
	            <li>Removed the Labyrinth added the Company Building, it was a test.</li>
	            <li>Added mod version to the Main Menu (compatible with MoreCompany).</li>
	            <li>Added a Configurable Popup hud for Contextual Notifications.</li>
	            <li>Added a Version Checker.</li>
	            <li>Fixed Moon Route prices getting wrong after returned to Main Menu then joined a new Lobby.</li>
	        </ul>
	    </li>
	    <li>1.1.9 :
	        <ul>
	            <li>Fixed terrain shader making the game crash when loading a moon with a terrain.</li>
	        </ul>
	    </li>
	    <li>1.1.8 :
	        <ul>
	            <li>Fixed urgent bug with the new Modules loader.</li>
	        </ul>
	    </li>
	    <li>1.1.7 :
	        <ul>
	            <li>Reworked the Modules loader to make it compatible with LC_API and R2Modman.</li>
	            <li>New file extension for Modules.</li>
	        </ul>
	    </li>
	    <li>1.1.6 :
	        <ul>
	            <li>Renamed the Old Sea Port moon into Wateridge.</li>
	            <li>Added Orbit prefab and description for Wateridge.</li>
	            <li>Edited Wateridge scraps and monsters.</li>
	            <li>Fixed network desync with global time speed.</li>
	            <li>Added auto scroll in ship main monitor to see read text.</li>
	            <li>Fixed an issue that prevent the new moons to load after returned from lobby to main menu.</li>
	        </ul>
	    </li>
	    <li>1.1.5 :
	        <ul>
	            <li>Support for 1.1.5 version of SDK.</li>
	            <li>Minor fixes.</li>
	        </ul>
	    </li>
	    <li>1.1.4 :
	        <ul>
	            <li>Game Version 45 Ready.</li>
	            <li>Added some error catches for SDK.</li>
	        </ul>
	    </li>
	    <li>1.1.3 :
	        <ul>
	            <li>Fixed bundle loading issue.</li>
	        </ul>
	    </li>
	    <li>1.1.2 :
	        <ul>
	            <li>Fixed new landmine system wasn't working.</li>
	            <li>Fixed orbited moons stopping to show after leaving the Company Building.</li>
	        </ul>
	    </li>
	    <li>1.1.1 :
	        <ul>
	            <li>Fixed critical issue that prevent the mod to load.</li>
	        </ul>
	    </li>
	    <li>1.1.0 :
	        <ul>
	            <li>Support for 1.1.0 version of SDK (Full custom moons support).</li>
	            <li>Removed useless assets and compressed the main skybox.</li>
	        </ul>
	    </li>
	    <li>1.0.1 : Removed useless patches.</li>
	</ul>
</details>

## Planned features :
- New landmine system network rework
- Mod version compatibility checker

## Credits :
	- Template Scraps :
		- https://assetstore.unity.com/packages/3d/props/tools/survival-game-tools-139872
	- Wateridge Moon :
		- https://assetstore.unity.com/packages/3d/environments/old-sea-port-environment-36897

## More screenshots :
![Scraps2](https://raw.githubusercontent.com/HolographicWings/LethalExpansion/main/Screenshots/Scraps2.webp "Scraps2")
![Scraps1](https://raw.githubusercontent.com/HolographicWings/LethalExpansion/main/Screenshots/Scraps1.webp "Scraps1")
![MoonCatalogue](https://raw.githubusercontent.com/HolographicWings/LethalExpansion/main/Screenshots/MoonCatalogue.webp "MoonCatalogue")
![NewMoon1](https://raw.githubusercontent.com/HolographicWings/LethalExpansion/main/Screenshots/NewMoon1.webp "NewMoon1")
![NewMoon2](https://raw.githubusercontent.com/HolographicWings/LethalExpansion/main/Screenshots/NewMoon2.webp "NewMoon2")

## Contribution
If you would like to contribute to the project, please take a look at [CONTRIBUTING.md](https://github.com/HolographicWings/LethalExpansion/blob/main/CONTRIBUTING.md) for details!
Thank you to user [Panthr75](https://github.com/Panthr75) for writing most of this very helpful document.

</details>
