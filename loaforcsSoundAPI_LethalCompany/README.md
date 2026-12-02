> **Original mod: [loaforcsSoundAPI_LethalCompany by loaforc](https://thunderstore.io/c/lethal-company/p/loaforc/loaforcsSoundAPI_LethalCompany/)** ([source](https://github.com/loaforcsSoundAPI/loaforcsSoundAPI.LethalCompany)). Please support the creator there.
>
> **This fork will be taken down immediately if loaforc (SoundAPI's creator) asks.** It exists only so an amazing mod keeps working on newer versions of Lethal Company. All credit for SoundAPI and these bindings goes to loaforc and its contributors. If an official update for v81 comes out, use that instead.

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
Tested on Lethal Company **v81**, on one Windows PC, with **one player** (the host of a LAN game). **Multiplayer hasn't been tested.** Versions 81.0.0 (2026-12-01) and 81.1.0 (2026-12-01 and 2026-12-02) were tested, always with loaforcsSoundAPI 2.0.13.

### How a test run works
1. The fork is copied into a test profile of the Thunderstore Mod Manager, and the game is started through Steam with BepInEx and a small test plugin (the smoke test from our Modpack Builder tools).
2. The test plugin plays by itself, with no one at the keyboard: main menu, host a LAN game on a throwaway save, in the ship, land on 41 Experimentation (it waits until the interior is built), kill the player, wait for the ship to take off, alive again in orbit, then quit and delete the save. Each of these 6 steps is logged as OK or FAIL with its time. Landing is the step that failed on v81 before the fork (`TypeLoadException` in the `RoundManager.GenerateNewFloor` patch).
3. Afterwards the BepInEx log is read: every error and exception is counted and listed, and the log shows which version BepInEx loaded and whether it skipped the original.

### Runs
| Date | Version | Mods installed | Result |
|---|---|---|---|
| 2026-12-01 | 81.0.0 | With and without LethalLevelLoader, and with the LETHALRESONANCE sound pack | 6/6 steps; LETHALRESONANCE's 961 sounds loaded and its conditions registered |
| 2026-12-01 | 81.1.0 | The fork **and** the original 1.0.2, no LethalLevelLoader | BepInEx skipped the original and loaded the fork; 6/6; 0 errors, 0 exceptions |
| 2026-12-01 | 81.1.0 | A 70-mod test pack (LethalLevelLoader 1.7.13, LETHALRESONANCE, the original 1.0.2 and more) | **Failed** at landing. The cause was an early build of our Diversity v81 Patch in the same pack (two copies of Diversity), fixed later |
| 2026-12-02 | 81.1.0 | The same pack with a different Diversity patch build (dropped, never released) | **Failed** at landing, again caused by that Diversity build |
| 2026-12-02 | 81.1.0 | The same 70-mod pack | BepInEx skipped the original and loaded the fork; 961 audio files loaded; 6/6; no errors from this fork (the other errors in that run come from other mods, including two LETHALRESONANCE sounds for FacilityMeltdown, which isn't in the pack) |

### Not tested
- Multiplayer.
- Each condition one by one (apparatus state, facility power, footstep surface, time of day and so on). The runs show the conditions register and sound packs load, not that every replacement plays at the right moment.
- Sound packs other than LETHALRESONANCE.
- Linux, Mac or Steam Deck.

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

<details>
<summary>Every test run (6)</summary>

| Date | Mod version | Game | Players | Other mods installed | What was done | Result |
|---|---|---|---|---|---|---|
| 2026-12-01 | None: original 1.0.2 only (for comparison) | v81 | 1 | loaforcsSoundAPI 2.0.13 (no LethalLevelLoader) | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | 6/6 steps, but a ReflectionTypeLoadException warning at start and a TypeLoadException in the sound-report patch at landing |
| 2026-12-01 | 81.0.0 | v81 | 1 | loaforcsSoundAPI, with and without LethalLevelLoader, and with LETHALRESONANCE (several runs; the records don't list them one by one) | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | 6/6; LETHALRESONANCE's 961 sounds loaded and its conditions registered (from the README of the time; logs not kept) |
| 2026-12-01 | 81.1.0 | v81 | 1 | loaforcsSoundAPI 2.0.13 and the original 1.0.2 (no LethalLevelLoader) | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | BepInEx skipped the original and loaded the fork; 6/6; 0 exceptions, 0 errors |
| 2026-12-01 | 81.1.0 | v81 | 1 | 70-mod test pack (LethalLevelLoader 1.7.13, LETHALRESONANCE, the original 1.0.2, an early build of our Diversity v81 Patch and more) | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | **Failed** at landing, caused by the Diversity build (two copies of Diversity); 961 audio files had started loading |
| 2026-12-02 | 81.1.0 | v81 | 1 | The same pack with a dropped Diversity patch build | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | **Failed** at landing, caused by that Diversity build |
| 2026-12-02 | 81.1.0 | v81 | 1 | The same pack with Diversity v81 Patch 81.1.0 | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | 6/6; original skipped, fork loaded, 961 audio files loaded; no errors from this fork |

</details>
