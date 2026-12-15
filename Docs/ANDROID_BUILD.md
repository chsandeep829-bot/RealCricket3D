# Android APK build with GitHub Actions

The repository uses Unity **6000.6.4f1** and GameCI to build a signed Android ARM64 APK.

## Required GitHub Actions secrets

Open **RealCricket3D → Settings → Secrets and variables → Actions** and add these repository secrets:

### Unity activation
- `UNITY_LICENSE`: contents of the Unity license file for the Unity account used by the build.
- `UNITY_EMAIL`: email address of that Unity account.
- `UNITY_PASSWORD`: Unity account password (not a Google account password).

### Android signing
- `ANDROID_KEYSTORE_BASE64`: Base64-encoded contents of your own Android release keystore.
- `ANDROID_KEYSTORE_PASSWORD`: password for that keystore.
- `ANDROID_KEY_ALIAS`: alias of the signing key inside the keystore.
- `ANDROID_KEY_PASSWORD`: password for that signing key.

Create and keep the keystore in a safe place. Back it up securely: future updates must be signed with the same key. Never commit the keystore, license file, passwords, or signing secrets to GitHub source files or paste them into chat, issues, or screenshots. Configure secrets privately in GitHub repository settings.

If the Unity account uses Google sign-in, make sure the Unity account has a separate Unity password configured before using the workflow. Do not share account credentials with anyone.

## Start a build

1. Open the repository's **Actions** tab.
2. Select **Build RealCricket3D Signed Release APK**.
3. Select **Run workflow** on the `main` branch.
4. Open the completed run and download the **RealCricket3D-release-apk** artifact.
5. Install and test the APK on a compatible Android device.

The workflow targets Android API 35, ARM64, and creates `Builds/Android/RealCricket3D.apk`. The APK is signed when the signing secrets are correctly configured. This workflow does not publish the game to an app store.

## Troubleshooting

- **License activation error:** verify that the Unity license, email, and password belong to the same Unity account and that the license is valid for the configured build.
- **Android SDK error:** check that the GameCI image provides Android Build Support, Android SDK/NDK, and OpenJDK for the selected Unity editor.
- **Signing error:** verify the Base64 keystore value, keystore password, key alias, and key password. Never print secret values into build logs.
- **C# compile error:** open the project in Unity 6000.6.4f1, wait for compilation, and fix the first Console error before later errors.
- **Build succeeds but gameplay is broken:** a successful build proves packaging only. It does not prove gameplay, touch controls, match rules, or device performance have been tested.

## Project status

The generated match scene is a greybox prototype. Original production-quality player/stadium assets, complete cricket rules, gameplay balancing, and Android device testing remain unfinished. Online multiplayer is not implemented; see [ONLINE_MULTIPLAYER.md](ONLINE_MULTIPLAYER.md).
