# SkullEnemy v81 Fork: testing

Our own automated checks on Lethal Company **v81**, on one Windows PC. **No human has played with it yet, alone or in multiplayer.**

## How a test run works
The Modpack Builder smoke test (`modpack-builder/tools/smoketest`, a small BepInEx plugin) plays by itself in a test profile: main menu, host a LAN game on a throwaway save, land on 41 Experimentation, run the steps in `BepInEx/mb-kill.txt`, die, ship takes off, alive again in orbit, quit. Blame Finder runs alongside and names the mod behind every error. The kill-test steps used here:
- `kill|Skull|destroy|5|<label>|<seconds>`: spawn the Skull at an inside AI node, watch it for that many seconds (how far it moves, whether it targets a player), then remove it (the Skull can't be killed, so it's destroyed).
- `player|near|on`: right after the spawn, put the local player inside at the nearest AI node 3 to 20 m away. `player|near|touch`: put the player right where the Skull spawns. `player|report`: the player's position, health, death, the game's cause and Coroner's.

Logs of each run are in [`test-logs/`](test-logs/) (trimmed; local paths removed).

## Runs
| # | Date | Mods | Steps | Result |
|---|---|---|---|---|
| 1 | 2026-12-04 | **Original** Skull Enemy 1.2.0 alone (with LethalLib) | 6/7 OK | **Broken, as expected:** the player 5.2 m away was targeted and reached, and the Skull threw **1,905 `MissingMethodException`s** (`PlayerControllerB.KillPlayer(Vector3, bool, CauseOfDeath, int)`) from `EnemyAICollisionDetect.OnTriggerStay`, one per physics frame while it touched them; the player stayed alive at 100 health. (The FAIL is our second kill step asking for an enemy called "SkullEnemy": its name is "Skull".) |
| 2 | 2026-12-04 | **Fork** alone (with LethalLib) | 6/7 OK | **0 errors, 0 exceptions.** Player put where the Skull spawned: **the Skull killed them** (game cause Unknown, as in the original); every player dead, so the ship left and the round removed the Skull (that's the FAIL: "gone before the kill") |
| 3 | 2026-12-04 | Fork (no preloader yet) **+ the original 1.2.0** + **Coroner** 2.4.2 + **LethalConfig** 1.4.6 + **FixPluginTypesSerialization** 1.1.4 | 7/7 OK | BepInEx: "Skipping [SkullEnemy 1.2.0] because a newer version exists (SkullEnemy 81.0.0)", and all 15 settings registered with LethalConfig. **But the Skull ran the original's code:** FPTS had handed Unity the original `SkullEnemy.dll` too, and the asset bundle's `SkullEnemyAI` bound to it: a `NullReferenceException` in its `Start` (its plugin never started, so no settings) and **1,009 `MissingMethodException`s** (`KillPlayer`) while it touched the player, who stayed alive. Fixed with the fork's preloader (README) |
| 3b | 2026-12-04 | Same, first preloader build (removed the original from FPTS's list) | game closed at startup | FPTS threw `ArgumentOutOfRangeException` in `AbsolutePathString.FixAbsolutePath`: it keeps its own count of that list. The preloader now swaps the entry for the fork's path instead (as our patches do). No logs kept |
| 4 | 2026-12-04 | Same as 3, with the fork's preloader | 6/7 OK | **0 errors, 0 exceptions.** "The original SkullEnemy.dll is installed too: pointed FixPluginTypesSerialization at the v81 fork's instead (1)"; Blame Finder: SkullEnemy.dll loaded from the fork's folder only. Player put where the Skull spawned: **killed**, game cause Unknown, **Coroner: DeathEnemySkull** (the round ended, so the kill step found the Skull gone: the FAIL) |
| 5 | 2026-12-04 | Fork + Coroner + LethalConfig, **two clients over LAN** on one PC (host + client), kill-test steps on the host | host 11/12, client 8/9 | Both sides load the fork and its preloader; **no error from the fork on either side**. On the host the Skull spawned 14.5 m from the host player, targeted them and **floated 12.4 m towards them in 6 s**, then was removed. The two FAILs ("dropped Dust pan in the ship", "host still alive while the client spectates") and the game's own `NullReferenceException`s (`IngamePlayerSettings.waitToLoadSettings` on both, `PlayerControllerB.GrabObject` on the host; no mod code) show up in our LAN runs of other mods too. The client's view of the Skull wasn't recorded. Logs: `test-logs/2026-12-04-5-2client-lan/` |

## Not tested
- Human play, and play with two real players.
- `CanOnlyCollideWithTargetPlayer` with a second player (passing through non-targets), the movement and rotation settings, and spawning by the moons' spawn tables (the runs spawn it directly).
- Interiors other than Experimentation's facility.
