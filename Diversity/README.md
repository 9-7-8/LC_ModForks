> **Original mod: [Diversity: Remastered by IntegrityChaos](https://thunderstore.io/c/lethal-company/p/IntegrityChaos/Diversity/)**. Please support the creator there.
>
> **This fork will be taken down immediately if Diversity's creator asks.** It exists only so an amazing mod keeps working on newer versions of Lethal Company. All credit for Diversity goes to its creator, IntegrityChaos ("Chaos"). If an official update for v81 comes out, use that instead.

# Diversity v81 Fork

[Diversity: Remastered](https://thunderstore.io/c/lethal-company/p/IntegrityChaos/Diversity/) 3.1.0 by IntegrityChaos, made to run on Lethal Company **v81**. Everything in it is the original mod. The only changes are the ones needed for v81, listed below.

## Why it was needed
On v81, Diversity 3.1.0 does nothing at all:
1. Its package puts `DiversityDungeonGen.dll` one folder above the main DLL, while the mod loads it from its own folder. The missing file stops Diversity's setup on its first lines, so no monster, setting or patch is ever set up. The game shows no sign of this beyond one error in the log.
2. With that file moved into place, setup gets further but then fails on v81's changed game code (see below), so ships can't land.

## What this fork changes (v81)
| Where | v81 change | Fix |
|---|---|---|
| Package | `DiversityDungeonGen.dll` in the wrong folder | Shipped next to `Diversity Remastered.dll` |
| Adding the Walker and Watcher to moons | `SpawnableEnemyWithRarity` lost its empty constructor | Uses the new `(enemy, rarity)` constructor |
| Kills (Bracken, Walker, Watcher, eye, kill zones) | `PlayerControllerB.KillPlayer` gained a last parameter | Passes v81's default (`false`) |
| Walker, eye and stairs line of sight | `HasLineOfSightToPosition` gained a last parameter | Passes v81's default (`-1`, all layers) |
| The Void | `DropAllHeldItemsServerRpc` was removed | Calls v81's `DropAllHeldItemsAndSyncNonexact` |

Nothing else is different: same monsters, same rooms, and the same **37 config options** with the same names, so an existing `Chaos.Diversity.cfg` keeps working.

## If you have the original installed too
This fork uses Diversity's own plugin ID with a higher version (81.0.0), so BepInEx loads the fork and skips the original. You'll see `Skipping [Diversity Remastered 3.1.0] because a newer version exists` in the log. Removing the original is tidier, but not needed.

## Tested
One player, v81: main menu, new save, land on Experimentation, die, ship leaves, back in orbit. Diversity sets up fully (the Walker is added to every moon). Not tested yet: multiplayer, meeting each monster, the Floppy Reader and disks.

**Known:** at landing, Netcode logs "Spawning NetworkObjects with nested NetworkObjects is only supported for scene objects". It didn't stop the run, but it may matter with other players.

## How it's built
The fork changes Diversity's own compiled DLL with [Mono.Cecil](https://github.com/jbevain/cecil), so every other line is exactly the original. `patcher/` is the small tool that does it. Its `check` mode lists every game method the DLL uses that the current game doesn't have, so the next game update's breaks are easy to find.

`reference-source/` is Diversity decompiled with ILSpy and cleaned up until it compiles (`fix_decompiled.py`), with the same v81 fixes. It's there for reading and for writing future fixes. **Don't ship a build of it:** the recompiled DLL crashes the game during hosting, and the patched original doesn't. Its 200 MB of embedded assets (`DiversityRemastered.Properties.Resources.resx`) aren't in this repo; decompile 3.1.0 yourself to get them.

```
sh build.sh <path to IntegrityChaos-Diversity-3.1.0.zip>
```

## Licence
- **Diversity's own code and files are IntegrityChaos's**, under **CC BY-NC-SA 4.0** (`LICENSE-Diversity-CC-BY-NC-SA-4.0.txt`). That includes `reference-source/` (their code, decompiled) and the patched DLL in the package. That licence requires changed versions to keep it, so the package stays CC BY-NC-SA 4.0: credit the creator, no commercial use, share changes the same way.
- **`patcher/` was written for this fork** and is **GPL-3.0** (`patcher/LICENSE`). It contains none of Diversity's code.
