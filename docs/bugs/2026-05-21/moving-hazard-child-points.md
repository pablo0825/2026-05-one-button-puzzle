# Moving Hazard Child Points

## Symptom

After moving `MovePoint_Left` and `MovePoint_Right` under `MovingHazard` in the Hierarchy, the moving hazard traveled off-screen during Play Mode. After a later fix, another issue appeared: when the ball hit the moving hazard and the level reset, the hazard resumed moving from the collision position instead of its original left endpoint.

## Root Cause

The path points were children of `MovingHazard`, so their world positions changed whenever the parent hazard moved.

The original movement logic read `startPoint.position` and `endPoint.position` during movement and reset. Because those points moved with the parent, the target positions were not stable. The reset logic also re-cached the point positions after collision, which overwrote the original path with the hazard's current moved position.

## Fix

Updated `MovingHazard` to cache endpoint world positions once at Play start.

- `EnsurePathCached()` stores `startPosition` and `endPosition` only once.
- `ResetHazard()` returns the hazard to the cached `startPosition`.
- Movement uses cached positions instead of live child transform positions.
- Play Mode gizmos draw the cached path, making the actual runtime path visible.

## Verification

Manual Play Mode test:

1. Keep `MovePoint_Left` and `MovePoint_Right` as children of `MovingHazard`.
2. Press Play and confirm the hazard moves only between the intended endpoints.
3. Launch the ball into the moving hazard.
4. Confirm the level resets.
5. Confirm the hazard returns to the original left endpoint, not the collision position.

## Notes

Child endpoint objects are useful for Hierarchy organization, but moving parent objects cannot use live child world positions as path targets unless the path is intentionally local-space based.
