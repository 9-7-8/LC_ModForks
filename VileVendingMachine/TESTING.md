# Vile Vending Machine v81 Fork: testing

Our own automated checks on Lethal Company **v81**, on one Windows PC. **No human has played with it yet, alone or in multiplayer.**

## How a test run works
The Modpack Builder smoke test (`modpack-builder/tools/smoketest`, a small BepInEx plugin) plays by itself in a test profile: main menu, host a LAN game on a throwaway save, land on 41 Experimentation, run the steps in `BepInEx/mb-kill.txt`, die, ship takes off, alive again in orbit, quit. Blame Finder runs alongside and names the mod behind every error. Here the kill-test step `kill|VileVendingMachine|destroy|5|<label>|45` spawns the vending machine at an inside AI node, watches it for 45 s (it should move itself to a door) and then removes it.

The two-client runs (`tools/smoketest/lan.py`) start two copies of the game on the same PC: one hosts on 127.0.0.1, the other joins, both land, the host carries a scrap item, the client dies, both go back to orbit. Each side writes its own log, and the two sides' facts (moon, seed, items, players) are compared.

Logs of each run are in [`test-logs/`](test-logs/) (trimmed; local paths removed).

## Runs
| # | Date | Mods | Steps | Result |
|---|---|---|---|---|
| 1 | 2026-12-04 | **Original** Vile Vending Machine 1.1.2 alone (with LethalLib) | stuck after landing | **Broken, as expected:** the machine's `Start` threw `MissingMethodException: EnemyAI.EnableEnemyMesh(bool, bool)`, so it never placed itself; removing it then threw a `NullReferenceException` in `EnemyAI.KillEnemy`, which also stopped the smoke test (closed by its process ID; the test tool now reports such a throw instead). Blame Finder's scan listed 4 missing members (`exitPoint`, `KillPlayer`, `HasLineOfSightToPosition`, `EnableEnemyMesh`) |
| 2 | 2026-12-04 | **Fork**, first build, alone | stopped at startup | `FileNotFoundException: LethalConfig` in the original's `InitializeNetworkStuff`, which reads every method in the DLL: one of our LethalConfig helpers had a LethalConfig type in its signature. Fixed (it returns `object` now), rebuilt; game closed by its process ID |
| 3 | 2026-12-04 | **Fork** alone (with LethalLib) | 7/7 OK | **0 errors, 0 exceptions.** Spawned inside, **placed itself at the main entrance** (moved 252.5 m to (-113.4, 2.9, -14.1)), removed cleanly |
| 4 | 2026-12-04 | Fork + VoodooEnemy with its v81 Patch + **Coroner** 2.4.2 + **LethalConfig** 1.4.6 + **FixPluginTypesSerialization** 1.1.4 | 7/7 OK | 0 errors. Placed itself at the main entrance again. **All 22 settings registered with LethalConfig** under "Vile Vending Machine v81 Fork"; Coroner loaded our language file |
| 5 | 2026-12-04 | Fork + VoodooEnemy patch + Coroner + LethalConfig, **two clients** (host + client, LAN) | host 10/11, client 8/9 | Both sides load the fork with **no error from it**; same moon, seed and items on both sides. The two FAILs ("dropped Cookie pan in the ship", "host still alive while the client spectates") and the two game `NullReferenceException`s (`IngamePlayerSettings.waitToLoadSettings`, `PlayerControllerB.GrabObject`, no mod code) show up in our LAN runs of other mods too. **No machine spawned in this run** (the kill-test steps weren't switched on), and no config sync was logged on either side (see the README: it has never run) |
| 6 | 2026-12-04 | Same as 5, with the kill-test step on the host | host and client DONE | The host spawned the machine while the client was on the moon: it **placed itself at the main entrance** (moved 255.6 m), and was removed; **no error from the fork on either side**. Each side logged one error from the game itself, also seen in our earlier LAN runs of other mods: `[Netcode] Invalid Destroy … RagdollGrabbableObject` (the dead client's body, as the ship leaves) and the `IngamePlayerSettings` NRE. The client's view of the machine's position wasn't recorded |

## Not tested
- **Trading and the grab** (giving it scrap, getting a cola, being ground into a Crushed Company Cola) and so **Coroner's line for it**: the smoke test can't hand an item to the machine. The grab's `KillPlayer` call is compiled against v81 and `ilpatch check` finds nothing missing, but nobody has seen it happen.
- Human play, and play with two real players.
- The plushie and the colas as scrap; the belt bag patch.
- Fire exits and spawning outside other than Experimentation's main entrance.
