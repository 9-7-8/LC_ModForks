> **This isn't our mod.** All credit goes to **mattplays**, who made [HoarderBugUseItems](https://thunderstore.io/c/lethal-company/p/mattplays/HoarderBugUseItems/). Please support the creator there.
>
> We only made this patch so HoarderBugUseItems works on Lethal Company **v81**, because the original hasn't been updated since 2023. It exists only so the mod keeps working. **We'll take this patch down straight away if mattplays asks.**
>
> **Original mod:** [HoarderBugUseItems on Thunderstore](https://thunderstore.io/c/lethal-company/p/mattplays/HoarderBugUseItems/)
>
> *What this patch changes:* a small patch on top of the original, which you need installed: it contains none of HoarderBugUseItems' files, and only fixes what v81 broke, in a copy of the mod it makes as the game starts. With Coroner installed, being shot by a hoarding bug gets its own line on the performance report.

# HoarderBugUseItems v81 Patch (developer README)

A BepInEx **preloader patcher** that makes mattplays' **HoarderBugUseItems 1.0.3** run on Lethal Company **v81**. It ships none of HoarderBugUseItems' files: the original must be installed next to it (the mod manager does this, it's a dependency). This page is for modders and reviewers: what the patch changes, how, every method it rewrites or patches, and how it has been tested.

- **Store README** (the player page: disclaimer box, then the original README): [`thunderstore/README.md`](thunderstore/README.md); the original README on its own: [`thunderstore/ORIGINAL-README.md`](thunderstore/ORIGINAL-README.md).
- **Original:** [HoarderBugUseItems on Thunderstore](https://thunderstore.io/c/lethal-company/p/mattplays/HoarderBugUseItems/) 1.0.3 by mattplays, last updated 2023-12-27. The package lists no website. **No public source and no licence found** (searched 2026-12-04: the creator's public GitHub repos and GitHub code search for the mod's class names; the DLL only says "Copyright © 2023"), which is why this is a patch on top of the original and not a rebuilt fork (our rule: no source or no licence means a patch that ships only our code).
- **Thunderstore or GitHub only:** the original hasn't been updated since v81 came out (2026-04-08), so under our rules this patch may go on Thunderstore. Nothing is released yet.
- **Patcher:** `BepInEx/patchers/HoarderBugUseItemsV81Patch/HoarderBugUseItemsV81Patch.dll`, version 81.0.0, Harmony ID `nine78.hoarderbuguseitemsv81patch`. It's not a BepInEx plugin (no GUID); the original's own plugin (GUID `mattplays-HoarderBugUseItems`, which calls itself 1.0.0) loads as usual, from the fixed copy.
- **Licence:** this patch's own code is GPL-3.0 ([`LICENSE-GPL-3.0`](LICENSE-GPL-3.0)); HoarderBugUseItems, its boombox song (`boomBoxAudio.mp3`) and its icon stay their owners'. The loader is the VoodooEnemy v81 Patch's (same repo, itself from the Diversity v81 Patch), adapted.

## What it does (the original mod, unchanged)
A hoarding bug that is holding one of these items uses it, with one Harmony prefix on `HoarderBugAI.Update` (it runs on every player's game, for every hoarding bug):
- **Stun grenade:** pulls the pin, drops it and lets it go off.
- **Air horn, clown horn** (any `NoisemakerProp`): sounds it whenever it's off cooldown.
- **Boombox:** turns it on, playing the song in `boomBoxAudio.mp3` from the mod's folder instead of the game's tracks.
- **Flashlight:** switches it on or off every 2 seconds.
- **Walkie-talkie:** every 5 seconds switches it on and plays one of the bug's chitter sounds through every walkie-talkie in the game.
- **Shotgun:** every 1.75 seconds takes the safety off, reloads it to 2 shells if empty, and fires it at the player it's watching.

See the original README below the box on the store page.

## What the patch changes for v81, and how
| Change | Why v81 broke it | Fix | Where in our code |
|---|---|---|---|
| A fixed copy of HoarderBugUseItems is loaded | Its walkie-talkie code calls `RoundManager.PlayRandomClip(AudioSource, AudioClip[], bool, float, int)`. v81 gave it one more optional parameter, `maxIndex = 1000`, and C# bakes optional parameters into the caller, so the old DLL asks for a signature that no longer exists: on v81 `HoarderBugUseItemPatch.ActivateWalkieTalkie` throws a `MissingMethodException` every 5 seconds while a bug holds a walkie-talkie, and no chitter is played | Before any plugin loads, the original `HoarderBugUseItems.dll` is read with Mono.Cecil, the call is pointed at the 6-parameter method with `1000` pushed (the old method picked from the whole array; `maxIndex = 1000` does the same for any array under 1000 clips: exactly what any mod compiled against v81 gets for the same call), the result is written to `BepInEx/cache/HoarderBugUseItemsV81Patch/<key>/`, and BepInEx's `Assembly.LoadFile`/`LoadFrom` of the original is pointed at that copy. The mod's own folder is never written to | `Patcher.Initialize`, `Patcher.Redirect`, `Patcher.PatchedCopy`, `Fixes.Apply` |
| Works with FixPluginTypesSerialization | FPTS hands Unity a list of every plugin DLL; with the original's path in it, Unity would load a second "HoarderBugUseItems" assembly (the Diversity patch hit exactly this) | The original's entry in FPTS's `PluginPaths` list is swapped for the copy (at startup, when FPTS loads, and in `Finish`) | `Patcher.PointFixPluginTypesSerialization` |
| No error when the bug watches nobody (not a v81 break) | The mod fires a held shotgun at `HoarderBugAI.watchingPlayer` without checking there is one. A bug holding a shotgun while watching nobody threw a `NullReferenceException` on every frame (1,265 in one 12-second test run), and since that happens in a prefix on `HoarderBugAI.Update`, the bug's own AI stopped on those frames | A Harmony prefix on `HoarderBugUseItemPatch.ActivateShotgunItem` skips the shot when `watchingPlayer` is null (the mod only ever aims at that player, so there was nothing to shoot at); the mod's 1.75-second timer then waits as after a shot | `ShotgunGuard.Hook`, `OnlyWithATarget` |
| Coroner (soft dependency) | (our standard: the shotgun-firing bug can kill) | Coroner blames any shotgun held by an enemy on a Nutcracker. A prefix and finalizer on `HoarderBugUseItemPatch.ActivateShotgunItem` mark that a hoarding bug is firing; a prefix on `PlayerControllerB.KillPlayer` then sets Coroner's cause `DeathEnemyHoarderBugShotgun` for a player who dies from that shot (Coroner's own shotgun patch then leaves it). Coroner is reached by reflection (no reference); without Coroner nothing happens. Lines in `coroner/Strings_en-us_hoarderbuguseitems.xml` (shipped to `BepInEx/config/EliteMasterEric-Coroner/`) | `Coroner.Hook`, `StartShot`, `EndShot`, `BeforeKill` |
| Cache | | The cache key is a SHA-256 of the mod's DLL, its folder, the patch's version and the game's `Assembly-CSharp.dll` size and time; a copy counts only once its `complete` marker is written; old copies are deleted. If a future version needs no fix, the marker says `original` and it loads untouched | `Patcher.PatchedCopy`, `Patcher.CleanOldCopies` |

The mod's behaviour, timings and song are unchanged. It has **no settings** (no config file), so there's nothing for LethalConfig to show, and the patch has none of its own.

### Left as it is (the original's behaviour, not v81 breakage)
- `UpdatePrefix` creates a new BepInEx log source (`Logger.CreateLogSource`) on every frame for every hoarding bug, and never removes it; the walkie-talkie use also logs "5 Seconds since last Walkie Transmission." each time. The timers are shared by all bugs (one static each).
- The boombox song is read from `BepInEx/plugins/mattplays-HoarderBugUseItems/boomBoxAudio.mp3` (a fixed folder name: the mod manager's), with a busy-wait at startup.
- Every player's game fires the shotgun locally and also asks the server to fire it (`ShootGunServerRpc`).
- The walkie-talkie chitter is played on every player's game, for every walkie-talkie.

## Patched methods
| Kind | Method | Why |
|---|---|---|
| IL rewrite (in the cached copy) | `HoarderBugUseItems.Patches.HoarderBugUseItemPatch::ActivateWalkieTalkie` | `PlayRandomClip` |
| Harmony prefix | `System.Reflection.Assembly::LoadFile(string)`, `::LoadFrom(string)` | load the fixed copy instead of the original |
| Harmony prefix | `HoarderBugUseItems.Patches.HoarderBugUseItemPatch::ActivateShotgunItem` | skip the shot when the bug watches nobody (`ShotgunGuard`) |
| Harmony prefix + finalizer | `HoarderBugUseItems.Patches.HoarderBugUseItemPatch::ActivateShotgunItem` | Coroner: a bug is firing |
| Harmony prefix | `GameNetcodeStuff.PlayerControllerB::KillPlayer` | Coroner: name the cause (does nothing unless a bug is firing right then) |

No game method's code is rewritten. The original's own Harmony patch (`HoarderBugAI.Update` prefix) is unchanged. `ilpatch check` (in `../Diversity/patcher/`) on the original `HoarderBugUseItems.dll` against v81: 1 member missing (`PlayRandomClip`, above); on the cached fixed copy made in game: **0 missing**.

## Building
`sh build.sh` (needs the .NET SDK and a Lethal Company profile with BepInEx; `Core=<profile>/BepInEx/core` to pick one). It builds `patch/HoarderBugUseItemsV81Patch.csproj` and packs `dist/HoarderBugUseItems_v81_Patch-81.0.0.zip` with `../tools/package_fork.py`: the patcher DLL in `BepInEx/patchers/HoarderBugUseItemsV81Patch/`, the Coroner language file in `BepInEx/config/EliteMasterEric-Coroner/`, plus the store README, CHANGELOG, icon, manifest and licence. No file of the original and no test code (the packager refuses a DLL that looks like test code).

## Testing
Automated runs on v81, 2026-12-04, one PC (details and every run in [`TESTING.md`](TESTING.md), logs in [`test-logs/`](test-logs/)):
- **Original alone:** a bug holding a walkie-talkie threw 912 `MissingMethodException`s (`PlayRandomClip`), every frame once its 5-second timer ran out.
- **With this patch:** the walkie-talkie use runs with no error (a transmission every 5 s). The first build showed the original's shotgun use throwing every frame when the bug watched nobody (1,265 times); the patch now skips that shot.
- **With Coroner, LethalConfig and FixPluginTypesSerialization:** 0 errors; one copy loads; a bug with a shotgun shot the player dead and Coroner's report gave **DeathEnemyHoarderBugShotgun**.
- **Two clients over LAN** (one PC): both sides load the fixed copy with no error from the mod or the patch; the host's bug used a walkie-talkie.
- Not yet: any human play, or two real players; the other items (stun grenade, horns, boombox, flashlight), which use nothing v81 changed.
