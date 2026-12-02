# loaforcsSoundAPI_LethalCompany v81 Fork: testing

These are our own automated checks, plus hand play where the rows say so, all with one player. Nobody has played it in multiplayer yet.

Run on Lethal Company **v81**, on one Windows PC, with **one player** (the host of a LAN game). **No human multiplayer play has been done yet.** Versions 81.0.0 (2026-12-01) and 81.1.0 (2026-12-01 and 2026-12-02) were tested, always with loaforcsSoundAPI 2.0.13.

## How a test run works
1. The fork is copied into a test profile of the Thunderstore Mod Manager, and the game is started through Steam with BepInEx and a small test plugin (the smoke test from our Modpack Builder tools).
2. The test plugin plays by itself, with no one at the keyboard: main menu, host a LAN game on a throwaway save, in the ship, land on 41 Experimentation (it waits until the interior is built), kill the player, wait for the ship to take off, alive again in orbit, then quit and delete the save. Each of these 6 steps is logged as OK or FAIL with its time. Landing is the step that failed on v81 before the fork (`TypeLoadException` in the `RoundManager.GenerateNewFloor` patch).
3. Afterwards the BepInEx log is read: every error and exception is counted and listed, and the log shows which version BepInEx loaded and whether it skipped the original.

## Runs
| Date | Version | Mods installed | Result |
|---|---|---|---|
| 2026-12-01 | 81.0.0 | With and without LethalLevelLoader, and with the LETHALRESONANCE sound pack | 6/6 steps; LETHALRESONANCE's 961 sounds loaded and its conditions registered |
| 2026-12-01 | 81.1.0 | The fork **and** the original 1.0.2, no LethalLevelLoader | BepInEx skipped the original and loaded the fork; 6/6; 0 errors, 0 exceptions |
| 2026-12-01 | 81.1.0 | A 70-mod test pack (LethalLevelLoader 1.7.13, LETHALRESONANCE, the original 1.0.2 and more) | **Failed** at landing. The cause was an early build of our Diversity v81 Patch in the same pack (two copies of Diversity), fixed later |
| 2026-12-02 | 81.1.0 | The same pack with a different Diversity patch build (dropped, never released) | **Failed** at landing, again caused by that Diversity build |
| 2026-12-02 | 81.1.0 | The same 70-mod pack | BepInEx skipped the original and loaded the fork; 961 audio files loaded; 6/6; no errors from this fork (the other errors in that run come from other mods, including two LETHALRESONANCE sounds for FacilityMeltdown, which isn't in the pack) |

## Not tested
- Multiplayer.
- Each condition one by one (apparatus state, facility power, footstep surface, time of day and so on). The runs show the conditions register and sound packs load, not that every replacement plays at the right moment.
- Sound packs other than LETHALRESONANCE.
- Linux, Mac or Steam Deck.

## Every test run (6)

| Date | Mod version | Game | Players | Other mods installed | What was done | Result |
|---|---|---|---|---|---|---|
| 2026-12-01 | None: original 1.0.2 only (for comparison) | v81 | 1 | loaforcsSoundAPI 2.0.13 (no LethalLevelLoader) | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | 6/6 steps, but a ReflectionTypeLoadException warning at start and a TypeLoadException in the sound-report patch at landing |
| 2026-12-01 | 81.0.0 | v81 | 1 | loaforcsSoundAPI, with and without LethalLevelLoader, and with LETHALRESONANCE (several runs; the records don't list them one by one) | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | 6/6; LETHALRESONANCE's 961 sounds loaded and its conditions registered (from the README of the time; logs not kept) |
| 2026-12-01 | 81.1.0 | v81 | 1 | loaforcsSoundAPI 2.0.13 and the original 1.0.2 (no LethalLevelLoader) | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | BepInEx skipped the original and loaded the fork; 6/6; 0 exceptions, 0 errors |
| 2026-12-01 | 81.1.0 | v81 | 1 | 70-mod test pack (LethalLevelLoader 1.7.13, LETHALRESONANCE, the original 1.0.2, an early build of our Diversity v81 Patch and more) | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | **Failed** at landing, caused by the Diversity build (two copies of Diversity); 961 audio files had started loading |
| 2026-12-02 | 81.1.0 | v81 | 1 | The same pack with a dropped Diversity patch build | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | **Failed** at landing, caused by that Diversity build |
| 2026-12-02 | 81.1.0 | v81 | 1 | The same pack with Diversity v81 Patch 81.1.0 | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | 6/6; original skipped, fork loaded, 961 audio files loaded; no errors from this fork |
