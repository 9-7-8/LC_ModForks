> **This isn't our mod.** All credit goes to **IntegrityChaos**, who made [Diversity: Remastered](https://thunderstore.io/c/lethal-company/p/IntegrityChaos/Diversity/).
>
> We only made this patch so Diversity: Remastered works on Lethal Company **v81**, because the original hasn't been updated for v81. It exists only so the mod keeps working. **We'll take this patch down straight away if IntegrityChaos asks.**
>
> **Original mod:** [Diversity: Remastered on Thunderstore](https://thunderstore.io/c/lethal-company/p/IntegrityChaos/Diversity/)
>
> *What this patch changes:* a small patch on top of the original, which you need installed: it contains none of Diversity's files, and only fixes what v81 broke, in a copy of Diversity it makes as the game starts.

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
**Help test it with two players:** [how to test](https://9-7-8.github.io/LC_ModForks/Diversity/test-logs/HOW-TO-TEST.html) gives the mods to install, who does what, and where to send the logs.

**Test logs:** [automated two-client LAN checks](https://github.com/9-7-8/LC_ModForks/tree/main/Diversity/test-logs): two copies of the game on one PC over LAN, driven by a test plugin. They catch basic multiplayer errors; they are our own automated checks, not human play.

Checked on Lethal Company **v81** by our own automated runs with **one player** (the host of a LAN game): Diversity sets itself up fully, alone, with FixPluginTypesSerialization and in a 70-mod pack, and a scripted round on Experimentation (land, die, take off) works. Nobody has played it by hand yet, so Diversity's monsters, the Void and its other features haven't been met in game, and **multiplayer hasn't been tested yet**.

**81.1.1 (GitHub pre-release only):** in 81.1.0 and earlier, **nobody could join a host that had Diversity**. The host refused every joining player because of Diversity's ship posters. An automated two-client LAN check found this on 2026-12-02. With 81.1.1 the client joined, landed and left normally in the same check. Still open, and from Diversity itself: in that check the client saw one more Floppy Disk on the moon than the host did (5 against 4), and logged a few errors from the Floppy Reader while joining.

**Known:** at landing, Netcode logs "Spawning NetworkObjects with nested NetworkObjects is only supported for scene objects". It comes from Diversity's **Watcher** prefab; with other players, part of the Watcher may not show up for them. It's left as is until it can be tested with more players.

The runs, how they work and what hasn't been checked: [TESTING.md on GitHub](https://github.com/9-7-8/LC_ModForks/blob/main/Diversity/TESTING.md).

## Building
`sh build.sh` builds `patch/` and the Thunderstore zip into `dist/`. `patcher/` is a separate tool whose `check` mode lists every game method a DLL uses that the current game doesn't have; use it after the next game update. `reference-source/` is Diversity decompiled, for reading only.

## Licence
- **This patch's code** (`patch/`, `patcher/`, `build.sh`) is **GPL-3.0** (see `../LICENSE`). It contains none of Diversity.
- **Diversity is IntegrityChaos's**, under **CC BY-NC-SA 4.0** (`LICENSE-Diversity-CC-BY-NC-SA-4.0.txt`), and so are `reference-source/` (their code, decompiled) and this patch's icon (their icon with a "v81 PATCH" band). The patched copy is made on your own computer and never shared.
