# Crash

A mobile driving game made solo in Unity as a school project. Pick a car, collect coins and knock animals flying while a tornado chases you and keeps getting faster.

Unity 6 (6000.0.56f1), C#, URP

## How it plays

- Choose one of three cars. The choice is saved and carried into the game scene.
- Coins are worth 100 points and animals are worth 10. The best score is saved between runs.
- The tornado follows the car and speeds up over time. If it lifts you high enough, the run ends.

## Code

| Script | What it does |
|---|---|
| [CarController](Assets/Scripts/CarController.cs) | WheelCollider driving, steering, braking, drift marks, tornado lift |
| [CarControlWithTouch](Assets/Scripts/CarControlWithTouch.cs) | Connects the on-screen buttons to the spawned car |
| [CoinSpawnRange](Assets/Scripts/CoinSpawnRange.cs), [AnimalSpawnRange](Assets/Scripts/AnimalSpawnRange.cs) | Random placement on the map with raycasts, skipping steep slopes |
| [FollowCarTornaedo](Assets/Scripts/FollowCarTornaedo.cs) | Tornado chase with increasing speed |
| [WhenAnimalCrashCar](Assets/Scripts/WhenAnimalCrashCar.cs) | Knockback when the car hits an animal |
| [CarSound](Assets/Scripts/CarSound.cs) | Engine pitch that follows the car's speed |
| [GameManager](Assets/Scripts/GameManager.cs) | Car spawning, score, best score, game over |

## About this repository

This repository holds the game's C# scripts only. The models, effects, fonts and sounds came from third parties and are not included because they can't be redistributed, so the project does not run as is.

Third-party packages used: Kajaman's Roads, Painter Cars, EzTornado, ithappy Animals FREE, PROMETEO Car Controller, SimpleInput, Game Sound Solutions 8 bits Elements.
