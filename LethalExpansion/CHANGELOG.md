# Changelog (LethalExpansion v81 Fork)

## 81.0.0 (GitHub release only, not on Thunderstore)
- Rebuilt HolographicWings' newest LethalExpansion source (1.3.46) for Lethal Company v81: DunGen from its new assembly, `IndoorMapType` interiors, the new constructors, `GrabbableObjectPhysicsTrigger` for whoopie-cushion scrap.
- LethalSDK rebuilt without its Unity editor tools (they broke the game's SoftMask menus on v81); one LethalSDK for both this fork and the LethalExpansionCore v81 Fork, with Core's `interfaceType` field merged in.
- The fork's LethalSDK.dll is loaded before the original's, which Thunderstore installs next to it.
- Interior generation, end-of-round despawn and the clock now let the game's own v81 code run and add only LethalExpansion's part; the per-moon fire exit amount no longer stays on the interior for later moons.
- Duplicate-route cleanup only removes true duplicates (it removed one of the game's own words for Dine).
- Every setting registered with LethalConfig (optional).
- Less log spam: no "Item Grabbed." on every pickup, one line per known mod at start-up, no warning about the original packages' copies of lethalexpansion.lem.
