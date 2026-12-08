# Platformer | Movement, traps and combat

A 2D platformer prototype with movement, jumping, hazards and room-based exploration.

**Unity 2022.3.11f1** · **C#** · **Game development prototype**

![Gameplay preview](media/gameplay.png)

## Gameplay

**Gameplay preview** (30-second excerpt; full recording linked below)

https://github.com/user-attachments/assets/5dc71faf-7d1f-41f2-9c2a-f563e03497ff

- [Watch gameplay recording 1](media/gameplay-1.mp4)

The recordings were captured in the Unity Editor.

## Code highlights

- **[Player controller](Assets/Scripts/player%20Scripts/playerMoveScript.cs)** — Uses Rigidbody2D velocity, animation parameters and 2D box casts for movement and ground/wall detection.
- **[Player combat](Assets/Scripts/player%20Scripts/playerAttack.cs)** — Handles the attack interaction alongside projectile and health scripts.
- **[Hazards and rooms](Assets/Scripts/Enemy%20Scripts/ArrowTraps.cs)** — Combines traps and enemy scripts with room and door behaviour.

These links point to the actual implementation, making it easy to explore the mechanics in context.

## Open in Unity

1. Install Unity Hub, Unity **2022.3.11f1**, and [Git LFS](https://git-lfs.com/).
2. Run `git lfs install`, then clone this repository.
3. Add the cloned directory in Unity Hub and allow Unity to import its assets.
4. Open `Assets/Scenes/SampleScene.unity` and press Play.

## Repository layout

- `Assets/` — C# scripts, scenes, prefabs and game assets
- `Packages/` — Unity package configuration
- `ProjectSettings/` — Unity project and build settings
- `media/` — gameplay recording(s) and preview image

## Status and credits

The project is shared as a learning and portfolio prototype; behaviour and full rule coverage have not been independently verified in Unity.
> **Project note:** This is a development prototype. Review third-party asset licenses and verify individual contributions before reuse or attribution.

