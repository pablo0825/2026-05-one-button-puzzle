# Prototype Level 01 Spec

## Planned Features

This prototype will implement the following features:

1. Ball launch
2. Drag aiming arrow
3. Fixed hazards
4. Moving hazards
5. Goal trigger
6. Level state and reset flow

The purpose is to validate the first prototype level, "Gap and Timing": drag to aim, release to launch, pass through wall gaps, avoid a moving hazard, and reach the goal.

## Spec Approach

This spec is organized by single responsibility. Each feature owns one clear behavior area and communicates through level state changes instead of each object controlling the whole game flow.

## 1. Ball Launch

### User Story

As a player, when I drag the ball and release, the ball launches in the intended direction with force based on drag distance.

### Input/Output

- Input: mouse press on the ball, mouse drag position, mouse release.
- Output: the ball receives Rigidbody2D velocity or force and enters the launched state.

### Rules

- The ball launches opposite the drag direction.
- Longer drag distance creates stronger launch force.
- Launch force has minimum and maximum limits.
- The ball can only launch from `Ready` or `Aiming`.
- After launch, the player cannot control the ball again.
- The ball does not use rebound-based puzzle behavior; hazard collision causes failure.

### Test Case

- Drag downward and release: the ball moves upward.
- Drag farther: the ball launches faster than a short valid drag.
- Release inside cancel radius: the ball does not launch.
- Try dragging after launch: no second launch occurs.

### Notes

Use Rigidbody2D for movement, but keep the prototype focused on aim, timing, and failure clarity.

## 2. Drag Aiming Arrow

### User Story

As a player, while dragging the ball, I want an arrow to show the launch direction and approximate force.

### Input/Output

- Input: current drag vector from ball position to mouse position.
- Output: visible arrow direction, length, and hidden/cancel state.

### Rules

- The arrow points toward the ball's launch direction, not the mouse drag direction.
- The arrow appears only during valid aiming.
- Arrow length increases with drag distance and is clamped to a maximum.
- If drag distance is below `cancelRadius`, the arrow hides and release cancels launch.
- The arrow disappears after launch or cancel.

### Test Case

- Start dragging beyond cancel radius: arrow appears.
- Move mouse around ball: arrow updates direction.
- Drag farther: arrow becomes longer.
- Move back inside cancel radius: arrow disappears.
- Release after arrow disappears: no launch occurs.

### Notes

Do not add trajectory prediction, impact preview, or a numeric power meter in this prototype.

## 3. Fixed Hazards

### User Story

As a player, when the ball hits a fixed obstacle, I want the attempt to fail clearly and reset quickly.

### Input/Output

- Input: ball collision with a fixed hazard.
- Output: level enters `Failed`, ball stops, then the level resets after a short delay.

### Rules

- Fixed hazards are static danger objects.
- Collision with the ball causes failure.
- On failure, pause for about `0.5` seconds before reset.
- Reset returns the ball to the start position and clears velocity.
- Fixed hazards do not move, break, or bounce the ball.

### Test Case

- Ball hits a wall: failure triggers.
- After about `0.5` seconds: ball returns to start.
- After reset: player can aim again.
- Ball does not bounce off the wall and continue.

### Notes

Prototype level 01 uses three fixed walls to create two visible gaps.

The original simple failure pause is superseded by `docs/specs/2026-05-28/failure-wipe-reset-spec.md`. Hazard collision still enters `Failed`, stops active objects, and resets the attempt, but the reset presentation now uses a left-to-right black screen wipe instead of only a simple pause.

## 4. Moving Hazards

### User Story

As a player, I want a hazard to move left and right so I must wait for the correct timing before launching.

### Input/Output

- Input: left endpoint transform, right endpoint transform, movement speed, reset event.
- Output: hazard moves between endpoints and triggers failure on ball collision.

### Rules

- The moving hazard travels between two Scene endpoint objects.
- It starts from the same endpoint on each reset.
- It moves at a fixed speed and reverses at each endpoint.
- It displays its endpoint path in the Scene view for editing.
- Ball collision causes the same failure flow as fixed hazards.
- During failure pause or clear state, the hazard stops moving.

### Test Case

- Press Play: hazard moves from the start endpoint toward the other endpoint.
- Reaches endpoint: hazard reverses direction.
- Ball hits hazard: failure triggers and resets after delay.
- After reset: hazard returns to its start endpoint.

### Notes

Do not implement random movement, curved paths, acceleration, or more than two path points.

The original simple failure pause is superseded by `docs/specs/2026-05-28/failure-wipe-reset-spec.md`. Moving hazard collision still uses the same centralized failure flow as fixed hazards, but the reset presentation now uses a left-to-right black screen wipe.

## 5. Goal Trigger

### User Story

As a player, when the ball reaches the goal, I want clear feedback that the prototype level is complete.

### Input/Output

- Input: ball collision or trigger overlap with the goal.
- Output: level enters `Cleared`, ball stops, hazards stop, and clear text appears.

### Rules

- Goal contact marks the attempt as successful.
- The ball stops moving after clear.
- Player control is disabled after clear.
- Moving hazards stop after clear.
- Show simple clear text such as `Level Clear`.

### Test Case

- Ball touches goal: clear text appears.
- After clear: player cannot drag or relaunch the ball.
- Moving hazard no longer moves.
- No next level loads.

### Notes

Do not add scoring, stars, save data, level select, or next-level navigation.

## 6. Level State and Reset Flow

### User Story

As a player, I want the level to behave consistently when aiming, launching, failing, resetting, or clearing.

### Input/Output

- Input: aim start, launch, hazard hit, goal hit, reset delay completion.
- Output: current level state and reset commands for ball and moving hazards.

### Rules

- Use these states: `Ready`, `Aiming`, `Launched`, `Failed`, `Cleared`.
- The ball can be controlled only in `Ready` or `Aiming`.
- Launch changes state to `Launched`.
- Hazard collision changes state to `Failed`.
- Goal contact changes state to `Cleared`.
- In `Failed`, stop ball and hazards, wait about `0.5` seconds, reset objects, then return to `Ready`.
- In `Cleared`, stop ball and hazards and keep player control disabled.
- Avoid reloading the whole Scene for normal retry.

### Test Case

- Start level: state is `Ready`.
- Begin dragging: state becomes `Aiming`.
- Release valid drag: state becomes `Launched`.
- Hit hazard: state becomes `Failed`, then returns to `Ready`.
- Hit goal: state becomes `Cleared` and stays cleared.

### Notes

Centralizing state prevents each object from independently controlling the full game flow.

The original `Failed` pause-and-reset presentation is superseded by `docs/specs/2026-05-28/failure-wipe-reset-spec.md`. The state flow remains centralized in `LevelController`, but failure reset should be visually covered by the wipe transition.
