<!-- TODO before committing: check every feature and class name below against main, then search this file for "TODO". HTML comments like this one don't render on GitHub. -->

# Riposte

A 2.5D platform fighter in Unity (C#), built around a custom finite state machine, physics-based movement, and platform-fighter knockback. Art and animations are placeholders; this is a systems prototype under active development.

https://github.com/user-attachments/assets/45f17d38-32b2-4b65-9079-ffc5dc2ec922

The fighter's color shows its current state: green is grounded and blue is airborne ([all state colors](###state-machine)).*

## Features

- **Custom finite state machine** for locomotion, aerial, blocking, attack, and tumble states, with explicit transition rules
- **Physics-based movement** with momentum-conserving air control, short hop vs. full hop from input hold time, midair jumps, and fast-fall
- **Percent-based knockback** that converts the target's damage and weight, plus per-move data, into a decaying launch velocity
- **Directional attacks**, with smash vs. tilt decided by stick magnitude
- **Shared input interface**, so human players (GameCube controller with tuned analog deadzones) and a CPU opponent drive fighters through the same code path
- **Data-driven fighters**: moves, movesets, and stats live in ScriptableObjects, and per-fighter animations swap in through Animator Override Controllers
- -**Parry system**: pressing Block at the correct time will offset damage and knockback calculation

## Architecture

### State machine

Each fighter state is a class implementing `IFighterState` (`Enter`, `Tick`, `Exit`). `FighterController` owns the current state, and every transition goes through its `ChangeState` method. Each state defines its transition rules explicitly, so animation and gameplay logic can't push a fighter into conflicting states.

Each state has an assigned Debug color to assist with debugging state machine related issues.

| State | Color |
|---|---|
| Grounded | Green |
| Airborne | Blue |
| Block | Teal |
| Grabbing | Purple |
| Grabbed | Pink |
| OnLedge | Orange |

### Movement

Fighters move with custom velocity on a `CharacterController` rather than Rigidbody physics. Each frame, the active state applies gravity, player input, and knockback explicitly, then passes the combined result to a single `Move` call. Jump velocity is derived from each fighter's jump height and gravity, fast-fall raises gravity while falling, and air control conserves the momentum a fighter carries off the ground. Keeping every force under direct control is also what rollback netcode will depend on.

### Combat

Knockback is modeled on the community platform-fighter formula: launch power scales with the target's damage and weight and with the move's base knockback, scaling, and angle. The result becomes a separate launch velocity that decays exponentially, so launches carry and then slow down. A fresh hit replaces any leftover launch instead of stacking on it, and hits past a threshold send the victim into `TumbleState`.

Attack inputs are quantized into stick directions and resolved through enum lookups (`AerialDir`, `GroundAttack`).

### Data-driven fighters

Each move is a `MoveData` ScriptableObject, grouped into a `MovesetData` asset per fighter that also supplies the animation clips swapped in through an Animator Override Controller. Moves reference their hitboxes by index into the fighter's hitbox list, since ScriptableObjects can't hold references to scene objects. Fighter stats such as run speed, jump height, and weight live in ScriptableObjects too, so adding a fighter is mostly new data rather than new code.

## Controls

Controls are currently tied to GameCube controller and keyboard, with the GameCube controller having the full supported functionality.

| Action | GameCube controller | Keyboard |
|---|---|---|
| Move | Control stick | A/D |
| Jump | X/Y | Space |
| Attack | A + Control stick | E + W/A/S/D |
| Block | L/R (Bumpers) | LShift |
| Fast-fall | Control stick down (Airborne) | S (Airborne) |

## Roadmap

- **Rollback netcode**, as my M.S. project at the University of Pittsburgh: a custom rollback library, a network emulator for simulated latency, jitter, and packet loss, and benchmarks against delay-based netcode. The groundwork is a fixed simulation tick with per-frame input snapshots.
- **Unique models and animations** for each fighter
- **A standalone build**, so you can play without the Unity editor

## Running locally

1. Install Unity **6000.6.8f1** through Unity Hub.
2. Clone the repo:
   ```
   git clone https://github.com/aidan-smagh/PlatformFighter.git
   ```
3. In Unity Hub, choose **Add > Add project from disk** and select the cloned `PlatformFighter` folder.
4. Open `Assets/Scenes/Match.unity` and press Play.

A playable build will be published eventually.

<!-- TODO: if you rename the repo to Riposte, update the clone URL and folder name above -->
