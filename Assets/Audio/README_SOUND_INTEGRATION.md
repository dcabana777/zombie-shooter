# ZombieShooter Audio Pack — Original Synthesized SFX

This archive contains 24 original, programmatically synthesized WAV files for your Unity project. No third-party recordings or copyrighted music were used.

## Install
Copy the `Assets/Audio` folder into the root of your Unity project's `Assets` folder. Unity will import the WAV files automatically. Preserve any `.meta` files already in the project.

## Audio format
44,100 Hz, 16-bit PCM WAV. Mono audio; suitable for Unity 2D or spatial 3D AudioSources. All tracks peak around -2 dBFS. Unity may compress on import for game size.

## Hookup guide
* Weapon: call `AudioSource.PlayOneShot(Gun_Fire)` when `PlayerShoot.Shoot()` actually fires. Reload sound when its coroutine starts; empty click only when a fire input is rejected because magazine is empty. Don't trigger sounds every rendered frame.
* Zombies: attach spatial AudioSources to zombie prefabs; one-shots for hurt, attack and death. Play idle sounds randomly rather than looping identically for every zombie.
* Boss: trigger `Bruiser_GroundSmash` when the boss swings; its main impact peaks about **0.82 seconds into the file**. Prefer an animation event precisely at impact or trim the lead-in to align; avoid double-triggering.
* Player: footstep audio at gait events; damage and death through `PlayerHealth`; ammo pickup after successful collection.
* UI: AudioSources in non-spatial (2D) mode; level-up, upgrade and game-over triggered by corresponding game events.
* Music/ambience: import with Loop enabled (and optionally load as compressed streaming for longer tracks); turn off Play On Awake where appropriate and start in the right scenes.

## Compatibility note
Your current main GitHub branch contains a separate enemy gameplay system (`ZombieStats`, `ZombieMeleeAttack`, `ZombieAnimatorBridge`) from the locally built prototype boss using `ZombieChaseAI`. Wire SFX to the final merged gameplay components, not only the temporary test scene.

## Quality & production status
These are **synthetic first-pass effects**, not professional field recordings or actor-performed zombie voices. Review in Unity on headphones; remix/replace any whose timbre is not suitable. The provided music is minimalist synth, not an orchestral soundtrack. You can use these as a complete functional first pass for the course demo.

See `SOUND_MANIFEST.csv` for file names, lengths, trigger suggestions and loop labels.
