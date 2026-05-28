# Stationary Rotating Spike Wheel Prefab Implementation Plan

## Goal

Create a reusable stationary rotating spike wheel prefab that stays fixed in place, rotates its visual child around the Z axis, and triggers the existing hazard failure flow when the ball collides with it.

This implements `docs/specs/2026-05-28/stationary-rotating-spike-wheel-prefab-spec.md`.

## Architecture

Use the existing moving hazard prefab structure as the reference, but remove movement-specific objects and scripts.

The prefab should use this hierarchy:

```text
StationaryRotatingSpikeWheel
- Visual
```

Responsibilities:

- `StationaryRotatingSpikeWheel` root:
  - Owns the gameplay collision.
  - Owns the `Rigidbody2D` if needed for stable 2D collision callbacks.
  - Owns `Hazard`.
  - Does not rotate during normal gameplay.
  - Does not move through `MovingHazard`.
- `Visual` child:
  - Owns `SpriteRenderer`.
  - Owns `RotatingObstacleVisual`.
  - Rotates around local Z.

This keeps collision, failure ownership, and visual animation separate.

## Files

Create:

- `Assets/Prefabs/Hazards/`
- `Assets/Prefabs/Hazards.meta`
- `Assets/Prefabs/Hazards/StationaryRotatingSpikeWheel.prefab`
- `Assets/Prefabs/Hazards/StationaryRotatingSpikeWheel.prefab.meta`
- `Assets/Tests/EditMode/StationaryRotatingSpikeWheelPrefabTests.cs`
- `Assets/Tests/EditMode/StationaryRotatingSpikeWheelPrefabTests.cs.meta`

Modify:

- No runtime C# changes are expected.
- No scene changes are required unless a later manual placement task is approved.

Reference existing assets:

- `Assets/Art/Sprites/spike-wheel-4frame-256.png`
- `Assets/Scripts/Hazards/Hazard.cs`
- `Assets/Scripts/Hazards/RotatingObstacleVisual.cs`

## Tasks

### Task 1: Create Prefab Folder

Create `Assets/Prefabs/Hazards/` with a Unity `.meta` file.

Keep the existing `Assets/Prefabs/MovingHazard.prefab` unchanged.

### Task 2: Create Stationary Prefab

Create `Assets/Prefabs/Hazards/StationaryRotatingSpikeWheel.prefab`.

Root object setup:

- Name: `StationaryRotatingSpikeWheel`
- `Transform` at origin in prefab asset.
- `CircleCollider2D`
  - `Is Trigger`: disabled.
  - Radius should roughly match the visible spike wheel danger area.
- `Rigidbody2D`
  - Body Type: Kinematic.
  - Simulated: enabled.
  - Gravity Scale can remain serialized but should not move the object because the body is kinematic.
- `Hazard`
  - `levelController`: left unassigned in the prefab asset because it must point to each scene's `LevelController` after placement.

Visual child setup:

- Name: `Visual`
- Local position: `(0, 0, 0)`
- Local rotation: identity.
- Local scale: `(1, 1, 1)`
- `SpriteRenderer`
  - Sprite: first sprite from `Assets/Art/Sprites/spike-wheel-4frame-256.png`.
- `RotatingObstacleVisual`
  - `rotationSpeed`: `180`

Do not include:

- `MovingHazard`
- `MovePoint_Left`
- `MovePoint_Right`
- Any path movement settings

### Task 3: Add Prefab Validation Test

Add `Assets/Tests/EditMode/StationaryRotatingSpikeWheelPrefabTests.cs`.

The test should load the prefab with `AssetDatabase.LoadAssetAtPath<GameObject>()` and verify:

- The prefab exists.
- The root has `Hazard`.
- The root has `CircleCollider2D`.
- The root has `Rigidbody2D`.
- The root does not have `MovingHazard`.
- The root has a `Visual` child.
- The visual child has `SpriteRenderer`.
- The visual child has `RotatingObstacleVisual`.
- The visual child does not have a collider.

This is an Edit Mode asset-structure test. It does not replace Play Mode collision verification.

### Task 4: Verify Compile And Tests

Run available compile/test checks.

Preferred Unity test command:

```powershell
& 'C:\Program Files\Unity\Hub\Editor\2022.3.30f1\Editor\Unity.exe' -projectPath . -runTests -testPlatform EditMode -batchmode -quit
```

If Unity cannot run because the project is open, run the compile-only fallback:

```powershell
& 'C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe' 'My project (2).sln' /t:Build /p:Configuration=Debug /p:Platform='Any CPU'
```

Record clearly which verification was performed.

## Verification

Automated checks:

- Edit Mode test for prefab asset structure.
- Existing `RotatingObstacleVisualTests` should continue passing.
- Existing failure wipe and level controller tests should continue passing.

Compile checks:

- Unity Edit Mode test run if the Unity Editor is not already locking the project.
- MSBuild compile-only fallback if Unity command-line cannot run.

## Manual Play Mode Checks

After implementation, manually verify in Unity:

- Drag `StationaryRotatingSpikeWheel.prefab` into a prototype scene.
- Assign the scene `LevelController` to the prefab instance's `Hazard.levelController`.
- Enter Play Mode.
- Confirm the visual rotates around Z in place.
- Confirm the root object stays fixed and does not drift or fall.
- Launch the ball into the spike wheel.
- Confirm the existing black failure wipe reset flow starts.
- Place two instances and confirm both rotate and both trigger failure.
- Confirm existing moving hazards still move and reset normally.

## Documentation Updates

The spec already exists:

- `docs/specs/2026-05-28/stationary-rotating-spike-wheel-prefab-spec.md`

No older spec is superseded because this feature adds a new reusable prefab and does not replace moving hazards, fixed wall authoring, or the failure wipe reset behavior.

After implementation, optionally add a short note to `docs/one-button-puzzle-game-design.md` if the prefab becomes part of the standard level authoring workflow.
