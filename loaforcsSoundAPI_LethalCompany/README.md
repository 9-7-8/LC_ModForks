> **This isn't our mod.** All credit goes to **loaforc**, who made [loaforcsSoundAPI_LethalCompany](https://thunderstore.io/c/lethal-company/p/loaforc/loaforcsSoundAPI_LethalCompany/).
>
> We only updated it for Lethal Company **v81**, because the original hasn't been updated for v81. It exists only so the mod keeps working. **We'll take this fork down straight away if loaforc asks.**
>
> **Original mod:** [loaforcsSoundAPI_LethalCompany on Thunderstore](https://thunderstore.io/c/lethal-company/p/loaforc/loaforcsSoundAPI_LethalCompany/) · [source code](https://github.com/loaforcsSoundAPI/loaforcsSoundAPI.LethalCompany)
>
> *What this fork changes:* rebuilt against v81's game code and LethalLevelLoader 1.7 (1.0.2 failed every landing on v81), with a few error fixes. Same conditions and sound report.

# loaforcsSoundAPI LethalCompany v81 Fork (developer notes)

loaforc's **loaforcsSoundAPI_LethalCompany 1.0.2** (the Lethal Company bindings for [loaforcsSoundAPI](https://thunderstore.io/c/lethal-company/p/loaforc/loaforcsSoundAPI/)), rebuilt for Lethal Company **v81**. SoundAPI is the engine that replaces sounds from sound packs; these bindings add Lethal Company **conditions** (moon, dungeon, weather, player location, apparatus and so on) that packs use to decide when a replacement plays, and Lethal Company sections in SoundAPI's sound report. On v81, 1.0.2 failed every landing with a `TypeLoadException`; this fork fixes that.

This page is for developers and modders: what the mod does, how it works, which game methods it patches, what our fork changed and how it was tested.

| | |
|---|---|
| Store page README (what players see) | [`thunderstore/README.md`](thunderstore/README.md) (disclaimer box + the original README verbatim; the original alone: [`thunderstore/ORIGINAL-README.md`](thunderstore/ORIGINAL-README.md)) |
| On Thunderstore | [9_7_8/loaforcsSoundAPI_LethalCompany_v81_Fork](https://thunderstore.io/c/lethal-company/p/9_7_8/loaforcsSoundAPI_LethalCompany_v81_Fork/) |
| Original mod | [loaforc/loaforcsSoundAPI_LethalCompany](https://thunderstore.io/c/lethal-company/p/loaforc/loaforcsSoundAPI_LethalCompany/) 1.0.2 · [source](https://github.com/loaforcsSoundAPI/loaforcsSoundAPI.LethalCompany) (forked at commit `e00f63a`) |
| Needs | BepInEx 5, loaforcsSoundAPI 2.0.13 (`me.loaforc.soundapi`, hard dependency). Optional: LethalLevelLoader (soft dependency) |
| Licence | GPL-3.0 (`LICENSE`): loaforc's code and our changes |
| Changes, version by version | [`CHANGELOG.md`](CHANGELOG.md) |
| Tests | [`TESTING.md`](TESTING.md), logs in [`test-logs/`](test-logs/) |

## What the mod does
**Conditions** for SoundAPI sound packs (registered from the `[SoundAPICondition]` attributes by `SoundAPI.RegisterAll`):

| Condition | Value | True when |
|---|---|---|
| `LethalCompany:apparatus_state` | `PULLED` / `PLUGGED_IN` | the apparatus has / hasn't been pulled this round |
| `LethalCompany:dungeon:name` | name | the current dungeon flow's name matches |
| `LethalCompany:dungeon:power_state` | bool (default `true`) | the facility power matches (tracked from `RoundManager.onPowerSwitch`) |
| `LethalCompany:moon:name` | name | the current level's name matches |
| `LethalCompany:moon:current_time` | range | **never**: registered, but `Evaluate` always returns `false` (an upstream "todo") |
| `LethalCompany:moon:time_of_day` | `DayMode` | the time of day matches |
| `LethalCompany:weather:name` | weather | the current weather matches (modded weathers by name) |
| `LethalCompany:ship:state` | `IN_ORBIT` / `LANDED` | the ship phase matches |
| `LethalCompany:player:location` | `INSIDE` / `ON_SHIP` / `OUTSIDE` | where the player is (false when dead) |
| `LethalCompany:player:standing_on` | footstep surface | the surface under the player matches |
| `LethalCompany:player:audio_reverb` | reverb preset | the player's current reverb matches |
| `LethalCompany:player:is_alone` | bool (default `true`) | the player's `isPlayerAlone` matches |
| `LethalCompany:player:health` | number range | the player's health is in range |
| `LethalCompany:player:insanity` | number range | the player's insanity is in range |
| `LethalLevelLoader:dungeon:has_tag`, `LethalLevelLoader:moon:has_tag` | tag | only registered when LethalLevelLoader is installed |

Player conditions use the player that owns the AudioSource (a `PlayerContext` set on each player's movement, status-effect and water-bubble AudioSources), and fall back to the local player.

**Sound report sections** (when SoundAPI's report is on): found dungeon types, moon names, footstep surfaces, reverb presets, player location types, apparatus state types, time-of-day types, and LethalLevelLoader's content tags if it's installed.

### Config
**None.** 1.0.2 has no settings (its one planned option, `SoundFixes.PlayShipSpeakerOnClientJoin` in `SoundFixesConfig.cs`, is never bound: the call is commented out as a "todo"), and neither does the fork.

## What our v81 fork changes, and how
| Version | Change | Why | Where |
|---|---|---|---|
| 81.0.0 | **Rebuilt against v81's game code** (NuGet `LethalCompany.GameLibs.Steam` 81, publicized) **and LethalLevelLoader 1.7.** | 1.0.2 was built for older game code: on v81, its `RoundManager.GenerateNewFloor` sound-report postfix threw `TypeLoadException` at every landing. | csproj |
| 81.0.0 | **Patches its five patch classes by name** (`harmony.PatchAll(typeof(...))` for each) instead of `PatchAll()` over the assembly. | HarmonyX scanning every type also touched the LethalLevelLoader condition types, which can't load without LethalLevelLoader, and logged `ReflectionTypeLoadException`. | `loaforcsSoundAPILethalCompany.Awake` |
| 81.0.0 | **Same plugin GUID and assembly name**, higher version. | `me.loaforc.soundapi.lethalcompany`, version 81.x: BepInEx skips the original if both are installed, and packs that depend on it keep working. | csproj |
| 81.1.0 | **No exceptions on sound plays:** `player:standing_on` guards a bad footstep index or missing `StartOfRound`; `player:location` works without ship bounds (main menu, scene changes); `dungeon:name` checks for a missing generator; every player condition handles a missing context. | Conditions are evaluated on every matching sound play, so each throw was log spam. | `PlayerStandingOnCondition`, `PlayerLocationCondition`, `DungeonNameCondition`, the `Player/` conditions |
| 81.1.0 | **Player contexts set as intended:** the `PlayerControllerB.Start` patch had no prefix/postfix attribute; now an explicit `[HarmonyPostfix, HarmonyWrapSafe]` that skips missing AudioSources. | Relying on the method name, and one missing AudioSource could break player setup. | `PlayerControllerPatch.UpdatePlayerContexts` |
| 81.1.0 | **Apparatus state resets** in `StartOfRound.Awake` (new save or lobby). | Quitting mid-round with the apparatus pulled carried "pulled" over. | `StartOfRoundPatch.ReportFootstepSurfaces` |
| 81.1.0 | **Faster checks:** `weather:name` and `moon:time_of_day` parse the pack's value once and compare enums instead of building a string per evaluation; name compares are ordinal. | Hot path on every sound play. | `CurrentWeatherCondition`, `TimeOfDayCondition` |
| 81.1.0 | **Report and power patches null-safe**, using the patched instance. | Missing generator/level; `onPowerSwitch` null. | `RoundManagerPatch.Reporting`, `ListenForPowerChanges` |
| 81.1.0 | 0 compiler warnings. | Polish rule for our forks. | all |

Same conditions, same report sections, same (lack of) config as 1.0.2.

## How it works
| File | Job |
|---|---|
| `loaforcsSoundAPILethalCompany.cs` | The BepInEx plugin (`[BepInDependency("me.loaforc.soundapi")]`, soft dependency on LethalLevelLoader). `Awake`: `SoundAPI.RegisterAll(assembly)` (registers every `[SoundAPICondition]` class); if LethalLevelLoader is loaded, `RegisterLLLConditions` (in its own non-inlined method, so the LLL types are only touched when LLL exists); `LethalCompanySoundReport.Init()` if a report is being made; then the five Harmony patch classes. |
| `Conditions/**` | One class per condition, `Condition` or `Condition<PlayerContext>` from SoundAPI; `Value` is filled from the sound pack's JSON. |
| `Conditions/Contexts/PlayerContext.cs` | Wraps a `PlayerControllerB` so player conditions know whose sound it is. |
| `Patches/*.cs` | Keep the state the conditions read (apparatus, power, player contexts) and collect sound-report data. |
| `Reporting/LethalCompanySoundReport.cs` | Writes the Lethal Company sections into SoundAPI's report. |
| `NGONetworkAdapter.cs`, `SoundFixesConfig.cs` | Unused upstream stubs (the network adapter's registration is commented out). |

**Networking (host vs client).** None. Every condition reads local game state on each player's own game; nothing is sent. Players with and without it can play together (as with SoundAPI itself, each player hears their own packs).

**Integrations.** SoundAPI (hard). LethalLevelLoader (soft): adds the two `has_tag` conditions and the report's tag section.

## Patched game methods
**7** Harmony patches in the shipped DLL, generated with Mono.Cecil on 2026-12-02 from `BepInEx/plugins/loaforcsSoundAPI_LethalCompany_v81_Fork/me.loaforc.soundapi.lethalcompany.dll` in [`dist/loaforcsSoundAPI_LethalCompany_v81_Fork-81.1.0.zip`](dist/), and checked against the source and the decompiled DLL (one `PatchAll(Type)` per class, no manual `Harmony.Patch`, no MonoMod hooks). All are `[HarmonyWrapSafe]` (an exception inside is logged, not thrown into the game), and none can skip the original.

| Type::Method | Patch kind | Can skip original? | Changed by our fork? | Why |
|---|---|---|---|---|
| `LungProp::EquipItem` | Prefix (`ApparatusPatch.OnApparatusPull`) | No | No | If the apparatus is still docked when picked up, mark it pulled (`apparatus_state`). |
| `StartOfRound::EndOfGame` | Prefix (`StartOfRoundPatch.ResetApparatusState`) | No | No | Reset the apparatus state at the end of a round. |
| `StartOfRound::Awake` | Postfix (`StartOfRoundPatch.ReportFootstepSurfaces`) | No | Yes: also resets the apparatus state; null-safe | Report the footstep surfaces. |
| `RoundManager::GenerateNewFloor` | Postfix (`RoundManagerPatch.Reporting`) | No | Yes: rebuilt against v81 (this is the patch that threw `TypeLoadException`); null-safe | Report the dungeon flow and moon names. |
| `RoundManager::Awake` | Postfix (`RoundManagerPatch.ListenForPowerChanges`) | No | Yes: null check on `onPowerSwitch` | Track facility power (`dungeon:power_state`). |
| `AudioReverbTrigger::ChangeAudioReverbForPlayer` | Postfix (`AudioReverbTriggerPatch.LogFoundReverbPreset`) | No | No | Report the reverb presets. |
| `GameNetcodeStuff.PlayerControllerB::Start` | Postfix (`PlayerControllerPatch.UpdatePlayerContexts`) | No | Yes: explicit postfix attribute, skips missing AudioSources | Attach a `PlayerContext` to the player's AudioSources. |

## Building
`sh build.sh` (from Git Bash):
1. `dotnet build loaforcsSoundAPI.LethalCompany/loaforcsSoundAPI.LethalCompany.csproj -c Release`. Game references come from NuGet (`LethalCompany.GameLibs.Steam`, publicized by `BepInEx.AssemblyPublicizer.MSBuild`). `me.loaforc.soundapi.dll` and `LethalLevelLoader.dll` aren't in the repo: set `ModsDir` to a mod-manager profile's `BepInEx/plugins` folder that has both (`ModsDir=<profile>/BepInEx/plugins sh build.sh`).
2. Runs `python -I ../tools/package_fork.py --check <dll>`: refuses a DLL whose type names or decompiled code (read with `ilspycmd`) look like test code (`Test`, `Harness`, `Smoke`, `Driver` types; `--mb-`, `SelfTest`, `GetCommandLineArgs`, `GetEnvironmentVariable` and similar).
3. Zips `dist/loaforcsSoundAPI_LethalCompany_v81_Fork-<version>.zip`: the DLL in `BepInEx/plugins/loaforcsSoundAPI_LethalCompany_v81_Fork/`, `manifest.json`, `icon.png` and the store README from `thunderstore/`, `CHANGELOG.md`, `LICENSE`.

**Configurations.** Only **Release** is built and shipped. There is no test code of ours in this fork in any configuration: our game checks drive it from outside (the Modpack Builder smoke-test plugin, only in test profiles).

## Testing
All runs so far are **our own automated checks** with **one player** (the host of a LAN game), on v81, with loaforcsSoundAPI 2.0.13: the original 1.0.2 shows the `TypeLoadException` at landing, the fork lands cleanly; the LETHALRESONANCE pack's 961 sounds load and its conditions register; with the original also installed, BepInEx skips it and loads the fork; in a 70-mod pack the fork logs no errors. Two runs in that pack failed at landing because of an early Diversity patch build, not this fork. **Nobody has played or listened to it by hand, the conditions haven't been checked one by one, and there has been no human multiplayer session yet.** How the runs work and what isn't tested: [`TESTING.md`](TESTING.md).

**Automated two-client LAN checks** (two game copies on one PC, driven by the test plugin; not human play): [`test-logs/2026-12-02-automated-2client-lan/`](test-logs/2026-12-02-automated-2client-lan/) with the fork, loaforcsSoundAPI 2.0.13 and LETHALRESONANCE: PASS, host and client agree, and the only exception and error on each side are the game's own (also in a run with no mods). [`test-logs/2026-12-02-automated-2client-lan-combined-pack/`](test-logs/2026-12-02-automated-2client-lan-combined-pack/) with all our mods and forks: the client couldn't join, caused by the Diversity v81 Patch 81.1.0, not this fork (see its summary).

**Help test it with two players:** [how to test](https://9-7-8.github.io/LC_ModForks/loaforcsSoundAPI_LethalCompany/test-logs/HOW-TO-TEST.html).

<details><summary>Every test run (6, from TESTING.md)</summary>

| Date | Mod version | Game | Players | Other mods installed | What was done | Result |
|---|---|---|---|---|---|---|
| 2026-12-01 | None: original 1.0.2 only (for comparison) | v81 | 1 | loaforcsSoundAPI 2.0.13 (no LethalLevelLoader) | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | 6/6 steps, but a ReflectionTypeLoadException warning at start and a TypeLoadException in the sound-report patch at landing |
| 2026-12-01 | 81.0.0 | v81 | 1 | loaforcsSoundAPI, with and without LethalLevelLoader, and with LETHALRESONANCE (several runs; the records don't list them one by one) | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | 6/6; LETHALRESONANCE's 961 sounds loaded and its conditions registered (from the README of the time; logs not kept) |
| 2026-12-01 | 81.1.0 | v81 | 1 | loaforcsSoundAPI 2.0.13 and the original 1.0.2 (no LethalLevelLoader) | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | BepInEx skipped the original and loaded the fork; 6/6; 0 exceptions, 0 errors |
| 2026-12-01 | 81.1.0 | v81 | 1 | 70-mod test pack (LethalLevelLoader 1.7.13, LETHALRESONANCE, the original 1.0.2, an early build of our Diversity v81 Patch and more) | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | **Failed** at landing, caused by the Diversity build (two copies of Diversity); 961 audio files had started loading |
| 2026-12-02 | 81.1.0 | v81 | 1 | The same pack with a dropped Diversity patch build | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | **Failed** at landing, caused by that Diversity build |
| 2026-12-02 | 81.1.0 | v81 | 1 | The same pack with Diversity v81 Patch 81.1.0 | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | 6/6; original skipped, fork loaded, 961 audio files loaded; no errors from this fork |

</details>

## Known limits
- The condition names in the original README (`dungeon_name`, `moon_name`, `facility_power_state`, `time_of_day`) are older spellings; the code registers the names in the table above.
- `apparatus_state` is tracked from `LungProp.EquipItem` on each game; whether every client sees the pull hasn't been tested.
- `LethalCompany:moon:current_time` never matches (upstream "todo"; the fork keeps the original behaviour).
- No config options (none upstream either).
- Not tested: multiplayer, each condition one by one, packs other than LETHALRESONANCE, Linux/Mac/Steam Deck.

## If you have the original installed too
This fork keeps the original's plugin ID (`me.loaforc.soundapi.lethalcompany`) and assembly name, with a higher version (81.x). BepInEx loads the fork and skips the original (`Skipping [loaforcsSoundAPI.LethalCompany 1.0.2] because a newer version exists`), and mods that depend on the original keep working.

## Licence and credits
loaforcsSoundAPI and these bindings are by **loaforc**, under **GPL-3.0** (`LICENSE`); this fork's changes are GPL-3.0 too. Forked from [loaforcsSoundAPI/loaforcsSoundAPI.LethalCompany](https://github.com/loaforcsSoundAPI/loaforcsSoundAPI.LethalCompany) at commit `e00f63a`. The original README is kept verbatim in [`thunderstore/ORIGINAL-README.md`](thunderstore/ORIGINAL-README.md).
