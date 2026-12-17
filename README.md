
# Dead Perspective — ZombieShooter

## CS 583 — Final Group Game Project
**Institution:** San Diego State University  
**Semester:** Fall 2026  
**Game Engine:** Unity 6.5 (6000.5.9f1)

## 1. Game Description

Dead Perspective is a 3D top-down zombie survival shooter developed in Unity. Players fight increasingly challenging zombies, earn experience, unlock weapons, select upgrades, and defeat bosses to progress between different environments.

The project combines player combat, enemy artificial intelligence, character animation, environment design, audio, and user interface systems.

## 2. Gameplay Features

- Player movement, aiming, shooting, and reloading.
- Automatic rifle, shotgun, and sniper rifle.
- Multiple zombie types with different combat behaviors.
- Zombie navigation, chasing, attacks, and spawning.
- Boss encounters and map progression.
- Experience points and player upgrades.
- Health and ammunition management.
- Animated zombie characters.
- Background music, environmental audio, and sound effects.
- Main menu, options menu, pause menu, and game-over screen.

## 3. Playable Maps

| Map | Description |
|---|---|
| Industrial | An industrial environment with buildings, obstacles, and open combat areas. |
| Arena | An arena designed for zombie survival encounters. |
| The Lab | A laboratory environment with interconnected rooms and corridors. |

Players progress between maps by defeating bosses. Player progression is carried across map transitions.

## 4. Game Controls

| Input | Action |
|---|---|
| W, A, S, D | Move |
| Mouse | Aim |
| Left Mouse Button | Shoot |
| R | Reload |
| 1, 2, 3 | Switch between unlocked weapons |
| Escape | Pause or resume the game |

## 5. Team Members and Contributions

### Joaquin — Player and Weapons
- Player Mechanics
  - Implemented WASD movement and mouse-based aiming.
  - Developed a smooth top-down camera-follow system.
  - created a reusable player prefab for integration into the main game.
- Weapon System
  - Developed three unique weapons: automatic rifle, shotgun, and piercing rifle.
  - Implemented weapon switching, fire rates, shotgun pellet spread, and projectile piercing.
  - Developed magazine capacity, reserve ammunition, and reloading mechanics.
  - Implemented ammunition pickups and a configurable enemy loot-drop system.
  - Created reusable weapon and projectile prefabs.
- First-Person Perspective
  - Implemented real-time switching between top-down and first-person perspectives.
  - Developed first-person mouse controls and camera positioning.
  - Implemented aiming down sights (ADS) with adjustable sensitivity and zoom.
  - Created dynamic, weapon-specific crosshairs and a sniper scope overlay.
- Main character Model and Animations
  - Integrated 3D character and weapon models.
  - Implemented idle and running animations using Unity's Animator.
  - Configured upper-body animation masking for consistent weapon handling while moving.
  - Implemented inverse kinematics (IK) for realistic hand positioning and weapon attachment.
- Visual effects and polish
  - Created bullet tracer effects using Unity's Trail Renderer.
  - Developed muzzle flash effects using Unity's Particle System.
  - Improved projectile accuracy and weapon alignment across both camera perspectives.
  - Tested player and weapon functionality alongside the team's enemy and environment systems.

### Isaiah Cortez — Zombie AI and Spawning
- Zombie artificial intelligence.
- Player detection and chasing.
- Enemy navigation and attacks.
- Zombie spawning and enemy behaviors.
- Industrial Map environment and assets
- Arena Layout design

### Esteban Naranjo — Zombie Models, Animation, and Audio
- Zombie character models, materials, and textures.
- Humanoid animation configuration.
- Idle, walking, running, attack, and death animations.
- Animator Controller development.
- Zombie sound effects and footsteps.
- Music and gameplay audio contributions.
- Audio mixer routing and volume balancing.
- Initial playable laboratory integration prototype.
- Gameplay testing and troubleshooting.

### Matthew — Map and Environment
- Environment design and development.
- laboratory environment assets.
- Map layout, materials, and obstacles.

### Deryn Cabana — UI, Menus, and Integration
- Main menu and options menu.
- Gameplay user interface.
- Player health and progression systems.
- Upgrade and game-state management.
- Final laboratory integration and map progression.
- Integration of gameplay systems and final improvements.

## 6. How to Run the Game

1. Clone or download the GitHub repository.
2. Open the project through Unity Hub.
3. Use Unity version 6000.5.9f1.
4. Allow Unity to import the project assets.
5. Open Assets/Scenes/TitleScreen.unity.
6. Enter Play Mode and select Play from the main menu.

## 7. Development and Collaboration

The team used GitHub feature branches, commits, pull requests, and merges to develop and integrate individual contributions into the main project.

## 8. Future Improvements

- Additional maps, weapons, and enemy variations.
- Further gameplay and difficulty balancing.
- Animation and audio refinement.
- Performance optimization and additional playtesting.

## 9. Conclusion

Dead Perspective demonstrates the integration of multiple game development systems into a playable 3D zombie survival experience. The final project combines the individual contributions of all five team members.
