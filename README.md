# OH-58D Kiowa Warrior Simulator — Unity

Expanded Unity port with procedural OH-58D mesh, FADEC engine, instruments, loadouts, rotor animation, and UI Toolkit panel.

## Quick Start

1. Open folder in **Unity 2021.3 LTS** or newer (UI Toolkit is included).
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

## UI Toolkit Instrument Panel

The OnGUI overlay works immediately. For the UI Toolkit version:

1. **Create Panel Settings**  
   Assets → Create → UI Toolkit → Panel Settings Asset.  
   Assign the default runtime theme (Unity creates one, or use Assets → Create → UI Toolkit → Default Runtime Theme File).

2. **Create UI Document**  
   GameObject → UI Toolkit → UI Document.  
   Assign the Panel Settings and set Source Asset to `Assets/UI/Instruments.uxml`.

3. **Attach controller**  
   Add `UIToolkitInstruments` to the same GameObject.  
   Drag the helicopter’s `FadecController` and `LoadoutSystem` into the fields.

4. Play — the green phosphor bars and labels update live.

### Files

| File | Role |
|------|------|
| `Assets/UI/Instruments.uxml` | Layout (NR / TGT / TRQ bars, Ng, loadout, warning) |
| `Assets/UI/Instruments.uss` | Green-on-black styling |
| `Assets/Scripts/UIToolkitInstruments.cs` | Binds FADEC state to the visual tree |

## Scripts

| Script | Purpose |
|--------|---------|
| `FadecController.cs` | Nr governing, TGT/TRQ limiting |
| `HelicopterController.cs` | Flight dynamics, VRS, ground effect |
| `InputManager.cs` | Keyboard input + loadout cycle |
| `OH58DMeshBuilder.cs` | Procedural low-poly OH-58D mesh |
| `LoadoutSystem.cs` | 10 authorized weapons configurations |
| `InstrumentOverlay.cs` | OnGUI RPM/TGT/TRQ/Ng display (always works) |
| `UIToolkitInstruments.cs` | UI Toolkit version of the panel |
| `RotorAnimator.cs` | Main and tail rotor spin |
| `ProceduralTerrain.cs` | fBm terrain |
| `SceneBootstrap.cs` | Wires everything at runtime |

## Visual Style

Low-poly primitives, olive drab, flat materials. Matches the Tiny Combat Arena / A-10 Attack! direction.

## Original

`helicopter_sim.html` remains as the browser reference.
