# OH-58D Kiowa Warrior Simulator — Unity Port

Browser prototype ported to Unity. FADEC engine model, procedural terrain, and instrument hooks.

## Quick Start

1. Open this folder in **Unity 2021.3 LTS** or newer (3D template).
2. Create a new empty scene.
3. Create an empty GameObject named `Bootstrap` and attach `SceneBootstrap.cs`.
4. Press Play.

Controls:
- **WASD** — Cyclic
- **Q / E** — Pedals (yaw)
- **Shift / Ctrl** — Collective
- **Esc** — Pause (add your own)

## Scripts

| Script | Purpose |
|--------|---------|
| `FadecController.cs` | Engine model: Nr governing, TGT/TRQ limiting |
| `HelicopterController.cs` | Flight dynamics, lift, VRS, ground effect |
| `InputManager.cs` | Keyboard → collective / cyclic / pedals |
| `InstrumentPanel.cs` | Drives UI bars and text from FADEC state |
| `ProceduralTerrain.cs` | fBm terrain mesh |
| `SceneBootstrap.cs` | Creates heli + terrain + camera follow at runtime |

## Next Steps

- Replace the cube body with a proper low-poly OH-58D model.
- Build a Canvas instrument panel and wire `InstrumentPanel` Image/Text fields.
- Add weapons loadouts and firing.
- Enforce Tiny Combat Arena visual style (flat shading, limited materials, no AA).

## Original Browser Version

See `helicopter_sim.html` in the repo root for the original Three.js prototype.
