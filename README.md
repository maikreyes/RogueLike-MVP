# One Room, Three Waves — RogueLike MVP

[![RogueLike - MVP CI/CD](https://github.com/maikreyes/RogueLike-MVP/actions/workflows/pipeline.yaml/badge.svg)](https://github.com/maikreyes/RogueLike-MVP/actions/workflows/pipeline.yaml)
![Unity](https://img.shields.io/badge/Unity-6000.6.10f1-black?logo=unity)
![Platforms](https://img.shields.io/badge/platforms-Android%20%7C%20iOS%20%7C%20WebGL-3DDC84)
![License](https://img.shields.io/badge/code-MIT-blue)

A small 2D roguelike built in Unity with C#. The game is intentionally tiny: the point of this repository is the **test automation, CI/CD pipeline and release workflow** around it.

> **Status:** the pipeline comes first, on purpose. Every pull request is tested, built for three platforms and opened on an Android emulator; every merge to `main` is published to itch.io and uploaded to Google Play. The gameplay is at an early stage and is built on top of that pipeline.

<!-- Uncomment when the itch.io page is public -->
<!-- **[Play it in the browser on itch.io](https://archivesstudio.itch.io/roguelike-mvp)** -->

**Legend:** ✅ done · 🚧 in progress · 🔜 next

---

## CI/CD pipeline

### Today

```mermaid
flowchart TD
    A[Pull request or merge to main] --> B[EditMode tests]
    A --> C[PlayMode tests]
    B --> D[Unity builds: signed APK, signed AAB, Xcode project, WebGL]
    C --> D
    D --> E[Smoke test on an Android emulator]
    D --> F[Xcode archive on macOS, unsigned IPA]
    E -->|only on main| G[itch.io: WebGL, APK, IPA]
    F -->|only on main| G
    E -->|only on main| H[Google Play internal track, as a draft]
```

- **Protected `main`.** Changes arrive through pull requests, and both test jobs are required checks.
- **Tests gate everything.** If a test fails, no build starts and nothing is published.
- **The game is opened before it is published.** The signed APK is installed on an Android 15 emulator with `adb` and launched. If the process is no longer running after 45 seconds, nothing is published. Each run keeps a screenshot and the logcat.
- **iOS is compiled, not just exported.** Unity exports the Xcode project on Linux, and a macOS runner archives it with Xcode 26. It is not signed yet.
- **Signing keys stay out of the repository.** The Android keystore and the Google Play service account live in GitHub Actions secrets. The service account can only release to testing tracks.
- **Versions come from Git.** The version name and the Android `versionCode` are generated from the repository history, so they are never edited by hand.
- **Superseded pull request runs are cancelled.** A run in progress on `main` is never cancelled, so a release is not cut halfway.
- **Two Unity builds at a time.** The Unity Personal license has a limited number of activations, so builds are throttled to avoid licensing failures.

### Artifacts of every run

| Artifact | Contents |
| --- | --- |
| `Android` | Signed APK |
| `Android-AAB` | Signed app bundle for Google Play |
| `WebGL` | Browser build |
| `iOS` | Xcode project exported by Unity |
| `iOS-Archive` | Unsigned `.xcarchive`, kept for 7 days |
| `iOS-IPA` | Unsigned `.ipa` |
| `smoke-test` | Emulator screenshot and logcat |

### Next

```mermaid
flowchart LR
    A[Google Play internal track] --> B[Closed testing]
    B --> C{Manual approval}
    C --> D[Production]
    E[Signed iOS build] --> F[TestFlight]
    F --> G[App Store]
```

## What this project demonstrates

| Area | Tools | Status |
| --- | --- | --- |
| Unit and integration tests | Unity Test Framework (EditMode, PlayMode), NUnit | ✅ |
| Continuous integration | GitHub Actions, GameCI, required checks | ✅ |
| Multi-platform builds | Android (APK and AAB), iOS (Xcode archive), WebGL | ✅ |
| Android signing | Keystore in GitHub Actions secrets, IL2CPP, ARM64 | ✅ |
| Continuous delivery | itch.io with Butler, Google Play internal track with Fastlane | ✅ |
| Smoke test on an emulator | Android Emulator, `adb`, logcat | 🚧 |
| Signed iOS release | Fastlane, TestFlight | 🔜 |
| End-to-end tests on device | AltTester, `adb` | 🔜 |
| Performance testing | Unity Profiler, FPS measurements | 🔜 |

## The game

You start in a room with one random weapon. Take it into the combat room, survive three waves of enemies, collect one random upgrade in the reward room, and try to beat your high score. Every random choice comes from the seed of the run, so any run can be reproduced.

| Feature | Status |
| --- | --- |
| Movement with keyboard (WASD) | ✅ |
| Touch controls shown only on mobile devices, including mobile browsers | ✅ |
| Player state machine (idle, walk) | ✅ |
| Player stats and armor-based damage reduction | ✅ |
| Touch joystick and room boundaries | 🚧 |
| Melee attack with two base weapons: fast and heavy | 🔜 |
| Three waves with two enemy types | 🔜 |
| Room sequence: start, combat, reward, end screen | 🔜 |
| Seeded weapon, waves, spawn points and upgrade | 🔜 |
| One random upgrade per run (health, armor or strength) | 🔜 |
| Main menu, pause and defeat screen | 🔜 |
| Local high score and settings (volume, vibration) | 🔜 |

## Test strategy

| Layer | What it checks | Runs | Status |
| --- | --- | --- | --- |
| EditMode (13 tests) | Player stats and damage, state machine transitions, assembly setup | Every pull request and every push to `main` | ✅ |
| PlayMode (1 test) | On-screen joystick input | Every pull request and every push to `main` | ✅ |
| Smoke | The signed APK installs, opens and stays alive on Android 15 | Every pull request and every push to `main` | ✅ |
| Smoke | The scene loads and the log has no exceptions, on several Android versions | CI | 🔜 |
| EditMode | Combat rules, weapon balance, seeded generation, scoring | CI | 🔜 |
| PlayMode | Room sequence and wave transitions | CI | 🔜 |
| End-to-end | Full run on a real phone: menu → 3 waves → end screen | Physical device | 🔜 |
| Persistence | Settings survive `adb shell am force-stop` | Physical device | 🔜 |
| Performance | Average and minimum FPS in wave 3 | Physical device | 🔜 |

**Known issue.** The emulator log shows an `InvalidOperationException` from the on-screen joystick when the scene loads on Android. The smoke test does not fail on it yet: the next step is to make it catch the exception, and then fix the bug.

🔜 A set of bugs planted on purpose, documented together with the test that catches each one.

## Architecture

All code lives in `Assets/Scripts`, grouped by feature (screaming architecture): the folder names say what the game does.

```
.github/
├── workflows/pipeline.yaml  ✅ the whole pipeline
└── scripts/smoke-test.sh    ✅ emulator smoke test
fastlane/                    ✅ Google Play upload
Assets/
├── Scripts/
│   ├── Player/              ✅ stats, damage, player states
│   ├── StateMachine/        ✅ generic, reusable state machine
│   ├── Input/               ✅ input actions
│   ├── Settings/            ✅ platform-dependent UI · 🔜 volume and vibration
│   ├── Utils/               ✅ logging to the console and to a CSV file
│   ├── Combat/              🔜 combat rules and weapons
│   ├── Waves/               🔜 seeded wave generation
│   ├── Upgrades/            🔜 random upgrade in the reward room
│   ├── Score/               🔜 scoring and high score
│   ├── GameFlow/            🔜 room sequence, menus, pause, end screens
│   └── Shared/              🔜 seeded random, persistence interfaces
├── ScriptableObjects/       data assets
├── Tests/
│   ├── EditMode/            Tests.EditMode.asmdef
│   └── PlayMode/            Tests.PlayMode.asmdef
├── PreFabs/
├── Scenes/
├── Art/
├── Images/
└── Audio/
```

Design decisions that make the game testable:

- ✅ **Assembly definitions** separate the game code from the tests.
- ✅ **Player stats come from a ScriptableObject**, so tests can inject their own values.
- ✅ **Fake states** test the state machine without a scene.
- 🔜 **Game rules in plain C# classes** with no dependency on `UnityEngine`; MonoBehaviours only connect them to the engine.
- 🔜 **Seeded randomness.** All randomness goes through an injectable seeded generator. Same seed, same run.
- 🔜 **Persistence behind an interface**, replaced by an in-memory fake in tests.
- 🔜 **Stable UI object names**, so AltTester can find them.
- 🔜 **Debug mode only in test builds**, behind a custom scripting define: set the seed, win or lose a wave instantly.
- 🔜 **AltTester never included in release builds.**

## Getting started

**Requirements**

- Unity **6000.6.10f1**, with the build support module of the platform you want to build (Android, iOS or WebGL)
- [Git LFS](https://git-lfs.com)
- An Android phone with USB debugging enabled (optional)

**Clone and open**

```bash
git lfs install
git clone https://github.com/maikreyes/RogueLike-MVP.git
```

Open the folder from Unity Hub.

**Run the tests**

- In the editor: *Window → General → Test Runner*
- From the command line, with the project closed in the editor:

```bash
<path-to-unity> -batchmode -projectPath . -runTests -testPlatform EditMode -testResults results-editmode.xml
```

Use `PlayMode` instead of `EditMode` to run the other suite.

**Install on an Android phone**

Download the `Android` artifact from a successful [pipeline run](https://github.com/maikreyes/RogueLike-MVP/actions/workflows/pipeline.yaml) (you need to be signed in to GitHub), unzip it, and install the APK inside:

```bash
adb devices
adb install -r Android.apk
adb logcat -s Unity
```

**Install on an iPhone**

The `iOS-IPA` artifact is not signed, so iOS will not install it directly. You can re-sign it with your own Apple ID using a sideloading tool such as Sideloadly or AltStore, or build the project from Unity and Xcode with your own team. With a free Apple ID, the app stops opening after 7 days.

**Unity YAML merge (recommended)**

```bash
git config merge.unityyamlmerge.driver '"<path-to-unity>/Tools/UnityYAMLMerge" merge -p %O %B %A %A'
```

## Roadmap

**Pipeline first**

- [x] Project setup and first tests
- [x] Tests on every pull request, with `main` protected
- [x] Android, iOS and WebGL builds
- [x] Signed Android APK and AAB on every run
- [x] Automatic publishing to itch.io
- [x] Fastlane to the Google Play internal track
- [x] iOS archive compiled with Xcode on every run
- [ ] Smoke test that fails on exceptions and covers several Android versions

**Then the game**

- [ ] Touch joystick and room boundaries
- [ ] Melee combat and weapons
- [ ] Seeded waves, rooms and upgrade
- [ ] Menus, high score, settings and debug mode

**Then device testing and release**

- [ ] AltTester end-to-end, persistence and performance tests
- [ ] Closed testing on Google Play and TestFlight
- [ ] Store listings and version 1.0

## License

- **Source code** (`*.cs`, scripts, configuration, workflows): [MIT](LICENSE).
- **Original images and audio, the name "One Room, Three Waves" and the app icon**: © 2026 Michael Estiven Reyes Escobar. All rights reserved. They may not be reused or redistributed, including in builds published to app stores.
- **Third-party assets**, such as the touch-control sprites in `Assets/Art/Sprites/UI`, remain under their own licenses.