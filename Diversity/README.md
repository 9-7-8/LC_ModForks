> **Original mod: [Diversity: Remastered by IntegrityChaos](https://thunderstore.io/c/lethal-company/p/IntegrityChaos/Diversity/)**. This patch needs it installed. Please support the creator there.
>
> **This patch will be taken down immediately if Diversity's creator asks.** It exists only so an amazing mod keeps working on newer versions of Lethal Company. All credit for Diversity goes to IntegrityChaos ("Chaos"). If an official update for v81 comes out, use that instead.

# Diversity v81 Patch

A small patch that makes **Diversity 3.1.0** work on Lethal Company **v81**. It contains none of Diversity's files: install the original alongside it (the mod manager does this for you).

## Why it's needed
On v81, Diversity 3.1.0 does nothing at all:
1. Its package puts `DiversityDungeonGen.dll` one folder above the main DLL, but the mod loads it from its own folder. The missing file stops Diversity's setup on its first line, so no monster, setting or patch is ever set up.
2. With that file found, setup gets further but then fails on v81's changed game code, so ships can't land.

## What it does
It's a BepInEx preloader patcher, so it's ready before any mod loads.
- Before anything loads Diversity, the patch makes the v81 fixes below to a copy in `BepInEx/cache/DiversityV81Patch/`, and everything that loads Diversity is pointed at that copy: BepInEx, and **FixPluginTypesSerialization** if it's installed (it hands Unity a list of plugin files; without this, Unity loaded the original as well and two copies of Diversity broke the game). The copy is only rebuilt when Diversity, this patch or the game changes. **Diversity's own folder is never written to.**
- `DiversityDungeonGen.dll` is found where the package really put it.
- Diversity's save hook no longer stops the game's own save when the game quits.

| Where | v81 change | Fix |
|---|---|---|
| Adding the Walker and Watcher to moons | `SpawnableEnemyWithRarity` lost its empty constructor | Uses the new `(enemy, rarity)` constructor |
| Kills (Bracken, Walker, Watcher, eye, kill zones) | `PlayerControllerB.KillPlayer` gained a last parameter | Passes v81's default (`false`) |
| Walker, eye and stairs line of sight | `HasLineOfSightToPosition` gained a last parameter | Passes v81's default (`-1`, all layers) |
| The Void | `DropAllHeldItemsServerRpc` was removed | Calls v81's `DropAllHeldItemsAndSyncNonexact` |

Everything else is Diversity exactly as released, with all **37 of its config options** (`Chaos.Diversity.cfg`).

## Testing
Tested on Lethal Company **v81**, on one Windows PC, with **one player** (the host of a LAN game). **Multiplayer hasn't been tested.** The latest version, 81.1.0, was tested on 2026-12-02; the runs before it are listed too, including the ones that failed.

### How a test run works
1. A script copies the patch into a test profile of the Thunderstore Mod Manager, clears the patch's cache in `BepInEx/cache/DiversityV81Patch/`, and starts the game through Steam with BepInEx and a small test plugin (the smoke test from our Modpack Builder tools).
2. The test plugin plays by itself, with no one at the keyboard: main menu, host a LAN game on a throwaway save, in the ship, land on 41 Experimentation (it waits until the interior is built), kill the player, wait for the ship to take off, alive again in orbit, then quit and delete the save. Each of these 6 steps is logged as OK or FAIL with its time.
3. Afterwards the script reads the BepInEx log: it counts and lists every error and exception, checks that Diversity logged "Diversity is patched!" and "Added Walker to ..." for every moon, and counts "Watcher must be a DiversityAI!" messages and errors from Diversity's HUD (signs that two copies of Diversity loaded). Both counts must be 0.
4. Quitting at the end also checks the game's save on quit (Diversity's save hook used to throw there).

### Runs
| Date | Version | Mods installed | Result |
|---|---|---|---|
| 2026-12-01 | 81.0.0 | Diversity 3.1.0, its two dependencies (GraphicsAPI, LCCutscene) and the patch | 6/6 steps; Diversity set up fully (the Walker added to every moon) |
| 2026-12-01 | 81.1.0, first build | The same, run twice (fresh cache, then the cached copy) | 6/6 both times; 0 exceptions, 1 error (the Watcher network message below) |
| 2026-12-01 | 81.1.0, first build | A 70-mod test pack with FixPluginTypesSerialization, LethalLevelLoader and LETHALRESONANCE | **Failed:** the ship couldn't land. Two copies of Diversity loaded, with 15,000+ errors from its HUD. This is the FixPluginTypesSerialization problem that 81.1.0 fixes |
| 2026-12-02 | A different approach (fixing Diversity in memory) | Alone, and the 70-mod pack | **Failed** both times (the ship couldn't land). Dropped; never released |
| 2026-12-02 | **81.1.0** (released) | Diversity 3.1.0, its two dependencies and the patch | 6/6; 0 exceptions, 1 error (the Watcher message) |
| 2026-12-02 | **81.1.0** | The same plus FixPluginTypesSerialization | 6/6; the log shows the patch pointed FixPluginTypesSerialization at the fixed copy; 0 exceptions, 1 error (the same message) |
| 2026-12-02 | **81.1.0** | The 70-mod test pack | 6/6; no Diversity errors and no "Watcher must be" messages. The 4 exceptions and other errors in that run come from other mods in the pack |

**Known:** at landing, Netcode logs "Spawning NetworkObjects with nested NetworkObjects is only supported for scene objects". It comes from Diversity spawning the **Watcher**: its prefab has a second network object inside it, and Netcode only sends the outer one to other players. It doesn't stop anything with one player; with others, that inner part of the Watcher may not show up for them. Fixing it means changing Diversity's prefab, so it's left as is until it can be tested with more players.

### Not tested
- Multiplayer, including whether other players see the whole Watcher.
- Meeting Diversity's monsters (Walker, Watcher, the changed Bracken), the Void, its kill zones, the Floppy Reader and disks. The runs only check that Diversity sets them up.
- Moons other than Experimentation (the Walker is added to them, but the test doesn't land there).
- Changing any of Diversity's 37 config options from their defaults.
- Linux, Mac or Steam Deck.

## Building
`sh build.sh` builds `patch/` and the Thunderstore zip into `dist/`. `patcher/` is a separate tool whose `check` mode lists every game method a DLL uses that the current game doesn't have; use it after the next game update. `reference-source/` is Diversity decompiled, for reading only.

## Licence
- **This patch's code** (`patch/`, `patcher/`, `build.sh`) is **GPL-3.0** (see `../LICENSE`). It contains none of Diversity.
- **Diversity is IntegrityChaos's**, under **CC BY-NC-SA 4.0** (`LICENSE-Diversity-CC-BY-NC-SA-4.0.txt`), and so are `reference-source/` (their code, decompiled) and this patch's icon (their icon with a "v81 PATCH" band). The patched copy is made on your own computer and never shared.

<details>
<summary>Every test run (10)</summary>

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

</details>
