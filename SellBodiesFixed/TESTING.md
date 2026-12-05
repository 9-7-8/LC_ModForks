# Sell Bodies v81 Fork: testing

Our own checks on Lethal Company **v81**, on one Windows PC. **No human has played with it yet, alone or in multiplayer.** Per the user's call (2026-12-04), the fork gets one quick automated run now and is then tested with the rest of the friends pack.

## Offline checks (2026-12-04)
- `tools/verify_bundle.py` (run by `build.sh`): same 952 objects and container paths as the original bundle; all 879 non-texture objects byte for byte the same; sounds and videos (`.resource`) identical; all 73 textures decode, and each one's data is exactly the size its format, size and mip count need.
- Every asset path `Plugin.cs` loads (33) is in the bundle; every object in the bundle is reachable from them (so nothing unused to remove).
- 0 compiler warnings; NetcodePatcher 4.5.0 ran; the built DLL decompiled and read: 21 RPC registrations, and the only `[RuntimeInitializeOnLoadMethod]` is empty.
- `package_fork.py`: no test code in the DLL.

## Game runs
| # | Date | Mods | Steps | Result |
|---|---|---|---|---|
| 1 | 2026-12-04 | Fork (first build) + LethalLib, InputUtils, LethalConfig; smoke test with Blame Finder 0.1.1; kills: hoarding bug, thumper, bunker spider, Nutcracker | 7/7 OK | **Broken: Unity refused the bundle** ("Failed to decompress data for the AssetBundle"), so Sell Bodies switched itself off and no bodies appeared. Cause: UnityPy stores a chunk LZ4 can't shrink uncompressed (flag 0, or 0x40 as we had set it); Unity's own LZ4 bundles have every chunk compressed with flag 3. Fixed in `tools/slim_bundle.py`. (The smoke test and Blame Finder 0.1.1 counted 0 errors: neither caught the plugin's own LogError.) No logs kept |
| 2 | 2026-12-04 | Same, fixed bundle | 7/7 OK | **Works.** "Sell Bodies is patched! 26 enemies drop a body." Every kill left its body 3.7 s later where the enemy died (the 4 s default spawn delay), and the enemy was moved away to -10000 as in the original: Dead Hoarder Bug ($66), Dead Thumper ($135), Dead Bunker Spider ($76), Dead Nutcracker ($132) plus its Shotgun ($61). No error from any mod; the 90 errors are the game's own Manticoil (Doublewing) "Agent not on nav mesh" on Experimentation (Blame Finder: no mod code in the stack; seen in other packs' runs too). Logs: [`test-logs/2026-12-04-2-fork-kills/`](test-logs/2026-12-04-2-fork-kills/) |

## Not tested yet (the user's call, 2026-12-04: one quick run now, the rest with the friends-pack tests)
- Memory and launch time with Blame Finder 0.2.0 (its latest build was on hold), compared with the original's 299 MB and 4.1 s in the friends pack.
- Selling a body at the Company, the Gameboy (buying, cartridges, videos, volume keys), confetti, masks from Masked, modded-enemy bodies, save and reload.
- Two clients (bodies are network prefabs), and the fork with the original also installed (with FixPluginTypesSerialization).
- How the 1024 textures look in the game (only compared as pictures offline).
