# Aim Arrow Launch Threshold

## Symptom

When the player dragged the ball slightly beyond the cancel range and released quickly, the ball launched even though the aiming arrow had not clearly appeared. This made the player feel like the drag did not register, but the ball still fired.

## Root Cause

`BallLauncher.OnMouseUp()` recalculated the current drag distance and launched if it was outside `cancelRadius`. This meant launch eligibility could become true on release even if the aiming arrow had never been shown during drag.

## Fix

Added a `hasValidAim` flag in `BallLauncher`.

- `hasValidAim` becomes true only after the arrow is shown during a valid drag.
- Releasing the mouse launches only when `hasValidAim` is true and the drag is still outside `cancelRadius`.
- If the arrow was never shown, releasing cancels the action.

## Verification

Manual Play Mode test:

1. Press the ball.
2. Drag slightly or release before the arrow clearly appears.
3. Confirm the ball does not launch.
4. Drag until the arrow appears.
5. Release and confirm the ball launches.

## Notes

The player-facing rule is now simple: if the arrow is visible, release launches; if the arrow is not visible, release cancels.
