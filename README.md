
# Dead Perspective — ZombieShooter

## CS 583 — Final Group Game Project

**Institution:** San Diego State University  
**Semester:** Fall 2026  
**Game Engine:** Unity 6.5 (6000.5.9f1)

## 1. Game Description

Dead Perspective is a 3D zombie survival shooter that allows players to switch between top-down and first-person perspectives in real time.

Players fight increasingly challenging zombies, earn experience, unlock weapons, select upgrades, and defeat bosses to progress between different environments. The game also features an interactive title screen with animated characters and live zombie spawning.

## 2. Gameplay Features

- Top-down and first-person gameplay.
- Automatic rifle, shotgun, and sniper rifle.
- Aiming down sights (ADS) and weapon-specific crosshairs.
- Multiple zombie variants and boss encounters.
- Dynamic enemy spawning and progressive difficulty.
- Experience, weapon unlocking, and player upgrades.
- Health, ammunition, and loot systems.
- Background music, spatial audio, and sound effects.
- Boss-based map progression with persistent player upgrades.
- Interactive title screen, options, pause, and game-over menus.

## 3. Playable Maps

| Map | Description |
|---|---|
| Industrial | Industrial environment with buildings, obstacles, and open combat areas. |
| Arena | Arena designed for zombie survival encounters. |
| The Lab | Laboratory environment featuring interconnected rooms and corridors. |

Players progress between maps by defeating bosses while retaining their health, weapons, experience, and upgrades.

## 4. Game Controls

| Input | Action |
|---|---|
| W, A, S, D | Move |
| Mouse | Aim / Look around |
| Left Mouse Button | Shoot |
| Right Mouse Button | Aim down sights in first-person mode |
| R | Reload |
| 1, 2, 3 | Switch between unlocked weapons |
| V | Switch camera perspectives |
| Escape | Pause or resume |

## 5. Team Members and Contributions

### Joaquin — Player and Weapons

- Developed player movement, mouse aiming, and a smooth top-down camera system.
- Implemented three weapons with individual fire rates, ammunition, reloading, and projectile behaviors.
- Developed first-person camera switching, aiming down sights, dynamic crosshairs, and a sniper scope.
- Integrated the player model, idle and running animations, upper-body animation masking, and hand IK.
- Created reusable player, weapon, projectile, and ammunition pickup prefabs.
- Implemented bullet tracers, muzzle flashes, and weapon alignment improvements.
- Tested combat mechanics across both camera perspectives.

### Isaiah Cortez — Zombie AI and Spawning

- Developed zombie artificial intelligence and player-tracking behavior using Unity NavMesh.
- Implemented enemy chasing, obstacle avoidance, and melee attacks.
- Developed zombie health, damage, attack timing, and configurable combat statistics.
- Created reusable enemy and spawn point prefabs.
- Implemented the original spawning system with configurable spawn intervals and enemy population limits.
- Tested enemy navigation, combat behavior, and spawning functionality.

### Esteban Naranjo — Zombie Models, Animation, Audio, and Integration

- Developed and configured ZombieRunner and ZombieBruiser character models, materials, textures, and Humanoid rigs.
- Created Animator Controllers with idle, walking, running, attack, and death animation states, including a boss ground-smash animation state.
- Implemented zombie audio for Slow, Runner, Bulky, Boss, and Bruiser variants.
- Improved 21 game sound effects, including weapons, footsteps, zombie vocalizations, environmental audio, and UI sounds.
- Configured audio mixer routing, spatial sound, volume balancing, and overlapping footstep controls.
- Provided an optional library of 83 audio files with source documentation and credits.
- Developed and tested the original playable Lab prototype with a baked NavMesh and seven validated reachable zombie spawn points.
- Resolved Windows asset compatibility issues, performed gameplay testing, and updated project documentation.

### Matthew — Map and Environment

- Designed and developed laboratory environments, including interconnected rooms, hallways, and combat areas.
- Contributed industrial environment assets and preliminary level scenes.
- Imported and configured materials, textures, and environmental props.
- Developed laboratory office spaces, storage areas, obstacles, and visual details.
- Prepared potential zombie spawn locations for gameplay integration.
- Converted imported materials for rendering pipeline compatibility and experimented with environmental lighting.
- Prepared the laboratory environment for final gameplay integration.

### Deryn Cabana — UI, Menus, Progression, and Integration

- Developed the interactive 3D title screen with live zombie spawning, main menu, options menu, pause menu, and game-over screen.
- Implemented gameplay UI displaying health, ammunition, experience, and player progression.
- Developed experience points, leveling, weapon unlocking, and upgrade selection systems.
- Implemented progressive enemy difficulty, expanded spawning behavior, and boss encounters.
- Integrated player combat, zombie AI, animations, damage, experience rewards, and loot systems.
- Developed persistent gameplay state and boss-based map progression.
- Completed the final Lab integration and connected all three playable environments.
- Coordinated gameplay integration, bug fixes, balancing, and final project improvements.

## 6. Technologies

- Unity 6.5 and C#
- Universal Render Pipeline (URP)
- Unity Input System
- NavMesh and AI Navigation
- Animator and Animation Rigging
- Unity Audio Mixer
- Particle Systems
- Git and GitHub

## 7. How to Run the Game

1. Clone or download the GitHub repository.
2. Open the project through Unity Hub using Unity 6000.5.9f1.
3. Allow Unity to import the project assets.
4. Open Assets/Scenes/TitleScreen.unity.
5. Enter Play Mode and select Play.

Git LFS should be installed and initialized when cloning the repository to ensure large tracked assets are downloaded correctly.

## 8. Future Improvements

- Additional maps, weapons, and enemy variants.
- Further gameplay balancing and optimization.
- Expanded boss mechanics.
- Improved shooting consistency while moving.
- Additional animation, audio, and environmental refinements.

## 9. Conclusion

Dead Perspective demonstrates the successful integration of character animation, artificial intelligence, combat mechanics, environment design, sound design, user interfaces, and player progression into a playable 3D zombie survival game.

The project provided all five team members with practical experience in game development, debugging, system integration, version control, and collaborative software engineering.
