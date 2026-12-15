# REAL CRICKET 3D

An original Unity 6.6 cricket simulation project for Android, developed by Sandeep Developments.

## Open the Unity project

- Unity Editor: **6000.6.4f1**
- Primary target: Android (ARM64)
- UI dependency: Unity UI (uGUI)
- Open the repository folder in Unity Hub and allow the Editor to finish importing and compiling.
- Use **RealCricket3D → Build Match Stadium Scene** to generate the playable 3D match venue. This replaces the generated scene, so back up manual scene edits first.

## Project status

This repository is an actively developed 3D cricket game project, not yet a finished commercial release. The generated match venue now has an oval boundary with LED panels and rope, marked cricket pitch and creases, mowing bands, covered grandstands, roof supports, crowd seating, sight screens, pavilion, dugouts, floodlights and a broadcast scoreboard. Playable systems include ball physics, first-pass batting/bowling/fielding, match progression, career/tournament foundations and mobile controls. Important production work remains: detailed rigged player assets and animation clips, richer animated crowds, audio/commentary, complete cricket rules, gameplay balancing, performance tuning and real-device QA.

**Online multiplayer is planned but not implemented.** Read [Docs/ONLINE_MULTIPLAYER.md](Docs/ONLINE_MULTIPLAYER.md) for the architecture, required Unity services setup, milestones, and validation gates.

## Android APK from GitHub Actions

See [Docs/ANDROID_BUILD.md](Docs/ANDROID_BUILD.md) for the Unity license and Android signing secret setup and APK download steps. The workflow is `.github/workflows/android-apk.yml`; run it from the repository's **Actions** tab.

A successful APK build is not proof that gameplay or online multiplayer is complete. Original production-quality player/stadium assets, complete cricket rules, gameplay balancing, multiplayer services, and Android device testing remain unfinished.


## Branding and 3D presentation update

The Android build now generates an original Sandeep Cricket 3D launcher icon and applies the product name `Sandeep Cricket 3D`. The generated match scene has additional crowd silhouettes with heads, player helmet grille and jersey details, cricket-ball seam detail, and stadium lighting improvements. These are original procedural assets intended to keep the project self-contained and mobile-friendly. They are not scanned photorealistic player models or motion-captured animation assets.


## Rigged FBX character import

Place rigged Humanoid FBX characters in `Assets/Art/Characters/FBX`, then run **RealCricket3D → Import Rigged FBX Characters** in Unity. The editor pipeline validates weighted skinned meshes, imports the Humanoid Avatar and embedded clips, creates Animator Controllers and prefabs, and the generated match scene will use role-named prefabs when available. See [Assets/Art/Characters/FBX/README.md](Assets/Art/Characters/FBX/README.md).

The free Mint cricket character models linked below are detailed CC0 static meshes, not rigged animated characters. Their FBX exports do not include skeletons, skin weights or animation clips, so they are not substituted for the animated match players. A rigged FBX asset still needs to be supplied/imported before the game can use authored skeletal animations.

- [CC0 cricket batsman model](https://mint.gg/free-3d-models/cricket-batsman-character)
- [CC0 cricket player model](https://mint.gg/free-3d-models/cricket-player-character)
