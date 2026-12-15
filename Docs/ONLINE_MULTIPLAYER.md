# Online multiplayer implementation plan

## Current state

The repository currently contains an offline-first Unity 6.6 cricket prototype. Batting, bowling, fielding, match progression, career saves, tournament foundations, mobile controls, and a greybox scene generator are present. These systems are not yet validated as a complete game in the Unity Editor or on Android.

**Online multiplayer is not implemented yet.** Do not advertise matchmaking, room codes, live 1v1 play, server authority, reconnect, or anti-cheat as working until the milestones below are integrated and tested.

## Target architecture

- Unity Netcode for GameObjects (NGO) for replicated player/session objects and network messaging.
- Unity Transport as the NGO transport.
- Unity Gaming Services Authentication for player identity.
- Unity Gaming Services Lobby for room discovery, private room codes, and matchmaking.
- Unity Relay for player connectivity without requiring players to configure router ports.
- A server-authoritative match simulation: the host/dedicated server validates deliveries, shot inputs, ball outcomes, wickets, and score changes. Clients send input intent; they must never submit final scores or outcomes.
- Firestore or another persistence service may store profiles and progression, but must not be trusted as the real-time authority for a live match.

Package versions must be selected in Unity Package Manager for the installed editor version and committed in Packages/manifest.json and Packages/packages-lock.json. Do not copy arbitrary package versions from tutorials.

## Milestones

### M0 — Preserve and verify the offline foundation
1. Open the repository with Unity Editor 6000.6.4f1.
2. Wait for package import and script compilation.
3. Run **RealCricket3D → Build Prototype Scene**.
4. Play-test setup, batting, bowling, fielding, scoring, innings, and post-match flow.
5. Fix every Console error before networking work begins.

### M1 — Unity services project setup
1. Create or select a Unity Dashboard project owned by the developer.
2. Link the Unity Editor project to that Dashboard project.
3. Enable Authentication, Lobby, and Relay for the project.
4. Enable the anonymous sign-in option for the prototype; add account linking and recovery before public release.
5. Keep service credentials and private keys out of source control. Only publish non-secret project identifiers where the SDK requires them.

### M2 — Lobby and room lifecycle
1. Add compatible NGO, Unity Transport, and Multiplayer Services packages through Package Manager.
2. Implement sign-in, create public/private lobby, join by code, leave, lobby heartbeat, and host migration policy.
3. Handle full rooms, expired rooms, duplicate joins, network timeouts, and app background/resume.
4. Add a clear connection state and retry/cancel UI.

### M3 — Real-time match
1. Start a Relay allocation and configure NGO transport for the allocation.
2. Spawn networked match participants and synchronize match phase, innings, legal-ball count, and validated score state.
3. Send batting/bowling input intent to the authority. Validate timing, legal actions, and input rate on the authority.
4. Replicate ball state and important match events. Use interpolation for presentation only; never let client visuals decide scoring.
5. Add disconnect/reconnect grace period and deterministic match-end handling.

### M4 — Fair-play and release
1. Keep all score and wicket decisions on the authority.
2. Reject malformed, late, impossible, or excessive client inputs.
3. Add server-side event logs and basic abuse monitoring without collecting unnecessary personal data.
4. Test two physical Android devices on different networks, packet loss, background/resume, and interrupted connections.
5. Profile frame time, memory, battery, thermal behavior, and network traffic on target devices.

## Android build

The existing workflow builds with Unity 6000.6.4f1 and GameCI. It requires Unity license secrets and Android signing secrets as documented in [ANDROID_BUILD.md](ANDROID_BUILD.md). Do not put license files, account passwords, keystore files, or signing passwords in the repository or chat.

A successful CI build only proves that Unity produced an APK. It does not prove the game works, that online services are configured, or that multiplayer is stable.

## Asset and licensing policy

Use original or properly licensed player models, animations, stadiums, logos, music, sound effects, and commentary. Do not copy assets, team marks, player likenesses, UI, or audio from existing cricket games or broadcasts.
