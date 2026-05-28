# Out-of-Bounds Detector Spec

## Planned Feature

This feature adds an invisible gameplay boundary for the portrait prototype. When the launched ball leaves the playable area, the attempt fails and reuses the existing level reset flow.

## User Story

As a player, when the ball flies out of the playable area, I want the game to automatically fail and reset the attempt so the prototype never gets stuck with the ball off-screen.

## Input/Output

- Input: ball position, boundary center, boundary size, and current `LevelState`.
- Output: call `LevelController.FailAttempt()` when the launched ball leaves the boundary.

## Rules

- The boundary is visible in the Scene view through Gizmos.
- The boundary is invisible in the Game view.
- The boundary is rectangular.
- Boundary center and size are editable in the Inspector.
- The boundary should be slightly larger than the visible 9:16 camera area.
- Out-of-bounds detection only runs during `Launched`.
- `Ready`, `Aiming`, `Failed`, and `Cleared` do not trigger out-of-bounds failure.
- When the ball leaves the boundary, reuse the existing failure flow:
  - stop ball and moving hazards;
  - wait about `0.5` seconds;
  - reset the ball to start;
  - reset moving hazards to their start positions;
  - return to `Ready`.
- Do not use physical boundary walls.
- Do not bounce the ball back into the level.
- Do not reload the Scene.
- Do not show the boundary to the player.

## Test Case

- Launch the ball above the visible screen.
  - Expected: failure triggers and the ball resets.
- Launch the ball left or right out of the visible screen.
  - Expected: failure triggers and the ball resets.
- Keep the ball inside the boundary.
  - Expected: no failure occurs.
- Leave the ball at the start before launch.
  - Expected: no failure occurs.
- Clear the level, then let the ball position remain outside the boundary if physics carries it.
  - Expected: clear state remains; no out-of-bounds failure overrides it.

## Notes

Recommended script path:

```text
Assets/Scripts/Level/OutOfBoundsDetector.cs
```

Recommended scene object:

```text
OutOfBoundsDetector
```

Recommended first portrait boundary:

```text
Boundary Center: X 0, Y 0
Boundary Size: X 6.2, Y 10.8
```
