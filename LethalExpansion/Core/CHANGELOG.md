# Changelog (LethalExpansionCore v81 Fork)

## 81.0.0 (GitHub release only, not on Thunderstore)
- Rebuilt jockie's LethalExpansionCore 1.3.15 source for Lethal Company v81: DunGen from its new assembly, `IndoorMapType` interiors, the new constructors.
- LethalSDK rebuilt without its Unity editor tools (they broke the game's SoftMask menus on v81), shared with the LethalExpansion v81 Fork; Core's own network-prefab behaviour kept. Entrance data from `SI_NetworkDataInterfacing` is now applied on clients too, not only on the host.
- The fork's LethalSDK.dll is loaded before the original's, which Thunderstore installs next to it.
- Fire exit fix for custom moons: no exception on interiors without a fire exit prop, safe when no round is running.
- Every setting registered with LethalConfig (optional).
