# Diversity v81 Patch 81.1.0 + join fix (source, unreleased): automated two-client LAN check, 2026-12-02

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
- Host: DONE, 1 exceptions, 2 errors
- Client: DONE, 5 exceptions, 1 errors
- Host and client facts that differ: 4

### Host steps
```
12.8 s  OK   reached the main menu (LAN mode)
   12.8 s  OK   Steam is off (LAN mode)
   32.5 s  OK   hosting a LAN lobby on 127.0.0.1, in the ship
   42.5 s  FAIL unspawned network objects under spawned ones (would break joining): 4
   62.9 s  OK   the client joined (players connected: 2)
  107.2 s  OK   landed on 41 Experimentation (interior built: True)
  147.3 s  OK   found a scrap item to collect: Egg beater
  152.3 s  OK   picked up Egg beater
  159.3 s  OK   dropped Egg beater in the ship (in ship: True)
  219.2 s  OK   pulled the lever: ship took off, back in orbit
  234.2 s  OK   both players alive in orbit (host's view)
  236.2 s  OK   the client left
```

### Client steps
```
13.9 s  OK   reached the main menu (LAN mode)
   13.9 s  OK   Steam is off (LAN mode)
   34.1 s  OK   joined the host at 127.0.0.1:7777 (attempts: 1)
   34.1 s  OK   in the ship as player #1
   81.6 s  OK   saw the ship land on 41 Experimentation
  139.7 s  OK   client died on the moon
  144.7 s  OK   host still alive while the client spectates
  192.1 s  OK   ship took off, back in orbit
  207.1 s  OK   client alive again in orbit
```

### Host vs client
```
info      before_leaving.credits: host 60 | client 60
info      before_leaving.enemies: host 1 | client 1
DIFFERENT before_leaving.item_names: host Apparatus x1, Big bolt x1, Body x1, clipboard x1, Dust pan x1, Egg beater x1, Floppy Disk x4, Key x6, Plastic fish x1, Ring x1, Steering wheel x2, Sticky note x1, V-type engine x2 | client Apparatus x1, Big bolt x1, Body x1, clipboard x1, Dust pan x1, Egg beater x1, Floppy Disk x5, Key x6, Plastic fish x1, Ring x1, Steering wheel x2, Sticky note x1, V-type engine x2
DIFFERENT before_leaving.items_total: host 23 | client 24
SAME      before_leaving.moon: host 41 Experimentation | client 41 Experimentation
SAME      before_leaving.players: host 2 | client 2
SAME      before_leaving.scrap_in_ship: host 1 | client 1
SAME      before_leaving.scrap_on_moon: host 10 | client 10
SAME      before_leaving.scrap_on_moon_value: host 342 | client 342
SAME      before_leaving.seed: host 14014009 | client 14014009
info      client_dead.spectating: host - | client host
info      collect.held_by_host: host True | client -
info      collect.in_ship: host True | client -
info      collect.item: host Egg beater | client -
info      collect.scrap_in_ship_seen_by_client: host - | client Egg beater
info      collect.value: host 22 | client -
info      game_version: host 81 | client 81
info      landed.credits: host 60 | client 60
info      landed.enemies: host 0 | client 0
DIFFERENT landed.item_names: host Apparatus x1, Big bolt x1, clipboard x1, Dust pan x1, Egg beater x1, Floppy Disk x4, Key x6, Plastic fish x1, Ring x1, Steering wheel x2, Sticky note x1, V-type engine x2 | client Apparatus x1, Big bolt x1, clipboard x1, Dust pan x1, Egg beater x1, Floppy Disk x5, Key x6, Plastic fish x1, Ring x1, Steering wheel x2, Sticky note x1, V-type engine x2
DIFFERENT landed.items_total: host 22 | client 23
SAME      landed.moon: host 41 Experimentation | client 41 Experimentation
SAME      landed.players: host 2 | client 2
SAME      landed.scrap_in_ship: host 0 | client 0
SAME      landed.scrap_on_moon: host 10 | client 10
SAME      landed.scrap_on_moon_value: host 359 | client 359
SAME      landed.seed: host 14014009 | client 14014009
info      orbit.unspawned_nested_network_objects: host Environment/HangarShip/Terminal/Poster3(Clone) | Environment/HangarShip/Poster(Clone) | Environment/HangarShip/Poster2(Clone) | Environment/HangarShip/Poster4(Clone) | client -
info      orbit_end.credits: host 60 | client 60
info      orbit_end.enemies: host 0 | client 0
SAME      orbit_end.item_names: host clipboard x1, Egg beater x1, Floppy Disk x1, Sticky note x1 | client clipboard x1, Egg beater x1, Floppy Disk x1, Sticky note x1
SAME      orbit_end.items_total: host 4 | client 4
SAME      orbit_end.moon: host 41 Experimentation | client 41 Experimentation
SAME      orbit_end.players: host 2 | client 2
SAME      orbit_end.scrap_in_ship: host 1 | client 1
SAME      orbit_end.scrap_on_moon: host 0 | client 0
SAME      orbit_end.scrap_on_moon_value: host 0 | client 0
SAME      orbit_end.seed: host 14014009 | client 14014009
info      orbit_start.credits: host 60 | client 60
info      orbit_start.enemies: host 0 | client 0
SAME      orbit_start.item_names: host clipboard x1, Floppy Disk x1, Sticky note x1 | client clipboard x1, Floppy Disk x1, Sticky note x1
SAME      orbit_start.items_total: host 3 | client 3
SAME      orbit_start.moon: host 41 Experimentation | client 41 Experimentation
SAME      orbit_start.players: host 2 | client 2
SAME      orbit_start.scrap_in_ship: host 0 | client 0
SAME      orbit_start.scrap_on_moon: host 0 | client 0
SAME      orbit_start.scrap_on_moon_value: host 0 | client 0
SAME      orbit_start.seed: host 59298752 | client 59298752
```

## Exceptions and errors
Host:
- 1x Exception (first during 'main menu'): `NullReferenceException: Object reference not set to an instance of an object`
- 1x Error (first during 'landing'): `Spawning NetworkObjects with nested NetworkObjects is only supported for scene objects. Child NetworkObjects will not be spawned over the network!`
- 1x Error (first during 'ship leaving'): `[Netcode-Server Sender=1] [Invalid Destroy][RagdollGrabbableObject(Clone)][NetworkObjectId:101] Destroy a spawned NetworkObject on a non-host client is not valid. Call Destroy or Despawn on the server`

Client:
- 5x Exception (first during 'main menu'): `NullReferenceException: Object reference not set to an instance of an object`
- 1x Error (first during 'ship leaving'): `[Netcode] [Invalid Destroy][RagdollGrabbableObject(Clone)][NetworkObjectId:101] Destroy a spawned NetworkObject on a non-host client is not valid. Call Destroy or Despawn on the server/host instead.`
## Notes
- **This run used the patch with the join fix**: 81.1.0 plus a fix in the source that isn't released yet. The patch no longer sends Diversity's never-spawned ship posters to a joining player. The host's first step, "unspawned network objects ... 4", is that check firing. The fix logs `Not sending 4 never-spawned network objects to the joining player (Diversity's ship posters)`, and the client then joined on the first try.
- **Still open (Diversity's own behaviour, not fixed):**
  - On the moon the client saw **5 Floppy Disks, the host 4**. Every other item matched. This is a disk only the client can see.
  - At landing the host logged "Spawning NetworkObjects with nested NetworkObjects is only supported for scene objects", the known Watcher warning.
  - While joining, the client logged 4 NullReferenceExceptions in `FloppyReader.Update`. They stopped once it was in.
- The `waitToLoadSettings` and `RagdollGrabbableObject` errors appear in every profile, including one with only BepInEx and Collider Fix, so they're most likely the game's own.

## Files
- `host-LogOutput.log`, `client-LogOutput.log`: BepInEx logs. `host-mb-smoke.txt`, `client-mb-smoke.txt`: the driver's steps, facts and errors.
- Logs are scrubbed: the user folder is `%USERPROFILE%`, players are "Host" and "Client".

