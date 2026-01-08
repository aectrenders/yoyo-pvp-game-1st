# Yoyo PVP Game

A 2D arena combat game where players wield a **yoyo tethered to their cursor** as their only weapon. Built with Unity.

## Features (MVP)

- **Player Movement**: WASD controls with smooth physics
- **Yoyo Combat**:
  - **Spike Attack** (Left Click): Quick attack dealing damage at peak extension
  - **Charge Attack** (Hold Left Click): Longer charge = more damage
  - **Parry** (Right Click): Timing-based deflection of enemy projectiles
- **Physics-Based Yoyo**: Spring physics tethering with max distance constraint
- **Wave-Based Enemies**: Basic enemies with lunge attacks
- **Arena**: Enclosed arena with walls

## Getting Started

### Requirements

- Unity 2022.3 LTS (or later)
- Windows/Mac/Linux

### Setup

1. Clone this repository
2. Open the project in Unity Hub
3. Open `Assets/Scenes/Arena.unity`
4. **Quick Setup**:
   - Create an empty GameObject
   - Add the `SceneSetup` component
   - Right-click the component → "Setup Complete Scene"
5. Press Play!

## Controls

| Input | Action |
|-------|--------|
| WASD / Arrow Keys | Move player |
| Mouse | Aim yoyo |
| Left Click | Spike attack |
| Hold Left Click | Charge attack |
| Right Click | Parry |
| R | Restart (after death) |
| Escape | Quit |

## Project Structure

```
Assets/
├── Scripts/
│   ├── Player/
│   │   ├── PlayerController.cs    # Movement
│   │   └── YoyoController.cs      # Yoyo mechanics
│   ├── Combat/
│   │   └── DamageSystem.cs        # Health & damage
│   ├── Enemy/
│   │   ├── BaseEnemy.cs           # Enemy base class
│   │   └── BasicEnemy.cs          # Simple enemy AI
│   ├── Core/
│   │   ├── GameManager.cs         # Game state
│   │   ├── CameraController.cs    # Camera follow
│   │   └── SceneSetup.cs          # Quick scene setup
│   ├── Environment/
│   │   └── ArenaBoundary.cs       # Arena walls
│   └── UI/
│       └── GameHUD.cs             # Health/wave display
├── Scenes/
│   └── Arena.unity                # Main game scene
└── ...
```

## Future Features (from plan.md)

- [ ] Combo system with skill checks
- [ ] Bouncing mechanics (air momentum)
- [ ] Upgrade/progression system
- [ ] More enemy types (Agile, Heavy)
- [ ] Boss fights
- [ ] Audio feedback
- [ ] Multiplayer

## License

See [LICENSE](LICENSE) file.
