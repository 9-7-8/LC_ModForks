> **Original mod: [LCSoundTool by no00ob](https://thunderstore.io/c/lethal-company/p/no00ob/LCSoundTool/)** ([source](https://github.com/no00ob/LCSoundTool)). Please support the creator there.
>
> **This fork will be taken down immediately if no00ob asks.** It exists only so an amazing mod keeps working on newer versions of Lethal Company. All credit for LCSoundTool goes to no00ob. If an official update comes out, use that instead.

# LCSoundTool v81 Fork

LCSoundTool 1.5.1, rebuilt for Lethal Company **v81**. The original is marked deprecated on Thunderstore, but many sound mods still need it (jester music, monster sound swaps and more). This keeps them working. Everything below the line is the original README.

## What this fork changes
- **Built against v81's game code.** v80 moved the DunGen dungeon code out of the game's main assembly; the fork references it where it now lives.
- **Network code patched with the current NetcodePatcher** (Unity 2022.3.62, Netcode 1.12) instead of the original's hand-run patcher: the same 9 network calls.
- **The 1.5.1 release code** (tag `v.1.5.1`), so every public function sound mods call is still there, with the same features and the same **4 config options** with the same names.
- **Polished in 81.1.0** (the original isn't maintained any more): crash fixes for missing sound files and debug logging, a faster replacement lookup on every sound played, file paths with special characters, language-independent text handling. Details in `CHANGELOG.md`.

## If you have the original installed too
This fork keeps the original's plugin ID (`LCSoundTool`) and file name (`LC_SoundTool.dll`), with a higher version (81.x). BepInEx loads the fork and skips the original, and every mod that depends on the original keeps working.

## Testing
Tested on Lethal Company **v81**, on one Windows PC, with **one player** (the host of a LAN game). **Multiplayer hasn't been tested.** The LCSoundTool and CustomSounds forks were tested together, as 81.0.0 and then 81.1.0, both on 2026-12-01.

### How a test run works
1. A script (`tools/test_sound_forks.sh`) makes four test profiles in the Thunderstore Mod Manager from one with three sound mods that need these tools: **DIO_Thumper** and **AAAAAGHH** (CustomSounds packs) and **JesterFree** (LCSoundTool). It copies the fork DLLs in where a run needs them.
2. For each profile it starts the game through Steam with BepInEx and a small test plugin (the smoke test from our Modpack Builder tools). The plugin plays by itself, with no one at the keyboard: main menu, host a LAN game on a throwaway save, in the ship, land on 41 Experimentation, kill the player, wait for the ship to take off, alive again in orbit, then quit and delete the save. Each of these 6 steps is logged as OK or FAIL.
3. Afterwards it reads the BepInEx log: which versions loaded and which were skipped, how many sound files finished loading, how many sounds were replaced, and every error and exception.

### Runs
Every run below passed all 6 steps (the step file of the one rerun wasn't kept).

| Date | Version | Mods installed | Result |
|---|---|---|---|
| 2026-12-01 | (comparison) | The **originals** (LCSoundTool 1.5.1, CustomSounds 2.3.2) and the three packs | 15 sound files loaded, 13 sounds replaced, 0 errors |
| 2026-12-01 | 81.0.0 | Originals **and** forks, and the three packs | BepInEx skipped both originals and loaded the forks; 15 loaded, 13 replaced, 0 errors |
| 2026-12-01 | 81.0.0 | Forks only, and the three packs | 15 loaded, 13 replaced. The first try logged about 200 errors from a Manticoil "not on nav mesh" in the game's own AI; a rerun was clean (0 errors) |
| 2026-12-01 | 81.0.0 | Forks alone | Both load; 0 errors |
| 2026-12-01 | 81.1.0 | Originals only (comparison again) and the three packs | 15 loaded, 13 replaced, 0 errors |
| 2026-12-01 | 81.1.0 | Originals **and** forks, and the three packs | BepInEx skipped both originals and loaded 81.1.0; 15 loaded, 13 replaced, 0 errors |
| 2026-12-01 | 81.1.0 | Forks only, and the three packs | 15 loaded, 13 replaced, 0 errors |
| 2026-12-01 | 81.1.0 | Forks alone | Both load; no errors from these mods. One NullReferenceException from the game's own settings loader, which also shows up in runs without them |

### Not tested
- Multiplayer, and LCSoundTool's optional networking (off by default).
- Listening: the runs count loaded and replaced sounds in the log; nobody listened to them.
- CustomSounds' terminal commands (`CUSTOMSOUNDS LIST`, `RELOAD`, `REVERT`, `HELP`).
- Sound packs other than the three above.
- Linux, Mac or Steam Deck.

## Building
`sh build.sh` builds the DLL and the Thunderstore zip into `dist/` (needs Lethal Company installed; set `GameDir` if it's not in the default Steam folder).

## Licence
LCSoundTool is no00ob's, under the **MIT licence** (`LICENSE`, kept as is). This fork's changes are **GPL-3.0** (`LICENSE-GPL-3.0`).

---

# LC Sound Tool
This mod is by default **FULLY CLIENT SIDE**, but if you enable the networking feature in the config it requires everyone to have it installed and for everyone to have the networking feature on.

Simplistic Lethal Company sound tool/API and debugger. Patches all native Unity AudioSource components allowing you to dynamically replace any sound in the game at the final stages of playback depending on what is making it (audio source names) with one or multiple random options with specified chances by simply supplying new audio clip(s) and the original clip's name to this mod. 

Let's you easily load your own custom .wav, .ogg or .mp3 sound files for use with your own mods. Experimental networking for sending and syncing audio clips across all of the connected players and syncing the Unity randomization seed for consistant random clips. 

Lastly, optionally allows logging all AudioSources playback, including PlayOneShot, PlayClipAtPoint etc. and the names of each audio clip playing into the BepInEx console and log when you press the F5 key. More in depth logging can be toggled with LeftAlt + F5 and more informational logs with LeftControl + F5. All sounds replaced by this mod with LeftShift + F5.

## ATTENTION
This mod won't work without a mod of your own that does the replacing. This mod is just purely a tool/API for replacing, loading and networking sound files. To be able to replace sound without creating a mod of your own you can try the following seperate mod utilizing this tool: https://thunderstore.io/c/lethal-company/p/Clementinise/CustomSounds/

## Features

- Press F5 to log all audio playback to BepInEx console. + Various other logging possibilities.
- Load your own custom loose .wav, .ogg or .mp3 audio files for use within your mod.
- Replace any audio clip with another one or multiple random ones with specified chances for playback.
- (Optional) Send audio clips over the network and sync the hosts clips with all clients.
- (Optional) Sync the Unity randomization seed with all players.

## Installation

Install like any other BepInEx mod, either manually or with mod manager of your choice. I recommend r2modman.

When installing manually, install the mod to the following directory: `\GAME_LOCATION\Lethal Company\BepInEx\plugins`

## Usage/Examples

Check the [mod wiki](https://thunderstore.io/c/lethal-company/p/no00ob/LCSoundTool/wiki/828-audio-logging/) for detailed instructions on how to use this mod as mod developer or user.

And for more in-depth developer example see the following github repo: https://github.com/no00ob/LCSoundToolTest

## FAQ

#### Why are none of the logs showing up?

Make sure you have at least the following BepInEx.cfg settings:
- [Chainloader] HideManagerGameObject = true
- [Logging.Console] Enabled = true
- [Logging.Console] LogLevels = Fatal, Error, Info, Debug, Warning
- Possibly [Logging.Disk] WriteUnityLog = false

If nothing else works you can try my BepInEx.cfg from here: https://pastebin.com/LdsPhH5U

If they're still not showing up just shoot me a msg in Discord (@no00ob) and we can try to figure it out.

#### Why does this one sound not show up in log and I cannot replace it?

This should not be happening. If you are sure you found a sound that does not work, please take note of the name and where it plays and send it over to me in Discord as either a DM or on the Lethal Company Modding Server in the LC Sound Tool forum as a post.

#### Why are some of my sounds cutting out or some sounds are not playing all of a sudden randomly?

This seems to be Unity's built in virtual audio limit. The engine by default for some reason can only apparently play up to 32 sounds at the same time and if you exceed that it starts cutting them out and playing them based on the priority in the audio source of each sound. If you're using bunch of mods and have lot of sounds playing you seem to be able to hit it relatively consistently no matter do you have my mod installed or not, as it does not effect this at all, it just plays different sounds, but not more of them just the same amount like the vanilla game. If you want this fixed go ask Zeekerss to increase the limit or try to figure out something yourself, I will not look further into this issue.

#### Why are some sounds seemingly playing incorrectly? Like I have the wrong 'Scream' sound replacing one of the vanilla 'scream' sounds?

This is caused by other mods. If a fellow mod developer uses the same name for their custom sound as the vanilla game, it kinda breaks my mod. I have tried multiple solutions to this, but there does not seem to be anything I could automatically do to fix this, as either I add a requirement to each replacement sound where you have to specify is it from vanilla or a mod or then mod developers just start using unique names for their custom sounds. If you have a mod that seemingly is struggling with randomly playing incorrect sounds and think it might be caused by a conflict with my mod, please drop the mod developer a suggestion to switch their sound names to unique ones that don't clash with the basegame.

#### Why is the networking not working?

Make sure you turn the feature on in the mod config. When networking is turned on everyone needs LCSoundTool installed to join a lobby or else you will get an error.

#### Can you use this tool to record sounds or interact with the voice chat?

No, not at the moment. I might look into this later. If you want enemies to use player voices check out SkinWalkers mod.

#### What is the performance impact of this tool compared to just manual replacement?

I have not done any major testing. In theory this should add very tiny slight delay and overhead to any audio playback, but no major delays or issues have been encountered. The programming in this game is so messy sometimes that finding certain audio clips was painful enough where I just decided that a tool like this might come in handy.

#### Can you add this or that?

Depends totally on what you're asking. If you want a new feature that has something to do with this mods original scope and improves it in a meaningful way, feel free to shoot me a message on Discord as a DM or on the Lethal Company Modding Server in the LC Sound Tool forum as a post or in Github as an issue and I'll take a look. Otherwise no.

#### Does this mod work with other Unity games?

Any version prior to 1.2.0 should and versions past that will not work. I tried the pre 1.2.0 version with my Unity 2022.3.x game and it did work for it too. The mods replacing the audio do not however, as different games use different sounds obviously.

#### Can I contribute somehow?

Yes. If you find any bugs or errors let me know and feel free to send pull requests my way if you feel like you can provide better programming, bug fixes or more features.

## Config

The config can be found from: `\GAME_LOCATION\Lethal Company\BepInEx\config\LCSoundTool.cfg`

or if you're using mod managers you can find the config from here: [Example](https://i.imgur.com/OZAgeNL.png)

```
## Settings file was created by plugin LC Sound Tool v1.5.1
## Plugin GUID: LCSoundTool

[Experimental]

## Whether or not to use the networking built into this plugin. If set to true everyone in the lobby needs LCSoundTool installed and networking enabled to join.
# Setting type: Boolean
# Default value: false
EnableNetworking = true

## Whether or not to sync the default Unity randomization seed with all clients. For this feature, networking has to be set to true. Will send the UnityEngine.Random.seed from the host to all clients automatically upon loading a networked scene.
# Setting type: Boolean
# Default value: false
SyncUnityRandomSeed = true

## How long to wait between checks for new playOnAwake AudioSources. Runs the same patching that is done when each scene is loaded with this delay between each run. DO NOT set too low or high. Anything below 10 or above 600 can cause issues. This time is in seconds. Set to 0 to disable rerunning the patch, but be warned that this might break runtime initialized playOnAwake AudioSources.
# Setting type: Single
# Default value: 90
NewPlayOnAwakePatchRepeatDelay = 90

[Logging]

## Whether or not to print additional information logs created by this mod by default. If set to false, informational logs may be toggled on any time with LeftAlt + F5.
# Setting type: Boolean
# Default value: false
PrintInfoByDefault = true
```

## Known Issues

- Wrong sounds. Check FAQ for details.
- Sounds cutting out. Check FAQ for details.
- Currently should be mostly none :)
- Some small bugs and edge cases can be found here and there, just let me know when you find one!

<details>
<summary>Every test run (9)</summary>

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
