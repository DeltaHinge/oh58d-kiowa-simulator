# OH-58D Kiowa Warrior Simulator — Unity

Expanded Unity port with procedural OH-58D mesh, FADEC engine, instruments, loadouts, and rotor animation.

## Quick Start

1. Open folder in **Unity 2021.3 LTS** or newer.
2. New empty scene.
3. Empty GameObject → attach `SceneBootstrap`.
4. Press Play.

## Controls

| Key | Action |
|-----|--------|
| WASD | Cyclic |
| Q / E | Pedals (yaw) |
| Shift / Ctrl | Collective |
| L | Cycle weapons loadout |

## Scripts

| Script | Purpose |
|--------|---------|
| `FadecController.cs` | Nr governing, TGT/TRQ limiting |
| `HelicopterController.cs` | Flight dynamics, VRS, ground effect |
| `InputManager.cs` | Keyboard input + loadout cycle |
| `OH58DMeshBuilder.cs` | Procedural low-poly OH-58D mesh |
| `LoadoutSystem.cs` | 10 authorized weapons configurations |
| `InstrumentOverlay.cs` | OnGUI RPM/TGT/TRQ/Ng display |
| `RotorAnimator.cs` | Main and tail rotor spin |
| `ProceduralTerrain.cs` | fBm terrain |
| `SceneBootstrap.cs` | Wires everything at runtime |

## Visual Style

Low-poly primitives, olive drab, flat materials. Matches the Tiny Combat Arena / A-10 Attack! direction. Replace primitives with imported models later if desired.

## Original

`helicopter_sim.html` remains as the browser reference.
