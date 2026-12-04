> **Deprecated (2026-12-04).** This fix is now part of [Modpack Harmonizer](https://github.com/9-7-8/LC_ModpackHarmonizer/releases/tag/v0.1.2) 0.1.2. Use that instead; this patch gets no more updates. If both are installed, the harmonizer skips its copy of the fix.

> **This isn't our mod.** All credit goes to **Flof**, who made [MemeSoundboard](https://thunderstore.io/c/lethal-company/p/Flof/MemeSoundboard/). Please support the creator there.
>
> We only made this patch so MemeSoundboard works cleanly on Lethal Company **v81**, because the original hasn't been updated since 2023. It exists only so the mod keeps working. **We'll take this patch down straight away if Flof asks.**
>
> **Original mod:** [MemeSoundboard on Thunderstore](https://thunderstore.io/c/lethal-company/p/Flof/MemeSoundboard/)
>
> *What this patch changes:* a small patch on top of the original, which you need installed: it contains none of MemeSoundboard's files. It gives the soundboard the terminal info page it was registered without, and shows MemeSoundboard's two settings in LethalConfig.

# MemeSoundboard v81 Patch (developer README)

A small BepInEx plugin that fixes Flof's **MemeSoundboard 1.1.2** on Lethal Company **v81**. It ships none of MemeSoundboard's files: the original must be installed next to it (the mod manager does this, it's a dependency). This page is for modders and reviewers: what the patch changes, how, what it patches, and how it has been tested.

- **Store README** (the player page: disclaimer box, then MemeSoundboard's original README): [`thunderstore/README.md`](thunderstore/README.md); the original README on its own: [`thunderstore/ORIGINAL-README.md`](thunderstore/ORIGINAL-README.md).
- **Original:** [MemeSoundboard on Thunderstore](https://thunderstore.io/c/lethal-company/p/Flof/MemeSoundboard/) by Flof (1.1.2, last updated 2023-12-12). Its source isn't public and it has no licence, which is why this is a patch on top of the original and not a rebuilt fork.
- **Thunderstore or GitHub only:** the original hasn't been updated since v81 came out (2026-04-08) and nobody is working on it, so under our rules this patch may go on Thunderstore. Nothing is released yet.
- **Plugin:** GUID `nine78.memesoundboard_v81_patch`, name "MemeSoundboard v81 Patch", version 81.0.0, DLL `MemeSoundboardV81Patch.dll`. Hard BepInDependency on MemeSoundboard's GUID `florianbutz.memesoundboard` (so its setup always runs first); soft dependency on LethalConfig (`ainavt.lc.lethalconfig`).
- **Licence:** this patch's own code is GPL-3.0 ([`LICENSE-GPL-3.0`](LICENSE-GPL-3.0)); MemeSoundboard and its icon stay Flof's.

## What it fixes
MemeSoundboard 1.1.2 adds a "Soundboard" to the store (15 credits). In `MemeSoundboardBase.Awake` it registers the item with LethalLib like this (decompiled):

```csharp
TerminalNode val2 = (TerminalNode)ScriptableObject.CreateInstance("TerminalNode");
Items.RegisterShopItem(val, (TerminalNode)null, (TerminalNode)null, val2, 15);
```

`val2`, the item's info page, is a brand-new empty node: no name, `displayText` null. It isn't a node from MemeSoundboard's asset bundle that lost its text: the bundle (`soundboarditemmodel`, read with UnityPy on 2026-12-04) holds no TerminalNode at all, only the `Item` ("Soundboard", tooltips "Next Sound: [R]" / "Previous Sound: [Q]"), the model, sounds and screen. LethalLib (1.2.0) only makes its default info page ("[No information about this object was found.]") when it gets **no** node; given this empty one, it adds it as the result of `info soundboard` as it is.

On v81 packs with **DawnLib** (TeamXiaolan-DawnLib 0.9.27), DawnLib hooks `Terminal.Start` with `Dawn.TerminalCommandRegistration.AssignTerminalPriorites`. For every keyword without a description it calls `TryGetKeywordInfoText` (the `info` keyword's compatible noun with the same word, returning its `result.displayText`) and then `text.Trim()`. For `soundboard` that text is null, so every host logs:

```
NullReferenceException ... Dawn.TerminalCommandRegistration.AssignTerminalPriorites
```

and DawnLib's setup of the keywords after it in the list is cut short. Without DawnLib the terminal's `info soundboard` shows an empty page.

**The fix** fills in that same node, right after MemeSoundboard has registered it (our `Awake` runs after its `Awake`, because of the hard dependency) and long before any terminal exists. It looks up MemeSoundboard's entry in LethalLib's public `Items.shopItems` list (the entry whose `item.spawnPrefab` is `MemeSoundboardBase.soundboardItemPrefab`) and, only if its `itemInfo` node exists and has no text, sets:

| Field | Value |
|---|---|
| `name` | `Soundboard-InfoNode` (LethalLib's naming for the info pages it makes) |
| `displayText` | the info page below |
| `clearPreviousText` | `true` (as the game's and LethalLib's info pages) |
| `maxCharactersToType` | `25` (LethalLib's default) |

The info page (`InfoPageFix.InfoText`):

```
A handheld soundboard loaded with meme sounds: Vine Boom, Metal Pipe, Yippee and more. Everyone nearby hears it.

While holding it, press R for the next sound and Q for the previous one; the selected sound shows on its screen. Use it to play the sound.

```

It ends with a blank line ("\n\n"), like the game's own info pages. The keys are the ones MemeSoundboard reads (`Key.R` and `Key.Q` in `Soundboard.Update`). If a future MemeSoundboard registers no node, or a node that already has text, the patch logs that and changes nothing; if MemeSoundboard failed to load, it logs an error and changes nothing. The cause is fixed, not the error hidden: nothing in DawnLib or the game is patched.

### Settings
The patch has **no settings of its own**. MemeSoundboard has two, in its own `BepInEx/config/Soundboard.cfg` (a separate `ConfigFile`, not its plugin config, so LethalConfig can't list them by itself). With LethalConfig installed, the patch shows both as sliders, with MemeSoundboard's own names, defaults and descriptions; changing them still writes `Soundboard.cfg`. Both need a restart, because MemeSoundboard applies them to the soundboard's audio source when the game loads.

| Section | Setting | Default | LethalConfig control |
|---|---|---|---|
| Config | Soundboard master volume | 1 | slider 0 to 1 (MemeSoundboard clamps to this) |
| Config | Soundboard doppler level | 0.5 | slider 0 to 2 (MemeSoundboard clamps to this) |

They are read from MemeSoundboard's internal `MemeSoundboard.Configuration` class (private static fields `soundboardVolume`, `dopplerLevel`) by reflection; if they can't be found the patch logs a warning and LethalConfig just doesn't list them.

**Coroner:** not needed; the soundboard can't kill anyone.

## Patched methods
**None.** The patch has no Harmony patches, transpilers or MonoMod hooks: it changes one data object (the soundboard's info `TerminalNode`) once while plugins load, and registers two LethalConfig items. Checked on the built DLL with `ilspycmd` (no `[HarmonyPatch]`, no `Harmony` use).

| What | Where in our code | When |
|---|---|---|
| Fill in the soundboard's info page (`LethalLib.Modules.Items.shopItems[...].itemInfo`) | `InfoPageFix.Apply` | Our plugin's `Awake`, after MemeSoundboard's |
| MemeSoundboard's two settings in LethalConfig | `LethalConfigSupport.TryRegister` | Same, only if LethalConfig is installed |

### MemeSoundboard's own patches (unchanged, checked against v81)
MemeSoundboard applies two Harmony postfixes (`harmony.PatchAll()`, Harmony ID `florianbutz.memesoundboard`). Both still exist on v81:

| Type::Method | Patch kind | What it does |
|---|---|---|
| GameNetworkManager::Start | Postfix (`NetworkObjectManager.Init`) | Adds the soundboard prefab to the network prefabs |
| StartOfRound::Awake | Postfix (`NetworkObjectManager.SpawnNetworkHandler`) | On the host, spawns one soundboard at the world origin (see "Left as it is" below) |

`ilpatch check` (in `../Diversity/patcher/`) on `MemeSoundboard.dll` against the v81 game, LethalLib 1.2.0 and BepInEx core (2026-12-04): **0 members missing**. Everything else MemeSoundboard uses (`GrabbableObject` overrides, `Battery`, `NetworkVariable<int>`, its one ServerRpc, LethalLib's `RegisterShopItem`) still exists on v81.

### Left as it is (the original's behaviour, not v81 breakage)
Found in the decompile; not changed by the patch because they aren't v81 problems and changing them would change the mod:
- `SpawnNetworkHandler` spawns a real soundboard item at (0, 0, 0) on the host every time `StartOfRound` wakes (its "network handler" is the item prefab itself). To check in game whether it shows up anywhere players can reach.
- `Soundboard.Update` reads `Keyboard.current` without a null check, so with no keyboard connected every soundboard would throw each frame.
- `Soundboard.Awake` logs every sound name (15 lines) for each soundboard spawned, and switching sound logs a few lines.

## How it works
`src/` (`MemeSoundboardV81Patch.dll`, shipped in `BepInEx/plugins/MemeSoundboardV81Patch/`):
- `Plugin.cs`: the BepInEx plugin (GUID, dependencies), calls the two parts below from `Awake`.
- `InfoPageFix.cs`: finds MemeSoundboard's shop entry in LethalLib and fills in its info page.
- `LethalConfigSupport.cs`: MemeSoundboard's two settings in LethalConfig. Only one `NoInlining` method touches LethalConfig's types, and only when it's installed.

**Networking:** none. The info page is local terminal data that every player's game builds for itself, so the patch works the same for host and clients; a player without it just has MemeSoundboard's empty page.

## Building
- `sh build.sh` builds `src/MemeSoundboardV81Patch.csproj` in **Release** (0 warnings; warnings are errors) and runs `python -I ../tools/package_fork.py`, which checks the DLL for test code (`--check`) and private words and makes `dist/MemeSoundboard_v81_Patch-81.0.0.zip`: `BepInEx/plugins/MemeSoundboardV81Patch/MemeSoundboardV81Patch.dll`, `manifest.json`, `icon.png`, the store `README.md`, `CHANGELOG.md` and `LICENSE-GPL-3.0`.
- References (compile only, none shipped): `BepInEx.dll` from a profile's `BepInEx/core`; `MemeSoundboard.dll`, `LethalLib.dll` and `LethalConfig.dll` from that profile's plugins (`Profile=<profile folder>`, default the MB-FriendsPack Thunderstore Mod Manager profile); `Assembly-CSharp`, `UnityEngine` and `UnityEngine.CoreModule` from the game (`GameDir=<Lethal Company folder>`).
- There is no test code in the patch in any configuration.
- Icon: MemeSoundboard's own icon with a "v81 PATCH" band (`python -I ../tools/fork_icon.py <icon> thunderstore/icon.png "v81 PATCH"`).

## Testing
**One automated one-player run (2026-12-04)**, the Modpack Builder smoke test on the friends pack (125 mods, DawnLib 0.9.27 and LethalLib 1.2.0 among them): the patch loaded, logged "Gave the Soundboard its terminal info page", LethalConfig registered both settings, and DawnLib's NullReferenceException in `AssignTerminalPriorites` was gone (it was there in every earlier run of the same pack without the patch). Nobody has bought or used the soundboard with the patch yet.

Before that: the bug was seen in game (the NullReferenceException in `AssignTerminalPriorites` on every host, with `info` -> `soundboard` having no `displayText`), the cause was confirmed in MemeSoundboard's and LethalLib's decompiled code and MemeSoundboard's asset bundle, the patch builds with 0 warnings, `package_fork.py --check` finds no test code, and `ilpatch check` finds nothing MemeSoundboard uses missing from v81.

Still to do: `info soundboard` shown on the terminal, buying and using the soundboard by hand, and a two-client multiplayer test before it counts as tested. The GitHub release stays a pre-release until then.
