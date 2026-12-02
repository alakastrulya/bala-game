# Week 10 - Three Types of Enemies
2026-11-10  Asked an agent to help me resolve issues with `EnemyBase`.
The agent created a "doctor-shooter" character; I replaced it with a field mouse carrying seeds, fitting the steppe theme.
2026-11-11  The fox would chase the player but wouldn't bite—the attack range of 1.2 was smaller than the size of the colliders. I increased the attack range to 2 and bumped the fox's mass from 1 to 20 so the player couldn't push it around.
2026-11-11  The mouse couldn't see me when I was to its left; in its "Idle" state, it was always facing right. I added a rotation mechanic that triggers every 2 seconds (`lookTime`).
2026-11-12  The fox was running in place, and an error kept appearing: the ground-check rays were configured for the old sprite, and the collider was getting stuck at the seams between ground segments. I updated the rays to match the collider's dimensions, switched from a `Box Collider` to a `Capsule Collider`, and applied a frictionless physics material.
# Playtest
2026-11-12  Playtest on mobile: Konstantin took 1 attempt, Rashidin took 2–3 attempts. The joystick was too small, and both the goose and the mouse were too light—they could dodge with ease.
2026-11-12  Increased joystick size from 0.8 to 1.7 (doubled in scale) because it was difficult to hit with a finger on an Android phone.
2026-11-12  Adjusted the goose’s "wind-up" time from 0.7 to 0.5 and the mouse’s "aim" time from 0.6 to 0.4 to make the enemies more dangerous.

# Week 11 - Data and Saves

2026-11-17 I asked for an explanation on how to move all numerical balance parameters into ScriptableObjects. Originally, there was one large class for all stats; I broke it down into an abstract `EnemyStats` class with specific implementations for the fox, mouse, and goose. I also added separate classes for the player, items, and bosses, so that each asset now contains only the fields relevant to it.

2026-11-18 The game would always launch on Level 3; the issue was that the `GameSession.LevelIndex` variable was static. I couldn't figure out what was wrong even after debugging, so I asked for help in the chat.

2026-11-18 A `NullReference` error occurred when selecting a level: the `LevelCatalog` object was located in a folder named "Resources 1," which caused the `Resources.Load` method to return `null`. I moved it into the "Resources" folder.

# Week 12 - Sound

2026-11-23 I checked where my old sounds came from. The music (Adai) and the win fanfare were taken from YouTube with no license, so I could not list them in the README. I replaced all music and sound effects others, synthesized online: dombra and sybyzgy-style music.

# Week 13 - Juice Pass

2026-12-01 In my HitFlash Shader Graph I first connected the white Color to Lerp A and the sprite to B, so the enemy was white all the time and normal on a hit. Swapped A and B. The flash uses a MaterialPropertyBlock, not a new Material on every hit.

2026-12-01 The Sprite Unlit graph ignored the Sprite Renderer colour, so dying enemies no longer faded out. Added a Vertex Color node (Multiply with the texture, alpha through Split).

2026-11-25 I accidentally deleted the Data folder in the Project window, and Cmd+Z did not bring it back. I restored it from the Trash, together with the .meta files, so all references in the scenes stayed.
