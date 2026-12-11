# Changelog

## 81.1.1 (2026-12-05)
- **The Glitched cartridge's "Insert URL" box in the game's terminal style.** The original drew it with Unity's default box and font; it's now a near-black panel with an orange border, in the ship terminal's own font, with `PASTE : [CTRL+V]  SAVE : [ENTER]  CANCEL : [ESC]` hints. Same behaviour: type or paste a URL, Enter saves it (only if something was typed), Esc cancels. If the cartridge goes away while the box is open, the box now closes and you get your controls back (before, you were left unable to look around).

## 81.1.0 (2026-12-05)
- **New setting: Easter Egg > Enable Gameboy Easter Egg (on by default).** Off: the Strange Device (Gameboy) isn't sold and every kill drops its body (no cartridge instead, 1 kill in 150). Gameboys and cartridges already in a save stay and still work; the Gameboy stays registered, so every mod's items keep their place in the item list that saves use. Entity378 asked for the Easter egg not to be made optional; this setting is only in the fork, and it stays on unless you turn it off.
- **Fix: cartridge names with square brackets.** "Cartridge [Glitched]" and the other two are now "Cartridge (Glitched)" and so on: square brackets can't be in a BepInEx config key, so mods that make a setting per scrap item (Mirage) failed on all three, with a warning at every start.

## 81.0.1 (2026-12-04)
- **Fix: big flat black planes on screen near a Strange Device (the Gameboy) and possibly some bodies.** 81.0.0's lighter bundle broke 26 meshes: Unity keeps their vertex data in the same data file as the textures, and the rebuild of that file kept only the textures, so those meshes read texture bytes as vertices (the Gameboy's body had 4,251 of 6,673 normals broken). Each mesh's vertex data is now copied over unchanged, and the bundle check compares every mesh's vertices with the original's.

## 81.0.0 (2026-12-04, GitHub pre-release)
First fork of Entity378's SellBodiesFixed 1.14.1, rebuilt from its MIT source (commit 3b5ad8f), to make it lighter. Same gameplay, items and settings.
- **Asset bundle in LZ4 instead of LZMA.** Unity can't read part of an LZMA bundle, so the original's was unpacked whole (about 200 MB) into memory at startup; the fork's is read from disk in 128 KB pieces, only when something is needed.
- **Textures above 1024x1024 brought down to 1024x1024** (29 of them: the top mip level dropped, the rest copied byte for byte; one without mips re-encoded). The one uncompressed texture (the Backwater Gunkfish body's normal map, 4.2 MB) is now DXT5 512x512, like the other bodies' normal maps. Texture data: 167.6 MB → 67.2 MB.
- **Less work every frame:** the original looked up a component on every item in the level every frame (to turn a body the right way once it lands); the fork only checks the few items that are still falling. A Gameboy no longer re-subscribes its keys every frame on every player's game.
- **Faster start:** no scan of every method in the mod at startup (it found only an empty method), one log line instead of one per body, no log lines each time a body, mask or shotgun spawns.
- **LethalConfig:** every setting in its in-game menu, each with a description (soft dependency). Same names, sections and defaults.
- Same plugin GUID (`Entity378.sellbodies`) and DLL name (`SellBodies.dll`), higher version.
