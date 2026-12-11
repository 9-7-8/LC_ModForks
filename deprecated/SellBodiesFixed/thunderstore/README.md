> **Deprecated (2026-12-10).** Selling the bodies of killed monsters is now part of our own mod [Extermination Crew](https://github.com/9-7-8/LC_ExterminationCrew/releases/tag/v0.2.0) 0.2.0, with bodies made from each monster's own model (no asset bundle). This fork gets no more updates and its release stays up for reference. If you want Sell Bodies itself, use the original, [SellBodiesFixed](https://thunderstore.io/c/lethal-company/p/Entity378/SellBodiesFixed/), which is maintained.

> **This isn't our mod.** All credit goes to **Entity378**, who made [SellBodiesFixed](https://thunderstore.io/c/lethal-company/p/Entity378/SellBodiesFixed/) (itself an update of malco's [SellBodies](https://thunderstore.io/c/lethal-company/p/malco/SellBodies/)). Please support the creator there.
>
> The original works on v81 and is still kept up by its creator. This fork exists only to make it lighter: it was made because, in a large modpack, Sell Bodies' single asset bundle took about 300 MB of memory and 4 seconds of startup. **It is a GitHub release only, never on Thunderstore** (our rule for mods updated after v81 came out), and **we'll take it down straight away if Entity378 asks.** When the original gets the same savings, use that instead.
>
> **Original mod:** [SellBodiesFixed on Thunderstore](https://thunderstore.io/c/lethal-company/p/Entity378/SellBodiesFixed/) · [source code](https://github.com/Entity378/LC-SellBodiesFixed)
>
> *What this fork changes:* the same gameplay, settings and items, with a lighter asset bundle (LZ4 instead of LZMA, so Unity no longer unpacks all of it into memory at startup; textures above 1024x1024 brought down to 1024; one uncompressed texture compressed) and less work every frame. All settings also show in [LethalConfig](https://thunderstore.io/c/lethal-company/p/AinaVT/LethalConfig/). **Remove the original when you install this:** both use the same plugin ID, so BepInEx would load only this one, but with FixPluginTypesSerialization the original's DLL could still be handed to Unity. **One setting the original doesn't have:** *Easter Egg > Enable Gameboy Easter Egg* (on by default). Turned off, the Strange Device (Gameboy) isn't sold and kills always drop their body. Entity378 asked for the Easter egg not to be made optional (see their README below); it stays on unless you turn it off. The cartridges are named "Cartridge (Glitched)" and so on, with round brackets, so mods that make a setting per scrap item (Mirage) can include them. How it was made and tested: [on GitHub](https://github.com/9-7-8/LC_ModForks/tree/main/SellBodiesFixed).

---

## Sell Bodies Fixed
This is an updated and fixed version of the Sell Bodies mod.

There is also a small EasterEgg, the mod adds an item in the shop that is part of it.\
**The EasterEgg will not be made optional or removable. Please don't ask for a way to disable it.**

Original author of the mod: https://thunderstore.io/c/lethal-company/p/malco/SellBodies/

## Support Me
If you like this mod and feel generous you can support me: \
PayPal: [paypal.me/Entity378](https://www.paypal.com/paypalme/Entity378) (preferred option)\
Buy Me a Coffee: [buymeacoffee.com/entity378](https://buymeacoffee.com/entity378)

## Config
In the config you can change the amount of credits the bodies are worth, the weight of the bodies, if the bodies are one-handed or two-handed and which mobs can spawn bodies **(modded enemies are supported)**.\
**This mod does not and will never support the following enemies: Butler and Earth Leviathan.**\
Even enemies that aren't normally killable have bodies/drops, this was done in case someone created a mod capable of killing those enemies.\
**If you don't have ways to kill the vanilla unkillable enemies, those bodies/drops will be unobtainable.**

## Known Issues
- The configs are not fully synced, so please make sure all players have the same configs.