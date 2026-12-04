# Changelog

## 81.0.0 (2026-12-04, GitHub pre-release)
First v81 patch for mattplays' HoarderBugUseItems 1.0.3 (needs the original installed; ships none of its files).
- **Walkie-talkies work again.** HoarderBugUseItems called `RoundManager.PlayRandomClip(AudioSource, AudioClip[], bool, float, int)`, which v81 replaced with a version that has one more optional parameter (`maxIndex = 1000`). On v81 a hoarding bug holding a walkie-talkie threw a MissingMethodException instead of chittering into every walkie. A preloader patcher now fixes that call in a cached copy of the mod's DLL, with the default the old game used.
- **No error spam from the shotgun:** a hoarding bug holding a shotgun while watching nobody made the original throw an error every frame; the shot is now skipped until it has someone to aim at.
- **Coroner:** a player shot by a hoarding bug's shotgun gets its own line on the performance report (soft dependency); before, Coroner blamed a Nutcracker.
- Works with FixPluginTypesSerialization (only the fixed copy loads).
