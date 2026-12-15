# REAL CRICKET 3D

An original Unity 6.6 cricket simulation project for Android, developed by Sandeep Developments.

## Open the Unity project

- Unity Editor: **6000.6.4f1**
- Primary target: Android (ARM64)
- UI dependency: Unity UI (uGUI)
- Open the repository folder in Unity Hub and allow the Editor to finish importing and compiling.
- Use **RealCricket3D → Build Prototype Scene** to generate the 3D prototype match scene with articulated low-poly players and a procedural stadium. This replaces the generated scene, so back up manual scene edits first.

## Project status

This repository is an actively developed 3D cricket prototype, not a finished commercial game. The generated match scene now includes articulated low-poly 3D cricketers assembled from separate body meshes, a 3D cricket ground/stadium, stumps, ball physics, first-pass batting/bowling/fielding, match progression, career/tournament foundations and mobile controls. The character and stadium art is procedural placeholder-quality: production-quality rigged models, authored animation clips, detailed stadium/crowd assets, audio, full cricket rules, gameplay balancing and device QA are still required.

**Online multiplayer is planned but not implemented.** Read [Docs/ONLINE_MULTIPLAYER.md](Docs/ONLINE_MULTIPLAYER.md) for the architecture, required Unity services setup, milestones, and validation gates.

## Android APK from GitHub Actions

See [Docs/ANDROID_BUILD.md](Docs/ANDROID_BUILD.md) for the Unity license and Android signing secret setup and APK download steps. The workflow is `.github/workflows/android-apk.yml`; run it from the repository's **Actions** tab.

A successful APK build is not proof that gameplay or online multiplayer is complete. Original production-quality player/stadium assets, complete cricket rules, gameplay balancing, multiplayer services, and Android device testing remain unfinished.
