# Changelog

## 81.0.0 (2026-12-04, GitHub pre-release)
First v81 fork of Vile Vending Machine 1.1.2 (MeatBallDemon and Louis Silva), rebuilt from the 1.1.2 source (commit 4b2987d).
- **Works on v81 again.** The original called three game methods whose signatures changed in v81 (`KillPlayer`, `HasLineOfSightToPosition`, `EnableEnemyMesh`) and a removed field (`EntranceTeleport.exitPoint`), so on v81 the vending machine threw an error as soon as it spawned and never placed itself (and its grab would have thrown too). Rebuilt against v81; the door's exit point is now taken from the door it leads to, which is the same point the game used to store.
- **Its network calls arrive again.** The 1.1.2 DLL was prepared by an old NetcodePatcher whose RPC table v81's Netcode no longer reads, so none of the machine's or the cola's RPCs ran (not even on the host). Rebuilt with NetcodePatcher 4.5.0 for Netcode 1.12.
- **LethalConfig:** all 22 settings show in LethalConfig's menu (soft dependency), with the original's names, sections, defaults and descriptions.
- **Coroner:** being grabbed and ground into a cola gets its own line on the performance report (soft dependency).
- Same plugin GUID (`LethalCompanyVileVendingMachine`), assembly name, settings and asset bundle as 1.1.2; version 81.0.0, so BepInEx loads this and skips the original if both are installed.
