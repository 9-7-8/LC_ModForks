# VoodooEnemy v81 Patch: testing

Our own automated checks on Lethal Company **v81**, on one Windows PC. **No human has played with it yet, alone or in multiplayer.**

## How a test run works
The Modpack Builder smoke test (`modpack-builder/tools/smoketest`, a small BepInEx plugin) plays by itself in a test profile: main menu, host a LAN game on a throwaway save, land on 41 Experimentation, run the steps in `BepInEx/mb-kill.txt`, die, ship takes off, alive again in orbit, quit. Blame Finder runs alongside and names the mod behind every error. The kill-test steps used here:
- `kill|VoodooEnemy|destroy|5|<label>|<seconds>`: spawn the ghost at an inside AI node, watch it for that many seconds (how far it moves, its behaviour states, whether it targets a player), then remove it.
- `player|near|on`: before the watch, put the local player inside at the nearest AI node 3 to 20 m from the spawn, on the same floor and in sight if there is one. `player|near|touch`: put the player right where the ghost spawns.
- `player|health|n`: set the player's health (under 10 the player is also marked critically injured, as the game does after a hit, so the next hit kills). `player|report`: the player's position, health, death and Coroner's cause.

Logs of each run are in [`test-logs/`](test-logs/) (trimmed; local paths removed).

## Runs
| # | Date | Mods | Steps | Result |
|---|---|---|---|---|
| 1 | 2026-12-04 | **Original** VoodooEnemy 2.1.0 alone (with LethalLib) | 7/7 OK | **Broken, as expected:** 3,908 `MissingMethodException` (`EnemyAI.TargetClosestPlayer(float, bool, float)`) from `EnemyAI.Update` in 40 s; the ghost moved 0.3 m and never left state 0 |
| 2 | 2026-12-04 | Original + **this patch** | 7/7 OK | "Fixed VoodooEnemy 2.1.0.0 for v81 (5 changes)"; **0 errors, 0 exceptions**. Alone: stood still (no player inside). With the player 4.2 m away on another floor: it targeted the player, and after losing sight jumped to a vent ("Teleported Voodoo closer to player"): moved 24.4 m |
| 3 | 2026-12-04 | Original + patch + Vile Vending Machine v81 Fork + **Coroner** 2.4.2 + **LethalConfig** 1.4.6 + **FixPluginTypesSerialization** 1.1.4 | 7/7 OK | 0 errors. "Pointed FixPluginTypesSerialization at the fixed VoodooEnemy" (one copy loaded). Player at 15 health, 5.9 m away in sight: the ghost went through states 0, 1, 2, chased and **touched the player**: teleported ~38 m away, items dropped, left alive at 5 health by the game's own rule (a hit that would kill a player who isn't critically injured leaves 5; then it heals to 20), so no death, as in vanilla |
| 4 | 2026-12-04 | Same as 3 | (out of sight) | Spawned on another floor with no node in sight: it targeted the player but never reached them; no errors. Logs not kept (overwritten by run 5) |
| 5 | 2026-12-04 | Same as 3 | 4/7, then the test tool stopped | Player at 5 health (critically injured), put where the ghost spawned: **the ghost killed them**; Coroner: "Serializing … DeathEnemyVoodoo", stored for player 0, and the performance report used **DeathEnemyVoodoo**. Every player dead → the ship left and the round removed the ghost, and the smoke test's kill step threw a `NullReferenceException` on the missing enemy (our test tool, fixed afterwards), so the run stopped; the game was closed by its process ID. No error from VoodooEnemy, the patch or Coroner |
| 6 | 2026-12-04 | Both forks + Coroner + LethalConfig, **two clients over LAN** on one PC (host + client) | host and client DONE | Both sides load the fixed copy ("Fixed VoodooEnemy 2.1.0.0 for v81"), no error from VoodooEnemy or the patch; no ghost was spawned in these runs (details in the Vile Vending Machine fork's TESTING.md, runs 5 and 6) |

Coroner logs one warning per death it's told about on the host: "Player 0 already has a cause of death set (DeathEnemyVoodoo), not overwriting it with DeathEnemyVoodoo." That's Coroner 2.4.2's own `API.SetCauseOfDeath`: it sends the cause to the server, which on the host stores it straight away, then stores it again locally and warns. The cause is right. Every mod that uses Coroner's public API gets it on the host; we kept the public API rather than Coroner's internal forced-override method.

Blame Finder's startup scan still lists the 4 missing members for VoodooEnemy: it reads the original `VoodooEnemy.dll` on disk, not the fixed copy that actually loads. That's expected with this patch.

## Not tested
- Human play, and play with two real players.
- Its scare (`HasLineOfSightToPosition` → fear) was not checked on its own; the call no longer throws.
- Interiors other than Experimentation's facility; the rare second body (1 spawn in 100).
