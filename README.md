> **Every fork here will be taken down immediately if its creator asks.** They exist only so amazing mods keep working on newer versions of Lethal Company. All credit for each mod goes to its creator. When an official update comes out, use that instead.

# Lethal Company mod forks

Other creators' Lethal Company mods, fixed to run on the current game version. Each folder is one mod, with its own README saying what changed, how it was tested and how to build it.

| Folder | Original | Creator | Fork version | Original licence |
|---|---|---|---|---|
| [`Diversity/`](Diversity/) | [Diversity: Remastered](https://thunderstore.io/c/lethal-company/p/IntegrityChaos/Diversity/) 3.1.0 | IntegrityChaos | 81.0.0 (for v81) | CC BY-NC-SA 4.0 |
| [`loaforcsSoundAPI_LethalCompany/`](loaforcsSoundAPI_LethalCompany/) | [loaforcsSoundAPI_LethalCompany](https://thunderstore.io/c/lethal-company/p/loaforc/loaforcsSoundAPI_LethalCompany/) 1.0.2 | loaforc | 81.0.0 (for v81) | GPL-3.0 |

## How the forks work together with the originals
Each fork keeps the original's BepInEx plugin ID with a higher version (81.x). If someone has both installed, BepInEx loads the fork and skips the original, so they never clash, and mods that depend on the original keep working.

## Licences
- **The original creators' code and files stay under their own licences**, named in each folder (`LICENSE-…` files) and in the table above.
- **Everything written for these forks** (patch tools, build scripts, fixes) is released under **GPL-3.0** (`LICENSE` in this folder), as far as each original's licence allows.
- Where an original's licence requires changed versions to keep that licence, the changed mod keeps it. Diversity is CC BY-NC-SA 4.0, so the patched Diversity package stays CC BY-NC-SA 4.0. Only the separate patch tool in `Diversity/patcher/` is GPL-3.0.
