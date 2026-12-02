# Changelog (v81 fork)

## 81.0.1
- README now links to the original mod at the very top. No code changes.

## 81.0.0
- First release: loaforcsSoundAPI_LethalCompany 1.0.2 by loaforc, rebuilt for Lethal Company v81.
- Built against v81's game code (LethalCompany.GameLibs.Steam 81) and LethalLevelLoader 1.7: fixes the `TypeLoadException` in the `RoundManager.GenerateNewFloor` sound-report patch on every landing.
- Patches its five patch classes by name, so there's no `ReflectionTypeLoadException` warning when LethalLevelLoader isn't installed.
- Same plugin ID and assembly name as the original with a higher version, so the original is skipped if both are installed.
