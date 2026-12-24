> **This is our own add-on, not a fork.** It changes where the [Vile Vending Machine](https://thunderstore.io/c/lethal-company/p/MeatBallDemon/VileVendingMachine/) (by **MeatBallDemon** and **Louis Silva**) appears; the machine itself is theirs and is unchanged. It needs the [Vile Vending Machine v81 Fork](https://github.com/9-7-8/LC_ModForks/tree/main/VileVendingMachine) installed.

---

# Vile Vending At The Company

Nobody feeds the Vile Vending Machine during a run, because dying on a moon costs the crew. Dying at the Company is funny.

- **Never on moons.** The machine no longer spawns on any moon.
- **One at the Company.** Each time the ship lands at the Company (Gordion), one machine is placed near the selling desk, against a wall, out of the way of the counter, the doors and the ship. It works as usual (feed it, get a cola, or get ground into one). It's gone when the ship leaves.
- **Host only.** Everyone needs the vending machine mod itself; only the host needs this add-on.
- **Settings** (`BepInEx/config/nine78.vilevendingatcompany.cfg`):
  - `General/Enabled` (on): off = the machine spawns as its own settings say.
  - `General/Position` (empty): a fixed spot at the Company, `x, y, z, facing`, if you don't like the one it finds. The log prints the spot it found in this form.
- With [No Unfair Traps](https://github.com/9-7-8/LC_NoUnfairTraps) 0.4.6 or later, the Company's machine is left alone even after its Shut-Off is researched.

**This hasn't been tested in the game yet.**
