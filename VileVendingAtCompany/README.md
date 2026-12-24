# Vile Vending At The Company

**This is our own add-on, not a fork.** It's the only folder in this repo that isn't a fork or patch of someone else's mod; it lives
here because it only makes sense next to the [Vile Vending Machine v81 Fork](../VileVendingMachine/). None of the original's code or files
are in it. The machine (MeatBallDemon's art, Louis Silva's code) is unchanged; this only decides where it appears.

- **What:** the Vile Vending Machine never spawns on moons; the host places exactly one at the Company (Gordion) each time the ship lands
  there, and removes it when the ship leaves. The owner's words (2026-12-23): "None of my players engage with it during runs because dying
  on a run sucks, but dying on gordion is funny".
- **Plugin:** GUID `nine78.vilevendingatcompany`, version 0.1.0. Hard dependency: `LethalCompanyVileVendingMachine` (the v81 Fork, 81.x).
  The machine's code is reached by reflection, so the build needs only the game and BepInEx.
- **Store page:** [`thunderstore/README.md`](thunderstore/README.md). **Changelog:** [`CHANGELOG.md`](CHANGELOG.md). **Licence:** GPL-3.0.
- **Status:** GitHub pre-release only (never Thunderstore). Builds; **not run in the game yet.**

## How it works (`Plugin.cs`)

| Hook | What it does |
|---|---|
| `RoundManager.LoadNewLevel` (prefix) | On every moon but the Company: each `Enemies` / `OutsideEnemies` / `DaytimeEnemies` entry for the machine's `EnemyType` (`VileVendingMachinePlugin._vileVendingMachineEnemyType`) gets rarity 0. The old rarities are kept and put back when `Enabled` is off at the next level load. |
| `VileVendingMachineServer.PlaceVendingMachine` (prefix, host: the machine's `Start` runs it only on the server) | Our machine at the Company: replaced by our placement (below). Any other machine (another mod's spawn on a moon, or a second one at the Company): replaced by a coroutine that despawns it one frame later through `RoundManager.DespawnEnemyOnServer` (spawn power given back). It is still invisible then (the machine hides its mesh until placed). |
| A runner's `Update` (host) | When `shipHasLanded`, not `inShipPhase`, not leaving, and `currentLevel.sceneName == "CompanyBuilding"`: once per landing, 2 s later, one machine through `RoundManager.SpawnEnemyGameObject(pos, 0, -1, type)` (the game's normal network spawn; `destroyWithScene`). |
| `StartOfRound.ShipLeave` (postfix, host) | Despawns our machine. |

**Placement at the Company.** `General/Position` if set (`x, y, z, facing`). Otherwise: points on rings 5-20 m round the selling desk's
trigger (`DepositItemsDesk.triggerCollider`), 24 per ring; each needs a floor below (normal up, within 4 m of the desk's height), at least
15 m from the ship (`elevatorTransform`, and outside `shipBounds`), 5 m from the desk's trigger box, 3.5 m from every `InteractTrigger`,
`DoorLock` and `EntranceTeleport`, and a wall within 2 m (16 rays at 1 m height). The machine is turned to face away from the wall and moved
out from it 2 cm at a time until the machine's own placement test passes (its `backCollider` touches, `frontCollider` and `centreCollider`
don't, through its own `IsColliderColliding` on `collidersAndRoomMaskAndDefault`), as it does beside a door. Best: closest to 9 m from the
desk, at the desk's floor height, seen from the desk. Then the machine's own `PlacementSuccess` (registry entry with door id -1, the
materialize effect at that spot for everyone, mesh on, arm animation). No spot: a warning, and none that landing. The spot found is
logged in the `Position` form.

**No Unfair Traps** counts the machine as a trap (through Extermination Crew) and, in `CompanyRnD` mode once researched, removes it after it
spawns. 0.4.6 leaves trap mobs alone at the Company, so the two don't fight. On moons it doesn't matter: nothing spawns there.

## Building

`sh VileVendingAtCompany/build.sh` (optional `GameDir=...`, `Profile=...` for a profile with BepInEx core). It makes
`dist/VileVendingAtCompany-<version>.zip` through `tools/package_fork.py` (private-word and test-code checks).

## Testing

Not run in the game yet. To check: land at the Company as host (one machine appears near the desk, against a wall, not in front of the
counter or the doors; feeding it works; the log shows "placed at the Company"); leave (it's gone); land on a moon (none, and no "Removed"
lines unless another mod spawned one); with No Unfair Traps and the Shut-Off researched, the Company's machine stays.
