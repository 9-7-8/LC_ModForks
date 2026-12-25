> **This is our own add-on, not a fork.** It changes where the [Vile Vending Machine](https://thunderstore.io/c/lethal-company/p/MeatBallDemon/VileVendingMachine/) (by **MeatBallDemon** and **Louis Silva**) appears; the machine itself is theirs and is unchanged. It needs the [Vile Vending Machine v81 Fork](https://github.com/9-7-8/LC_ModForks/tree/main/VileVendingMachine) installed.

---

# Vile Vending At The Company

Nobody feeds the Vile Vending Machine during a run, because dying on a moon costs the crew. Dying at the Company is
funny. This add-on moves the machine to the one place where the crew can afford to play with it.

## What you get

- **Never on moons.** The machine does not spawn on any moon.
- **One at the Company.** Each time the ship lands at the Company (Gordion), one machine is placed near the selling
  desk, against a wall, out of the way of the counter, the doors and the ship.
- **It works as usual.** Feed it and get a cola, or get ground into one.
- **Gone when you leave.** The machine is removed when the ship takes off.

## What it needs

- Lethal Company v81 and BepInEx 5.
- The [Vile Vending Machine v81 Fork](https://github.com/9-7-8/LC_ModForks/tree/main/VileVendingMachine), which every
  player needs. **Only the host needs this add-on.**
- Works with [No Unfair Traps](https://github.com/9-7-8/LC_NoUnfairTraps) 0.4.6 or later: the Company's machine is left
  alone even after its Shut-Off is researched.

## Settings

In `BepInEx/config/nine78.vilevendingatcompany.cfg`.

- `General/Enabled` (on): off = the machine spawns as its own settings say.
- `General/Position` (empty): a fixed spot at the Company, `x, y, z, facing`, if you don't like the one it finds. The
  log prints the spot it found in this form.

## Install

Unzip the release into the game folder, or import it in a mod manager, next to the Vile Vending Machine v81 Fork.

## Known limits

If it finds no good spot near the desk, it logs a warning and places no machine that landing. Set `General/Position`
to choose the spot yourself.

## Testing

It builds and was checked against the game's code. It has not been run in the game yet.

## Licence and credits

This add-on is GPL-3.0 ([LICENSE-GPL-3.0](https://github.com/9-7-8/LC_ModForks/blob/main/VileVendingAtCompany/LICENSE-GPL-3.0)).
The Vile Vending Machine is by MeatBallDemon (art) and Louis Silva (code); none of its code or files are in this add-on.

Developer notes: [DEVELOPERS.md](https://github.com/9-7-8/LC_ModForks/blob/main/VileVendingAtCompany/DEVELOPERS.md).
