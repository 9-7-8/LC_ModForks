> **This isn't our mod.** All credit goes to **IntegrityChaos**, who made [Diversity: Remastered](https://thunderstore.io/c/lethal-company/p/IntegrityChaos/Diversity/).
>
> We only made this patch so Diversity: Remastered works on Lethal Company **v81**, because the original hasn't been updated for v81. It exists only so the mod keeps working. **We'll take this patch down straight away if IntegrityChaos asks.**
>
> **Original mod:** [Diversity: Remastered on Thunderstore](https://thunderstore.io/c/lethal-company/p/IntegrityChaos/Diversity/)
>
> *What this patch changes:* a small patch on top of the original, which you need installed: it contains none of Diversity's files, and only fixes what v81 broke, in a copy of Diversity it makes as the game starts.

# Diversity v81 Patch (developer README)

A BepInEx **preloader patcher** that makes IntegrityChaos's **Diversity: Remastered 3.1.0** run on Lethal Company **v81**. It ships none of Diversity's files: the original must be installed next to it (the mod manager does this, it's a dependency). This page is for modders and reviewers: what the patch changes, how, every method it rewrites or patches, and how it has been tested.

- **Store README** (the player page: disclaimer box, then Diversity's original README): [`thunderstore/README.md`](thunderstore/README.md); the original README on its own: [`thunderstore/ORIGINAL-README.md`](thunderstore/ORIGINAL-README.md).
- **Original:** [Diversity: Remastered on Thunderstore](https://thunderstore.io/c/lethal-company/p/IntegrityChaos/Diversity/) by IntegrityChaos (CC BY-NC-SA 4.0). Its source isn't public, which is why this is a patch on top of the original and not a rebuilt fork (Thunderstore rejected our earlier full re-upload, Diversity_v81_Fork).
- **Versions:** 81.1.0 is on Thunderstore as `9_7_8-Diversity_v81_Patch`; **81.1.1** (the join fix) is a GitHub pre-release only so far.
- **Licence:** this patch's own code is GPL-3.0; Diversity, its decompiled `reference-source/` and the icon stay IntegrityChaos's under CC BY-NC-SA 4.0.

## What it does
On v81, Diversity 3.1.0 does nothing at all:
1. Its package puts `DiversityDungeonGen.dll` one folder above the main DLL, but the mod loads it from its own folder. The missing file stops Diversity's setup on its first line, so no monster, setting or patch is ever set up.
2. With that file found, setup gets further but then fails on v81's changed game code, so ships can't land.
3. On v81 nobody can join a host that has Diversity (its ship posters, see below).
4. Its save hook throws when the game quits, which skips the game's own save on quit.

The patch fixes those four things and nothing else. Diversity itself (its Walker, Watcher, the Void, the revamped Bracken, Spider, Centipede, Dress Girl, Puffer and Hydrogene, posters, cutscenes and menu music) is exactly as released.

### Settings
The patch has **no settings of its own**. All **37 of Diversity's config options** (`BepInEx/config/Chaos.Diversity.cfg`) are Diversity's own and unchanged; defaults from the `Bind` calls in Diversity's code (read in `reference-source/`):

| Section | Settings (default) |
|---|---|
| Spider | SpiderRevamp (true), SpiderSlow (0.8) |
| Crawler | CrawlerRevamp (true), CrawlerSlow (0.9) |
| Centipede | CentipedeRevamp (true), ClickAmount (30), HurtChance (10) |
| Bracken | BrakenRevamp (true), Braken Flashlight (true), BrakenPersonnalSpace (true), Braken Snatch Compatibility (false), BrakenRange (15), BrakenAnger (true), BrakenAngerTime (90), FlickerChance (100), BreakerChance (75), ApparatusAnger (true), ChaseTriggerer (true) |
| Dress Girl | DressGirlRevamp (true), WalkieTalkieFrequency (1), DressGirlIsolation (true) |
| Puffer | Puffer Revamp (true) |
| Hydregene | Hydrogene Revamp (true) |
| Player | InteractRange (3) |
| Walker | Walker (true), Walker Contact Amount (3), Walker Lurk Time Multiplier (1), Walker Spawn Weight (10), Walker Stairs Length (1) |
| Watcher | Watcher (true), Watcher Weight (30), Watcher Slam Multiplier (1) |
| Speaker | Voice lines (true) |
| Posters | Posters (true) |
| Cutscene | Ship Cutscene (true), Mysterious Intro Cutscene (false) |
| Menu | Custom Menu Music (true) |

## What the patch changes for v81, and how
| Change | Why v81 broke it | Fix | Where in our code |
|---|---|---|---|
| A fixed copy of Diversity is loaded | Diversity calls game members v81 removed or changed (below), so it can't run as compiled | Before any plugin loads, the original `Diversity Remastered.dll` is read with Mono.Cecil, the v81 call fixes are written into a copy in `BepInEx/cache/DiversityV81Patch/<key>/`, and every loader is pointed at that copy. Diversity's own folder is never written to | `Patcher.Initialize`, `Patcher.PatchedCopy`, `Fixes.Apply` |
| Adding the Walker and Watcher to moons | `SpawnableEnemyWithRarity` lost its empty constructor | `new SpawnableEnemyWithRarity()` becomes `new SpawnableEnemyWithRarity(null, 0)`; Diversity's field stores after it are unchanged, so the result is identical | `Fixes.Apply` |
| Kills (Bracken, Walker, Watcher, eye, kill zones, the Void) | `PlayerControllerB.KillPlayer` gained a last parameter (`setOverrideDropItems`) | v81's default `false` is pushed and the call points at the 6-parameter method | `Fixes.Apply` |
| Walker, eye and stairs line of sight | `PlayerControllerB.HasLineOfSightToPosition` gained a last parameter (`layerMask`) | v81's default `-1` (all layers) is pushed | `Fixes.Apply` |
| The Void | `PlayerControllerB.DropAllHeldItemsServerRpc` was removed | Calls v81's `DropAllHeldItemsAndSyncNonexact` | `Fixes.Apply` |
| `DiversityDungeonGen.dll` is found | The package ships it one folder above the main DLL (and the loaded DLL now lives in the cache) | A prefix on `Assembly.LoadFile` / `LoadFrom` sends a request for a missing `DiversityDungeonGen.dll` to the original package folder or the one above it; a clear error if it's missing | `Patcher.Redirect` |
| Works with FixPluginTypesSerialization (81.1.0) | FPTS hands Unity a list of every plugin DLL path; with the original's path in it, Unity loaded the original as well, two "Diversity Remastered" assemblies ran ("Watcher must be a DiversityAI!", 15,000+ HUD errors, the ship couldn't land) | The fixed copy is built in `Initialize`, before anything loads Diversity, and the original's entry in FPTS's static `PluginPaths` list is swapped for the copy (in `Initialize`, when FPTS's assembly loads, and in `Finish`) | `Patcher.PointFixPluginTypesSerialization`, `Patcher.OnAssemblyLoad`, `Patcher.Finish` |
| Save on quit (81.1.0) | Diversity's prefix on `GameNetworkManager.SaveGame` reads `NetworkManager.Singleton`, which is gone when the game quits; the exception skipped the game's own save | Our prefix on Diversity's hook skips Diversity's part only when the network manager is gone; the game's `SaveGame` still runs | `Fixes.GuardSaveOnQuit`, `Fixes.SaveGuard` |
| Players can join (81.1.1) | Diversity's four ship posters (`DiversityManager.SetupGame`) carry a `NetworkObject` that is never spawned. When a player joins, v81's Netcode also sends the objects below spawned ones (`SceneEventData.SortParentedNetworkObjects`), and an unspawned one throws "Nullable object must have a value" (its `IsSceneObject` was never set); the host refused every joining player | A postfix on `SceneEventData.AddSpawnedNetworkObjects` removes, from the list sent to the joining player, only objects that are not spawned and have no scene flag. Nothing else in the list changes; the posters stay as they are in each game | `Fixes.LetClientsJoin`, `Fixes.DropUnspawned` |
| Cache | | The cache key is a SHA-256 of Diversity's DLL, the patch's cache version (`81.1.0-fpts`; 81.1.1 didn't change the copy) and the game's `Assembly-CSharp.dll` size and time, so an update to any of them builds a fresh copy. A copy only counts once its `complete` marker is written (a crash mid-write rebuilds it); old copies are deleted. If a future Diversity needs none of the fixes, the marker says `original` and Diversity loads untouched | `Patcher.PatchedCopy`, `Patcher.CleanOldCopies` |

## How it works
The patch is `patch/` (`DiversityV81Patch.dll`, shipped in `BepInEx/patchers/DiversityV81Patch/`): `Patcher.cs` (the preloader entry point, the load redirect and the FPTS list), `Patcher.Cache.cs` (building and finding the fixed copy), `Fixes.Il.cs` (the call swaps made in the copy) and `Fixes.Runtime.cs` (the Harmony fixes added once the copy has loaded).

- **`Patcher`** follows the BepInEx 5 preloader-patcher contract: `TargetDLLs` is empty and `Patch` does nothing (nothing in the game folder is patched). The work happens in `Initialize`, which BepInEx calls before the chainloader loads any plugin:
  1. Harmony prefixes on `Assembly.LoadFile(string)` and `Assembly.LoadFrom(string)` (priority First), and an `AppDomain.AssemblyLoad` handler.
  2. Finds `Diversity Remastered.dll` under `BepInEx/plugins`, builds (or reuses) the fixed copy, then points FixPluginTypesSerialization at it if FPTS is loaded.
  3. When BepInEx later loads the original path, `Redirect` swaps the path argument for the fixed copy; when Diversity asks for `DiversityDungeonGen.dll` next to itself, `Redirect` swaps in the real location.
  4. When the fixed `Diversity Remastered` assembly has loaded, `OnAssemblyLoad` adds the quit-save guard and the join fix (both are Harmony patches applied only then, so Harmony only ever reads code that is valid on v81).
- **`Fixes.Apply`** is the IL rewrite: it walks every method body in Diversity's module and rewrites the four kinds of call listed above, importing the v81 members from the game's `Assembly-CSharp`. It returns the number of changes; 0 means "load the original".
- **Networking:** the patch adds no messages of its own. Diversity's own netcode is untouched; the only network change is the filter on the objects the host sends to a joining player, which runs on the host.
- **Why not in memory:** a MonoMod in-memory IL hook version (2026-12-02) failed, because hooking means reading Diversity's IL, which references members v81 removed. Don't retry it. The recompiled `reference-source/` crashes the game natively while hosting and must never be shipped.
- **`patcher/`** (`ilpatch`) is a separate command-line tool, not shipped: `ilpatch check <dll> <dirs>` lists every game member a DLL uses that the current game lacks (use it after the next game update); `ilpatch patch` is the old offline rewrite used by the rejected full fork.

## Patched and rewritten methods
Sources: the patch's source (`patch/`, the version shipped in `dist/Diversity_v81_Patch-81.1.1.zip`); the Harmony inventory of the shipped DLL (Mono.Cecil, 2026-12-02) finds no `[HarmonyPatch]` attributes, because every patch is applied with `Harmony.Patch` on methods looked up at run time. The list of rewritten Diversity methods comes from running the same rewrite rules (`patcher/`'s `ilpatch patch`, which logs each change) on Diversity 3.1.0's DLL on 2026-12-02, written to a scratch file only.

**15 in total: 4 Harmony patches at run time and 11 Diversity methods rewritten (15 call sites).** No transpilers, no MonoMod hooks.

### Harmony patches (applied by the patch at run time, Harmony ID `nine78.diversityv81patch`)
| Type::Method | Patch kind | Can skip original? | Changed by our patch? | Why |
|---|---|---|---|---|
| System.Reflection.Assembly::LoadFile(string) | Prefix (priority First) | No (rewrites the path argument) | Ours | Load the fixed copy instead of the original; find `DiversityDungeonGen.dll` |
| System.Reflection.Assembly::LoadFrom(string) | Prefix (priority First) | No (rewrites the path argument) | Ours | Same |
| DiversityRemastered.Patches.GameNetworkManagerPatch::SaveGame (Diversity's own prefix on `GameNetworkManager.SaveGame`) | Prefix | Yes: `NetworkManager.Singleton` is gone (the game is quitting); only Diversity's hook is skipped, the game's `SaveGame` still runs | Ours (81.1.0) | Quit-save guard |
| Unity.Netcode.SceneEventData::AddSpawnedNetworkObjects | Postfix | | Ours (81.1.1) | Drop never-spawned, non-scene network objects (Diversity's ship posters) from the list sent to a joining player |

Also at run time, not a patch: an `AppDomain.CurrentDomain.AssemblyLoad` handler, and a reflection write to FixPluginTypesSerialization's static `FixPluginTypesSerializationPatcher.PluginPaths` list.

### Diversity methods rewritten in the cached copy (Mono.Cecil, at preload)
| Type::Method (in `Diversity Remastered.dll`) | Rewrite | Why |
|---|---|---|
| DiversityRemastered.DiversityManager::SetupGame | `new SpawnableEnemyWithRarity()` to `(null, 0)` constructor | Adds the Walker and Watcher to moons |
| DiversityRemastered.Patches.StartOfRoundPatch::Debug_SetEnemyDropdownOptions | `new SpawnableEnemyWithRarity()` to `(null, 0)` constructor | Diversity's entries in the game's debug enemy list |
| DiversityRemastered.Monsters.BrackenV2::OnTriggerEnter | `KillPlayer` 5 to 6 parameters | Revamped Bracken kill |
| DiversityRemastered.Monsters.LongBoiAI::BashDoor | `KillPlayer` 5 to 6 parameters | Walker kill |
| DiversityRemastered.Monsters.LongBoiAI::IsSeenByLocalPlayer | `HasLineOfSightToPosition` 4 to 5 parameters (3 calls) | Walker line of sight |
| DiversityRemastered.Monsters.WatcherAI::GrabPlayer | `KillPlayer` 5 to 6 parameters | Watcher kill |
| DiversityRemastered.Misc.EyeBehaviour::Update | `HasLineOfSightToPosition` and `KillPlayer` | The eye |
| DiversityRemastered.Misc.KillTriggerDiversity::OnTriggerEnter | `KillPlayer` 5 to 6 parameters (2 calls) | Kill zones |
| DiversityRemastered.Misc.StairJumpscare::Update | `HasLineOfSightToPosition` 4 to 5 parameters | Stairs line of sight |
| DiversityRemastered.Misc.StartOfRoundRevamp::Diversity_KillPlayer | `KillPlayer` 5 to 6 parameters | Diversity's kill helper |
| DiversityRemastered.Misc.StartOfRoundRevamp::SendHimToTheVoid (its iterator, `<SendHimToTheVoid>d__26.MoveNext`) | `DropAllHeldItemsServerRpc` to `DropAllHeldItemsAndSyncNonexact` | The Void |

No method of the game itself is rewritten.

## Building
- `sh build.sh` builds `patch/DiversityV81Patch.csproj` in **Release**, runs `python -I ../tools/package_fork.py --check` on the DLL, and makes `dist/Diversity_v81_Patch-<version>.zip` (`BepInEx/patchers/DiversityV81Patch/DiversityV81Patch.dll`, `thunderstore/manifest.json`, `icon.png`, `README.md`, `CHANGELOG.md`, the GPL licence).
- References: BepInEx, 0Harmony, Mono.Cecil and MonoMod from a profile's `BepInEx/core` (set `Core=<profile>/BepInEx/core`), `UnityEngine.CoreModule` from the game (`GameManaged`). None are shipped.
- **Configurations:** only Release is built and shipped; there is no test code in the patch in any configuration (our game checks drive the game from outside, with the Modpack Builder smoke-test plugin). `package_fork.py --check` decompiles the DLL with ilspycmd and refuses it if its type names or code look like test code (`Test`, `Harness`, `Smoke`, `Driver`, `--mb-`, `mb-smoke`, `GetCommandLineArgs`, `GetEnvironmentVariable` and similar).
- `patcher/` (`ilpatch.csproj`, net8.0) builds separately with `dotnet build -c Release`.
- Test scripts: `../tools/test_diversity_fpts.sh` (alone, with FPTS, in a test pack) and `../tools/test_diversity_hook.sh` (the dropped in-memory approach).

## Testing
Our own automated checks, all with one player, plus automated two-client LAN checks since 2026-12-02 (two copies of the game on one PC, driven by a test plugin; not human play). **No human multiplayer play has been done yet.** Details, how a run works and what isn't tested: [`TESTING.md`](TESTING.md); logs: [`test-logs/`](test-logs/); how to help test with two players: [HOW-TO-TEST.html](https://9-7-8.github.io/LC_ModForks/Diversity/test-logs/HOW-TO-TEST.html).

In short: Diversity sets itself up fully on v81 (alone, with FixPluginTypesSerialization and in a 70-mod pack) and a scripted round on Experimentation (land, die, take off) works. 81.1.0 and earlier refused every joining player; with 81.1.1 the client joined, landed and left normally. Diversity's monsters, the Void and its other features haven't been met in game.

<details><summary>Every test run</summary>

| Date | Mod version | Game | Players | Other mods installed | What was done | Result |
|---|---|---|---|---|---|---|
| 2026-12-01 | None: original Diversity 3.1.0 only (for comparison) | v81 | 1 | GraphicsAPI, LCCutscene | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | 6/6 steps, but Diversity didn't set up: FileNotFoundException for `DiversityDungeonGen.dll`, no Walker added |
| 2026-12-01 | 81.0.0 | v81 | 1 | Diversity 3.1.0, GraphicsAPI, LCCutscene | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | 6/6; Diversity set up fully, the Walker added to every moon (from the README of the time; the log wasn't kept) |
| 2026-12-01 | 81.1.0, first build | v81 | 1 | Diversity 3.1.0, GraphicsAPI, LCCutscene | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read, fresh cache | 6/6; 0 exceptions, 1 error (the Watcher network message) |
| 2026-12-01 | 81.1.0, first build | v81 | 1 | Diversity 3.1.0, GraphicsAPI, LCCutscene | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read, cached copy | 6/6; 0 exceptions, 1 error (the same) |
| 2026-12-01 | 81.1.0, first build | v81 | 1 | 70-mod test pack (FixPluginTypesSerialization, LethalLevelLoader 1.7.13, LETHALRESONANCE, SoundAPI add-on fork 81.1.0 and more) | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | **Failed:** the ship didn't land (interior not built after about 5 minutes); 15,398 exceptions, two copies of Diversity loaded |
| 2026-12-02 | In-memory hook build (dropped, never released) | v81 | 1 | Diversity 3.1.0, GraphicsAPI, LCCutscene | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | **Failed** at landing: MissingMethodException for the old `SpawnableEnemyWithRarity` constructor; 15,399 exceptions |
| 2026-12-02 | In-memory hook build (dropped) | v81 | 1 | 70-mod test pack (FixPluginTypesSerialization, LethalLevelLoader 1.7.13, LETHALRESONANCE, SoundAPI add-on fork 81.1.0 and more) | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | **Failed** at landing; 15,398 exceptions |
| 2026-12-02 | 81.1.0 | v81 | 1 | Diversity 3.1.0, GraphicsAPI, LCCutscene | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | 6/6; 0 exceptions, 1 error (the Watcher message); Diversity patched, the Walker added to every moon |
| 2026-12-02 | 81.1.0 | v81 | 1 | The same plus FixPluginTypesSerialization | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | 6/6; 0 exceptions, 1 error (the same); FixPluginTypesSerialization pointed at the fixed copy |
| 2026-12-02 | 81.1.0 | v81 | 1 | 70-mod test pack (FixPluginTypesSerialization, LethalLevelLoader 1.7.13, LETHALRESONANCE, SoundAPI add-on fork 81.1.0 and more) | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | 6/6; 4 exceptions and 6 errors counted, none from Diversity apart from the Watcher message; no "Watcher must be" messages |
| 2026-12-02 | 81.1.0 | v81 | 2 (automated, two copies on one PC) | Diversity 3.1.0, GraphicsAPI, LCCutscene | Automated two-client LAN check: host and client join, land, compare what each sees, client dies, ship leaves | **Failed:** the client was refused on every try ("Nullable object must have a value" from Netcode while sending Diversity's never-spawned ship posters) |
| 2026-12-02 | 81.1.1 (join fix) | v81 | 2 (automated, two copies on one PC) | Diversity 3.1.0, GraphicsAPI, LCCutscene | Automated two-client LAN check, the same steps | Client joined and every step passed; client saw 5 Floppy Disks against the host's 4; 4 FloppyReader.Update errors on the client while joining; the Watcher message at landing |

</details>

## Known limits
- **The Watcher's nested network object:** at landing, Netcode logs "Spawning NetworkObjects with nested NetworkObjects is only supported for scene objects". Diversity's Watcher prefab has a second network object inside it, and Netcode only sends the outer one to other players; with other players, part of the Watcher may not show up for them. Fixing it means changing Diversity's prefab, so it's left as is until it can be tested with more players.
- **From Diversity itself, seen in the 81.1.1 two-client check:** the client saw one more Floppy Disk on the moon than the host (5 against 4) and logged a few Floppy Reader errors while joining.
- **81.1.0 on Thunderstore can't take joining players**; 81.1.1 (the fix) is a GitHub pre-release until it has had human two-player play.
- Not tested: human multiplayer, meeting Diversity's monsters, the Void, kill zones and Floppy Reader in game, moons other than Experimentation, non-default config, Linux / Mac / Steam Deck.
- Only Diversity 3.1.0 has been checked. A later Diversity gets a fresh cached copy automatically; if it needs none of the fixes, it loads untouched.

## Licence and credits
- **Diversity: Remastered** is IntegrityChaos's, under **CC BY-NC-SA 4.0** (`LICENSE-Diversity-CC-BY-NC-SA-4.0.txt`), and so are `reference-source/` (their code, decompiled, for reading only) and this patch's icon (their icon with a "v81 PATCH" band). The patched copy is made on each player's own computer and never shared.
- **This patch's own code** (`patch/`, `patcher/`, `build.sh`) is **GPL-3.0** (`../LICENSE`). It contains none of Diversity.
- Taken down straight away if IntegrityChaos asks.
