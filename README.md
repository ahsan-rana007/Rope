# Rope

▶️ **[Play the WebGL demo](https://ahsan-rana007.github.io/Rope/)**

A hyper-casual idle/management game built in Unity. Place and merge keys on racks, run the pumps and grow your earnings as money flows in.

## Gameplay / Features

- Tap-and-place gameplay: lift keys, check valid/invalid placement positions and set them on pads and racks
- Merging placed keys to upgrade them, with empty-rack checking
- Pump system that travels along spline points and pays out money on arrival
- Earnings tracking with present/total earning counters and animated money flow to the cash holder
- Power upgrades and a free-button reward check
- Save/load of key positions and game data between sessions
- Spline-based paths (Dreamteck Splines) and DOTween animations
- AdMob ads integration

## Tech Stack

- Unity 2021.3.12f1
- C#
- TextMesh Pro, Unity UI (uGUI), Timeline
- Dreamteck Splines, DOTween, RayFire
- Google Mobile Ads (AdMob) SDK

## Project Structure

- `Assets/Scripts/` — main controller, pumps, keys, racks, saving and ads
- `Assets/Scenes/` — SampleScene, the game's main scene
- `Assets/Prefabs/`, `Assets/Models/`, `Assets/Materials/`, `Assets/Sounds/` — game content
- `Assets/Dreamteck/`, `Assets/RayFire/`, `Assets/Demigiant/` — third-party plugins
- `Packages/` and `ProjectSettings/` — Unity package and project configuration

## Getting Started

1. Open the project in Unity 2021.3.12f1 (or a compatible 2021.3 LTS version).
2. Open `Assets/Scenes/SampleScene.unity`, the scene in the build settings.
3. Press Play in the editor, or build for Android/iOS from Build Settings.

## Notes

- AdMob app and ad-unit IDs in this repository are placeholders — replace them with your own IDs before publishing.
- The iOS RayFire native library (`Assets/RayFire/Plugins/Ios/libRF_CNative_ios.a`, 222 MB) exceeds GitHub's 100 MB per-file limit and is not included in this repository; restore it from the original project archive if you need iOS RayFire support.
