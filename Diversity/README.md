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

## Tested
81.1.0, one player, v81, 2026-12-02. Each run: main menu, new save, land on Experimentation, die, ship leaves, back in orbit (6/6 steps every time). Diversity set up fully every time ("Diversity is patched!", the Walker added to every moon), with no "Watcher must be a DiversityAI!" and no errors from its HUD.

| Run | Result |
|---|---|
| Diversity 3.1.0, its two dependencies and this patch | 6/6 steps; 0 exceptions; 1 error (the Watcher network message below) |
| The same plus FixPluginTypesSerialization | 6/6; the patch pointed FixPluginTypesSerialization at the fixed copy; 0 exceptions, 1 error (the same message) |
| A 70-mod pack (with FixPluginTypesSerialization, LethalLevelLoader and more) | 6/6; no Diversity errors (the others in that run come from other mods already flagged on the Modpack Builder list) |

Diversity's own save hook no longer errors when the game quits (it did in every 81.0.x run).

**Known:** at landing, Netcode logs "Spawning NetworkObjects with nested NetworkObjects is only supported for scene objects". It comes from Diversity spawning the **Watcher**: its prefab has a second network object inside it, and Netcode only sends the outer one to other players. It doesn't stop anything with one player; with others, that inner part of the Watcher may not show up for them. Fixing it means changing Diversity's prefab, so it's left as is until it can be tested with more players.

## Building
`sh build.sh` builds `patch/` and the Thunderstore zip into `dist/`. `patcher/` is a separate tool whose `check` mode lists every game method a DLL uses that the current game doesn't have; use it after the next game update. `reference-source/` is Diversity decompiled, for reading only.

## Licence
- **This patch's code** (`patch/`, `patcher/`, `build.sh`) is **GPL-3.0** (see `../LICENSE`). It contains none of Diversity.
- **Diversity is IntegrityChaos's**, under **CC BY-NC-SA 4.0** (`LICENSE-Diversity-CC-BY-NC-SA-4.0.txt`), and so are `reference-source/` (their code, decompiled) and this patch's icon (their icon with a "v81 PATCH" band). The patched copy is made on your own computer and never shared.
