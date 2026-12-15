# REAL CRICKET 3D

An original Unity 6.6 cricket simulation project for Android, developed by Sandeep Developments.

## Open the Unity project

- Unity Editor: **6000.6.4f1**
- Primary target: Android (ARM64)
- UI dependency: Unity UI (uGUI)
- Open the repository folder in Unity Hub and allow the Editor to finish importing and compiling.
- Use **RealCricket3D → Build Prototype Scene** to regenerate the current greybox gameplay scene. This replaces the generated scene, so back up manual scene edits first.

## Project status

This repository is an actively developed prototype foundation, not a finished commercial cricket game. It contains first-pass batting, bowling, fielding, match progression, career/tournament foundations, mobile controls, and a generated greybox scene. These systems still require Unity compilation, playtesting, and Android device validation.

**Online multiplayer is planned but not implemented.** Read [Docs/ONLINE_MULTIPLAYER.md](Docs/ONLINE_MULTIPLAYER.md) for the architecture, required Unity services setup, milestones, and validation gates.

## Android APK from GitHub Actions

See [Docs/ANDROID_BUILD.md](Docs/ANDROID_BUILD.md) for the Unity license and Android signing secret setup and APK download steps. The workflow is `.github/workflows/android-apk.yml`; run it from the repository's **Actions** tab.

A successful APK build is not proof that gameplay or online multiplayer is complete. Original production-quality player/stadium assets, complete cricket rules, gameplay balancing, multiplayer services, and Android device testing remain unfinished.
