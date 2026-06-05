# Animated Spike Trap Implementation Plan

## Goal

Implement an animated spike trap hazard that is safe on frames 1 and 5, dangerous on frames 2, 3, and 4, and routes failure through the existing `LevelController.FailAttempt()` flow.

The trap should support the current sprite-frame animation workflow by exposing frame-setting methods that Unity animation events can call.

## Architecture

The feature will add one focused hazard behavior script:

```text
AnimatedSpikeTrap
```

Responsibilities:

- Store a scene `LevelController` reference.
- Store a `Collider2D` reference for the spike hitbox.
- Track whether the current animation frame is dangerous.
- Track whether the ball is currently overlapping the hitbox.
- Trigger `LevelController.FailAttempt()` when the ball overlaps the hitbox during a dangerous frame.
- Trigger failure immediately when the frame changes from safe to dangerous while the ball is already inside the hitbox.

Non-responsibilities:

- It does not move the trap.
- It does not animate sprites directly.
- It does not change ball physics.
- It does not replace `Hazard` for existing static hazards.
- It does not own scene reset behavior.

Recommended authored hierarchy:

```text
AnimatedSpikeTrap
- Visual
- SpikeHitbox
```

- `AnimatedSpikeTrap`
  - Owns the `AnimatedSpikeTrap` script.
  - References the scene `LevelController`.
  - References the `SpikeHitbox` collider.
- `Visual`
  - Owns the `SpriteRenderer`.
  - Owns the `Animator`.
  - Owns `AnimatedSpikeTrapAnimationEvents` when animation events are authored on the visual child.
  - Plays the 5-frame spike trap animation.
- `SpikeHitbox`
  - Owns a trigger `Collider2D`.
  - Covers the core pit area, slightly smaller than the visible pit opening.

## Files

Create:

- `Assets/Scripts/Hazards/AnimatedSpikeTrap.cs`
- `Assets/Scripts/Hazards/AnimatedSpikeTrap.cs.meta`
- `Assets/Scripts/Hazards/AnimatedSpikeTrapHitbox.cs`
- `Assets/Scripts/Hazards/AnimatedSpikeTrapHitbox.cs.meta`
- `Assets/Scripts/Hazards/AnimatedSpikeTrapAnimationEvents.cs`
- `Assets/Scripts/Hazards/AnimatedSpikeTrapAnimationEvents.cs.meta`
- `Assets/Tests/EditMode/AnimatedSpikeTrapTests.cs`
- `Assets/Tests/EditMode/AnimatedSpikeTrapTests.cs.meta`
- `Assets/Tests/EditMode/AnimatedSpikeTrapAnimationEventsTests.cs`
- `Assets/Tests/EditMode/AnimatedSpikeTrapAnimationEventsTests.cs.meta`

Do not modify unless implementation reveals a necessary issue:

- `Assets/Scripts/Hazards/Hazard.cs`
- `Assets/Scripts/Hazards/MovingHazard.cs`
- `Assets/Scripts/Level/LevelController.cs`
- Existing prototype scenes

Reference docs:

- `docs/specs/2026-06-04/animated-spike-trap-spec.md`

## Tasks

### Task 1: Create `AnimatedSpikeTrap`

Add `Assets/Scripts/Hazards/AnimatedSpikeTrap.cs`.

Planned public API:

```csharp
public class AnimatedSpikeTrap : MonoBehaviour
{
    public bool IsDangerous { get; }

    public void SetFrame(int frameNumber);
    public void SetFrame1();
    public void SetFrame2();
    public void SetFrame3();
    public void SetFrame4();
    public void SetFrame5();
}
```

Serialized fields:

```csharp
[SerializeField] private LevelController levelController;
[SerializeField] private Collider2D spikeHitbox;
```

Behavior:

- `SetFrame(1)` and `SetFrame(5)` make the trap safe.
- `SetFrame(2)`, `SetFrame(3)`, and `SetFrame(4)` make the trap dangerous.
- Frame-specific wrapper methods call `SetFrame`.
- If the trap becomes dangerous while the ball is overlapping, call `levelController.FailAttempt()`.
- If the ball enters or stays in the hitbox while dangerous, call `levelController.FailAttempt()`.
- If `levelController` is not assigned, do nothing instead of throwing.
- If `spikeHitbox` is assigned, keep it trigger-enabled by checking setup in `Reset()` or `Awake()` only if that does not fight Unity authoring.

Collision/trigger callbacks:

- `AnimatedSpikeTrap` stays on the parent trap object.
- `AnimatedSpikeTrapHitbox` lives on the child `SpikeHitbox` object and forwards trigger callbacks to the parent trap.
- `AnimatedSpikeTrap` auto-configures the child hitbox relay when the assigned hitbox is on a different GameObject.

Final implementation:

- Put `AnimatedSpikeTrap` on the parent trap object.
- Put `AnimatedSpikeTrapAnimationEvents` on the `Visual` child with the `Animator`.
- Put the trigger `Collider2D` on the `SpikeHitbox` child.
- The trap can automatically find the scene `LevelController` and a child named `SpikeHitbox`, but explicit Inspector assignment is still acceptable.

### Task 2: Add Edit Mode Tests

Add `Assets/Tests/EditMode/AnimatedSpikeTrapTests.cs`.

Test cases:

- `SetFrame1_MakesTrapSafe`
- `SetFrame5_MakesTrapSafe`
- `SetFrame2_MakesTrapDangerous`
- `SetFrame3_MakesTrapDangerous`
- `SetFrame4_MakesTrapDangerous`
- `SetFrameSafeToDangerous_FailsWhenBallAlreadyOverlapping`
- `SafeFrame_DoesNotFailWhenBallOverlaps`

Testing approach:

- Instantiate a `LevelController` in a test GameObject.
- Instantiate an `AnimatedSpikeTrap`.
- Use reflection only for private serialized field assignment, matching existing test style.
- Add a ball GameObject with `Rigidbody2D` and `BallLauncher` where callback simulation or overlap state requires identifying the ball.
- If Unity physics callbacks are hard to drive deterministically in Edit Mode, expose a small internal/testable method only if necessary. Prefer testing public frame behavior and collision behavior through Unity messages where feasible.

### Task 3: Create Unity Authoring Instructions

Document the manual Unity setup in the implementation notes or final response.

Steps for the user:

1. Create or select the animated spike trap object.
2. Add the `AnimatedSpikeTrap` script to the parent trap object.
3. Assign the scene `LevelController`, or let the script find it at runtime.
4. Assign the `SpikeHitbox` `Collider2D`, or name the child object `SpikeHitbox` and let the script find it at runtime.
5. Set the hitbox collider to `Is Trigger`; the script also enforces this at runtime.
6. Size the hitbox to the pit core area, slightly smaller than the visible hole.
7. Add `AnimatedSpikeTrapAnimationEvents` to the `Visual` child that owns the `Animator`.
8. Add animation events:
   - Frame 1 calls `SetFrame1`
   - Frame 2 calls `SetFrame2`
   - Frame 3 calls `SetFrame3`
   - Frame 4 calls `SetFrame4`
   - Frame 5 calls `SetFrame5`

### Task 4: Preserve Existing Hazard Behavior

Confirm no behavior changes are made to:

- `Hazard`
- `MovingHazard`
- `LevelController`
- Ball launch scripts
- Goal scripts

If an implementation issue requires touching any of these files, stop and update the plan before editing.

### Task 5: Add Child Hitbox Relay

Implementation revealed one necessary Unity setup detail: when the visible animation and behavior script live on a root object but the hitbox collider lives on a child object, Unity trigger callbacks are received by the child collider object, not automatically by the root behavior.

Add a small `AnimatedSpikeTrapHitbox` relay component that:

- Lives on the assigned child hitbox object.
- Requires a `Collider2D`.
- Forwards `OnTriggerEnter2D`, `OnTriggerStay2D`, and `OnTriggerExit2D` to the owning `AnimatedSpikeTrap`.
- Is added/configured by `AnimatedSpikeTrap` during `Awake` when the assigned hitbox is on a different GameObject.

### Task 6: Add Animation Event Relay

Implementation revealed another Unity setup detail: if the `Animator` stays on the `Visual` child, animation events look for methods on the `Visual` GameObject. The main `AnimatedSpikeTrap` behavior is on the parent, so events such as `SetFrame2` will not reach it directly.

Add `AnimatedSpikeTrapAnimationEvents` for the `Visual` child:

- Lives on the same GameObject as the `Animator`.
- Finds the parent `AnimatedSpikeTrap` automatically.
- Exposes `SetFrame(int)` and `SetFrame1` through `SetFrame5`.
- Forwards animation events to the parent trap behavior.

## Verification

Run a compile check:

```powershell
& 'C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe' 'My project (2).sln' /t:Build /p:Configuration=Debug /p:Platform='Any CPU'
```

Run Unity Edit Mode tests if Unity is not already open:

```powershell
& 'C:\Program Files\Unity\Hub\Editor\2022.3.30f1\Editor\Unity.exe' -projectPath . -runTests -testPlatform EditMode -batchmode -quit
```

If Unity is already open and batch tests cannot run, report that explicitly and use MSBuild only as a compile fallback.

## Manual Play Mode Checks

In Unity Play Mode:

1. Place the animated spike trap in a prototype scene.
2. Assign the scene `LevelController`.
3. Confirm the animation calls the frame methods in order.
4. Confirm the ball can overlap the hitbox during frames 1 and 5 without failure.
5. Confirm the ball fails when entering the hitbox during frames 2, 3, or 4.
6. Confirm a ball already sitting in the hitbox fails as soon as the trap switches to frame 2, 3, or 4.
7. Confirm failure uses the black wipe reset and returns to `Ready`.
8. Confirm existing fixed hazards and moving hazards still trigger failure normally.
9. Confirm the hitbox feels fair near the visible pit edge and adjust the collider size if needed.

Current manual result:

- The user confirmed the trap resets the ball when the ball touches the spike during dangerous frames after adding animation events to the `Visual` animation clip.
- Temporary diagnostic logs used during setup were removed after the behavior was confirmed.

## Documentation Updates

After implementation:

- Add an implementation status section to `docs/specs/2026-06-04/animated-spike-trap-spec.md`.
- Mention created script and test files.
- Record verification performed and any pending Unity Play Mode checks.

## Risks

- Unity animation events must be added to the visual animation clip and should call `SetFrame1` through `SetFrame5` on `AnimatedSpikeTrapAnimationEvents`.
- Trigger callbacks require compatible 2D physics setup. The ball already has `Rigidbody2D` through `BallLauncher`, but scene setup should still be checked.
- If the hitbox is too large, players may feel the trap is unfair near the pit edge. Manual collider tuning is required.
- If the hitbox is too small, the trap may look dangerous but allow the ball to pass through visible spikes. Manual Play Mode testing is required.
