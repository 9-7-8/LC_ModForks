# Diversity v81 Patch 81.1.0 (released): automated two-client LAN check, 2026-12-02

**This is an automated check, not human play.** Two copies of Lethal Company ran on one PC, connected over LAN
(127.0.0.1), each driven by the Modpack Builder smoke-test plugin (`tools/smoketest` in LC_ModpackBuilder; test profiles only,
never part of a release). It catches basic multiplayer errors before a real two-player session; it doesn't replace one.

## Setup
- Game: Lethal Company v81 (the game's internal version number: 81), BepInEx 5.4.23.5, LAN mode, no Steam
- Two profile copies (host and client), so each has its own config and log. Mods in the profile:
- 9_7_8-Diversity_v81_Patch 81.1.0
- IntegrityChaos-Diversity 3.1.0
- IntegrityChaos-GraphicsAPI 1.0.0
- IntegrityChaos-LCCutscene 2.0.1
- Plus `ModpackBuilderSmokeTest` (the driver, test profiles only).

## What was checked
- Host: hosts a LAN lobby, waits for the client, lands, moves to the nearest scrap item, picks it up, carries it to the ship, drops it, pulls the lever.
- Client: joins 127.0.0.1:7777, follows along, dies on the moon (spectates), is alive again in orbit, leaves.
- Both record the same facts at the same moments (moon, map seed, players, scrap count and value on the moon, scrap in the ship,
  items, enemies, credits, mod objects where counted) and every error and exception their game logged.

## Result: PROBLEMS (see below)
- Host: INCOMPLETE (no client), 123272 exceptions, 0 errors
- Client: RUNNING, 
- Host and client facts that differ: 0

### Host steps
```
12.8 s  OK   reached the main menu (LAN mode)
   12.8 s  OK   Steam is off (LAN mode)
   32.7 s  OK   hosting a LAN lobby on 127.0.0.1, in the ship
  456.1 s  FAIL the client joined (players connected: 1)
```

### Client steps
```

```

### Host vs client
```
info      game_version: host 81 | client -
```

## Exceptions and errors
Host:
- 437x Exception (first during 'waiting for the client'): `ArgumentException: An item with the same key has already been added. Key: 1`
- 1x Exception (first during 'main menu'): `NullReferenceException: Object reference not set to an instance of an object`
- 1x Exception (first during 'waiting for the client'): `InvalidOperationException: Nullable object must have a value.`

Client:
- none
## Notes
- **Released 81.1.0: the client could not join.** With Diversity installed, the host threw `InvalidOperationException: Nullable object must have a value` (in Netcode's `HostCheckForGlobalObjectIdHashOverride`) every time the client tried to join, and refused it. The client tried 20 times and the host gave up after 7 minutes.
- **Cause:** Diversity's four ship posters (`Poster(Clone)` to `Poster4(Clone)`, made in `DiversityManager.SetupGame`) carry a NetworkObject that is never spawned. On v81, when a player joins, Netcode also sends every NetworkObject below a spawned one, and these unspawned ones throw.
- **Fix:** in the source since 2026-12-02 (not released yet); see the `-with-join-fix` folder of the same date.
- The host log was too big for GitHub, so repeated identical entries were cut after 5 copies (counts at the end of the file).

## Files
- `host-LogOutput.log`, `client-LogOutput.log`: BepInEx logs. `host-mb-smoke.txt`, `client-mb-smoke.txt`: the driver's steps, facts and errors.
- Logs are scrubbed: the user folder is `%USERPROFILE%`, players are "Host" and "Client".
- Too big for GitHub, so repeated identical entries were cut after 5 copies (counts at the end of the file): host-LogOutput.log: 136683 KB -> 94 KB, 123255 entries dropped
