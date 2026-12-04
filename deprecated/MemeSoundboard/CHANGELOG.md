# Changelog

## 81.0.0 (MemeSoundboard v81 Patch)
- First version. A small plugin on top of the original MemeSoundboard 1.1.2 (needed as a dependency); ships none of its files.
- **The soundboard gets a terminal info page.** MemeSoundboard registered its shop item with an empty info page (no name, no text). With DawnLib installed, the terminal setup read that missing text and threw a NullReferenceException in `Dawn.TerminalCommandRegistration.AssignTerminalPriorites` every time a game was hosted. The same page now has a name and a short description, so `info soundboard` shows it and the error is gone.
- **MemeSoundboard's two settings in LethalConfig** (soft dependency): master volume (0 to 1) and doppler level (0 to 2), with MemeSoundboard's own names, defaults and descriptions. They are still saved in `BepInEx/config/Soundboard.cfg`; both need a restart, as before.
- Checked in one automated one-player run of a 125-mod pack (the DawnLib error is gone); not yet played by hand or with two players.
