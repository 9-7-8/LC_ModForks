# Changelog (v81 fork)

## 81.1.0
Polish pass (no change to what sound packs can do; same plugin ID, assembly name and conditions):
- **No more errors on sound plays:** `player:standing_on` no longer throws on a bad footstep index or with no StartOfRound, `player:location` no longer throws without ship bounds (main menu, scene changes), `dungeon:name` checks for a missing dungeon generator, and every player condition handles a missing context.
- **Player contexts are set as intended:** the `PlayerControllerB.Start` patch had no prefix/postfix attribute; it's now an explicit, error-safe postfix that skips missing audio sources.
- **Apparatus state resets** when a new save or lobby starts, so quitting mid-round with the apparatus pulled no longer carries over.
- **Faster:** `weather:name` and `moon:time_of_day` parse the pack's value once and compare enums instead of building a string on every sound play (modded weathers still match by name). Name comparisons are ordinal (no culture rules, no allocations).
- Sound report and power-switch patches use the patched instance and skip missing data.
- 0 compiler warnings (also 0 under the stricter .NET analyzers, apart from names other mods rely on).

## 81.0.1
- README now links to the original mod at the very top. No code changes.

## 81.0.0
- First release: loaforcsSoundAPI_LethalCompany 1.0.2 by loaforc, rebuilt for Lethal Company v81.
- Built against v81's game code (LethalCompany.GameLibs.Steam 81) and LethalLevelLoader 1.7: fixes the `TypeLoadException` in the `RoundManager.GenerateNewFloor` sound-report patch on every landing.
- Patches its five patch classes by name, so there's no `ReflectionTypeLoadException` warning when LethalLevelLoader isn't installed.
- Same plugin ID and assembly name as the original with a higher version, so the original is skipped if both are installed.
