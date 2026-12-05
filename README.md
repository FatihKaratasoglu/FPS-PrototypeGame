# FPS/TPS Prototype Game

A PC-focused FPS/TPS game prototype developed in Unity 6 and C#, focusing on character locomotion, animation systems, camera mechanics and responsive player controls.

## Implemented Features

### Player Movement
- 8-directional walking, running, sprinting and crouching
- CharacterController-based movement
- Jumping and gravity system
- Crouch obstacle detection
- Smooth movement animation transitions

### Camera System
- First-person and third-person perspectives
- Smooth camera switching
- Mouse-based camera controls
- Third-person camera collision detection
- Smooth crouching camera transitions

### Animation System
- 2D directional blend trees
- Humanoid animation retargeting
- Jump, fall and landing animations
- Standing and crouching turn-in-place animations
- Independent character and camera rotation

### Weapon Integration
- Initial rifle attachment to the character's hand bone
- Foundation for future weapon and combat systems

## Controls

| Input | Action |
|---|---|
| WASD | Movement |
| Mouse | Look |
| Left Alt | Walk |
| Left Shift | Sprint |
| Left Ctrl | Crouch |
| Space | Jump |
| V | Switch FPS/TPS camera |

## Technologies

- Unity 6 LTS
- C#
- Universal Render Pipeline (URP)
- Unity Input System
- Unity Animator
- CharacterController
- Git & GitHub
- Git LFS
- Visual Studio

## Project Structure

- `Assets/Scripts/Player/` — Player movement and camera systems
- `Assets/Animations/` — Animator Controller
- `Assets/Input/` — Input System configuration
- `Assets/Scenes/` — Game scenes
- `Assets/Settings/` — Rendering configuration
- `Packages/` — Project dependencies
- `ProjectSettings/` — Unity project configuration

## Development Roadmap

- [x] Player locomotion
- [x] FPS/TPS camera system
- [x] Jumping and crouching
- [x] Directional animation blend trees
- [x] Turn-in-place system
- [x] Initial weapon attachment
- [ ] Weapon inverse kinematics (IK)
- [ ] Aim Down Sights (ADS)
- [ ] Shooting mechanics
- [ ] Reload system
- [ ] Weapon recoil
- [ ] Ammunition management
- [ ] Health and damage system
- [ ] Enemy AI

## Third-Party Assets

This public repository focuses on the project's source code, gameplay systems and technical implementation.

Third-party character models, weapon models and animation source files are excluded pending redistribution license verification. Consequently, the public repository is not a complete standalone playable project.

## Project Status

Work in progress — Gameplay programming and technical portfolio project.

## Developer

Fatih Mehmet Karataşoğlu