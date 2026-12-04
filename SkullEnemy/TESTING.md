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
SKULL_ROWS

## Not tested
- Human play, and play with two real players.
- `CanOnlyCollideWithTargetPlayer` with a second player (passing through non-targets), the movement and rotation settings, and spawning by the moons' spawn tables (the runs spawn it directly).
- Interiors other than Experimentation's facility.
