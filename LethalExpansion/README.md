> **This isn't our mod.** All credit goes to **HolographicWings**, who made [LethalExpansion](https://thunderstore.io/c/lethal-company/p/HolographicWings/LethalExpansion/).
>
> We only updated it for Lethal Company **v81**, because the original hasn't been updated for v81. It exists only so the mod keeps working. **We'll take this fork down straight away if HolographicWings asks.**
>
> **Original mod:** [LethalExpansion on Thunderstore](https://thunderstore.io/c/lethal-company/p/HolographicWings/LethalExpansion/) · [source code](https://github.com/HolographicWings/LethalExpansion)
>
> *What this fork changes:* rebuilt against v81's game code (it failed to load on v81), LethalSDK without its editor tools, and moons can be landed on again. All 48 settings kept.

# LethalExpansion v81 Fork

LethalExpansion, rebuilt for Lethal Company **v81**. The original is deprecated on Thunderstore and fails to load on v81, so every moon and scrap mod made with LethalSDK stopped working with it (Springfield, AllTheScrap, Druggie, Trophy and others). This brings them back. Everything below the line is the original README.

## What was broken on v81
- **The game moved DunGen** (its interior generator) out of its main assembly in v80. LethalExpansion and LethalSDK still looked for it in the old place, so the plugin failed to load (`TypeLoadException: ... DunGen.RuntimeDungeon`), and then failed again over 5,000 times while the game ran.
- **LethalSDK.dll contained its Unity editor tools.** The game's menu code (SoftMask) scans every loaded assembly; reading those editor types needs `UnityEditor`, which the game doesn't have, and it ended in more than 6,800 `SoftMask.UpdateMaskParameters` NullReferenceExceptions. Menus with soft masks broke too.
- **Moons couldn't be landed on**: v81 spawns indoor hazards (turrets, landmines, spike traps) from a new list that LethalSDK moons don't have, so the game's hazard spawning threw and the landing never finished.
- Several game functions it patched or called changed: interiors are now chosen through `IndoorMapType`, the clock no longer returns its text, the whoopie cushion's trigger became a general one, a few constructors gained parameters.

## What this fork changes
- **Built against v81**: DunGen from its new place, the new interior and constructor shapes, `GrabbableObjectPhysicsTrigger` for whoopie-cushion scrap.
- **LethalSDK without the editor tools.** Same assembly name and version (`LethalSDK` 1.0.0.0), and every runtime class, field and method that modules use is still there (checked against both original LethalSDK builds; only the Unity editor windows and inspectors are gone). `TerrainChecker` is kept, as a plain component.
- **One LethalSDK for both loaders**: jockie's LethalExpansionCore shipped its own slightly different LethalSDK build. This fork's LethalSDK has both: the extra fields of HolographicWings' newest build (scrap cooldowns, planet lore, spawn blacklists) and Core's `interfaceType` on `SI_NetworkPrefabInstancier`.
- **Patches that copied whole game functions now let the game's own function run** and add only LethalExpansion's part, so v81's newer code isn't skipped:
  - interior generation: the per-moon fire exit amount is set just before the interior is built, and put back afterwards (the original left it changed for the next moons)
  - end-of-round despawn: `PreventScrapWipeWhenAllPlayersDie` now tells the game's own cleanup that not everyone died
  - the 24-hour clock replaces the game's clock only when that option is on
- **Moons get v81's indoor hazard list**, built from the moon's own list, using the game's hazard settings where the prefab matches.
- **Source**: HolographicWings' newest source (1.3.46, the "Updated to V50" commit; Thunderstore stopped at 1.3.45), so nothing from a decompiler.
- **All 48 settings kept**, same names, sections and defaults, and **all of them are in LethalConfig's menu** if you have LethalConfig (optional). LethalExpansion's own settings menu (main menu, or O) still works too.
- **Polish**: no per-grab "Item Grabbed." log line, the mod list at start-up prints one line per mod LethalExpansion knows about instead of three for every mod, empty entries in a module's asset bank are skipped instead of stopping the rest of that module's sounds and planet models, no compiler warnings, safer null checks.
- If an original LethalSDK.dll ever gets loaded instead of the fork's, the log says so plainly instead of failing later.

## One fork, two packages
LethalExpansion and jockie's LethalExpansionCore are the same mod at heart (Core is a slimmed-down fork of LethalExpansion that only loads LethalSDK modules), and both ship LethalSDK.dll. Mods depend on one or the other, so this folder builds **two packages (two zips) from one source**:

| Package | Replaces | Plugin ID (same as the original) | Contains |
|---|---|---|---|
| **LethalExpansion v81 Fork** (this folder) | HolographicWings-LethalExpansion | `LethalExpansion` | LethalExpansion.dll, LethalSDK.dll, lethalexpansion.lem |
| **LethalExpansionCore v81 Fork** ([`Core/`](Core/)) | jockie-LethalExpansionCore | `com.github.lethalmods.lethalexpansioncore` | LethalExpansionCore.dll, the same LethalSDK.dll, Core's lethalexpansion.lem |

Why two and not one: each package has to keep its original's plugin ID so BepInEx skips that original, and the two originals behave differently (LethalExpansion also changes time, quota, scrap value and dungeon size; Core changes nothing on its own). Players who picked Core to avoid those changes keep that choice. Both packages share one LethalSDK build, so modules see the same classes either way. If both forks are installed, Core takes over and switches LethalExpansion off, exactly as the originals did (Core's `UseOriginalLethalExpansion` setting still flips that).

## How to get it
This fork is a **GitHub release only**; it is not on Thunderstore. Download `LethalExpansion_v81_Fork-81.0.0.zip` from this repository's releases and import it in r2modman / Thunderstore Mod Manager (Settings, "Import local mod"), or unzip its `BepInEx` folder into your game or profile folder. Keep installing the moon and scrap mods from Thunderstore as usual.

## If you have the original installed too
This fork keeps the original's plugin ID (`LethalExpansion`) and file names, with a higher version (81.x). BepInEx loads the fork and skips the original, and every mod that depends on the original keeps working. The mod manager will still install the original as a dependency of those mods from Thunderstore; that's fine, it stays switched off.

## Our automated checks
**Help test it with two players:** [how to test](https://9-7-8.github.io/LC_ModForks/LethalExpansion/test-logs/HOW-TO-TEST.html) gives the mods to install, who does what, and where to send the logs.

**Test logs:** [automated two-client LAN checks](https://github.com/9-7-8/LC_ModForks/tree/main/LethalExpansion/test-logs): two copies of the game on one PC over LAN, driven by a test plugin. They catch basic multiplayer errors; they are our own automated checks, not human play.

These are our automated checks only: a scripted single-player run in a clean test profile (main menu, new save, land, die, ship takes off, alive again in orbit), with the whole BepInEx log read afterwards. **Nobody has played this fork by hand or in multiplayer yet.** If you do, please report what happens.

All on 2026-12-02, Lethal Company v81. The Springfield runs used the final 81.0.0 build; the alone and with-original runs used the build just before its last two fixes (Core switching off the right LethalExpansion, and the drop ship's rope), which those runs don't reach.

| Check | Result |
|---|---|
| Original LethalExpansion 1.3.45 alone (before the fork) | Fails: plugin can't load (`TypeLoadException` for `DunGen.RuntimeDungeon`), about 17,600 exceptions in one session |
| Fork alone | 6/6 steps, no exceptions from the mod |
| Fork and original installed together | Original skipped by BepInEx ("a newer version exists"), fork loads, 6/6 steps, no exceptions from the mod |
| Fork with Springfield, AllTheScrap, Druggie and Trophy (originals installed too, as Thunderstore would) | All 4 modules load; 21 scrap items added; **landed on Springfield** with its interior, 7/7 steps |
| Both forks and both originals, with Springfield and all the scrap mods above | Originals skipped; Core switches LethalExpansion off, as the original Core did, and loads every module itself; landed on Springfield, 7/7 steps, no exceptions from the mods |

The one exception in every run is the game's own (`IngamePlayerSettings.waitToLoadSettings`, in vanilla too).

<details><summary>Warnings still in the log, and why</summary>

- `Module AllTheScrap have no version number, this is unsafe!`: AllTheScrap's module really has no version; LethalExpansion's own warning, left showing.
- `The given key 'battery' (cannedfood, matchbox, pills, tape) was not present`: Springfield's moon lists 5 scrap items that no installed mod provides. Probably from LethalExpansion's old optional default-modules pack, not confirmed. Those 5 are left out of Springfield's loot; the rest of its loot is there.
- `Spawning NetworkObjects with nested NetworkObjects is only supported for scene objects` (twice, in one of the Springfield runs, right as scrap spawned): one of the modules' scrap models has a network object inside another. That's in the module's own files, not something the loader can fix.
- Game warnings that appear without any mods too (negative BoxCollider scale, audio spatializer, `damageTrigger is disabled`).
</details>

## Building
`sh build.sh` builds LethalSDK, both loaders and both release zips (`dist/` and `Core/dist/`). Needs Lethal Company installed; set `GameDir` if it's not in the default Steam folder. LethalConfig is referenced from a test profile (set `LethalConfigDll` if yours is elsewhere); it isn't shipped.

## Licence
LethalExpansion and LethalSDK are HolographicWings' (DENIEL-VALERO Ewan), under the **MIT licence** (`LICENSE`, kept as is); LethalExpansionCore is jockie's fork of it under the same licence. This fork's changes are **GPL-3.0** (`LICENSE-GPL-3.0`).

---

# LethalExpansion

 This mod is an expansion project to add several settings and features, it come with an SDK to add new Scraps and Moons yourself.  
 [Github repository](https://github.com/HolographicWings/LethalExpansion)

 Features :
 - A mod menu with 28 settings to customize your game.
 - A support to load modules made with [my SDK](https://thunderstore.io/c/lethal-company/p/HolographicWings/LethalSDK/) to add new Scraps and Moons. (More soon)
 - A new Moon Catalogue ready for modded moons.
 - A Landmine extension to finally allow players to drop heavy items on them to avoid explosion, based on the weight of the items. (Disabled by default)
 - An optional automatic deadline system that increase the lenght of the expedition as much as the quota increase. (Disabled by default)
 - Added a space light to see the orbited planet though the ship camera.
 - A network system to synchronize your settings with the host.
 - Compatible with vanilla players. (Follow the "Vanilla Compatibility" section)
 - Settings to display the clock in 24H format and carried weight in KG.

# Looking for a successor !

### Looking for a successor to keep LethalExpansion and LethalSDK alife.

Hello, making this mod was an awesome adventure, but today i want to work on other projects and explore some game concept ideas to see if i can make my own game.
But i want deprecating this mod to be the last resort.
It's why i'm looking for someone interesting into continuing this mod and make it in his name.
If you are ever interested, invite me on discord with my username HolographicWings or write an issue either on LE or LSDK repositories.

Thanks you for supporting me during this project, i hope the LC modding will become even greater.

## Download and description :

If you have any issue, please read the "Report a bug" section

![Mod Menu](https://raw.githubusercontent.com/HolographicWings/LethalExpansion/main/Screenshots/ModSettings.webp "Mod Menu")
Settings list :
- GlobalTimeSpeedMultiplier: Change the global time speed.
- LengthOfHours: Change amount of seconds in one hour.
- NumberOfHours: Max lenght of an Expedition in hours. (Begin at 6 AM | 18 = Midnight)
- DeadlineDaysAmount: Change amount of days for the Quota.
- StartingCredits: Change amount of starting Credit.
- MoonsRoutePricesMultiplier: Change the Cost of the Moon Routes.
- StartingQuota: Change the starting Quota.
- ScrapAmountMultiplier: Change the amount of Scraps in dungeons.
- ScrapValueMultiplier: Change the value of Scraps.
- MapSizeMultiplier: Change the size of the Dungeons. (Can crash when under 1.0)
- PreventMineToExplodeWithItems: Prevent Landmines to explode by dropping items on them.
- MineActivationWeight: Set the minimal weight to prevent Landmine's explosion (0.15 = 16 lb, Player = 2.0)
- WeightUnit: Change the carried Weight unit : 0 = Pounds (lb), 1 = Kilograms (kg) and 2 = Both
- ConvertPoundsToKilograms: Convert Pounds into Kilograms (16 lb = 7 kg) (Only effective if WeightUnit = 1)
- PreventScrapWipeWhenAllPlayersDie: Prevent the Scraps Wipe when all players die.
- 24HoursClock: Display a 24h clock instead of 12h.
- ClockAlwaysVisible: Display clock while inside of the Ship.
- AutomaticDeadline: Automatically increase the Deadline depending of the required quota.
- AutomaticDeadlineStage: Increase the quota deadline of one day each time the quota exceeds this value.
- LoadModules: Load SDK Modules that add new content to the game. Disable it to play with Vanilla players. (RESTART REQUIRED)
- MaxItemsInShip: Change the Items cap can be kept in the ship.
- ShowMoonWeatherInCatalogue: Display the current weather of Moons in the Terminal's Moon Catalogue.
- ShowMoonRankInCatalogue: Display the rank of Moons in the Terminal's Moon Catalogue.
- ShowMoonPriceInCatalogue: Display the route price of Moons in the Terminal's Moon Catalogue.
- QuotaIncreaseSteepness: Change the Quota Increase Steepness. (Highter = less steep exponential increase)
- QuotaBaseIncrease: Change the Quota Base Increase.
- KickPlayerWithoutMod: Kick the players without Lethal Expansion installer. (Will be kicked anyway if LoadModules is True)
- BrutalCompanyPlusCompatibility: Leave Brutal Company Plus control the Quota settings.

## Vanilla Compatibility :
To make the mod compatible with vanilla players, keep default every setting that have "Mod required by client: Yes" in their description. (Keep mouse on a setting to see it's description)
![Mod Menu 2](https://raw.githubusercontent.com/HolographicWings/LethalExpansion/main/Screenshots/ModSettings2.webp "Mod Menu 2")

## Recommended Mods :
[LandmineFix](https://thunderstore.io/c/lethal-company/p/TheBeeTeam/LandmineFix/) by TheBeeTeam is recommended in order to use the PreventMineToExplodeWithItems setting.

## Report a bug :
I will maybe open a Discord for support if the mod gets a lot of users, meanwhile you can use the [github's issue tab](https://github.com/HolographicWings/LethalExpansion/issues).
Please enable the fellowing settings in the "BepInEx.cfg" setting file from the "Lethal Company\BepInEx\config\" folder:  
  
[Logging]  
UnityLogListening = true  
[Logging.Console]  
Enabled = true  
[Logging.Disk]  
WriteUnityLog = true  
  
Then send the "LogOutput.log" file from the "Lethal Company\BepInEx\" folder in the bug report.  

## Known issues :
- Hoarding bug killed when grabbed an item from a mine don't drop the item that make it irrecoverable.
- When deadline remaining days is over 3 days, outside monsters spawns more.
- Landmines stills bip if a player walk on them when theres already an item placed on it.
- Landmine instand explode when a player walk on them (Vanilla bug) use [LandmineFix](https://thunderstore.io/c/lethal-company/p/TheBeeTeam/LandmineFix/) by TheBeeTeam.

## Changes :
<ul>
	<li>1.3.45
		<ul>
			<li>Removed useless 8 screen monitor patch.</li>
			<li>Added advanced settings to disable some patchs for compatibility with other mods.</li>
		</ul>
	</li>
	<li>1.3.44
		<ul>
			<li>Added a Compatibility setting for General Improvements by ShaosilGaming.</li>
		</ul>
	</li>
	<li>1.3.43
		<ul>
			<li>Tweaked the previous MeshFilter checkup to only apply when the scrap have MeshVariants.</li>
		</ul>
	</li>
	<li>1.3.42
		<ul>
			<li>Added some checkups to fix issues with custom scraps. (Missing NetworkObject, Missconfigured NetworkObject and Missing MeshFilter)</li>
		</ul>
	</li>
	<li>1.3.41
		<ul>
			<li>Added UseCooldown field to scraps. (Fix noisemaker spam issue)</li>
		</ul>
	</li>
	<li>1.3.40
		<ul>
			<li>Added a popup about incompatibility between LE and LLL 1.1.X.</li>
		</ul>
	</li>
	<li>1.3.39
		<ul>
			<li>Added a setting to hide the version number of LE in the main menu.</li>
			<li>Added spaces to settings entries in the settings menu.</li>
			<li>Added a compatibility with SpaceSunShine by CatsArmy.</li>
			<li>Added a compatibility rank for SpaceShipDoor by Wolf11221/Nie.</li>
			<li>Changed the compatibility rank for BiggerLobby by Bizzlemip.</li>
		</ul>
	</li>
	<li>1.3.38
		<ul>
			<li>Fixed a typo in Scrap fields.</li>
		</ul>
	</li>
	<li>1.3.37
		<ul>
			<li>Reversed terrain tweak of 1.3.26.</li>
		</ul>
	</li>
	<li>1.3.36
		<ul>
			<li>Added moon info. (by MegaPiggy)</li>
		</ul>
	</li>
	<li>1.3.35
		<ul>
			<li>Added a compatibility patch for AdvancedCompany.</li>
		</ul>
	</li>
	<li>1.3.34
		<ul>
			<li>Added more fields for compatibility. (for Item and Selectable Level classes)</li>
			<li>Added back the normal item dropship in SDK.</li>
		</ul>
	</li>
	<li>1.3.33
		<ul>
			<li>Added a field in Terminal Nodes for compatibility.</li>
		</ul>
	</li>
	<li>1.3.32
		<ul>
			<li>Fix a mistake in 1.3.31.</li>
		</ul>
	</li>
	<li>1.3.31
		<ul>
			<li>Compatibility patch on terminal Keyword cleaning.</li>
		</ul>
	</li>
	<li>1.3.30
		<ul>
			<li>Whitelisted a new terrain helper for the SDK.</li>
		</ul>
	</li>
	<li>1.3.29
		<ul>
			<li>Tiny hotfix for retro-compatibility with moons made with post-1.3.28 SDK.</li>
		</ul>
	</li>
	<li>1.3.28
		<ul>
			<li>Finally fixed the Coil-Head that don't attack clients.</li>
		</ul>
	</li>
	<li>1.3.27
		<ul>
			<li>Possibility to make a custom animation on the moon orbit prefabs.</li>
			<li>Test to fix the Coil head who don't attack non-host players without changing the entrances.</li>
		</ul>
	</li>
	<li>1.3.26
		<ul>
			<li>Added a Hide ModSettings Menu setting and press O to open the ModSettings menu in main menu.</li>
			<li>Tiny tweak in Terrains.</li>
			<li>Added a compatibility patch for ExtraDaysToDeadline by Ustaalon.</li>
			<li>Tweaks in the setting sync for compatibility with other mods.</li>
		</ul>
	</li>
	<li>1.3.25
		<ul>
			<li>Fixed README link to default modules.</li>
		</ul>
	</li>
	<li>1.3.24
		<ul>
			<li>Allow custom scripts from a DLL.</li>
			<li>Moved Wateridge and default scraps to an [independent mod](https://thunderstore.io/c/lethal-company/p/HolographicWings/LEDefaultModules/).</li>
		</ul>
	</li>
	<li>1.3.23
		<ul>
			<li>Fixed WhoopieCushion.</li>
		</ul>
	</li>
	<li>1.3.22
		<ul>
			<li>Fixed issue where Noisemakers wouldn't play for other players.</li>
			<li>Added a lot more support for contributing.</li>
		</ul>
	</li>
	<li>1.3.21
		<ul>
			<li>Fixed a missing field in custom Noisemakers scraps.</li>
		</ul>
	</li>
	<li>1.3.20
		<ul>
			<li>Added DamagePlayer and AudioOutputInterface to scrap components whitelist.</li>
		</ul>
	</li>
	<li>1.3.19
		<ul>
			<li>Added a blacklist field for custom scraps and moons. (Need testing)</li>
			<li>Added a security against embed modules overwriting.</li>
			<li>Fixed custom Whoopie Cushions.</li>
		</ul>
	</li>
	<li>1.3.18
		<ul>
			<li>Finally fixed shovels.</li>
		</ul>
	</li>
	<li>1.3.17
		<ul>
			<li>Added several experimental animations support for scraps made with SDK (may fix two handed animations).</li>
			<li>Fixed some issues with new Scrap types.</li>
			<li>Checked compatibility with v47.</li>
			<li>Added a locker to don't go on the Challenge moon with LethalExpansion which can be cheaty (Please do this gamemode on Vanilla to respect the Leaderboard).</li>
		</ul>
	</li>
	<li>1.3.16
		<ul>
			<li>Reversed networking change with Entrances that causing issues.</li>
		</ul>
	</li>
	<li>1.3.15
		<ul>
			<li>New experimental method to ensure the proper loading of the custom moons.</li>
			<li>Small networking fix with Entrances.</li>
			<li>Used the experimental recursive scrap patch to apply the template scraps to every moons (testing goal).</li>
			<li>Added very experimental Shovel support with SDK.</li>
			<li>Added very experimental Flashlight support with SDK.</li>
			<li>Added very experimental Noisemaker support with SDK.</li>
			<li>Added very experimental WhoopieCushion support with SDK.</li>
		</ul>
	</li>
	<li>1.3.14
		<ul>
			<li>Changed Boombox Controller compatibility note from critical to good.</li>
			<li>Added an experimental recursive scrap patch to add custom scraps on custom moons of other modules without dependency.</li>
		</ul>
	</li>
	<li>1.3.13
		<ul>
			<li>Fixed tiny issue with compatibility patches.</li>
		</ul>
	</li>
	<li>1.3.12
		<ul>
			<li>Added a compatibility patch for MoreMoneyStart.</li>
			<li>Removed Christmas village and moved it to an [independent mod](https://github.com/HolographicWings/ChristmasVillage_LethalCompany).</li>
			<li>Added a setting to roll back to Synchronous custom moon loading.</li>
		</ul>
	</li>
	<li>1.3.11
		<ul>
			<li>Fixed multiple firexists wasn't working since the moon loading became asynchronous.</li>
		</ul>
	</li>
	<li>1.3.10
		<ul>
			<li>Added incompatibility note about Boombox Controller Mod.</li>
			<li>Reduced spawn luck of Christmas Star in Christmas Village.</li>
		</ul>
	</li>
	<li>1.3.9
		<ul>
			<li>Attempt to fix a crash that happen on certain setups when loading a custom moon.</li>
			<li>Increased AutomaticDeadlineStage cap to 3000 (from 1000)</li>
			<li>Slighty improved Compatibility logging.</li>
		</ul>
	</li>
	<li>1.3.8
		<ul>
			<li>Fixed a critical bug with SDK's character validator.</li>
		</ul>
	</li>
	<li>1.3.7
		<ul>
			<li>Added Coomfy Dungeon Compatibility.</li>
		</ul>
	</li>
	<li>1.3.6
		<ul>
			<li>Added Lethal Adjustments Compatibility.</li>
		</ul>
	</li>
	<li>1.3.5
		<ul>
			<li>Fixed missing saplin star in Christmas Village. (This is extremely important right ? :P Thanks to MegaPiggy to noticed it was missing)</li>
		</ul>
	</li>
	<li>1.3.4
		<ul>
			<li>Tiny improvements and additions to Christmas Village.</li>
		</ul>
	</li>
	<li>1.3.3
		<ul>
			<li>Fixed Item Drop Ship dummy don't dispawn.</li>
			<li>Fixed mistake that concider the dungeons as outside.</li>
		</ul>
	</li>
	<li>1.3.2
		<ul>
			<li>Fixed new moon's Item Drop Ship doesn't unloads and keep it's position on the next moons.</li>
		</ul>
	</li>
	<li>1.3.1
		<ul>
			<li>Added Entrance ScanNode to Christmas village.</li>
		</ul>
	</li>
	<li>1.3.0
		<ul>
			<li>Fixed Item Drop Ship networking of new moons.</li>
			<li>Added Christmas Village Moon.</li>
			<li>Fixed clock doesn't showing when leaving dungeon.</li>
			<li>Fixed water sound don't stopping when entering dungeon.</li>
			<li>Fixed terrain crash with a lot of GPU Instanced details.</li>
			<li>Fixed terrain holes support.</li>
			<li>Improved water surface support.</li>
			<li>Fixed issue with host/client validation when no module are loaded.</li>
			<li>Fixed material issue with Eclipsed weather of new moons.</li>
			<li>Fixed error when looking at an opened Item Dropship.</li>
			<li>Fixed description error in QuotaSteepness setting.</li>
			<li>Added experimental Ladder support for new moons.</li>
		</ul>
	</li>
</ul>
<details>
  <summary>Old updates:</summary>
	<ul>
	    <li>1.2.16
	        <ul>
	            <li>Compatibility patch for MoonOfTheDay mod.</li>
	        </ul>
	    </li>
	    <li>1.2.15
	        <ul>
	            <li>Removed a debugging test I forgot that made the seed always same. (thanks to @MaxWasUnavailable to noticed it)</li>
	        </ul>
	    </li>
	    <li>1.2.14
	        <ul>
	            <li>Attempt to fix generation desync once and for all! (Thanks to Olskor to helped me with this issue)</li>
	        </ul>
	    </li>
	    <li>1.2.13
	        <ul>
	            <li>Attempt to fix issue preventing to join someone already orbiting a modded moon.</li>
	            <li>Temporarily disabled the Version checker popup that was appearing sometimes outside of the Main Menu.</li>
	        </ul>
	    </li>
	    <li>1.2.12
	        <ul>
	            <li>Attempt to fix Weather desync.</li>
	        </ul>
	    </li>
	    <li>1.2.11
	        <ul>
	            <li>Fixed inside monsters spawning outside in custom moons.</li>
	        </ul>
	    </li>
	    <li>1.2.10
	        <ul>
	            <li>Fixed broken quota settings from 1.2.7.</li>
	        </ul>
	    </li>
	    <li>1.2.9
	        <ul>
	            <li>Reworked the assetbundles loading (again).</li>
	            <li>Fixed audio file registered with another name don't register properly.</li>
	        </ul>
	    </li>
	    <li>1.2.8
	        <ul>
	            <li>Ajusted default spawn weight for new scraps.</li>
	            <li>Ajusted version checker.</li>
	        </ul>
	    </li>
	    <li>1.2.7
	        <ul>
	            <li>Overall micro optimizations of assets made with SDK.</li>
	            <li>Wateridge optimization first pass.</li>
	            <li>Added Brutal Company Plus Compatibility.</li>
	            <li>Several improvement in scrap and moon loaders.</li>
	            <li>Security against template module overwrite.</li>
	            <li>Added a timeout before kick clients who don't answer to network sync packets (Not working).</li>
	            <li>Improved Configurable Popups focus.</li>
	            <li>Fixed external scan nodes.</li>
	            <li>Fixed custom audio files importation issues.</li>
	        </ul>
	    </li>
	    <li>1.2.6
	        <ul>
	            <li>More retrocompatibility with outdated modules.</li>
	            <li>Fixing some exceptions when missing ScanNode on new scraps.</li>
	        </ul>
	    </li>
	    <li>1.2.5
	        <ul>
	            <li>Better sound loader for new scraps and SDK asset banks.</li>
	        </ul>
	    </li>
	    <li>1.2.4
	        <ul>
	            <li>Added two settings to configure the quota increment.</li>
	            <li>Finished the Workaround for moons made with old versions of the SDK.</li>
	        </ul>
	    </li>
	    <li>1.2.3
	        <ul>
	            <li>Added a Workaround to keep minimal compatibility with moons made with old versions of the SDK and avoid crashing.</li>
	        </ul>
	    </li>
	    <li>1.2.2
	        <ul>
	            <li>Forgot to change the version number, occurring to always tell the mod is outdated.</li>
	            <li>Added a second fire exit to Wateridge to test the Fire Exit Amount implementation of the SDK.</li>
	        </ul>
	    </li>
	    <li>1.2.1
	        <ul>
	            <li>Removed a debug message.</li>
	            <li>Nerfed Wateridge (less scraps, enemies spawn sooner).</li>
	        </ul>
	    </li>
	    <li>1.2.0
	        <ul>
	            <li>Network sync Rework (should fix the map generation desync).</li>
	            <li>Added a workaround when playing with HDLethalCompany and using new moons with a missing Volume Profile.</li>
	            <li>Added support for more Fire Exits in maps done with SDK.</li>
	            <li>Added Item Drop Ship support for moons done with SDK.</li>
	            <li>Fixed an issue that could break the new moons loading when missing modules.</li>
	            <li>Increased the mods setting menu size to be able to read the last settings' description.</li>
	            <li>Added settings to show or hide the Moons Current Weather, Dangeer Rank and Route Price.</li>
	            <li>Removed the Labyrinth added the Company Building, it was a test.</li>
	            <li>Added mod version to the Main Menu (compatible with MoreCompany).</li>
	            <li>Added a Configurable Popup hud for Contextual Notifications.</li>
	            <li>Added a Version Checker.</li>
	            <li>Fixed Moon Route prices getting wrong after returned to Main Menu then joined a new Lobby.</li>
	        </ul>
	    </li>
	    <li>1.1.9 :
	        <ul>
	            <li>Fixed terrain shader making the game crash when loading a moon with a terrain.</li>
	        </ul>
	    </li>
	    <li>1.1.8 :
	        <ul>
	            <li>Fixed urgent bug with the new Modules loader.</li>
	        </ul>
	    </li>
	    <li>1.1.7 :
	        <ul>
	            <li>Reworked the Modules loader to make it compatible with LC_API and R2Modman.</li>
	            <li>New file extension for Modules.</li>
	        </ul>
	    </li>
	    <li>1.1.6 :
	        <ul>
	            <li>Renamed the Old Sea Port moon into Wateridge.</li>
	            <li>Added Orbit prefab and description for Wateridge.</li>
	            <li>Edited Wateridge scraps and monsters.</li>
	            <li>Fixed network desync with global time speed.</li>
	            <li>Added auto scroll in ship main monitor to see read text.</li>
	            <li>Fixed an issue that prevent the new moons to load after returned from lobby to main menu.</li>
	        </ul>
	    </li>
	    <li>1.1.5 :
	        <ul>
	            <li>Support for 1.1.5 version of SDK.</li>
	            <li>Minor fixes.</li>
	        </ul>
	    </li>
	    <li>1.1.4 :
	        <ul>
	            <li>Game Version 45 Ready.</li>
	            <li>Added some error catches for SDK.</li>
	        </ul>
	    </li>
	    <li>1.1.3 :
	        <ul>
	            <li>Fixed bundle loading issue.</li>
	        </ul>
	    </li>
	    <li>1.1.2 :
	        <ul>
	            <li>Fixed new landmine system wasn't working.</li>
	            <li>Fixed orbited moons stopping to show after leaving the Company Building.</li>
	        </ul>
	    </li>
	    <li>1.1.1 :
	        <ul>
	            <li>Fixed critical issue that prevent the mod to load.</li>
	        </ul>
	    </li>
	    <li>1.1.0 :
	        <ul>
	            <li>Support for 1.1.0 version of SDK (Full custom moons support).</li>
	            <li>Removed useless assets and compressed the main skybox.</li>
	        </ul>
	    </li>
	    <li>1.0.1 : Removed useless patches.</li>
	</ul>
</details>

## Planned features :
- New landmine system network rework
- Mod version compatibility checker

## Credits :
	- Template Scraps :
		- https://assetstore.unity.com/packages/3d/props/tools/survival-game-tools-139872
	- Wateridge Moon :
		- https://assetstore.unity.com/packages/3d/environments/old-sea-port-environment-36897

## More screenshots :
![Scraps2](https://raw.githubusercontent.com/HolographicWings/LethalExpansion/main/Screenshots/Scraps2.webp "Scraps2")
![Scraps1](https://raw.githubusercontent.com/HolographicWings/LethalExpansion/main/Screenshots/Scraps1.webp "Scraps1")
![MoonCatalogue](https://raw.githubusercontent.com/HolographicWings/LethalExpansion/main/Screenshots/MoonCatalogue.webp "MoonCatalogue")
![NewMoon1](https://raw.githubusercontent.com/HolographicWings/LethalExpansion/main/Screenshots/NewMoon1.webp "NewMoon1")
![NewMoon2](https://raw.githubusercontent.com/HolographicWings/LethalExpansion/main/Screenshots/NewMoon2.webp "NewMoon2")

## Contribution
If you would like to contribute to the project, please take a look at [CONTRIBUTING.md](https://github.com/HolographicWings/LethalExpansion/blob/main/CONTRIBUTING.md) for details!
Thank you to user [Panthr75](https://github.com/Panthr75) for writing most of this very helpful document.
