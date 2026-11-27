# OH-58D Kiowa Warrior Simulator

Browser-based helicopter flight simulator in the style of **A-10 Attack!**, **A-10 Cuba!**, and **Tiny Combat Arena**.

## Features

- **OH-58D Kiowa Warrior** as the player aircraft
- **FADEC engine model** with Nr governing, TGT and torque limiting
- **Drive train instruments**: RPM vertical scale, TGT/TRQ dual indicator, Multi-Parameter Display
- **Procedural terrain** with fBm noise and ground collision
- **Weapons loadouts** based on real OH-58D authorized configurations
- **2D instrument panel** using the actual Bell/Honeywell cutaway poster layout
- **Tiny Combat Arena visual style**: flat shading, palette colors, no anti-aliasing, low poly

## Controls

| Key | Action |
|-----|--------|
| WASD | Cyclic |
| Q / E | Yaw (pedals) |
| Shift / Ctrl | Collective |
| Space | Fire |
| C | Cycle camera (chase / cockpit / free) |
| L | Cycle loadout |
| P | Toggle 2D panel |
| Esc | Pause |

## Run

Open `helicopter_sim.html` in a browser. No build step required.

## Engine Model

The FADEC (Full Authority Digital Engine Control) meters fuel to hold Nr near 100%. Collective sets power demand. Torque and TGT limiting cut fuel when limits are approached. The RPM, TGT/TRQ, and MPD instruments update live.
