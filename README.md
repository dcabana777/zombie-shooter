
# Dead Perspective — ZombieShooter

## CS 583 — Final Group Game Project

**Institution:** San Diego State University  
**Semester:** Fall 2026  
**Game Engine:** Unity 6.5 (6000.5.9f1)

## 1. Game Description

Dead Perspective is a 3D zombie survival shooter developed in Unity featuring both top-down and first-person perspectives. Players can switch between camera perspectives in real time while fighting increasingly challenging zombies, earning experience, unlocking weapons, selecting upgrades, and defeating bosses to progress between different environments.

The game features an interactive main menu with a real-time 3D environment, animated characters, and dynamic zombie spawning.

The project combines player combat, enemy artificial intelligence, character animation, environment design, audio, player progression, and user interface systems to create an engaging zombie survival experience.

## 2. Gameplay Features

- Interactive main menu with a live 3D environment and dynamic zombie spawning.
- Real-time switching between top-down and first-person perspectives.
- Player movement, aiming, shooting, and reloading.
- Automatic rifle, shotgun, and sniper rifle.
- Aiming down sights (ADS) with adjustable sensitivity and zoom.
- Weapon-specific crosshairs and sniper scope overlay.
- Multiple zombie types with different combat behaviors.
- Zombie navigation, chasing, attacks, and spawning.
- Progressive enemy difficulty and boss encounters.
- Experience points and player upgrades.
- Health and ammunition management.
- Animated zombie characters.
- Background music, environmental audio, and sound effects.
- Three playable environments.
- Boss-based map progression.
- Persistent player progression between maps.
- Options menu, pause menu, and game-over screen.

## 3. Playable Maps

| Map | Description |
|---|---|
| Industrial | An industrial environment with buildings, obstacles, and open combat areas. |
| Arena | An arena designed for zombie survival encounters. |
| The Lab | A laboratory environment with interconnected rooms, corridors, and combat areas. |

The game randomly selects a starting environment. Players progress between maps by defeating bosses, receiving special upgrades, and transitioning to another environment.

Player health, weapons, upgrades, experience, and difficulty progression are carried across map transitions.

## 4. Game Controls

| Input | Action |
|---|---|
| W, A, S, D | Move |
| Mouse | Aim / Look around |
| Left Mouse Button | Shoot |
| Right Mouse Button | Aim down sights (first-person mode) |
| R | Reload |
| 1, 2, 3 | Switch between unlocked weapons |
| V | Switch between top-down and first-person perspectives |
| Escape | Pause or resume the game |

## 5. Team Members and Contributions

### Joaquin — Player and Weapons

- Player Mechanics
  - Implemented WASD movement and mouse-based aiming.
  - Developed a smooth top-down camera-follow system.
  - Created a reusable player prefab for integration into the main game.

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

- Main Character Model and Animations
  - Integrated 3D character and weapon models.
  - Implemented idle and running animations using Unity's Animator.
  - Configured upper-body animation masking for consistent weapon handling while moving.
  - Implemented inverse kinematics (IK) for realistic hand positioning and weapon attachment.

- Visual Effects and Polish
  - Created bullet tracer effects using Unity's Trail Renderer.
  - Developed muzzle flash effects using Unity's Particle System.
  - Improved projectile accuracy and weapon alignment across both camera perspectives.
  - Tested player and weapon functionality alongside the team's enemy and environment systems.

### Isaiah Cortez — Zombie AI and Spawning

- Enemy Artificial Intelligence
  - Developed the initial zombie pathfinding and player-tracking systems.
  - Implemented navigation around environmental obstacles using Unity's NavMesh system.
  - Configured enemies to pursue the player dynamically.
  - Developed reusable enemy prefabs with replaceable character models.

- Zombie Combat Mechanics
  - Implemented zombie melee attack functionality.
  - Developed configurable attack range, damage, and attack timing.
  - Implemented zombie health and damage handling.
  - Established enemy combat components for integration with the player and weapon systems.

- Spawning System
  - Developed the original SpawnManager and SpawnPoint scripts.
  - Created reusable spawn point prefabs.
  - Implemented configurable spawn intervals and maximum active enemy limits.
  - Supported randomized and sequential spawn point selection in the initial spawning system.
  - Provided documentation for configuring enemy spawning in gameplay scenes.

- Environment and Testing
  - Created preliminary structures and obstacles for testing enemy navigation.
  - Tested zombie movement, obstacle avoidance, and player pursuit.
  - Contributed the foundational enemy AI and combat components used by the integrated gameplay systems.

### Esteban Naranjo — Zombie Models, Animation, Audio, and Integration

- Zombie Character Development
  - Created and configured reusable 3D zombie character assets.
  - Developed the ZombieRunner model and its associated materials and textures.
  - Prepared the ZombieBruiser boss model with Humanoid rigging and animation states.
  - Restored the original Bruiser textures and materials without modifying existing gameplay components.
  - Configured reusable animated character prefabs for integration with enemy AI.

- Animation and Character Rigging
  - Imported, configured, and retargeted Humanoid animations in Unity.
  - Developed idle, walking, running, attack, and death animation states.
  - Created Animator Controllers and configured animation parameters and transitions.
  - Developed an additional ground-smash animation state for the ZombieBruiser boss.
  - Created Unity Editor utilities to support animation and prefab configuration.
  - Tested zombie movement, attack animations, damage responses, and death animations.

- Zombie Audio Integration
  - Configured audio for Slow, Runner, Bulky, Boss, and Bruiser zombie variants.
  - Integrated zombie footsteps, growls, attack sounds, and death sounds.
  - Improved running audio with realistic continuous footstep recordings.
  - Implemented randomized playback timing and limited overlapping zombie footstep sounds.
  - Configured spatial audio for zombie sound sources.

- Game Audio and Sound Design
  - Contributed sound effects for weapons, player movement, UI, zombies, bosses, and environmental interactions.
  - Updated 21 existing sound effects to improve gameplay immersion.
  - Improved weapon firing, reload, empty magazine, and bullet impact sounds.
  - Replaced player footstep audio with realistic concrete boot recordings.
  - Contributed music and environmental ambience assets.
  - Provided an additional optional audio library containing 83 WAV files.
  - Included audio source documentation, credits, and licensing information.

- Audio Mixer and Technical Integration
  - Configured the Unity master audio mixer and audio categories for different gameplay systems.
  - Balanced music, environmental ambience, zombie sounds, and other audio levels.
  - Restored audio mixer routing in the Industrial and Arena scenes.
  - Connected zombie audio sources to their appropriate mixer groups.
  - Resolved Windows asset-path compatibility issues while preserving Unity metadata and asset references.

- Laboratory Integration Prototype
  - Developed an initial playable version of the laboratory environment.
  - Integrated the player, gameplay UI, camera, audio, and enemy spawning systems.
  - Generated a NavMesh and configured seven validated reachable zombie spawn points.
  - Registered the prototype with the existing map rotation system.
  - Successfully playtested the prototype before it was superseded by the final laboratory integration.

- Gameplay Testing and Collaboration
  - Tested zombie animations and audio playback in Unity.
  - Identified and addressed audio overlap, volume imbalance, and asset configuration issues.
  - Contributed multiple feature branches, pull requests, and integration fixes.
  - Updated final project documentation and gameplay instructions.

### Matthew — Map and Environment

- Environment Design
  - Researched and imported environment assets suitable for the game's survival setting.
  - Contributed industrial environment assets and preliminary level scenes.
  - Developed the laboratory environment layout using interconnected rooms and hallways.
  - Designed dedicated combat areas and a room intended for boss encounters.

- Laboratory Level Development
  - Designed the laboratory's main room, branching corridors, office spaces, storage areas, and escape routes.
  - Organized the environment layout to support player movement and zombie encounters.
  - Created and positioned structural elements, environmental obstacles, and decorative objects.
  - Added placeholder objects identifying potential zombie spawn locations for gameplay integration.

- Materials and Environmental Assets
  - Imported materials, textures, and environmental prop collections.
  - Configured laboratory floor and wall materials.
  - Added industrial tanks, office props, and other environmental details.
  - Converted imported asset materials for compatibility with the project's rendering pipeline.
  - Experimented with lighting and spotlight placement to improve atmosphere.

- Map Preparation and Collaboration
  - Developed preliminary Industrial and Lab test scenes.
  - Refined the laboratory environment through multiple iterations.
  - Completed and submitted the laboratory's visual environment for final gameplay integration.
  - Coordinated environment development with player, enemy navigation, and integration systems.

### Deryn Cabana — UI, Menus, Progression, and Integration

- User Interface and Menus
  - Developed the main title screen and gameplay menu systems.
  - Implemented the pause menu and game-over screen.
  - Developed the gameplay HUD for player health, ammunition, weapons, experience, and levels.
  - Implemented upgrade selection interfaces.
  - Added an options menu with audio volume and mouse sensitivity settings.

- Interactive Title Screen
  - Developed a dynamic 3D title screen featuring animated characters and live zombie spawning behind the main menu.
  - Implemented a dedicated title-screen zombie spawning system.
  - Configured spawn intervals, randomized spawn locations, and enemy population limits.
  - Added title-screen character behavior and death handling.
  - Integrated the interactive environment with the Play, Options, and Quit buttons.

- Player Progression
  - Implemented experience points earned through zombie kills.
  - Developed player leveling and upgrade selection systems.
  - Integrated weapon unlocking through player progression.
  - Implemented standard and special gameplay upgrades.
  - Developed final scoring based on accumulated experience points.

- Enemy Difficulty and Boss Encounters
  - Implemented progressive zombie difficulty scaling.
  - Configured increasing enemy health, damage, movement speed, and attack speed.
  - Expanded the original spawning system to support increasing enemy populations and group encounters.
  - Integrated different zombie variants and boss encounters into the gameplay progression system.
  - Implemented special upgrade rewards following boss defeats.

- Gameplay Systems Integration
  - Integrated independently developed player, weapon, enemy, animation, and environment systems.
  - Connected zombie movement, attack, and death behavior to character animations.
  - Integrated player health, zombie melee damage, and projectile damage.
  - Connected enemy death events with experience rewards and loot drops.
  - Resolved gameplay integration issues involving enemy combat and cleanup.

- Map Progression and Final Integration
  - Developed the RunManager system to manage persistent gameplay state.
  - Implemented randomized starting map selection and map rotation.
  - Integrated boss-triggered transitions between playable environments.
  - Preserved player health, experience, upgrades, weapons, and difficulty across scene transitions.
  - Completed the final laboratory gameplay integration.
  - Connected the Industrial, Arena, and Lab environments to the final game flow.

- Project Coordination and Final Polish
  - Managed the integration and merging of team feature branches.
  - Integrated shared audio assets and environmental updates.
  - Addressed gameplay bugs and balance issues.
  - Updated the title screen with the final game name, Dead Perspective.
  - Coordinated final improvements and preparation for project submission.

## 6. Technologies and Tools

- Unity 6.5
- C#
- Universal Render Pipeline (URP)
- Unity Input System
- Unity NavMesh and AI Navigation
- Unity Animator and Humanoid Rigging
- Unity Animation Rigging
- Unity Audio Mixer
- Unity Particle System and Trail Renderer
- Git and GitHub

## 7. How to Run the Game

1. Clone or download the GitHub repository.
2. Open the project through Unity Hub.
3. Use Unity version 6000.5.9f1.
4. Allow Unity to import the project assets.
5. Open Assets/Scenes/TitleScreen.unity.
6. Enter Play Mode.
7. Select Play from the main menu.

If cloning the repository, ensure Git LFS is installed and initialized so that large tracked assets are downloaded correctly.

Repository:

https://github.com/dcabana777/zombie-shooter

## 8. Development and Collaboration

The team used GitHub feature branches, commits, pull requests, and merges to develop and integrate individual contributions into the main project.

Development was divided into five major areas:

- Player mechanics and weapons.
- Zombie artificial intelligence and spawning.
- Zombie models, animation, and audio.
- Map and environment development.
- User interface, progression, and gameplay integration.

Each team member contributed specialized systems that were combined into the final playable game.

## 9. Future Improvements

- Additional maps, weapons, and enemy variations.
- Further gameplay and difficulty balancing.
- Expanded boss mechanics.
- Animation and audio refinement.
- Additional environmental detail and lighting improvements.
- Improved shooting consistency while moving.
- Performance optimization and additional playtesting.

## 10. Conclusion

Dead Perspective demonstrates the integration of multiple game development systems into a playable 3D zombie survival experience featuring both top-down and first-person gameplay.

The final project combines character development, animation, artificial intelligence, combat mechanics, environment design, sound design, interactive menus, and progression systems through the collaborative contributions of all five team members.

The project provided practical experience in Unity development, C# programming, game system integration, asset management, debugging, version control, and collaborative software engineering.
