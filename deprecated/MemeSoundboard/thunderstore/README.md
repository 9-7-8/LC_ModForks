> **This isn't our mod.** All credit goes to **Flof**, who made [MemeSoundboard](https://thunderstore.io/c/lethal-company/p/Flof/MemeSoundboard/). Please support the creator there.
>
> We only made this patch so MemeSoundboard works cleanly on Lethal Company **v81**, because the original hasn't been updated since 2023. It exists only so the mod keeps working. **We'll take this patch down straight away if Flof asks.**
>
> **Original mod:** [MemeSoundboard on Thunderstore](https://thunderstore.io/c/lethal-company/p/Flof/MemeSoundboard/)
>
> *What this patch changes:* a small patch on top of the original, which you need installed: it contains none of MemeSoundboard's files. It gives the soundboard the terminal info page it was registered without (an empty page made the terminal setup throw an error every time a game was hosted with DawnLib installed), and shows MemeSoundboard's two settings in LethalConfig. The page below is MemeSoundboard's own. How it was made and tested: [on GitHub](https://github.com/9-7-8/LC_ModForks/tree/main/MemeSoundboard).

---

This is a simple serverside mod that adds an item to the shop which can be used to play back some meme sounds.

### For developers

To add more sounds add the MemeSoundboard.dll as refrence to your mod project and use the static function `AddNewSound(string, AudioClip)` inside of the MemeSoundboardBase class.

Current included sounds:
- Vine Boom
- Tacco Bell
- Siren
- Violin Screech
- Wilhelm Scream
- Augh (Snoring)
- Reverb Fart
- Horn (Spongebop)
- Bowomp (Spongebop)
- Ghost
- Inception
- Metal Pipe
- FNaF 1 Jumpscare
- What the hell bro
- Yippee