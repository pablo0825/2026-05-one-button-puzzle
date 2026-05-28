# Prototype Level 02 Implementation Plan

## Goal

Create Prototype Level 02 as a timing-focused level using the existing prototype systems. The level should use two moving hazards and require the player to wait for a shared safe timing window before launching.

## Source Spec

- `docs/specs/2026-05-27/levels/prototype-level-02-spec.md`

## Scope

This plan changes level content only.

Do:

- Duplicate the completed Level 01 scene.
- Reposition existing gameplay objects.
- Add a second moving hazard.
- Shape two gate areas with fixed hazards.
- Tune moving hazard paths and speeds.
- Test reset, failure, and clear behavior.

Do not:

- Change launch force logic.
- Change aim arrow logic.
- Change hazard scripts.
- Add new gameplay systems.
- Add bounce, timers, keys, switches, or multi-shot rules.

## Scene Setup

### Step 1: Duplicate The Current Scene

In Unity Project window:

1. Find the completed first prototype scene.
2. Duplicate it.
3. Rename the duplicate to:

```text
PrototypeLevel02.unity
```

If the current scene is still named `SampleScene.unity`, duplicate it and rename the duplicate to `PrototypeLevel02.unity`.

Recommended location:

```text
Assets/Scenes/PrototypeLevel02.unity
```

### Step 2: Open Level 02

Open `PrototypeLevel02.unity`.

Confirm the scene contains:

```text
LevelController
Ball
AimArrow
Goal
OutOfBoundsDetector
FixedWall objects
MovingHazard
ClearText
Grid / FloorTilemap if present
```

Do not delete working script references from the copied scene.

## Level Layout

### Step 3: Place The Ball

Place `Ball` near the lower center of the portrait screen.

Suggested starting position:

```text
X = 0
Y = -3.6
Z = 0
```

The exact value can be adjusted to match the camera and floor layout.

### Step 4: Place The Goal

Place `Goal` near the upper center or slightly offset.

Suggested starting position:

```text
X = 0
Y = 3.6
Z = 0
```

The goal should be reachable by one clean launch when both moving hazards expose the route.

### Step 5: Build Two Gate Areas

Use fixed hazards to create two horizontal gate areas:

```text
Goal

Upper gate

Lower gate

Ball
```

Suggested gate positions:

```text
Upper gate Y = 1.4
Lower gate Y = -0.8
```

Each gate should have a readable central route. Avoid making the gap so narrow that the level becomes a precision-only shot.

## Moving Hazards

### Step 6: Configure Lower Moving Hazard

Use the copied `MovingHazard` as the lower moving hazard.

Rename it:

```text
MovingHazard_Lower
```

Suggested setup:

```text
Position Y = -0.8
Movement direction = horizontal
Speed = slower than upper hazard
```

Suggested path points:

```text
MovePoint_Left X = -1.2
MovePoint_Right X = 1.2
```

### Step 7: Create Upper Moving Hazard

Duplicate `MovingHazard_Lower`.

Rename the duplicate:

```text
MovingHazard_Upper
```

Suggested setup:

```text
Position Y = 1.4
Movement direction = horizontal
Speed = slightly faster than lower hazard
```

Suggested path points:

```text
MovePoint_Left X = -1.2
MovePoint_Right X = 1.2
```

If the two hazards move in sync and the level feels too easy, offset one hazard's starting position by placing it closer to the opposite path point before entering Play Mode.

### Step 8: Confirm Moving Hazard References

For each moving hazard:

```text
MovingHazard_Lower
MovingHazard_Upper
```

Confirm its `MovingHazard` script references the correct child points:

```text
MovePoint_Left
MovePoint_Right
```

Each moving hazard should own its own path point children. Do not share the same path point objects between both hazards.

## Visual And Sorting

### Step 9: Confirm Visual Layers

Use the existing sorting order pattern:

```text
FloorTilemap / Background: behind gameplay
Fixed hazards: above floor
Moving hazards: above floor
Goal: above floor
Ball: above hazards or clearly readable
AimArrow: above ball
```

If any object disappears behind the floor, raise its `SpriteRenderer > Order in Layer`.

## Test Plan

### Step 10: Basic Launch Test

Enter Play Mode.

Test:

```text
Drag and release Ball.
Expected: Ball launches normally and AimArrow works.
```

### Step 11: Moving Hazard Timing Test

Wait without launching.

Expected:

```text
Both moving hazards continue moving.
There are moments where both gates are open.
```

Launch while one gate is blocked.

Expected:

```text
Ball hits a moving hazard.
Level resets.
```

Launch during the shared safe timing window.

Expected:

```text
Ball can pass both moving hazards.
Ball can reach Goal.
```

### Step 12: Failure And Reset Test

Test these cases:

```text
Hit fixed hazard -> reset
Hit lower moving hazard -> reset
Hit upper moving hazard -> reset
Leave bounds -> reset
Reach goal -> clear
```

After each reset:

```text
Ball returns to start.
Moving hazards return to their intended paths.
Aim arrow and ball visual feedback do not remain stuck.
```

## Tuning Notes

If too easy:

- Increase upper hazard speed slightly.
- Offset upper and lower hazard timing.
- Narrow the fixed-wall gaps slightly.

If too hard:

- Widen the gate gaps.
- Slow the upper hazard.
- Make the two hazards expose the route at the same time more often.

Tune hazard timing before changing launch force.

## Completion Criteria

Level 02 is ready when:

- It can be cleared with one launch.
- The main challenge is waiting for the two moving hazards.
- Failure and reset behavior still works.
- The level is readable on the 9:16 Game view.
- No new gameplay code is required.
