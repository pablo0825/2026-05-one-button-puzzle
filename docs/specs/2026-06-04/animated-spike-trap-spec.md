# Animated Spike Trap Spec

## Purpose

This feature adds an animated spike trap hazard that becomes dangerous only during selected animation frames. The trap uses the existing failure reset flow while supporting sprite-frame timing for a pit that opens into spikes.

The goal is to make the trap readable to players: frames that show visible spikes are dangerous, and frames that show only the pit are safe.

## User Story

As a level designer, I want an animated spike trap that can switch between safe and dangerous frames, so that I can place timing-based hazards in prototype levels.

As a player, when spikes are visible in the trap animation, I want the trap to reset the ball on contact, so that the hazard behavior matches the visual state.

## Input/Output

- Input: a level designer places an animated spike trap in a scene and assigns the scene `LevelController`.
- Input: the trap animation reports its current frame to the trap behavior script.
- Input: the ball enters, stays inside, or overlaps the trap's active hitbox while the trap is dangerous.
- Output: frames 1 and 5 are safe and do not trigger failure.
- Output: frames 2, 3, and 4 are dangerous and trigger the existing `LevelController.FailAttempt()` flow when the ball is in the trap hitbox.
- Output: if the ball is already sitting inside the trap hitbox when a dangerous frame begins, the attempt fails immediately.

## Rules

- The trap must route failure through `LevelController.FailAttempt()`.
- The trap must not reload the scene for normal retry.
- The trap must not change the existing black failure wipe reset behavior.
- The trap must treat frames 2, 3, and 4 as dangerous.
- The trap must treat frames 1 and 5 as safe.
- The gameplay hitbox should cover the core pit area, not the full visual card or full sprite frame.
- The gameplay hitbox should be slightly smaller than the visible pit opening to reduce edge false positives.
- The same hitbox shape should be used for all dangerous frames unless a future spec requires frame-specific hitboxes.
- The trap should fail the attempt when the ball enters the active hitbox.
- The trap should fail the attempt when the ball remains inside the hitbox as the trap becomes dangerous.
- The trap should avoid changing ball velocity, launch rules, drag rules, goal behavior, or visual feedback.
- Existing fixed hazards, moving hazards, and stationary rotating spike wheel hazards must continue to work unchanged.

## Non-Goals

- Do not modify the existing `Hazard` behavior for static hazards.
- Do not change `MovingHazard`.
- Do not change `LevelController` failure timing unless needed only to call the existing public failure method.
- Do not add damage, health, score, stun, knockback, or bounce behavior.
- Do not create new trap artwork.
- Do not require per-frame collider resizing for the current prototype.
- Do not make the pit itself pull or move the ball.

## Acceptance Criteria

- A reusable script exists for animated spike trap behavior.
- A trap can be configured with a `LevelController` reference and a `Collider2D` hitbox.
- The trap exposes a method that animation events can call to set the current frame.
- Calling the frame method with frame 1 or frame 5 makes the trap safe.
- Calling the frame method with frame 2, frame 3, or frame 4 makes the trap dangerous.
- When the ball collides with or enters the hitbox during a dangerous frame, the existing failure wipe reset flow starts.
- When the ball is already inside the hitbox and the frame changes from safe to dangerous, the existing failure wipe reset flow starts.
- When the trap is safe, the ball can overlap the hitbox without triggering failure.
- The trap hitbox can be sized to cover the core pit area and kept slightly smaller than the visible pit opening.
- Existing hazard tests and failure reset behavior remain valid.

## Implementation Notes

- Prefer a focused MonoBehaviour under `Assets/Scripts/Hazards/`, such as `AnimatedSpikeTrap`.
- Keep the animation visual and gameplay hitbox as separate scene objects or prefab children.
- A likely hierarchy is:

```text
AnimatedSpikeTrap
- Visual
- SpikeHitbox
```

- The root object can own the behavior script and `LevelController` reference.
- `Visual` can own the `SpriteRenderer`, `Animator`, and `AnimatedSpikeTrapAnimationEvents` relay.
- If animation events are authored on the `Visual` child, they should call `AnimatedSpikeTrapAnimationEvents`, which forwards the frame number to the parent `AnimatedSpikeTrap`.
- `SpikeHitbox` can own a `Collider2D` sized to the pit core area.
- A horizontal `CapsuleCollider2D` is preferred for an oval pit, but a `BoxCollider2D` is acceptable for fast prototype authoring.
- The hitbox should be configured as a trigger if the trap only needs overlap detection and should not physically block the ball.
- Animation events can call a method such as `SetFrame(int frameNumber)` on frames 1 through 5.
- The script should keep track of whether the ball is currently overlapping the hitbox so it can fail immediately when a dangerous frame begins.
- If the trap uses trigger overlap, ensure the ball has the 2D physics components required for trigger callbacks.
- If Unity animation events cannot pass the desired value cleanly, frame-specific wrapper methods such as `SetFrame1()`, `SetFrame2()`, `SetFrame3()`, `SetFrame4()`, and `SetFrame5()` are acceptable.

## Test Cases

- Set frame 1, then overlap the ball with the hitbox.
  - Expected: no failure.
- Set frame 5, then overlap the ball with the hitbox.
  - Expected: no failure.
- Set frame 2, then overlap the ball with the hitbox.
  - Expected: the existing failure flow starts.
- Set frame 3, then overlap the ball with the hitbox.
  - Expected: the existing failure flow starts.
- Set frame 4, then overlap the ball with the hitbox.
  - Expected: the existing failure flow starts.
- Place the ball inside the hitbox while frame 1 is active, then switch to frame 2.
  - Expected: the existing failure flow starts immediately.
- Switch from frame 2 to frame 1 while the ball is inside the hitbox.
  - Expected: the trap becomes safe and does not repeatedly trigger after reset state blocks failure.
- Launch the ball near the edge of the visible pit.
  - Expected: the slightly smaller hitbox avoids obvious edge false positives.

## Notes

This spec defines only the animated trap behavior and authoring rules. It does not supersede the existing fixed wall hazard guidelines, moving hazard behavior, stationary rotating spike wheel prefab, or failure wipe reset spec.

## Implementation Status

Implemented in:

- `Assets/Scripts/Hazards/AnimatedSpikeTrap.cs`
- `Assets/Scripts/Hazards/AnimatedSpikeTrapHitbox.cs`
- `Assets/Scripts/Hazards/AnimatedSpikeTrapAnimationEvents.cs`
- `Assets/Tests/EditMode/AnimatedSpikeTrapTests.cs`
- `Assets/Tests/EditMode/AnimatedSpikeTrapAnimationEventsTests.cs`

The implementation keeps the main trap behavior on `AnimatedSpikeTrap`, uses `AnimatedSpikeTrapHitbox` as a child-collider relay when the assigned hitbox is on a separate GameObject, and uses `AnimatedSpikeTrapAnimationEvents` as a visual animation event relay when the `Animator` is on the `Visual` child.

Verified so far:

- Existing MSBuild fallback succeeds for the currently generated project files.
- Manual C# compile check for the new runtime scripts succeeds with 0 warnings and 0 errors.
- Manual Play Mode testing by the user confirms that the ball resets when touching the spike during dangerous animation frames after animation events were added.
- Temporary diagnostic logs were removed after setup was confirmed.

Pending verification:

- Unity must reimport the new scripts and test file, regenerate project files, then run Edit Mode tests.
- Additional manual tuning may still be needed for final hitbox size and edge fairness in each authored scene.
