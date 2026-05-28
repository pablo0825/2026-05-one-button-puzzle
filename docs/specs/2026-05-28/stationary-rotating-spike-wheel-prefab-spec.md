# Stationary Rotating Spike Wheel Prefab Spec

## Purpose

This feature adds a reusable stationary rotating spike wheel prefab for level authoring. The prefab gives designers a fixed-position hazard that visually rotates in place and uses the existing failure flow when the ball collides with it.

The goal is to make fixed spike hazards quick to place, visually consistent with the moving spike wheel art, and aligned with the current hazard architecture.

## User Story

As a level designer, I want a reusable stationary rotating spike wheel prefab, so that I can place fixed rotating hazards in levels without rebuilding the object setup every time.

As a player, when I see a stationary rotating spike wheel, I want to recognize it as a dangerous fixed obstacle, so that I can aim and time the ball around it.

## Input/Output

- Input: a level designer places the stationary rotating spike wheel prefab in a scene and assigns the scene `LevelController` reference on its `Hazard` component.
- Input: during Play Mode, the ball collides with the spike wheel collider.
- Output: the spike wheel visual rotates around the Z axis while staying at the prefab instance position.
- Output: ball collision with the spike wheel triggers the existing `LevelController.FailAttempt()` failure flow through `Hazard`.

## Rules

- The prefab must stay fixed at the scene position where it is placed.
- The prefab must not use `MovingHazard`.
- The rotating visual should be a child object so visual rotation does not rotate or move the gameplay collider unexpectedly.
- The visual child should use `RotatingObstacleVisual` for Z-axis rotation.
- The root object should own the gameplay collision and hazard behavior.
- The root object should include a 2D collider sized to match the dangerous area of the spike wheel.
- The root object should include `Hazard` and route collision failure through the assigned `LevelController`.
- If a `Rigidbody2D` is needed for reliable 2D physics collision, it should be configured so the prefab remains stationary.
- The prefab should use existing spike wheel artwork from `Assets/Art/Sprites/` when suitable.
- The prefab should be reusable across prototype scenes without requiring duplicate setup work.
- Multiple prefab instances should be able to exist in the same scene.

## Non-Goals

- Do not add path movement.
- Do not use or modify `MovingHazard`.
- Do not change `Hazard` collision rules.
- Do not change the failure wipe reset behavior.
- Do not change ball launch, drag, force, trail, or visual feedback behavior.
- Do not add knockback, bounce, health, damage values, or score effects.
- Do not replace existing fixed wall hazards or moving hazards.
- Do not create new artwork unless the existing spike wheel sprite is unusable.

## Acceptance Criteria

- A reusable prefab exists for a stationary rotating spike wheel.
- The prefab has a root object for collision and hazard behavior.
- The prefab has a visual child that rotates around the Z axis during Play Mode.
- The prefab remains at its placed position during Play Mode.
- When the ball collides with the prefab collider, the existing failure wipe reset flow starts.
- The prefab can be duplicated or placed multiple times in a scene.
- Existing moving hazards continue to work unchanged.
- Existing failure wipe reset behavior continues to work unchanged.

## Implementation Notes

- Prefer a prefab path under `Assets/Prefabs/Hazards/`.
- Prefer a clear prefab name such as `StationaryRotatingSpikeWheel.prefab`.
- A likely hierarchy is:

```text
StationaryRotatingSpikeWheel
- Visual
```

- The root object should contain the collider and `Hazard`.
- The `Visual` child should contain `SpriteRenderer` and `RotatingObstacleVisual`.
- Keep rotation speed configurable through the existing serialized `rotationSpeed` field on `RotatingObstacleVisual`.
- The `Hazard.levelController` reference is scene-specific, so each scene instance should be checked after placement.
- If prefab setup is automated with a temporary editor script, remove the temporary script after the prefab is created unless it is intended to become permanent project tooling.

## Test Cases

- Place one prefab instance in a prototype scene.
  - Expected: the visual rotates in place and the root object stays fixed.
- Launch the ball into the prefab.
  - Expected: the existing failure wipe reset flow starts.
- Place two prefab instances in the same scene.
  - Expected: both visuals rotate and both trigger failure on ball collision.
- Compare existing moving hazards.
  - Expected: moving hazard movement and reset behavior are unchanged.
- Enter Play Mode without moving the ball.
  - Expected: the prefab does not drift, fall, or move from its authored position.

## Notes

This spec defines a reusable authoring prefab only. It does not supersede the moving spike wheel behavior, the fixed wall authoring guidelines, or the failure wipe reset spec.

## Implementation Status

Implemented in:

- `Assets/Prefabs/Hazards/StationaryRotatingSpikeWheel.prefab`
- `Assets/Tests/EditMode/StationaryRotatingSpikeWheelPrefabTests.cs`

The prefab uses a root `CircleCollider2D`, kinematic `Rigidbody2D`, and `Hazard`. The `Visual` child uses `SpriteRenderer` and `RotatingObstacleVisual` with the first sprite from `Assets/Art/Sprites/spike-wheel-4frame-256.png`.

Verified so far:

- Prefab YAML contains the expected root hazard components, visual child, spike wheel sprite reference, and rotating visual script reference.
- MSBuild solution build succeeds with `0` warnings and `0` errors for the currently generated project files.

Pending verification:

- Unity must reimport the new prefab and test script, regenerate project files, then run Edit Mode tests.
- Manual Play Mode checks for in-place rotation, collision failure, and unchanged moving hazard behavior.
