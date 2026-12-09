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


## Weeks 14-15 - Release Sprint

2026-12-02 Asked an agent for an AdMob manager and checked the order of calls against the lecture: first the UMP consent update/form, and MobileAds.Initialize runs only when ConsentInformation.CanRequestAds() is true. No ad request can happen before consent. Consent from the last session is reused, so a returning player sees the menu banner without waiting.

2026-12-02 Only Google's test ad unit IDs are in the code (separate Android and iOS IDs). Real IDs would go in only for a real release, never while testing, and I never tap live ads myself.

2026-12-02 The reward for the rewarded ad is a costume (red, green or purple chapan), not coins or lives, so ads never make the game easier. The costume is unlocked only inside the Show(reward => ...) callback; closing the video early gives nothing. A progress reset keeps costumes, because they were earned by watching ads.

2026-12-02 The interstitial is shown only in WinMenu.NextLevel, between two levels, never during play or on Restart. At most once every 180 s, counted from the last full-screen ad (rewarded too) and from game start. A double tap on Next could start two ads - a "leaving" flag stops that.

2026-12-02 The banner exists only in the Main Menu scene. AdsManager destroys it on every scene load that is not the menu, so it can never cover the game buttons.

2026-12-03 Pooling: one UnityEngine.Pool.ObjectPool per prefab (Pool.Spawn / Pool.Despawn) for asyks, seeds, syringes, falling items, warning marks and all particles. Problem: pooled hazards came back already "exploded" with a frozen Rigidbody. Hazard.OnEnable now resets the collider, physics, constraints, Animator and CancelInvoke (the bomb fuse). Seeds and syringes got Launch(speed) because Start runs only once in an object's life.

2026-12-03 A pooled object returned early (bullet hits the fox) still had its 3-second Destroy timer running in the old version. Despawn with a delay is now a coroutine on the object, and SetActive(false) stops it, so an old timer can never send a reused bullet back.

2026-12-07 Measured pooling with a switch (Tools > Release > Pooling OFF) and a 15 s auto-fire test (GcBenchmark) in Physics Game 3. 2026-12-09 re-measured in the Editor, same scene, same spot, player not dying during the test (the first try was not fair: the player died in the middle and the level reload added extra objects and garbage, so I re-ran it):
  - before (pooling OFF): 726 frames, 45 objects instantiated, GC Alloc 71 873.8 KB total, 101 376 B/frame average, biggest frame 326 109 B; a shooting frame in the Profiler: PlayerLoop 11.8 KB, all of it in UpdateScene (scripts) - profiler_before.png, profiler_before_console.png
  - after (pooling ON): 722 frames, 24 objects instantiated (-47%), GC Alloc 64 397.9 KB total (-10%), 91 334 B/frame average (-10%), biggest frame 274 274 B (-16%); a peak shooting frame in the Profiler: PlayerLoop 0.9 KB, all in UpdateScene (before: 11.8 KB, about 13x less) - profiler_after.png, profiler_after_console.png
  - Why the average drops only ~10%: in the Editor the GC Alloc counter also counts the Editor itself (EditorLoop, inspector, profiler): the Memory graph shows ~50 KB in a shooting frame, but the game part (PlayerLoop) is only 0.9 KB. The number pooling really removes is Instantiate/Destroy calls: 45 -> 24. The 24 left are the first copies the pool creates (warm-up) plus objects that are not pooled; after that bullets and hit effects are only reused.
  - FPS on real phones (release build, FPS counter on screen, clips filmed by friends): phone 1 Samsung Galaxy S25 Ultra - stable 60 FPS (the cap, targetFrameRate 60); phone 2 Redmi Note 12S - 58-60 FPS in the mountains and the yurt, lowest about 45 FPS on the steppe level and the boss fight (many grass sprites, animals, particles and enemies at once). Both stay above the 30 FPS target.
  - 2026-12-09 Profiler on a real device: development build (Development Build + Autoconnect Profiler) on my iPhone, Profiler connected over USB (target 'localhost', console shows iPhonePlayer). Frames stay around 16 ms = 60 FPS while playing; memory ~345 MB instead of ~4.7 GB in the Editor, and there is no EditorLoop, so these are the real phone numbers - docs/proofs/profiler_phone.png. The release AAB/APK are built without these options.
  - iOS problem: the first iPhone build crashed on start with 'Google Mobile Ads SDK was initialized without an application ID'. Reason: Unity crashed at the end of the iOS build (XcodeHelper.CloseTargetProjectOnXcode) because Xcode was open, so the post-build step that writes GADApplicationIdentifier into Info.plist never ran. Fix: close Xcode before building, and Assets/Editor/IosAdMobPlistFix.cs adds the test app ID after every iOS build if it is missing.


### Where the agent was wrong (weeks 14-15) and what I changed

2026-12-09 Asked the agent to explain my code for the defense. It named the wrong scripts: it said shooting is in Player2D (it is Shooter.cs, and the damage comes from PlayerStats) and that the fox wind-up has 3 sound clips (it has 1). I checked each script myself before writing my notes.

2026-12-09 Asked the agent how to take the Profiler "before" screenshot. Its first instructions gave only the CPU overview without GC Alloc, and in my first run the player died, so the level reload added garbage. I added the Memory module, picked a real shooting frame and re-ran the test without dying.

2026-12-09 The agent's earlier note here said the Editor shows ~155 KB per frame in both cases and left blanks for phone numbers. I replaced it with my own measured numbers and the two phones my friends tested on.

2026-12-09 The agent told me to rebuild the iOS project with Replace while Xcode was still open. Unity crashed every time (Editor.log: XcodeHelper.CloseTargetProjectOnXcode), and that is also why the iPhone build had no AdMob app ID. Now I close Xcode before building, and a post-build script checks the ID.

2026-12-07 My "MUSIC" label in the Settings prefab was five separate letter sprites, so the localization swapped only the first letter and the words overlapped. Replaced the letters with one Label_MusicFull picture in 3 languages, and moved the rows so Language sits next to Effects and Privacy / Consent above Close.

2026-12-07 In the Editor the UMP consent form is only a placeholder that freezes the game until it is clicked, so in the Editor the SDK starts directly; the real consent form is tested on the phone.

2026-12-07 Unity 6 kept going back to the iOS build profile, so the build script calls BuildPipeline.BuildPlayer with target Android directly. Signed builds: Builds/Bala-1.0.0-1.aab (53 MB) and .apk (57 MB), the Builds folder is in .gitignore.

2026-12-05 Unity 6.6 does not allow min API 24 any more (lowest is 26, Android 8.0). I kept min API 26, target API 36, IL2CPP, ARM64 only. Version 1.0.0, version code 1, +1 for every upload.

2026-12-05 The keystore is in a folder outside the project (~/Keys/bala-upload.keystore) and *.keystore / *.jks are in .gitignore. The passwords are in my password manager, not in the repo.

2026-12-06 Localization: my buttons are pictures with English words baked in, so Unity's text localization could not change them. I drew Kazakh and Russian versions (5x7 pixel font extended with Cyrillic and ә ғ қ ң ө ұ ү һ і) and LocalizedImage swaps them by language. Words have different lengths, so the button width follows the new picture.

2026-12-06 Scene texts are not changed by hand: after each scene load LocalizationManager finds every TMP text that is in the string table and adds LocalizedText. The story texts were only in Kazakh; I wrote Russian and English versions and fixed small typos in the Kazakh ones (боласың, соңында, кесесін). Texts use PressStart2P SDF, which has all Kazakh letters.

2026-12-07 First start picks the language from the phone (Kazakh -> kk, Russian -> ru, else English); Settings has ҚАЗ / РУС / ENG buttons, saved in save.json.

2026-12-08 Privacy policy is a static page in /docs on GitHub Pages (kk / ru / en). Settings has a Privacy button that opens it, and a Consent button that appears only when UMP says privacy options are required.
