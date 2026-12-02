# Changelog (v81 fork)

## 81.1.0
A polish pass, since the original is no longer maintained. Same features, public functions, plugin ID and 4 config options.
- **Fixed crashes:** a sound pack with a missing or unreadable file got an exception from `GetAudioClip` instead of `null`; `PlayClipAtPoint` with no clip threw inside the patch; with informational logging on (Ctrl+F5) two code paths read a clip right after removing it, and one read a sound's source before checking it existed; the networking helpers read the settings before checking the plugin had loaded.
- **Faster on every sound played:** the replacement lookup no longer copies and splits every replaced sound's name each time a sound plays, and looks each name up once instead of up to four times.
- **Sound files with special characters** in their folder path (`#`, `%`) now load: files are opened by a proper file URI.
- **Language-independent:** file types and scene names are compared the same way on every PC (on Turkish-language Windows, `"WAV".ToLower()` isn't `"wav"`).
- **Network audio:** converting a clip to bytes no longer allocates per sample, and loud samples are clipped instead of wrapping around into noise. A WAV under 44 bytes now gives a warning instead of an exception.
- **Clips at a point** (`PlayClipAtPoint`) stay alive for the length of the clip that actually plays, so a longer replacement isn't cut off.
- Tidier debug code (one method instead of four copies) and the loading wait yields the processor instead of spinning.

## 81.0.0
- First release: LCSoundTool 1.5.1 by no00ob, rebuilt for Lethal Company v81 (DunGen now in its own assembly; network code patched with NetcodePatcher 4.5.0 for Netcode 1.12).
- Same plugin ID (`LCSoundTool`) and DLL name as the original with a higher version, so the original is skipped if both are installed.

## Original changelog

-   **1.5.1**

    -   Fixed a bug where the Boombox and other vanilla audio was not being randomized properly after the last update.
    -	Fixed a bug where the Extension Ladder and few other vanilla audio sources that played multiple different sounds were not working properly after the last update. 
    -	Fixed a bug where all sounds using a specific audio source could get wrongly checked for the source name filter if one sound playing through it had it defined.
	-	Fixed a bug where syncing all networked sounds to clients could cause an overflow error if the string array was too long.
	-	Fixed a bug where the legacy path warning was triggered wrongly for CustomSounds based mods. (sorry for taking this long Clementinise lol)
	-	Fixed a bug where certain sounds could get stuck in the fileType dictionary as it has now been removed.
	-	Improved networked sound handling. Now channels and frequency gets synced and handled properly.
    -	Further tweaks to logging. New logging messages and fixes to existing ones.
    -	Rewrote the SoundTool class to remove bloat and simplify future updates. You need to now define all parameters and nothing gets parsed automatically from the sound name anymore!
	-	Other small internal tweaks and QoL changes for myself for future updates :)
	
-   **1.5.0**

    -   Added support for AudioSource names as filters to where sounds can play. No more same sound from different sources!
    -	Fixed a bug where AudioSources using the standard Play() would not randomize properly. 
    -	Added a config option to turn informational debugging on by default on launch.
    -	Some minor tweaks to logging again. Mostly the same this time too. Cleaned up some useless messages, fixed typos, etc.
    -	Added few new mod API methods and updated existing ones. You can now use some of the methods with different parameters than before.

-   **1.4.0**

    -   Added support for Ogg Vorbis and Mpeg MP3 files. Now any of the 3 file types should work. Wav, ogg or mp3.
    -	Reworked playOnAwake patching. Hopefully now ALL playOnAwake AudioSources and sounds should work without any problems. 
    -	Added a config option to let the mod patch any playOnAwake AudioSources that get created later during a game, as before it only ran when a new Unity scene was loaded. The option is for the delay between each runtime patch.
    -	Added config option to sync host's Unity built in randomization seed with all clients. Random sounds should be the same for everyone with this on.
    -	Some minor tweaks to logging. Mostly cleaned up some useless messages, fixed typos and added a new keybind for informational logs, F5 + LeftControl.
    -	Added few new mod API methods and updated existing ones. You can now add sounds with multiple random variants from code without having the chance specified in the file name and small tweaks like that.

-   **1.3.2**

    -   Small bug fixes.
    -	Made networking optional. It was never meant to be forced on. It can now be toggled from the config file.

-   **1.3.1**

    -   Changed the random clip seperator from "_" to "-".


-   **1.3.0**

    -   Internal restructure of multiple parts of the mod. Shouldn't change previous behaviour.
    -	Added support for random replacement clips. One vanilla sound can now have new multiple random clips with set chances that play randomly when the vanilla sound would.
    -	Fixed multiple small bugs. AudioSources with playOnAwake set to true should now play more than once when the scene is not reloaded between playback.
    -	Experimental networking for Unity AudioClips. Send AudioClips over the network to all connected players, also optionally sync all of the networked clips of the host to all clients.
    -	Minor tweaks for game v45

-   **1.2.2**

    -   Added support for mod managers. This changes the folder structure and loading of custom sounds a bit and all mods will need to be updated to work with mod managers. Old mods will continue to work with the newest release when manually installed. Mods only need to update to support mod managers, otherwise no sounds will load when using a mod manager.

-   **1.2.1**

    -   Minor edits to mod page.

-   **1.2.0**

    -   Added ability to load sound files from plugins folder, more in depth logging option and support for most AudioSources with playOnAwake flag set to true.

-   **1.1.1**

    -   Minor edits to mod page.

-   **1.1.0**

    -   Added a way to replace any in game audio clip by a custom one. Mod released on thunderstore.

-   **1.0.0**

    -   Mod released on github.
