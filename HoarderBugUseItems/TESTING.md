# HoarderBugUseItems v81 Patch: testing

Our own automated checks on Lethal Company **v81**, on one Windows PC. **No human has played with it yet, alone or in multiplayer.**

## How a test run works
The Modpack Builder smoke test (`modpack-builder/tools/smoketest`, a small BepInEx plugin) plays by itself in a test profile: main menu, host a LAN game on a throwaway save, land on 41 Experimentation, run the steps in `BepInEx/mb-kill.txt`, die, ship takes off, alive again in orbit, quit. Blame Finder runs alongside and names the mod behind every error. The kill-test steps used here:
- `hold|Hoarding bug|<item>|<seconds>|<label>` (added to the smoke test for this patch, 2026-12-04): spawn a hoarding bug at an inside AI node, spawn the item at it and make the bug grab it (the game's own `HoarderBugAI.GrabItem`, on the host), watch for that many seconds, report what it holds and the player's state, then remove the bug.
- `player|near|on`: right after the spawn, put the local player inside at the nearest AI node 3 to 20 m away, on the same floor and in sight if there is one. `player|report`: the player's position, health, death, the game's cause and Coroner's.

Logs of each run are in [`test-logs/`](test-logs/) (trimmed; local paths removed).

## Runs
| # | Date | Mods | Steps | Result |
|---|---|---|---|---|
| 1 | 2026-12-04 | **Original** HoarderBugUseItems 1.0.3 alone | 7/7 OK | **Broken, as expected:** with a walkie-talkie, **912 `MissingMethodException`s** (`RoundManager.PlayRandomClip(AudioSource, AudioClip[], bool, float, int)`) in `HoarderBugAI.Update`: once 5 s have passed, the mod's prefix throws on every frame (its timer is only reset after the call), which also stops the bug's own `Update`. With a shotgun: 11 `NullReferenceException`s in `ActivateShotgunItem` while the bug watched nobody, then it **shot the player dead** (cause Gunshots) |
| 2 | 2026-12-04 | Original + **this patch** (first build) | 7/7 OK | "Fixed HoarderBugUseItems 1.0.0.0 for v81 (1 changes)". Walkie-talkie: **0 errors**, "5 Seconds since last Walkie Transmission." 3 times in 16 s (the chitter played every 5 s). Shotgun: the bug never watched the player (3.3 m away), and the original's shotgun code threw a **`NullReferenceException` on every frame (1,265)**: not a v81 break, but an error every frame that also stops the bug's AI. So the patch now skips the shot when the bug watches nobody (`ShotgunGuard.cs`) |
| 3 | 2026-12-04 | Original + **this patch** (with the shotgun guard) + **Coroner** 2.4.2 + **LethalConfig** 1.4.6 + **FixPluginTypesSerialization** 1.1.4 | 7/7 OK | **0 errors, 0 exceptions.** "Pointed FixPluginTypesSerialization at the fixed HoarderBugUseItems, so only one copy loads." Walkie-talkie used with no error. Shotgun: the bug shot the player 4.2 m away dead; game cause Gunshots, **Coroner: DeathEnemyHoarderBugShotgun** (without the patch Coroner would say a Nutcracker shot them). Coroner's usual host warning "Player 0 already has a cause of death set" (its own public API on the host, as with our other forks) |
| 4 | 2026-12-04 | Patch + Coroner + LethalConfig, **two clients over LAN** on one PC (host + client), the walkie-talkie step on the host | host and client DONE (all steps OK) | Both sides load the fixed copy ("Fixed HoarderBugUseItems 1.0.0.0 for v81 (1 changes)"); **no error from the mod or the patch on either side**. The host's bug used the walkie-talkie 3 times in 16 s with no error. The client logged "Hoarder bug: my held item is null when attempting to drop it!!" once when the host removed the bug: our test tool makes the bug grab the item on the host only (not through the game's network call), so the client never knew it held one. Also the game's own `IngamePlayerSettings` NRE and `[Invalid Destroy] RagdollGrabbableObject`, seen in our other LAN runs. (A first attempt stopped before the client reached the menu: the two copies of the game clashed over the shared save file; not kept.) Logs: `test-logs/2026-12-04-4-2client-lan/` |

Blame Finder's startup scan still lists the missing `PlayRandomClip` for HoarderBugUseItems: it reads the original `HoarderBugUseItems.dll` on disk, not the fixed copy that actually loads. That's expected with this patch.

## Not tested
- Human play, and play with two real players.
- The other items (stun grenade, air horn, clown horn, boombox with its song, flashlight): they don't touch anything v81 changed (`ilpatch check` finds only the walkie-talkie call), but no run gave a bug one of them.
- Whether the walkie-talkie chitter is heard through another player's walkie (the call no longer throws, and the log shows each transmission).
- Interiors other than Experimentation's facility.
