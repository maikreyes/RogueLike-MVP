# One Room, Three Waves — RogueLike MVP

[![RogueLike - MVP CI/CD](https://github.com/maikreyes/RogueLike-MVP/actions/workflows/pipeline.yaml/badge.svg)](https://github.com/maikreyes/RogueLike-MVP/actions/workflows/pipeline.yaml)
![Unity](https://img.shields.io/badge/Unity-6000.6.10f1-black?logo=unity)
![Platforms](https://img.shields.io/badge/platforms-Android%20%7C%20iOS%20%7C%20WebGL-3DDC84)
![License](https://img.shields.io/badge/code-MIT-blue)

A small 2D roguelike built in Unity with C#. The game is intentionally tiny: the point of this repository is the **test automation, CI/CD pipeline and release workflow** around it.

> **Status:** the pipeline comes first, on purpose. Every change is already tested, built for three platforms and published automatically. The gameplay is at an early stage and is built on top of that pipeline.

<!-- Uncomment when the itch.io page is public -->
<!-- **[Play it in the browser on itch.io](https://archivesstudio.itch.io/roguelike-mvp)** -->

**Legend:** ✅ done · 🔜 next

---

## CI/CD pipeline

### Today

```mermaid
flowchart LR
    A[Pull request] --> B[EditMode tests]
    A --> C[PlayMode tests]
    B --> D[Builds: Android, iOS, WebGL]
    C --> D
    D --> E[Merge to main]
    E --> F[Tests and builds run again on main]
    F --> G[WebGL published to itch.io]
```

- **Protected `main`.** Changes arrive through pull requests, and both test jobs are required checks.
- **Tests gate everything.** If a test fails, no build starts and nothing is published.
- **Parallel jobs.** Test modes and target platforms run as matrix jobs.
- **Cached `Library` per job.** With warm caches, a full run dropped from about 25 minutes to about 9.
- **Superseded runs are cancelled**, so only the latest commit of each branch uses a runner.
- **Every run keeps its builds** as downloadable artifacts: an Android APK, an Xcode project and a WebGL build.

### Next

```mermaid
flowchart LR
    A[Merge to main] --> B[Signed AAB build]
    B --> C[Firebase Test Lab]
    C -->|pass| D[Fastlane → internal track]
    D --> E{Manual approval}
    E --> F[Closed testing / Production]
```

## What this project demonstrates

| Area | Tools | Status |
| --- | --- | --- |
| Unit and integration tests | Unity Test Framework (EditMode, PlayMode), NUnit | ✅ |
| Continuous integration | GitHub Actions, GameCI, required checks | ✅ |
| Multi-platform builds | Android (APK), iOS (Xcode project), WebGL | ✅ |
| Continuous delivery | itch.io with Butler | ✅ |
| Signed Android release | AAB, Fastlane, Google Play tracks | 🔜 |
| Signed iOS release | Xcode, TestFlight | 🔜 |
| Device coverage | Firebase Test Lab | 🔜 |
| End-to-end tests on device | AltTester, `adb` | 🔜 |
| Performance testing | Unity Profiler, FPS threshold tests | 🔜 |

## The game

You are alone in one room. Survive three waves of enemies, pick one of three upgrades after each wave, and try to beat your high score. A full run is designed to take 3–5 minutes.

| Feature | Status |
| --- | --- |
| Movement with keyboard (WASD) and touch joystick | ✅ |
| Touch controls shown only on mobile devices, including mobile browsers | ✅ |
| Player state machine (idle, walk) | ✅ |
| Player stats and armor-based damage reduction | ✅ |
| Automatic shooting at the nearest enemy | 🔜 |
| Three waves generated from a seed, so every run can be reproduced | 🔜 |
| Upgrades between waves (damage, speed, health) | 🔜 |
| Menus, pause, victory and defeat | 🔜 |
| Local high score and settings (volume, vibration) | 🔜 |

## Test strategy

| Layer | What it checks | Runs | Status |
| --- | --- | --- | --- |
| EditMode | Player stats and damage, state machine transitions, assembly setup | Every pull request and every push to `main` | ✅ |
| PlayMode | On-screen joystick input | Every pull request and every push to `main` | ✅ |
| EditMode | Wave generation, upgrades, scoring | CI | 🔜 |
| PlayMode | Scene loading, wave transitions, win and lose screens | CI | 🔜 |
| End-to-end | Full run on a real phone: menu → 3 waves → victory | Physical device | 🔜 |
| Persistence | Settings and high score survive `adb shell am force-stop` | Physical device | 🔜 |
| Performance | Fails if FPS drops below 30 in wave 3 | Physical device | 🔜 |
| Compatibility | Several device models | Firebase Test Lab, per release | 🔜 |

🔜 A set of bugs planted on purpose, documented together with the test that catches each one.

## Architecture

All code lives in `Assets/Scripts`, grouped by feature (screaming architecture): the folder names say what the game does.

```
Assets/
├── Scripts/
│   ├── Player/              ✅ stats, damage, player states
│   ├── StateMachine/        ✅ generic, reusable state machine
│   ├── Input/               ✅ input actions
│   ├── Settings/            ✅ platform-dependent UI · 🔜 volume and vibration
│   ├── Utils/               ✅ logging
│   ├── Combat/              🔜 damage and health rules
│   ├── Waves/               🔜 seeded wave generation
│   ├── Upgrades/            🔜 upgrades between waves
│   ├── Score/               🔜 scoring and high score
│   ├── GameFlow/            🔜 menus, pause, victory and defeat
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
- 🔜 **Seeded randomness.** All randomness goes through an injectable seeded generator. Same seed, same waves.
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

**Unity YAML merge (recommended)**

```bash
git config merge.unityyamlmerge.driver '"<path-to-unity>/Tools/UnityYAMLMerge" merge -p %O %B %A %A'
```

## Roadmap

**Pipeline first**

- [x] Project setup and first tests
- [x] Tests on every pull request, with `main` protected
- [x] Android, iOS and WebGL builds
- [x] Automatic WebGL publishing to itch.io
- [ ] Signed AAB on every merge
- [ ] Firebase Test Lab and Fastlane to the Google Play internal track

**Then the game**

- [x] Movement and touch controls
- [ ] Shooting and combat rules
- [ ] Seeded waves and upgrades
- [ ] Menus, high score, settings and debug mode

**Then device testing and release**

- [ ] AltTester end-to-end, persistence and performance tests
- [ ] Closed testing on Google Play and TestFlight
- [ ] Store listings and version 1.0

## License

- **Source code** (`*.cs`, scripts, configuration, workflows): [MIT](LICENSE).
- **Original images and audio, the name "One Room, Three Waves" and the app icon**: © 2026 Michael Estiven Reyes Escobar. All rights reserved. They may not be reused or redistributed, including in builds published to app stores.
- **Third-party assets**, such as the touch-control sprites in `Assets/Art/Sprites/UI`, remain under their own licenses.