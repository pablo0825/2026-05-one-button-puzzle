# Level Authoring Guidelines

## Purpose

This document defines shared authoring rules for prototype levels. It focuses on how level visuals and gameplay collision objects should be organized in Unity.

## Tilemap Visuals

- Tilemaps may be used to paint floor visuals.
- Tilemaps may also be used to paint fixed obstacle visuals.
- Tilemap obstacle visuals are visual-only in the prototype version.
- Do not add `TilemapCollider2D` to obstacle visual tilemaps unless a future feature spec explicitly requires it.
- Keep tilemap visuals readable and lower priority than the ball, aim arrow, goal, and hazards.

## Fixed Obstacle Collision

- Fixed obstacle collision should use separate `FixedWall_*` GameObjects.
- `FixedWall_*` remains the preferred naming pattern because it is easy to understand in the scene hierarchy.
- Each `FixedWall_*` object should own:

```text
BoxCollider2D
Hazard
```

- `FixedWall_*` objects do not need a `SpriteRenderer` when the obstacle visual is already painted on a Tilemap.
- Match the `BoxCollider2D` size and position to the visible obstacle tiles.
- The Tilemap shows the obstacle. The `FixedWall_*` object defines the actual fail area.

## Moving Hazards

- Moving hazards should remain separate GameObjects.
- Moving hazards should keep their own visuals, `BoxCollider2D`, `Rigidbody2D`, `Hazard`, and `MovingHazard` script.
- Moving hazard path points should remain child objects of that moving hazard when possible.
- Do not paint moving hazards on a Tilemap in the prototype version.

## Goal And Ball

- The ball should remain a separate GameObject with a visual child.
- The goal should remain a separate GameObject with a visual child.
- Do not paint the ball or goal on a Tilemap.

## Manual Alignment Rule

When using Tilemap visuals with separate collision objects:

- Paint the obstacle visuals first.
- Place `FixedWall_*` collider objects over the painted obstacle area.
- Use Scene view collider outlines to check alignment.
- Test by launching the ball into the visible obstacle edges.
- If the ball appears to hit empty space, shrink or move the `BoxCollider2D`.
- If the ball appears to pass through visible obstacle art, enlarge or move the `BoxCollider2D`.

## Notes

This approach is intentionally simple for the prototype. It keeps visual editing fast while preserving the existing `Hazard` failure logic.
