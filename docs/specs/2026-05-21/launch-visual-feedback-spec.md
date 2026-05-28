# Launch Visual Feedback Spec

## Planned Features

This spec defines visual feedback improvements for the prototype ball launch:

1. Drag charge feedback
2. Launch moment feedback
3. Flight speed feedback
4. Drag charge micro-shake
5. Aim arrow charge feedback

The goal is to make launching feel stronger and more satisfying without changing the current aiming rules, launch direction, launch force formula, collision rules, or level reset flow.

## Scope Decision

This feature should be implemented in phases.

First phase:

- Drag charge feedback through ball scale.
- Flight speed feedback through a Trail Renderer.

Second phase:

- Launch moment feedback through a ball visual pulse.

Third phase:

- Drag charge micro-shake while the player is validly aiming.

Fourth phase:

- Aim arrow color and width changes while the player is validly aiming.
- Aim arrow visual may be upgraded from a simple rectangle to a true arrow made from an arrow body and arrow head.

Later phase:

- Impact ring, particles, screen shake, phone vibration, or sound if the first four phases still lack impact.

## 1. Drag Charge Feedback

### User Story

As a player, while dragging the ball to aim, I want the ball to visually react to drag strength so I can feel that power is being built up before release.

### Input/Output

- Input: current drag distance, `cancelRadius`, `maxDragDistance`, and current level state.
- Output: ball visual scale or mild charge intensity.

### Rules

- Charge feedback only appears during valid aiming.
- Drag below `cancelRadius` shows no charge feedback.
- Drag beyond `cancelRadius` starts charge feedback.
- Longer drag distance makes the feedback stronger.
- First implementation should use ball visual scale only.
- Third phase may add a very small visual-only micro-shake while valid aiming.
- Recommended first scale range: `1.0` at no charge to about `0.85` at max charge.
- Charge feedback stops when launch is canceled.
- Charge feedback stops when the ball launches.
- Charge feedback stops on fail, reset, or clear.
- Charge feedback must not modify Rigidbody2D velocity, launch force, launch direction, or collision logic.
- Charge feedback should affect only visuals. If possible, scale a child visual object instead of the root object that owns the collider.
- Micro-shake must affect only the visual child local position and must reset to the original local position when aiming ends.

### Test Case

- Press the ball without dragging past `cancelRadius`.
  - Expected: no visible charge feedback.
- Drag past `cancelRadius`.
  - Expected: ball begins to visually compress or shrink.
- Drag farther.
  - Expected: charge feedback becomes stronger but remains readable.
- Drag farther after third phase.
  - Expected: micro-shake becomes slightly more visible but remains subtle.
- Drag back inside `cancelRadius`.
  - Expected: ball returns to normal.
- Release to launch.
  - Expected: charge feedback stops.
- Fail, reset, or clear.
  - Expected: ball returns to normal visual scale.

### Notes

Avoid strong shaking. The third phase allows only a very small micro-shake because this is a precision aiming game and the shake must not interfere with reading the launch direction.

## 2. Launch Moment Feedback

### User Story

As a player, when I release a valid drag and the ball launches, I want a short visual response that makes the release feel intentional and powerful.

### Input/Output

- Input: valid launch event.
- Output: short launch visual such as a pulse, flash, or impact ring.

### Rules

- Launch feedback plays only on successful launch.
- Launch feedback does not play when launch is canceled.
- Second phase should use a ball visual pulse.
- On valid launch, the ball visual briefly scales up to about `1.15`, then returns to normal.
- Pulse duration should be about `0.15` seconds.
- The pulse affects only the visual child object, not the root object that owns Rigidbody2D and CircleCollider2D.
- Launch feedback must not affect physics, collision, damage, or obstacle behavior.
- Launch feedback should not hide the ball, gap, moving hazard, or goal.
- Pulse stops and resets on fail, reset, or clear.
- Pulse must not play on canceled launch.

### Test Case

- Valid drag release.
  - Expected: ball visual quickly pulses larger and returns to normal.
- Release inside cancel range.
  - Expected: no launch feedback.
- Reset after failure.
  - Expected: no lingering launch feedback remains.
- Reach the goal.
  - Expected: pulse does not continue or create new gameplay effects.

### Notes

Second phase should implement only the quick ball visual pulse. Do not implement impact ring, particles, screen shake, or sound in this phase.

## 3. Flight Speed Feedback

### User Story

As a player, after the ball launches, I want to see a clear sense of motion so the ball feels faster and more forceful while flying.

### Input/Output

- Input: ball launch, ball reset, fail state, and clear state.
- Output: visible trail during flight and cleared trail on reset.

### Rules

- Trail appears only after a valid launch.
- Trail is hidden or cleared before launch.
- Trail is cleared when the ball resets.
- Trail stops on fail and clear.
- Trail must not affect collision or physics.
- Trail should be short enough that it does not obscure the gaps or moving hazard.
- First implementation should use Unity `TrailRenderer`.

### Test Case

- Launch the ball.
  - Expected: trail appears behind the ball.
- Cancel launch.
  - Expected: no trail appears.
- Hit a hazard or leave bounds.
  - Expected: trail stops and clears when the ball resets.
- Reach the goal.
  - Expected: trail stops or fades without creating new gameplay effects.

### Notes

Suggested initial Trail Renderer values:

```text
Time: 0.15 to 0.25
Start Width: near ball diameter
End Width: 0
Material: simple unlit or sprite material
Color: slightly transparent version of the ball color
```

## 4. Drag Charge Micro-Shake

### User Story

As a player, while dragging the ball with a valid aim, I want the ball to shake very slightly so it feels like energy is building up before launch.

### Input/Output

- Input: current aim strength from `0` to `1`, current aiming state, cancel state, launch, reset, fail, and clear.
- Output: small visual-only local position offset on the ball visual child.

### Rules

- Micro-shake runs only during valid aiming.
- Micro-shake does not run below `cancelRadius`.
- Micro-shake intensity increases with drag strength.
- Micro-shake stops immediately when the drag returns inside `cancelRadius`.
- Micro-shake stops when the ball launches.
- Micro-shake stops on fail, reset, or clear.
- Micro-shake affects only `BallVisual.localPosition`.
- Micro-shake must reset `BallVisual.localPosition` to its original local position when stopped.
- Recommended max shake offset is `0.04` to `0.06` Unity units.
- Recommended frequency is `30` to `45`.
- Prefer smooth pseudo-shake using `sin` and `cos` over random jitter.
- Micro-shake must not affect Rigidbody2D, CircleCollider2D, launch force, launch direction, hazards, goal, or boundary logic.

### Test Case

- Drag below `cancelRadius`.
  - Expected: no shake; visual local position stays at original.
- Drag beyond `cancelRadius`.
  - Expected: subtle shake begins.
- Drag farther.
  - Expected: shake becomes slightly stronger but not distracting.
- Drag back inside `cancelRadius`.
  - Expected: shake stops and visual returns to original local position.
- Release to launch.
  - Expected: shake stops before or as launch pulse begins.
- Fail, reset, or clear.
  - Expected: shake stops and visual local position resets.

### Notes

This is not camera shake and not phone vibration. It is a small local motion on the ball visual only.

## 5. Aim Arrow Charge Feedback

### User Story

As a player, while dragging the ball to aim, I want the arrow to change color and feel slightly more tense as drag strength increases, so the current launch power is easier to read.

### Input/Output

- Input: current aim strength from `0` to `1`, launch direction, and valid aiming state.
- Output: arrow length, arrow width, and arrow color.
- Output may also include separate arrow body and arrow head visuals.

### Rules

- Aim arrow charge feedback runs only during valid aiming.
- Below `cancelRadius`, the arrow remains hidden and resets its visual state.
- Arrow length continues to represent launch direction and approximate force.
- Arrow color interpolates from a low-charge color to a high-charge color.
- Recommended low-charge color is white or pale blue.
- Recommended high-charge color is cyan or light blue.
- Do not use red or orange as high-charge colors because those may conflict with danger obstacle colors.
- Arrow width may increase slightly with aim strength.
- Recommended first width range is `0.18` to `0.28`.
- Width change must remain subtle enough that it does not cover gaps, hazards, or the goal.
- If rectangle width feedback is not visually clear enough, replace the single rectangle visual with a true arrow visual.
- The true arrow visual should use two child objects:
  - `ArrowBody`: a scalable rectangle that represents direction and drag length.
  - `ArrowHead`: a triangle or arrowhead sprite that stays readable at the front of the arrow.
- `ArrowBody` length increases with drag strength.
- `ArrowBody` width may increase slightly with drag strength.
- `ArrowBody` should stay centered on the ball origin while scaling, so it extends both forward and backward from the ball center.
- `ArrowHead` follows the end of `ArrowBody`.
- `ArrowHead` should attach to the forward end of `ArrowBody`, not the center of `ArrowBody`.
- `ArrowHead` may scale slightly with drag strength to strengthen the feeling of launch power.
- `ArrowBody` and `ArrowHead` should use the same charge color interpolation.
- True arrow layout should account for the original sprite bounds when scaling, so the visual target length matches the intended world length.
- `ArrowBody` must not visually pass through `ArrowHead`.
- Launch and cancel both hide the arrow and reset color and width.
- This feedback must not change launch force, launch direction, collision, hazards, goal, boundary, or level state logic.

### Test Case

- Drag below `cancelRadius`.
  - Expected: arrow remains hidden.
- Drag slightly beyond `cancelRadius`.
  - Expected: arrow appears with low-charge color and base width.
- Drag farther.
  - Expected: arrow becomes closer to high-charge color and slightly wider.
- Drag farther after true arrow upgrade.
  - Expected: arrow body extends from the ball center in both directions, arrow head stays attached to the forward end, and the whole arrow reads as a launch direction.
- Use a wide arrow body sprite.
  - Expected: arrow body still scales to the intended world length and does not pass through the arrow head.
- Cancel drag.
  - Expected: arrow hides and resets color and width.
- Release to launch.
  - Expected: arrow hides and resets color and width.

### Notes

This is not a trajectory prediction line and not a power bar. It is a small visual improvement to the existing arrow.

The true arrow upgrade should be preferred if the current rectangle arrow does not make width and tension changes readable enough during playtesting. The goal is readability and launch feel, not decorative complexity.

## Out of Scope

- No launch force formula changes.
- No new trajectory prediction.
- No screen shake in the first version.
- No sound effects.
- No particle system requirement.
- No impact ring in the second phase.
- No collider scaling.
- No large random jitter.
- No camera shake.
- No phone vibration.
- No trajectory prediction line.
- No separate power bar UI.
- No red or orange high-charge arrow color in the first implementation.
- No complex arrow animation or particle effect for the true arrow upgrade.
- No scoring or combo feedback.
- No changes to hazard, goal, or boundary logic.
- No player-visible UI power bar.

## Self-Review

- The spec keeps visual feedback separate from gameplay rules.
- Drag charge affects only aiming visuals.
- Flight trail affects only launched visuals.
- Launch moment feedback is defined as a second phase ball visual pulse.
- Drag charge micro-shake is defined as a third phase and remains visual-only.
- Aim arrow charge feedback is defined as a fourth phase and remains arrow-visual-only.
- The true arrow upgrade is defined as a visual readability improvement and does not change launch behavior.
- The true arrow layout defines center-based body scaling from the ball origin, with the arrow head attached to the forward end.
- The first, second, third, and fourth phases are small enough to implement without risking the existing working prototype.
