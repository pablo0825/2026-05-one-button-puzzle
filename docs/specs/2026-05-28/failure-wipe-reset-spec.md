# Failure Wipe Reset Spec

## Purpose

This feature changes the failure reset presentation. When the ball touches a hazard, the level should no longer appear to reset abruptly. Instead, a black screen wipe moves from left to right until the screen is covered, then the ball and hazards reset while covered, then the black wipe reveals the reset view from left to right.

The goal is to make failure feel clear and intentional while preserving the current fast retry rhythm.

## User Story

As a player, when the ball touches a dangerous obstacle, I want a black screen wipe to sweep from left to right before the level resets, so I can clearly understand that the attempt failed and the game is preparing the next retry.

After the wipe covers the screen, the ball should reappear at the starting position and the level should return to the ready state.

## Input/Output

- Input: ball collision with a fixed hazard, moving hazard, or other failure source that uses the existing failure flow.
- Output: level enters `Failed`, active gameplay objects stop, a black wipe covers the screen from left to right, the attempt resets while covered, then the wipe reveals the reset view from left to right and the level returns to `Ready`.

## Rules

- Hazard collision still causes failure.
- Failure still uses the centralized `LevelController.FailAttempt()` flow.
- The ball stops immediately when failure starts.
- Moving hazards stop immediately when failure starts.
- A black overlay covers the screen from left to right.
- After reset, the overlay reveals the reset view from left to right by moving its left edge rightward until the overlay leaves the screen.
- The player cannot aim, drag, launch, or otherwise control the ball during the wipe.
- The attempt resets only after the screen is fully covered or visually near fully covered.
- Reset returns the ball to its start position and clears velocity.
- Reset returns moving hazards to their intended start positions.
- Ball visual feedback, including trail, charge scale, shake, and pulse, should not remain stuck after reset.
- After reset is complete, the black overlay wipes away from left to right, and the level state returns to `Ready`.
- The full failure-to-ready duration should stay short enough to support quick retries, ideally around `0.5` to `0.8` seconds unless later tuning shows a better value.
- The default timing should use a slightly slower cover and faster reveal, currently `0.4` seconds to cover and `0.25` seconds to reveal.
- The same wipe reset can be reused for out-of-bounds failure so all failure cases feel consistent.

## Non-Goals

- Do not change ball launch direction, launch force, drag rules, or physics tuning.
- Do not change hazard collision detection rules.
- Do not make the ball bounce, slide, or continue after touching a hazard.
- Do not reload the whole Scene for a normal retry.
- Do not change goal clear behavior.
- Do not add health, lives, score penalties, timers, or fail counters.
- Do not allow player input during the failure wipe.
- Do not use the wipe for ordinary non-failure collisions.
- Do not change the basic responsibilities of `Hazard`, `MovingHazard`, or `BallLauncher`.

## Acceptance Criteria

- When the ball hits a fixed hazard, the black wipe starts and the attempt resets.
- When the ball hits a moving hazard, the black wipe starts and the attempt resets.
- During the wipe, the ball and moving hazards are stopped.
- During the wipe, the player cannot begin aiming or launch again.
- After the wipe covers the screen, the ball returns to its starting position.
- After reset, moving hazards return to their intended start positions.
- After reset, the ball trail and launch feedback are cleared.
- After the reveal wipe finishes, the level returns to `Ready` and the player can aim again.
- The level does not load a new Scene after failure.
- Goal clear behavior remains unchanged.

## Implementation Notes

- Keep failure ownership inside `LevelController`.
- Add a small visual transition component for the black wipe instead of putting UI animation details directly into hazard scripts.
- `Hazard` should continue to report failure through `LevelController.FailAttempt()`.
- The wipe should use a screen-space overlay so it works consistently across the portrait `9:16` layout and different window sizes.
- The reset should happen while the overlay fully covers the screen, so object repositioning is hidden from the player.
- The reveal phase should expose the reset view from left to right rather than simply hiding the overlay instantly.
- If the wipe is implemented with UI, it should live on a Canvas and be above gameplay visuals.

## Test Cases

- Launch the ball into a fixed hazard.
  - Expected: ball stops, wipe plays, ball resets, level returns to `Ready`.
- Launch the ball into a moving hazard.
  - Expected: moving hazards stop, wipe plays, ball and hazards reset, level returns to `Ready`.
- Try to drag the ball during the wipe.
  - Expected: aiming does not start and no launch occurs.
- Let the ball leave the boundary, if the level has an out-of-bounds detector.
  - Expected: the same wipe reset flow is used.
- Touch the goal.
  - Expected: level clear behavior still happens and the failure wipe does not play.

## Implementation Status

Implemented in:

- `Assets/Scripts/Level/FailureWipeTransition.cs`
- `Assets/Scripts/Level/LevelController.cs`
- `Assets/Scripts/Prototype.Runtime.asmdef`
- `Assets/Tests/EditMode/FailureWipeTransitionTests.cs`
- `Assets/Tests/EditMode/LevelControllerTests.cs`

The wipe overlay is created automatically at runtime when `LevelController` has no manually assigned `FailureWipeTransition`. This avoids requiring each prototype scene to store a dedicated Canvas object while still using a screen-space overlay. The transition uses two phases: cover from left to right, reset while fully covered, then reveal from left to right. The current default timing is `0.4` seconds for cover and `0.25` seconds for reveal.

Verified so far:

- MSBuild solution build succeeds with `0` errors.

Pending manual verification:

- Unity EditMode test run, because the project was already open in another Unity Editor instance during command-line verification.
- Play Mode checks for fixed hazard failure, moving hazard failure, out-of-bounds failure, input lockout during wipe, and unchanged goal clear behavior.
