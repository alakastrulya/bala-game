Bala Game

A little boy from a Kazakh auyl runs and jumps through his childhood, collects candy to stay alive and fights his worst enemies: doctors, broccoli and diapers.
Genre: platform 2D
Platform: Android and iOS
Orientation: landscape only
2D: hand drawn pixel sprites (Pixilart)
Core loop
Run and jump through the level, then collect candy and coins, after that beat enemies and the boss and unlock the next level (back to run).
Candy is the hero's HP (3 candies), so collecting it keeps the run going.
Controls
Button	Place on screen	What it does
Joystick	Bottom left	move left / right
Jump	Bottom right	jump
Fire	Bottom right, next to Jump	throw an asyk at enemies
Pause	Top right	open the pause menu, time stops

Keyboard for testing on a computer: A/D or arrows to move, W or Space to jump, X to fire, Esc to pause.

Team: solo until week 14, Aisha Issabayeva, all roles.

## Sound and music: sources and licenses

All sound effects and both music tracks are **my own work**. They were generated from scratch with code (sine, square and saw waves, noise, filters and envelopes), with no samples or recordings from other people. The generator is in the repository: `Assets/Tools/make_sounds.py` (written with an AI agent's help, see DECISIONS.md). Run `python make_sounds.py` to make all files again.

License: own work, free to use in this project (CC0). No third-party audio is used in the game.

| File (Assets/Audio/...) | What it is | Source | License |
|---|---|---|---|
| Music/music_menu.wav | menu music, dombra and sybyzgy style loop | generated, make_sounds.py `music_menu()` | own work, CC0 |
| Music/music_level.wav | level music loop | generated, `music_level()` | own work, CC0 |
| SFX/jump_1.wav, jump_2.wav | jump (2 variants) | generated, `sfx_jump()` | own work, CC0 |
| SFX/shoot_1.wav, shoot_2.wav | throwing an asyk (2 variants) | generated, `sfx_shoot()` | own work, CC0 |
| SFX/coin_1.wav, coin_2.wav | coin / candy pickup (2 variants) | generated, `sfx_coin()` | own work, CC0 |
| SFX/heal.wav | heal pickup | generated, `sfx_heal()` | own work, CC0 |
| SFX/player_hurt_1.wav, player_hurt_2.wav | player takes damage | generated, `sfx_player_hurt()` | own work, CC0 |
| SFX/enemy_hit_1-3.wav | enemy is hit (3 variants) | generated, `sfx_enemy_hit()` | own work, CC0 |
| SFX/enemy_death.wav | enemy dies | generated, `sfx_enemy_death()` | own work, CC0 |
| SFX/fox_windup.wav | fox attack wind-up | generated, `sfx_fox_windup()` | own work, CC0 |
| SFX/goose_windup.wav | goose attack wind-up | generated, `sfx_goose_windup()` | own work, CC0 |
| SFX/mouse_windup.wav | mouse attack wind-up | generated, `sfx_mouse_windup()` | own work, CC0 |
| SFX/boss_windup.wav, boss_shoot.wav, boss_hit.wav | doctor boss: wind-up, shot, hit | generated, `sfx_boss_*()` | own work, CC0 |
| SFX/explosion.wav | hazard explosion | generated, `sfx_explosion()` | own work, CC0 |
| SFX/ui_click.wav | UI button click | generated, `sfx_ui_click()` | own work, CC0 |
| SFX/level_complete.wav | level complete | generated, `sfx_level_complete()` | own work, CC0 |
| SFX/win.wav | game won | generated, `sfx_win()` | own work, CC0 |
| SFX/lose.wav | game over | generated, `sfx_lose()` | own work, CC0 |

The mixer is `Assets/Audio/GameMix.mixer` (Master -> Music (-> Tracks), SFX, UI; snapshots Normal and Paused: Tracks -8 dB with a lowpass).

