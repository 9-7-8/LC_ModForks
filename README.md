> **Every fork here will be taken down immediately if its creator asks.** They exist only so amazing mods keep working on newer versions of Lethal Company. All credit for each mod goes to its creator. When an official update comes out, use that instead.

# Lethal Company mod forks

Other creators' Lethal Company mods, fixed to run on the current game version. Each folder is one mod, with its own README saying what changed, how it was tested and how to build it.

| Folder | Original | Creator | Fork version | Original licence |
|---|---|---|---|---|
| [`Diversity/`](Diversity/) | [Diversity: Remastered](https://thunderstore.io/c/lethal-company/p/IntegrityChaos/Diversity/) 3.1.0 | IntegrityChaos | Diversity v81 Patch 81.0.0: a patch on top of the original | CC BY-NC-SA 4.0 |
| [`loaforcsSoundAPI_LethalCompany/`](loaforcsSoundAPI_LethalCompany/) | [loaforcsSoundAPI_LethalCompany](https://thunderstore.io/c/lethal-company/p/loaforc/loaforcsSoundAPI_LethalCompany/) 1.0.2 | loaforc | 81.0.0 (for v81) | GPL-3.0 |
| [`LCSoundTool/`](LCSoundTool/) | [LCSoundTool](https://thunderstore.io/c/lethal-company/p/no00ob/LCSoundTool/) 1.5.1 (deprecated) | no00ob | LCSoundTool v81 Fork 81.0.0 | MIT |
| [`CustomSounds/`](CustomSounds/) | [CustomSounds](https://thunderstore.io/c/lethal-company/p/Clementinise/CustomSounds/) 2.3.2 (deprecated) | Clementinise | CustomSounds v81 Fork 81.0.0 | GPL-3.0 |
| [`LethalExpansion/`](LethalExpansion/) | [LethalExpansion](https://thunderstore.io/c/lethal-company/p/HolographicWings/LethalExpansion/) 1.3.45 and [LethalExpansionCore](https://thunderstore.io/c/lethal-company/p/jockie/LethalExpansionCore/) 1.3.15 (both deprecated) | HolographicWings; jockie (Core) | LethalExpansion v81 Fork and LethalExpansionCore v81 Fork 81.0.0, two zips from one source (GitHub release only) | MIT |

## How they work with the originals
A full fork keeps the original's BepInEx plugin ID with a higher version (81.x): if someone has both installed, BepInEx loads the fork and skips the original. Where a full re-upload isn't welcome on Thunderstore (Diversity), the fix is a patch that needs the original installed and changes nothing in its files.

## Licences
- **The original creators' code and files stay under their own licences**, named in each folder (`LICENSE-…` files) and in the table above.
- **Everything written for these forks** (patch tools, build scripts, fixes) is released under **GPL-3.0** (`LICENSE` in this folder), as far as each original's licence allows.
- Where an original's licence requires changed versions to keep that licence, a changed copy keeps it. The Diversity patch ships none of Diversity (it changes a copy on the player's own computer), so the patch itself is GPL-3.0; Diversity stays CC BY-NC-SA 4.0.
