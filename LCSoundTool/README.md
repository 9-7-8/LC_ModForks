> **This isn't our mod.** All credit goes to **no00ob**, who made [LCSoundTool](https://thunderstore.io/c/lethal-company/p/no00ob/LCSoundTool/).
>
> We only updated it for Lethal Company **v81**, because the original hasn't been updated for v81. It exists only so the mod keeps working. **We'll take this fork down straight away if no00ob asks.**
>
> **Original mod:** [LCSoundTool on Thunderstore](https://thunderstore.io/c/lethal-company/p/no00ob/LCSoundTool/) · [source code](https://github.com/no00ob/LCSoundTool)
>
> *What this fork changes:* rebuilt against v81's game code and the current NetcodePatcher, with a few crash and speed fixes. Same features and the same 4 settings.

# LCSoundTool v81 Fork (developer notes)

no00ob's **LCSoundTool 1.5.1**, rebuilt for Lethal Company **v81**. LCSoundTool is a sound API and debugger: other mods give it replacement clips by name, and it swaps them in as the game plays sounds. It does nothing on its own; sound mods (and [CustomSounds](../CustomSounds/)) call it. The original is deprecated on Thunderstore, but many sound mods still depend on it.

This page is for developers and modders: what the mod does, how it works, which game methods it patches, what our fork changed and how it was tested.

| | |
|---|---|
| Store page README (what players see) | [`thunderstore/README.md`](thunderstore/README.md) (disclaimer box + the original README verbatim; the original alone: [`thunderstore/ORIGINAL-README.md`](thunderstore/ORIGINAL-README.md)) |
| On Thunderstore | [9_7_8/LCSoundTool_v81_Fork](https://thunderstore.io/c/lethal-company/p/9_7_8/LCSoundTool_v81_Fork/) (81.1.0) |
| Original mod | [no00ob/LCSoundTool](https://thunderstore.io/c/lethal-company/p/no00ob/LCSoundTool/) 1.5.1 (deprecated) · [source](https://github.com/no00ob/LCSoundTool) (forked from tag `v.1.5.1`) · [usage wiki](https://thunderstore.io/c/lethal-company/p/no00ob/LCSoundTool/wiki/828-audio-logging/) · [developer example](https://github.com/no00ob/LCSoundToolTest) |
| Needs | BepInEx 5 |
| Licence | no00ob's code: MIT (`LICENSE`, kept as is); our changes: GPL-3.0 (`LICENSE-GPL-3.0`) |
| Changes, version by version | [`CHANGELOG.md`](CHANGELOG.md) |
| Tests | [`TESTING.md`](TESTING.md), logs in [`test-logs/`](test-logs/) |

## What the mod does
- **Replaces audio clips at playback.** Mods call `SoundTool.ReplaceAudioClip(originalName or originalClip, newClip[, chance][, source or source[]])`. When the game plays a clip with that name, LCSoundTool swaps in the replacement just before Unity plays it. Several replacements for one name are picked at random by their chances. A `source` restricts the replacement to AudioSources whose GameObject has that name. `RemoveRandomAudioClip` and `RestoreAudioClip` undo replacements.
- **Loads loose audio files**: `SoundTool.GetAudioClip(modFolder[, subFolder], fileName[, AudioType])` loads `.wav`, `.ogg` or `.mp3` from `BepInEx/plugins/<modFolder>[/<subFolder>]` (with fallbacks to the mod root and the old "legacy" location). Returns `null` if the file is missing or unreadable.
- **playOnAwake sources:** Unity starts these without calling `Play()`, so they'd bypass the swap. On every scene load (and again 1 s after a scene whose name contains "level", then every `NewPlayOnAwakePatchRepeatDelay` seconds) LCSoundTool stops each playOnAwake AudioSource, turns playOnAwake off and adds an `AudioSourceExtension` component that calls `Play()` from `OnEnable`, so the swap runs.
- **Optional networking** (off by default): send clips from the host to every client (`SendNetworkedAudioClip`, `RemoveNetworkedAudioClip`, `SyncNetworkedAudioClips`, events `ClientNetworkedAudioChanged`/`HostNetworkedAudioChanged`, dictionary `networkedClips`) and sync Unity's random seed.
- **Debug logging keys:** F5 logs every sound played; Left Alt+F5 in-depth (with the object hierarchy); Left Ctrl+F5 informational logs; Left Shift+F5 lists every replaced sound; F6 lists every AudioSource in the loaded scenes with its clip, volume and priority.

### Config (`BepInEx/config/LCSoundTool.cfg`, from the `Config.Bind` calls in `SoundTool.Awake`)
| Section | Key | Type | Default | What it does |
|---|---|---|---|---|
| Experimental | `EnableNetworking` | bool | `false` | Use LCSoundTool's networking. When on, everyone in the lobby needs LCSoundTool with networking on. |
| Experimental | `SyncUnityRandomSeed` | bool | `false` | Host sends `UnityEngine.Random` seed to all clients on each networked scene load (needs networking). |
| Experimental | `NewPlayOnAwakePatchRepeatDelay` | float | `90` | Seconds between re-runs of the playOnAwake setup in "level" scenes; clamped to 10..600; `0` turns the re-runs off. |
| Logging | `PrintInfoByDefault` | bool | `false` | Start with informational logs on (otherwise Left Ctrl+F5). |

The same 4 settings, names and defaults as 1.5.1. (Not yet registered with LethalConfig; that is on the to-do list for our forks.)

## What our v81 fork changes, and how
| Change | Why | Where |
|---|---|---|
| **Built against v81.** References `DunGen.dll` from the game's `Managed` folder. | v80 moved the DunGen dungeon code out of `Assembly-CSharp` into its own assembly; 1.5.1 was compiled against the old layout. | `LCSoundToolMod.csproj` |
| **Network code patched by NetcodePatcher 4.5.0** (Unity 2022.3.62, Netcode 1.12, MSBuild SDK) instead of the original's hand-run patcher: the same 9 RPCs. | The RPC plumbing must match v81's Netcode. | `LCSoundToolMod.csproj`, `NetworkHandler.cs` |
| **Same plugin GUID and DLL name**, higher version. | `LCSoundTool`, `LC_SoundTool.dll`, version 81.x: BepInEx loads the fork and skips the original, and mods that depend on the original keep working. Every public method of 1.5.1 is kept. | `SoundTool.cs`, csproj |
| **`GetAudioClip` returns `null`** for a missing or unreadable file instead of throwing. | Sound packs with a bad file crashed the caller's loading loop. | `SoundTool.GetAudioClip(string, string, string, AudioType)` |
| **`PlayClipAtPoint` with no clip** goes to the game's own method instead of throwing inside the patch; the temporary GameObject lives for the length of the clip that actually plays (a longer replacement isn't cut off). | Exception in the prefix; replacements cut short. | `AudioSourcePatch.PlayClipAtPoint_Patch` |
| **Informational-logging crashes fixed** (Ctrl+F5): two paths read a clip after removing it from the dictionary; one read the AudioSource's name before checking it existed. | `KeyNotFoundException`/`NullReferenceException` with logging on. | `AudioSourcePatch.RunDynamicClipReplacement`, `ReplaceClipWithNew` |
| **Faster on every sound played.** The replacement lookup (`FindFinalName`) scans keys with `IndexOf` instead of copying and splitting every replaced sound's name, and looks each name up once (`TryGetValue`) instead of up to four times. Same matching rules (substring, ordinal). | This runs on every `Play`/`PlayOneShot` in the game. | `AudioSourcePatch.FindFinalName`, `SourceAllows`, `PickRandom` |
| **File paths with `#`, `%` and other special characters** load: files are opened through a proper `file://` URI. | `UnityWebRequest` treated those characters as URL syntax. | `AudioUtility.LoadFromDiskToAudioClip` |
| **Language-independent** file types and scene names (`ToLowerInvariant`). | On Turkish-language Windows, `"WAV".ToLower()` isn't `"wav"`. | `SoundTool`, `AudioUtility` |
| **Network audio:** clip-to-bytes no longer allocates per sample, and loud samples are clamped instead of wrapping into noise; a WAV under 44 bytes warns instead of throwing; the networking helpers check the plugin has loaded before reading its settings. | Noise in networked clips; exceptions when called too early. | `AudioUtility.AudioClipToByteArray`, `SoundTool.SendNetworkedAudioClip` and siblings |
| **Tidier debug code**: one `DebugPlay` method instead of four copies; the synchronous loading wait yields the CPU (`Thread.Yield`) instead of spinning. | Readability, CPU use. | `AudioSourcePatch.DebugPlay`, `AudioUtility.LoadFromDiskToAudioClip` |

## How it works
| File | Job |
|---|---|
| `SoundTool.cs` | The BepInEx plugin (`LCSoundTool`) and the public API. `Awake`: config, NetcodePatcher initialisers, keybinds. `Start`: loads the network asset bundle (only with networking on), applies `AudioSourcePatch` always and `GameNetworkManagerPatch` + `StartOfRoundPatch` only with networking on, subscribes to `SceneManager.sceneLoaded`. `Update`: tracks whether the `NetworkHandler` exists; reads the debug keys. Holds `replacedClips` (`Dictionary<string, ReplacementAudioClip>`, key `clipName` or `clipName#source1,source2`). |
| `Patches/AudioSourcePatch.cs` | The playback hooks: before Unity plays, look up the clip name (plus the AudioSource's GameObject name for source-specific keys), pick a replacement by chance, swap `AudioSource.clip` (or the `PlayOneShot` clip argument), and restore the original once a replacement is removed. |
| `ReplacementAudioClip.cs`, `RandomAudioClip.cs` | A name's list of (clip, chance) options, its source filter and `canPlay`. |
| `AudioSourceExtension.cs` | Added to playOnAwake AudioSources: calls `Play()` from `OnEnable` (and handles looping) so the swap applies. |
| `Utilities/AudioUtility.cs` | Loads files with `UnityWebRequestMultimedia.GetAudioClip`; converts clips to and from 16-bit PCM bytes for networking. |
| `Utilities/InputHelper.cs`, `Extensions.cs` | Debug keybinds; `AudioClip.GetName()`. |
| `NetworkHandler.cs`, `Patches/GameNetworkManagerPatch.cs`, `Patches/StartOfRoundPatch.cs`, `Assets.cs`, `Bundles/soundtool` | The optional networking: a `NetworkBehaviour` prefab from the embedded asset bundle, registered at `GameNetworkManager.Start`, spawned by the host in `StartOfRound.Awake`, destroyed on disconnect. |

**Networking (host vs client).** With `EnableNetworking = false` (default) LCSoundTool is entirely client-side: every player swaps sounds locally, and players with and without it can play together. With it on, the host spawns `NetworkHandler`; clips go client/host → `SendAudioClipServerRpc` → `ReceiveAudioClipClientRpc` on everyone (as PCM bytes with channels and frequency); `SyncAudioClipsServerRpc` / `SendExistingAudioClipServerRpc` resend the host's clips to a late joiner; `SendSeedToClientsServerRpc` → `ReceiveSeedClientRpc` syncs the random seed. The helper methods refuse to send until `GameNetworkManagerPatch.networkHandlerHost` is set, which only happens on the host. Everyone must have it installed with networking on, or joining gives an error (upstream FAQ).

**Integrations.** None (no soft dependencies). Used by CustomSounds and by many sound mods directly.

## Patched game methods
**9** Harmony patches in the shipped DLL, generated with Mono.Cecil on 2026-12-02 from `BepInEx/plugins/LCSoundTool_v81_Fork/LC_SoundTool.dll` in [`dist/LCSoundTool_v81_Fork-81.1.0.zip`](dist/), and checked against the source and the decompiled DLL (three `PatchAll(Type)` calls, no manual `Harmony.Patch`, no MonoMod hooks). Six are on Unity's `AudioSource`, not on game code.

| Type::Method | Patch kind | Can skip original? | Changed by our fork? | Why |
|---|---|---|---|---|
| `UnityEngine.AudioSource::Play()` | Prefix (`Play_Patch`) | No | Yes: faster lookup, logging crash fixes | Swap `clip` for a registered replacement before playing. |
| `UnityEngine.AudioSource::Play(ulong)` | Prefix (`Play_UlongPatch`) | No | Yes: as above | Same, delayed-by-samples overload. |
| `UnityEngine.AudioSource::Play(double)` | Prefix (`Play_DoublePatch`) | No | Yes: as above | Same, scheduled overload. |
| `UnityEngine.AudioSource::PlayDelayed(float)` | Prefix (`PlayDelayed_Patch`) | No | Yes: as above | Same, for delayed play. |
| `UnityEngine.AudioSource::PlayClipAtPoint(AudioClip, Vector3, float)` | Prefix (`PlayClipAtPoint_Patch`) | **Yes**: always returns `false` when there is a clip, and does the work itself (creates `ClipAtPoint_<clip>` with an AudioSource, calls the patched `Play()`, destroys it after the playing clip's length). With no clip it returns `true` (fork change). | Yes: no-clip guard, lifetime from the playing clip | Static method that otherwise bypasses `Play()`. |
| `UnityEngine.AudioSource::PlayOneShotHelper(AudioSource, AudioClip, float)` | Prefix (`PlayOneShotHelper_Patch`, `ref clip`) | No | Yes: null-safe source name, faster lookup | Swap the one-shot clip argument (every `PlayOneShot` goes through this). |
| `GameNetworkManager::Start` | Prefix (`GameNetworkManagerPatch.Start_Patch`) | No | No | Load and register the `NetworkHandler` prefab. Only applied with `EnableNetworking = true`. |
| `GameNetworkManager::StartDisconnect` | Postfix (`GameNetworkManagerPatch.StartDisconnect_Patch`) | No | No | Host destroys the handler. Only with networking on. |
| `StartOfRound::Awake` | Postfix (`StartOfRoundPatch.SpawnNetworkHandler`) | No | No | Host spawns the handler. Only with networking on. |

## Building
`sh build.sh` (from Git Bash):
1. `dotnet build LCSoundToolMod.csproj -c Release` against the game's `Managed` folder (`GameDir` defaults to the Steam folder; `GameDir=<Lethal Company folder> sh build.sh` otherwise). NuGet: BepInEx.Core 5, UnityEngine.Modules 2022.3.62, BepInEx.PluginInfoProps; NetcodePatcher 4.5.0 runs as an MSBuild SDK step.
2. `python -I ../tools/package_fork.py` makes `dist/LCSoundTool_v81_Fork-<version>.zip`: the DLL in `BepInEx/plugins/LCSoundTool_v81_Fork/`, `manifest.json`, `icon.png` and the store README from `thunderstore/`, `CHANGELOG.md`, `LICENSE` and `LICENSE-GPL-3.0`.

**Configurations.** Only **Release** is built and shipped. There is no test code of ours in this fork in any configuration: our game checks drive it from outside (the Modpack Builder smoke-test plugin, only in test profiles). The F5 debug keys are the original's player/developer features, not test code. `package_fork.py` refuses to package a DLL whose type names or decompiled code (read with `ilspycmd`) look like test code (`Test`, `Harness`, `Smoke`, `Driver` types; `--mb-`, `SelfTest`, `GetCommandLineArgs`, `GetEnvironmentVariable` and similar), and refuses any file containing a private word from the pre-push word list.

## Testing
All runs so far are **our own automated checks** with **one player** (the host of a LAN game), on v81, together with the CustomSounds fork and three sound packs (DIO_Thumper, AAAAAGHH, JesterFree): 15 sound files load and 13 sounds are replaced, the same as with the originals; a scripted round on Experimentation (land, die, ship leaves, back in orbit) passes; with the originals also installed, BepInEx skips them and loads the forks. **Nobody has played or listened to it by hand, the optional networking hasn't been tried, and there has been no human multiplayer session yet.** How the runs work and what isn't tested: [`TESTING.md`](TESTING.md).

**Automated two-client LAN checks** (two game copies on one PC, driven by the test plugin; not human play): [`test-logs/2026-12-02-automated-2client-lan/`](test-logs/2026-12-02-automated-2client-lan/) with the fork and JesterFree: PASS, host and client agree, and the only exception and error on each side are the game's own (also in a run with no mods). [`test-logs/2026-12-02-automated-2client-lan-combined-pack/`](test-logs/2026-12-02-automated-2client-lan-combined-pack/) with all our mods and forks: the client couldn't join, caused by the Diversity v81 Patch 81.1.0, not this fork (see its summary).

**Help test it with two players:** [how to test](https://9-7-8.github.io/LC_ModForks/LCSoundTool/test-logs/HOW-TO-TEST.html).

<details><summary>Every test run (9, from TESTING.md)</summary>

| Date | Mod version | Game | Players | Other mods installed | What was done | Result |
|---|---|---|---|---|---|---|
| 2026-12-01 | None: originals only (for comparison) | v81 | 1 | LCSoundTool 1.5.1, CustomSounds 2.3.2, DIO_Thumper, AAAAAGHH, JesterFree | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | 6/6; 15 sound files loaded, 13 sounds replaced, 0 errors |
| 2026-12-01 | 81.0.0 | v81 | 1 | The originals and DIO_Thumper, AAAAAGHH, JesterFree | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | Both originals skipped, forks loaded; 6/6; 15 loaded, 13 replaced, 0 errors |
| 2026-12-01 | 81.0.0 | v81 | 1 | DIO_Thumper, AAAAAGHH, JesterFree | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | 6/6; 15 loaded, 13 replaced; 197 errors from a Manticoil "not on nav mesh" in the game's own AI |
| 2026-12-01 | 81.0.0 | v81 | 1 | DIO_Thumper, AAAAAGHH, JesterFree | The same run again (its step file wasn't kept) | 15 loaded, 13 replaced, 0 errors |
| 2026-12-01 | 81.0.0 | v81 | 1 | None | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | 6/6; both forks load, 0 errors |
| 2026-12-01 | None: originals only (for comparison) | v81 | 1 | LCSoundTool 1.5.1, CustomSounds 2.3.2, DIO_Thumper, AAAAAGHH, JesterFree | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | 6/6; 15 loaded, 13 replaced, 0 errors |
| 2026-12-01 | 81.1.0 | v81 | 1 | The originals and DIO_Thumper, AAAAAGHH, JesterFree | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | Both originals skipped, 81.1.0 loaded; 6/6; 15 loaded, 13 replaced, 0 errors |
| 2026-12-01 | 81.1.0 | v81 | 1 | DIO_Thumper, AAAAAGHH, JesterFree | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | 6/6; 15 loaded, 13 replaced, 0 errors |
| 2026-12-01 | 81.1.0 | v81 | 1 | None | Smoke test (menu, new save, land on Experimentation, die, ship leaves, back in orbit), log read | 6/6; no errors from these mods; 1 NullReferenceException from the game's own settings loader (also seen in runs without them) |

</details>

## Known limits
- Replacement is by clip **name**: a modded sound with the same name as a vanilla one gets the same replacement (see the original FAQ).
- Unity plays at most 32 voices at once; past that, sounds cut out with or without LCSoundTool.
- Every `AudioSource.Play`/`PlayOneShot` in the game runs the lookup; it's cheap but not free.
- Networking is experimental (upstream) and untested in this fork; with it on, everyone needs it on.
- Not yet registered with LethalConfig.
- Not tested: multiplayer, networking, listening by ear, packs other than the three in the runs, Linux/Mac/Steam Deck.

## If you have the original installed too
This fork keeps the original's plugin ID (`LCSoundTool`) and file name (`LC_SoundTool.dll`), with a higher version (81.x). BepInEx loads the fork and skips the original, and every mod that depends on the original keeps working.

## Licence and credits
LCSoundTool is by **no00ob**, under the **MIT licence** (`LICENSE`, kept as is). This fork's changes are **GPL-3.0** (`LICENSE-GPL-3.0`). The original README (features, FAQ, config) is kept verbatim in [`thunderstore/ORIGINAL-README.md`](thunderstore/ORIGINAL-README.md).
