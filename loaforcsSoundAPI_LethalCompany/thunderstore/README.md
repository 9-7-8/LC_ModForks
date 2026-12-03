> **This isn't our mod.** All credit goes to **loaforc**, who made [loaforcsSoundAPI_LethalCompany](https://thunderstore.io/c/lethal-company/p/loaforc/loaforcsSoundAPI_LethalCompany/).
>
> We only updated it for Lethal Company **v81**, because the original hasn't been updated for v81. It exists only so the mod keeps working. **We'll take this fork down straight away if loaforc asks.**
>
> **Original mod:** [loaforcsSoundAPI_LethalCompany on Thunderstore](https://thunderstore.io/c/lethal-company/p/loaforc/loaforcsSoundAPI_LethalCompany/) · [source code](https://github.com/loaforcsSoundAPI/loaforcsSoundAPI.LethalCompany)
>
> *What this fork changes:* rebuilt against v81's game code and LethalLevelLoader 1.7 (1.0.2 failed every landing on v81), with a few error fixes. Same conditions and sound report. How it was made and tested: [on GitHub](https://github.com/9-7-8/LC_ModForks/tree/main/loaforcsSoundAPI_LethalCompany).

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