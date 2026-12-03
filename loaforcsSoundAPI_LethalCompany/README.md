> **This isn't our mod.** All credit goes to **loaforc**, who made [loaforcsSoundAPI_LethalCompany](https://thunderstore.io/c/lethal-company/p/loaforc/loaforcsSoundAPI_LethalCompany/).
>
> We only updated it for Lethal Company **v81**, because the original hasn't been updated for v81. It exists only so the mod keeps working. **We'll take this fork down straight away if loaforc asks.**
>
> **Original mod:** [loaforcsSoundAPI_LethalCompany on Thunderstore](https://thunderstore.io/c/lethal-company/p/loaforc/loaforcsSoundAPI_LethalCompany/) · [source code](https://github.com/loaforcsSoundAPI/loaforcsSoundAPI.LethalCompany)
>
> *What this fork changes:* rebuilt against v81's game code and LethalLevelLoader 1.7 (1.0.2 failed every landing on v81), with a few error fixes. Same conditions and sound report.

# loaforcsSoundAPI LethalCompany v81 Fork

The [Lethal Company bindings for loaforcsSoundAPI](https://thunderstore.io/c/lethal-company/p/loaforc/loaforcsSoundAPI_LethalCompany/) 1.0.2, rebuilt for Lethal Company **v81**. Everything below the line is the original README.

## What this fork changes (v81)
- **Rebuilt against v81's game code and LethalLevelLoader 1.7.** 1.0.2 was built for older game code: on v81, its patch on `RoundManager.GenerateNewFloor` failed every landing with `TypeLoadException` (it feeds the sound report's dungeon and moon lists).
- **No warning without LethalLevelLoader.** HarmonyX used to scan every type in the mod, including the LethalLevelLoader conditions, and logged `ReflectionTypeLoadException` when LethalLevelLoader wasn't installed. The fork patches its five patch classes by name instead.
- **Polish (81.1.0):** no errors thrown while sounds play (footsteps, location, dungeon name), player contexts set as intended, apparatus state reset on a new save, faster weather and time-of-day checks. See CHANGELOG.md.
- Nothing else: same conditions, same sound-report sections, same config (1.0.2 has no config options yet, and neither does this).

## If you have the original installed too
This fork keeps the original's plugin ID (`me.loaforc.soundapi.lethalcompany`) and assembly name, with a higher version (81.0.0). BepInEx loads the fork and skips the original (`Skipping [loaforcsSoundAPI.LethalCompany 1.0.2] because a newer version exists`), and mods that depend on the original keep working.

## Testing
**Help test it with two players:** [how to test](https://9-7-8.github.io/LC_ModForks/loaforcsSoundAPI_LethalCompany/test-logs/HOW-TO-TEST.html) gives the mods to install, who does what, and where to send the logs.

**Test logs:** [automated two-client LAN checks](https://github.com/9-7-8/LC_ModForks/tree/main/loaforcsSoundAPI_LethalCompany/test-logs): two copies of the game on one PC over LAN, driven by a test plugin. They catch basic multiplayer errors; they are our own automated checks, not human play.

Checked on Lethal Company **v81** by our own automated runs with **one player** (the host of a LAN game), with loaforcsSoundAPI 2.0.13: the LETHALRESONANCE sound pack loads, a scripted round on Experimentation (land, die, take off) works, and BepInEx loads the fork instead of the original when both are installed. Nobody has played it or listened to it by hand yet, and **multiplayer hasn't been tested yet**.

The runs, how they work and what hasn't been checked: [TESTING.md on GitHub](https://github.com/9-7-8/LC_ModForks/blob/main/loaforcsSoundAPI_LethalCompany/TESTING.md).

## Building
`sh build.sh` builds the DLL and the Thunderstore zip into `dist/`. The build needs `me.loaforc.soundapi.dll` and `LethalLevelLoader.dll`; set `ModsDir` to a mod-manager profile's `BepInEx/plugins` folder that has both.

Licensed **GPL-3.0** (see `LICENSE`): loaforc's original code under its own GPL-3.0, and this fork's changes under GPL-3.0 too. Forked from [loaforcsSoundAPI/loaforcsSoundAPI.LethalCompany](https://github.com/loaforcsSoundAPI/loaforcsSoundAPI.LethalCompany) at commit `e00f63a`.

---

## loaforcsSoundAPI LethalCompany
Lethal Company bindings for SoundAPI.

## Conditions
- `LethalCompany:apparatus_state`
- `LethalCompany:dungeon_name`
- `LethalCompany:facility_power_state`
- `LethalCompany:moon_name`
- `LethalCompany:player:standing_on`
- `LethalCompany:time_of_day`
- `LethalCompany:player:audio_reverb`
- `LethalCompany:player:is_alone`
- `LethalCompany:player:health` 
- `LethalCompany:player:insanity`
- `LethalCompany:player:location`

### Sound Report Sections
- Found Dungeon Types
- Found Moon Names
- Found Footstep Surfaces
- Player Location Types
- Apparatus State Types
- Time Of Day Types
- Found Reverb Presets

### Updating from SoundAPI v1
- BREAKING: Condition types changed from `LethalCompany:player_health` to `LethalCompany:player:health`
- Make sure to list this package as an explicit dependency.
