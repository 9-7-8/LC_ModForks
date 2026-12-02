# Changelog (LethalExpansionCore v81 Fork)

## 81.0.0 (GitHub release only, not on Thunderstore)
- Rebuilt jockie's LethalExpansionCore 1.3.15 source for Lethal Company v81: DunGen from its new assembly, `IndoorMapType` interiors, the new constructors.
- LethalSDK rebuilt without its Unity editor tools (they broke the game's SoftMask menus on v81), shared with the LethalExpansion v81 Fork; Core's own network-prefab behaviour kept. Entrance data from `SI_NetworkDataInterfacing` is now applied on clients too, not only on the host.
- The fork's LethalSDK.dll is loaded before the original's, which Thunderstore installs next to it.
- Fire exit fix for custom moons: no exception on interiors without a fire exit prop, safe when no round is running.
- Moons get v81's new indoor hazard list (turrets, landmines, spike traps), built from their old one; without it, landing on a LethalSDK moon threw in the game's hazard spawning and never finished.
- Empty entries in a module's asset bank are skipped; before, one empty entry (AllTheScrap has one) stopped the rest of that module's sounds and planet models from loading.
- Drop ships on LethalSDK moons get the vehicle rope that v81's drop ship expects; without it they threw an exception every frame.
- With the LethalExpansion v81 Fork installed too, Core now switches off the fork (the newest LethalExpansion.dll), not an original copy it happened to find first; before, both ran.
- Every setting registered with LethalConfig (optional).
