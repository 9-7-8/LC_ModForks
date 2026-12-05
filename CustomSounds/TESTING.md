# CustomSounds v81 Fork: testing

These are our own automated checks, plus hand play where the rows say so, all with one player. Nobody has played it in multiplayer yet.

Run on Lethal Company **v81**, on one Windows PC, with **one player** (the host of a LAN game). **No human multiplayer play has been done yet.** The LCSoundTool and CustomSounds forks were tested together, as 81.0.0 and then 81.1.0, both on 2026-12-01.

## How a test run works
1. A script (`tools/test_sound_forks.sh`) makes four test profiles in the Thunderstore Mod Manager from one with three sound mods that need these tools: **DIO_Thumper** and **AAAAAGHH** (CustomSounds packs) and **JesterFree** (LCSoundTool). It copies the fork DLLs in where a run needs them.
2. For each profile it starts the game through Steam with BepInEx and a small test plugin (the smoke test from our Modpack Builder tools). The plugin plays by itself, with no one at the keyboard: main menu, host a LAN game on a throwaway save, in the ship, land on 41 Experimentation, kill the player, wait for the ship to take off, alive again in orbit, then quit and delete the save. Each of these 6 steps is logged as OK or FAIL.
3. Afterwards it reads the BepInEx log: which versions loaded and which were skipped, how many sound files finished loading, how many sounds were replaced, and every error and exception.

## Runs
Every run below passed all 6 steps (the step file of the one rerun wasn't kept).

| Date | Version | Mods installed | Result |
|---|---|---|---|
| 2026-12-01 | (comparison) | The **originals** (LCSoundTool 1.5.1, CustomSounds 2.3.2) and the three packs | 15 sound files loaded, 13 sounds replaced, 0 errors |
| 2026-12-01 | 81.0.0 | Originals **and** forks, and the three packs | BepInEx skipped both originals and loaded the forks; 15 loaded, 13 replaced, 0 errors |
| 2026-12-01 | 81.0.0 | Forks only, and the three packs | 15 loaded, 13 replaced. The first try logged about 200 errors from a Manticoil "not on nav mesh" in the game's own AI; a rerun was clean (0 errors) |
| 2026-12-01 | 81.0.0 | Forks alone | Both load; 0 errors |
| 2026-12-01 | 81.1.0 | Originals only (comparison again) and the three packs | 15 loaded, 13 replaced, 0 errors |
| 2026-12-01 | 81.1.0 | Originals **and** forks, and the three packs | BepInEx skipped both originals and loaded 81.1.0; 15 loaded, 13 replaced, 0 errors |
| 2026-12-01 | 81.1.0 | Forks only, and the three packs | 15 loaded, 13 replaced, 0 errors |
| 2026-12-01 | 81.1.0 | Forks alone | Both load; no errors from these mods. One NullReferenceException from the game's own settings loader, which also shows up in runs without them |

## Not tested
- Multiplayer, and LCSoundTool's optional networking (off by default).
- Listening: the runs count loaded and replaced sounds in the log; nobody listened to them.
- CustomSounds' terminal commands (`CUSTOMSOUNDS LIST`, `RELOAD`, `REVERT`, `HELP`).
- Sound packs other than the three above.
- Linux, Mac or Steam Deck.

## Every test run (11)

| Date | Mod version | Game | Players | Other mods installed | What was done | Result |
|---|---|---|---|---|---|---|
| 2026-12-01 | None: originals only (for comparison) | v81 | 1 | LCSoundTool 1.5.1, CustomSounds 2.3.2, DIO_Thumper, AAAAAGHH, JesterFree | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | 6/6; 15 sound files loaded, 13 sounds replaced, 0 errors |
| 2026-12-01 | 81.0.0 | v81 | 1 | The originals and DIO_Thumper, AAAAAGHH, JesterFree | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | Both originals skipped, forks loaded; 6/6; 15 loaded, 13 replaced, 0 errors |
| 2026-12-01 | 81.0.0 | v81 | 1 | DIO_Thumper, AAAAAGHH, JesterFree | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | 6/6; 15 loaded, 13 replaced; 197 errors from a Manticoil "not on nav mesh" in the game's own AI |
| 2026-12-01 | 81.0.0 | v81 | 1 | DIO_Thumper, AAAAAGHH, JesterFree | The same run again (its step file wasn't kept) | 15 loaded, 13 replaced, 0 errors |
| 2026-12-01 | 81.0.0 | v81 | 1 | None | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | 6/6; both forks load, 0 errors |
| 2026-12-01 | None: originals only (for comparison) | v81 | 1 | LCSoundTool 1.5.1, CustomSounds 2.3.2, DIO_Thumper, AAAAAGHH, JesterFree | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | 6/6; 15 loaded, 13 replaced, 0 errors |
| 2026-12-01 | 81.1.0 | v81 | 1 | The originals and DIO_Thumper, AAAAAGHH, JesterFree | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | Both originals skipped, 81.1.0 loaded; 6/6; 15 loaded, 13 replaced, 0 errors |
| 2026-12-01 | 81.1.0 | v81 | 1 | DIO_Thumper, AAAAAGHH, JesterFree | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | 6/6; 15 loaded, 13 replaced, 0 errors |
| 2026-12-01 | 81.1.0 | v81 | 1 | None | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | 6/6; no errors from these mods; 1 NullReferenceException from the game's own settings loader (also seen in runs without them) |
| 2026-12-05 | 81.2.0 | v81 | 1 | SCP-087-B Death Music Replacement 1.1.0 (bundles an old CustomSounds.dll) | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | The preloader ignored the bundled old CustomSounds.dll and the fork loaded; its 3 death-music sounds replaced; 6/6; 0 errors ([log](test-logs/2026-12-05-81.2.0-with-scp087b/)) |
| 2026-12-05 | 81.2.0 | v81 | 1 | LCSoundTool v81 Fork 81.1.0, SCP-087-B Death Music Replacement 1.1.0 (bundles an old CustomSounds.dll), CreepyGirl, the Modpack Builder core set, Haunted Harpist, The Rolling Chair, SCP-999, EverythingCanDieAlternative | Smoke test with kill steps (menu, new save, land on Experimentation, 5 enemy kills, die, ship leaves, back in orbit), Blame Finder, log read | 7/7; the old bundled copy ignored; 8 sounds replaced (3 + 5), 0 errors |
