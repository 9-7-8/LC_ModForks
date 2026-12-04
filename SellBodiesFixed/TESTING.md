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
