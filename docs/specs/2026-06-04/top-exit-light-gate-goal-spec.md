# Top Exit Light Gate Goal Spec

## Status

Draft / In Progress.

This design is not final. The top exit light gate visual, collider placement, glow, and beam presentation are still being tuned in Unity.

## Pending Decisions

- Final core visual style.
- Glow intensity and size.
- Downward light beam shape.
- Exact top placement.
- Collider size and out-of-bounds relationship.
- Whether this goal presentation should be reused across all prototype scenes after the first scene is accepted.

## Purpose

This change replaces the current circular target-style goal presentation with a glowing top exit light gate. The goal should read as an exit at the top of the portrait play area, not as a circular target.

The design is inspired by a floor or doorway light portal: a bright cyan horizontal core marks the actual goal trigger, while soft light beams extend downward as visual guidance.

## User Story

As a player, I want the goal to look like a glowing top exit gate, so that I understand the objective is to launch the ball into the upper exit.

As a level designer, I want a clear 4-by-1 unit goal shape, so that I can place a readable endpoint near the top of each portrait level.

## Input/Output

- Input: the player launches the ball toward the top exit light gate.
- Input: the ball enters the bright core trigger area.
- Output: the existing `GoalTrigger` calls `LevelController.ClearLevel()`.
- Output: downward cyan light beams help guide the player visually but do not affect collision.

## Rules

- The goal should be placed near the top of the portrait play area.
- The bright core should be about 4 units wide and 1 unit tall.
- The bright core is the gameplay trigger area.
- The visible glow may extend beyond the core, but the glow does not define collision by itself.
- Downward light beams are visual-only and must not count as goal collision.
- The goal should stay visually distinct from hazards.
- The goal should avoid red, orange, or sharp spike-like visual language.
- The preferred color direction is cyan, teal, blue-green, or white-cyan.
- The goal should remain separate from out-of-bounds detection so the player can clearly touch the goal before leaving the playable area.
- Existing `GoalTrigger` logic should remain unchanged.

## Non-Goals

- Do not change `GoalTrigger` collision rules.
- Do not change `LevelController.ClearLevel()` behavior.
- Do not change level progression timing.
- Do not make the goal pull, teleport, launch, or otherwise move the ball.
- Do not make the light beams block, slow, or affect the ball.
- Do not change hazard, failure reset, launch force, drag, trail, or out-of-bounds behavior.
- Do not require new gameplay scripts unless the visual setup cannot be authored with existing Unity components.

## Acceptance Criteria

- The circular target-style goal presentation is replaced by a top exit light gate in the target scene.
- The goal has a bright horizontal core near the top of the play area.
- The core is approximately 4 units wide and 1 unit tall.
- The goal uses the existing `GoalTrigger` to clear the level.
- The goal trigger collider matches the bright core area, not the full glow or light beams.
- The light beams extend downward from the core and are visual-only.
- The ball clears the level when entering the core trigger.
- The ball does not clear the level merely by touching the decorative light beams.
- The goal remains readable against the existing level background.
- Existing hazard, reset, launch, and progression behavior remain unchanged.

## Implementation Notes

- Prefer a reusable scene object or prefab-style hierarchy:

```text
TopExitLightGateGoal
- Core
- Glow
- LightBeams
```

- The root object can keep the existing `GoalTrigger`.
- The root or `Core` object should own the trigger `Collider2D`.
- `Core` should provide the bright 4-by-1 unit visual.
- `Glow` should provide a soft aura around the core.
- `LightBeams` should provide translucent downward beams.
- A `BoxCollider2D` trigger is likely sufficient for the core.
- If visual-only light beams use sprites, quads, or simple transparent shapes, they should not include colliders.
- The gate should be positioned far enough inside the playable area that out-of-bounds does not trigger before goal clear.

## Test Cases

- Launch the ball into the bright core.
  - Expected: the existing level clear flow starts.
- Launch the ball through only a decorative light beam, without touching the core collider.
  - Expected: the level does not clear.
- Launch the ball near the top edge around the goal.
  - Expected: goal clear and out-of-bounds behavior do not conflict.
- Enter Play Mode and inspect the goal.
  - Expected: the light gate reads as an exit and does not resemble a hazard.
- Compare existing hazards and reset behavior.
  - Expected: they remain unchanged.

## Notes

This spec defines the goal presentation and scene authoring rules only. It does not supersede the existing `GoalTrigger`, level progression, or failure reset specs.

## Implementation Status

In progress.

The feature has a draft spec and implementation plan, but the Unity scene setup, visual tuning, collider placement, and manual Play Mode verification are not complete yet.
