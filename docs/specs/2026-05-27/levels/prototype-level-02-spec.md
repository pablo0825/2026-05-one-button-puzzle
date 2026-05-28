# Prototype Level 02 Spec

## Planned Level

Prototype Level 02 is a timing-focused level that uses existing prototype systems:

- Ball launch
- Aim arrow
- Fixed hazards
- Moving hazards
- Goal trigger
- Out-of-bounds reset

No new gameplay feature is planned for this level.

## Level Goal

The player must launch the ball from the lower area to the goal near the upper area while avoiding two moving hazards.

## Player Learning

This level teaches the player to observe multiple moving hazards and wait for a shared safe timing window before launching.

Level 01 introduced moving hazards. Level 02 should make the timing requirement clearer by using two moving hazards instead of one.

## Layout

Recommended high-level layout:

```text
Goal

Upper fixed-wall gap with upper MovingHazard

Lower fixed-wall gap with lower MovingHazard

Ball
```

- Ball starts near the lower center.
- Goal sits near the upper center or slightly offset.
- Fixed walls create two horizontal gate areas.
- Each gate area has one moving hazard.
- The path should be readable as one main vertical route.

## Objects

### Ball

- Starts in the lower portion of the level.
- Uses the existing `BallLauncher`, `BallVisualFeedback`, and `AimArrow` setup.
- Does not require new launch rules.

### Goal

- Placed above the moving hazard gates.
- Uses the existing `GoalTrigger`.
- Should remain visually readable above the floor and hazards.

### Fixed Hazards

- Used to shape the route and define the two gate areas.
- Should not create a very narrow precision-only shot.
- Should guide the player toward the timing challenge.

### Moving Hazards

- Two moving hazards are used.
- Both move horizontally.
- The lower moving hazard should be slightly slower.
- The upper moving hazard may be slightly faster or offset in timing.
- Their movement should create moments where both gates are open at the same time.

## Rules

- The player clears the level by touching the goal.
- Touching any fixed hazard causes failure and reset.
- Touching either moving hazard causes failure and reset.
- Leaving the boundary causes failure and reset.
- The level should be possible with one clean launch.
- The level should not require bouncing off walls.
- The level should not require a perfect pixel-level shot.
- The main challenge should be timing, not complex aiming.

## Test Case

- Start the level and wait without launching.
  - Expected: both moving hazards continue moving and periodically expose a safe route.
- Launch while either moving hazard blocks the route.
  - Expected: ball hits a hazard and the level resets.
- Launch during the shared safe timing window.
  - Expected: ball can pass both moving hazards and reach the goal.
- Launch too far left or right.
  - Expected: ball hits fixed hazards or leaves bounds and resets.
- Touch the goal.
  - Expected: level enters clear state.
- Reset after failure.
  - Expected: ball returns to start, moving hazards return to their intended paths, and no visual feedback remains stuck.

## Notes

- Use this level to test whether two moving hazards are readable on a vertical mobile screen.
- Keep the first version simple. If the level feels too easy, adjust hazard speed or timing offset before adding more objects.
- If the level feels too hard, widen the fixed-wall gaps before changing launch force.
- Do not add new systems such as timers, keys, switches, bounce pads, or multi-shot rules in this level.
