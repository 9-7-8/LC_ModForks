> **This isn't our mod.** All credit goes to **Cantan**, who made [VoodooEnemy](https://thunderstore.io/c/lethal-company/p/Cantan/VoodooEnemy/). Please support the creator there.
>
> We only made this patch so VoodooEnemy works on Lethal Company **v81**, because the original hasn't been updated since 2024. It exists only so the mod keeps working. **We'll take this patch down straight away if Cantan asks.**
>
> **Original mod:** [VoodooEnemy on Thunderstore](https://thunderstore.io/c/lethal-company/p/Cantan/VoodooEnemy/)
>
> *What this patch changes:* a small patch on top of the original, which you need installed: it contains none of VoodooEnemy's files, and only fixes what v81 broke, in a copy of VoodooEnemy it makes as the game starts. With Coroner installed, a death from the ghost gets its own line on the performance report.

# VoodooEnemy v81 Patch (developer README)

A BepInEx **preloader patcher** that makes Cantan's **VoodooEnemy 2.1.0** run on Lethal Company **v81**. It ships none of VoodooEnemy's files: the original must be installed next to it (the mod manager does this, it's a dependency). This page is for modders and reviewers: what the patch changes, how, every method it rewrites or patches, and how it has been tested.

- **Store README** (the player page: disclaimer box, then VoodooEnemy's original README): [`thunderstore/README.md`](thunderstore/README.md); the original README on its own: [`thunderstore/ORIGINAL-README.md`](thunderstore/ORIGINAL-README.md).
- **Original:** [VoodooEnemy on Thunderstore](https://thunderstore.io/c/lethal-company/p/Cantan/VoodooEnemy/) 2.1.0 by Cantan (the package's manifest names the author skarybbat), last updated 2024-02-26. **No public source and no licence**, which is why this is a patch on top of the original and not a rebuilt fork (our rule: no source or no licence means a patch that ships only our code).
- **Thunderstore or GitHub only:** the original hasn't been updated since v81 came out (2026-04-08), so under our rules this patch may go on Thunderstore. Nothing is released yet.
- **Patcher:** `BepInEx/patchers/VoodooEnemyV81Patch/VoodooEnemyV81Patch.dll`, version 81.0.0, Harmony ID `nine78.voodooenemyv81patch`. It's not a BepInEx plugin (no GUID); VoodooEnemy's own plugin (GUID `VoodooEnemy`, 2.1.0) loads as usual, from the fixed copy.
- **Licence:** this patch's own code is GPL-3.0 ([`LICENSE-GPL-3.0`](LICENSE-GPL-3.0)); VoodooEnemy, its art (an early version of Mia Makila's collage "Lolita's Phantom") and its icon stay their owners'. The loader is the Diversity v81 Patch's (same repo), adapted.

## What it does (the original mod, unchanged)
Adds one indoor enemy, a ghost (VoodooEnemy, can't be killed). It waits near where it spawned and turns to face players. When it sees one (within 260° and in line of sight), it scares them and rushes at them, speeding up over a few seconds. If it touches a player, they drop everything they hold, are teleported to a random spot inside at least 30 m away, take 20 damage and hear a teleport sound. If it loses sight of everyone for a while it goes back, and after 30 to 60 s it jumps to the nearest vent that is more than 20 m from the player it last chased. One spawn in a hundred uses a different body. See the original README below the box on the store page.

## What the patch changes for v81, and how
| Change | Why v81 broke it | Fix | Where in our code |
|---|---|---|---|
| A fixed copy of VoodooEnemy is loaded | VoodooEnemy calls game methods whose signatures changed in v81 (below), so its AI throws a MissingMethodException every frame (`EnemyAI.Update` → `DoAIInterval`) and the ghost never moves | Before any plugin loads, the original `VoodooEnemy.dll` is read with Mono.Cecil, the call fixes below are written into a copy in `BepInEx/cache/VoodooEnemyV81Patch/<key>/`, and BepInEx's `Assembly.LoadFile`/`LoadFrom` of the original is pointed at that copy. VoodooEnemy's own folder is never written to | `Patcher.Initialize`, `Patcher.Redirect`, `Patcher.PatchedCopy`, `Fixes.Apply` |
| Seeing and chasing players (2 calls) | `EnemyAI.TargetClosestPlayer(float, bool, float)` gained `doGroundCast = false, requirePath = false, checkForMineshaftStartTile = true` | Those defaults are pushed and the call points at the 6-parameter method: exactly what any mod or game enemy compiled against v81 gets for the same call | `Fixes.Apply` (`VoodooEnemyAI.DoAIInterval`) |
| Scaring the player it spots | `PlayerControllerB.HasLineOfSightToPosition(Vector3, float, int, float)` gained `layerMask = -1` | `-1` (all layers, the old behaviour) is pushed | `Fixes.Apply` (`DoAIInterval`) |
| The teleport sound | `RoundManager.PlayRandomClip(AudioSource, AudioClip[], bool, float, int)` gained `maxIndex = 1000` | `1000` is pushed (the old method picked from the whole array; with one clip that's the same) | `Fixes.Apply` (`TeleportPlayerToRandomPos`) |
| Dropping items when teleported | `PlayerControllerB.DropAllHeldItemsAndSync()` was replaced by `DropAllHeldItemsAndSyncNonexact()` | Calls the v81 method, which does what the old one did: drop everything on this player's game, then tell the other players to drop it too | `Fixes.Apply` (`TeleportPlayerToRandomPos`) |
| Its asset bundle is found | The copy runs from the cache, but VoodooEnemy loads `modassets` from next to its own DLL (`Assembly.GetExecutingAssembly().Location`) | In the copy's `Assets.PopulateAssets` only, that location becomes the original DLL's path | `Fixes.Apply` |
| Works with FixPluginTypesSerialization | FPTS hands Unity a list of every plugin DLL; with the original's path in it, Unity would load a second "VoodooEnemy" assembly (the Diversity patch hit exactly this) | The original's entry in FPTS's `PluginPaths` list is swapped for the copy (at startup, when FPTS loads, and in `Finish`) | `Patcher.PointFixPluginTypesSerialization` |
| Coroner (soft dependency) | (our standard: the ghost's 20 damage can kill) | A prefix and finalizer on `VoodooEnemyAI.TeleportPlayerToRandomPos` remember which player is being hit; a prefix on `PlayerControllerB.KillPlayer` then sets Coroner's cause `DeathEnemyVoodoo` if that player dies from it. Coroner is reached by reflection (no reference); without Coroner nothing happens. Lines in `coroner/Strings_en-us_voodooenemy.xml` (shipped to `BepInEx/config/EliteMasterEric-Coroner/`) | `Coroner.Hook`, `StartHit`, `EndHit`, `BeforeKill` |
| Cache | | The cache key is a SHA-256 of VoodooEnemy's DLL, its folder, the patch's version and the game's `Assembly-CSharp.dll` size and time; a copy counts only once its `complete` marker is written; old copies are deleted. If a future VoodooEnemy needs none of the fixes, the marker says `original` and it loads untouched | `Patcher.PatchedCopy`, `Patcher.CleanOldCopies` |

VoodooEnemy's own behaviour, sounds, numbers and spawn weight (35, all moons) are unchanged. It has **no settings** (no config file), so there's nothing for LethalConfig to show, and the patch has none of its own.

### Left as it is (the original's behaviour, not v81 breakage)
- `TeleportPlayerToRandomPos` picks random inside AI nodes until one is at least 30 m from the ghost, with no limit: on an interior where every node is within 30 m it would loop forever. Not seen on any vanilla interior.
- It logs its spawn position at every spawn and "voodoo attempted to teleport player" at every teleport (once each, not per frame).
- `OnCollideWithPlayer` only acts for the local player, so the teleport, the item drop and the damage all run on the touched player's own game, as in the original.

## Patched methods
| Kind | Method | Why |
|---|---|---|
| IL rewrite (in the cached copy) | `VoodooEnemy.VoodooEnemyAI::DoAIInterval` | 2 × `TargetClosestPlayer`, 1 × `HasLineOfSightToPosition` |
| IL rewrite (in the cached copy) | `VoodooEnemy.VoodooEnemyAI::TeleportPlayerToRandomPos` | `DropAllHeldItemsAndSync`, `PlayRandomClip` |
| IL rewrite (in the cached copy) | `VoodooEnemy.Assets::PopulateAssets` | the bundle's folder |
| Harmony prefix | `System.Reflection.Assembly::LoadFile(string)`, `::LoadFrom(string)` | load the fixed copy instead of the original |
| Harmony prefix + finalizer | `VoodooEnemy.VoodooEnemyAI::TeleportPlayerToRandomPos` | Coroner: remember who's being hit |
| Harmony prefix | `GameNetcodeStuff.PlayerControllerB::KillPlayer` | Coroner: name the cause (does nothing unless that player is being hit by the ghost) |

No game method's code is rewritten. VoodooEnemy itself has no Harmony patches. `ilpatch check` (in `../Diversity/patcher/`) on the original `VoodooEnemy.dll`: 4 members missing on v81; on the cached fixed copy made in game: **0 missing**.

## Building
`sh build.sh` (needs the .NET SDK and a Lethal Company profile with BepInEx; `Core=<profile>/BepInEx/core` to pick one). It builds `patch/VoodooEnemyV81Patch.csproj` and packs `dist/VoodooEnemy_v81_Patch-81.0.0.zip` with `../tools/package_fork.py`: the patcher DLL in `BepInEx/patchers/VoodooEnemyV81Patch/`, the Coroner language file in `BepInEx/config/EliteMasterEric-Coroner/`, plus the store README, CHANGELOG, icon, manifest and licence. No VoodooEnemy file and no test code (the packager refuses a DLL that looks like test code).

## Testing
Automated runs on v81, 2026-12-04, one PC (details and every run in [`TESTING.md`](TESTING.md), logs in [`test-logs/`](test-logs/)):
- **Original alone:** 3,908 `MissingMethodException`s in 40 s; the ghost never moved.
- **With this patch:** 0 errors. The ghost targets a player, chases them (states 0, 1, 2), jumps to a vent when it loses them, and its touch teleports the player ~38 m and drops their items.
- **With Coroner, LethalConfig and FixPluginTypesSerialization:** 0 errors; one copy of VoodooEnemy loads; a critically injured player touched by the ghost died and Coroner's report gave **DeathEnemyVoodoo**.
- **Two clients over LAN** (one PC): both sides load the fixed copy with no error from it.
- Not yet: any human play, or two real players.
