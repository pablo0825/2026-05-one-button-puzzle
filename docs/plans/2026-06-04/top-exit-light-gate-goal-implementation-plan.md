# Top Exit Light Gate Goal Implementation Plan

## Implementation Status

In progress.

The feature has not been fully implemented or accepted yet. The current work is still in Unity scene setup and visual tuning.

Pending work:

- Choose and finalize the target scene setup.
- Finish the core visual.
- Tune glow and downward light beams.
- Confirm collider size and placement.
- Confirm out-of-bounds does not conflict with goal clear.
- Run manual Play Mode checks.

## Goal

Replace the current circular target-style goal presentation with a top exit light gate in the target prototype scene, while keeping the existing `GoalTrigger` and level clear behavior unchanged.

## Architecture

The goal remains a separate scene object. The gameplay trigger stays on the bright core, while glow and light beams are visual-only.

Recommended hierarchy:

```text
TopExitLightGateGoal
- Core
- Glow
- LightBeams
```

- `TopExitLightGateGoal`
  - Owns `GoalTrigger`.
  - References the scene `LevelController`.
  - Can own the trigger `BoxCollider2D`, or the collider can live on `Core` if the `GoalTrigger` is also moved there.
- `Core`
  - Bright cyan/white-cyan horizontal bar.
  - About 4 units wide and 1 unit tall.
  - Defines the visible gameplay target.
- `Glow`
  - Soft aura around the core.
  - Visual-only; no collider.
- `LightBeams`
  - Translucent cyan beams extending downward from the core.
  - Visual-only; no collider.

## Files

Likely modified by Unity scene authoring:

- One target prototype scene, chosen by the user.

Do not modify unless needed:

- `Assets/Scripts/Goals/GoalTrigger.cs`
- `Assets/Scripts/Level/LevelController.cs`
- Ball, hazard, reset, launch, and out-of-bounds scripts

Reference spec:

- `docs/specs/2026-06-04/top-exit-light-gate-goal-spec.md`

## Tasks

### Task 1: Choose Target Scene

Start with one scene only, preferably the scene currently being edited.

Do not propagate the visual change to every prototype scene until the look and collision feel are accepted.

### Task 2: Build The Goal Object

In the chosen scene:

1. Rename or replace the existing circular `Goal` object with `TopExitLightGateGoal`.
2. Keep or add `GoalTrigger`.
3. Assign the scene `LevelController` to `GoalTrigger`.
4. Add a `BoxCollider2D` trigger for the bright core.
5. Size the trigger to approximately:

```text
Width: 4 units
Height: 1 unit
Is Trigger: true
```

6. Place the goal near the top of the portrait play area, slightly inside the playable bounds.

### Task 3: Build The Core Visual

Create a `Core` child:

- Use a cyan, teal, or white-cyan horizontal bar.
- Match the visual core to the collider size.
- Keep the shape readable as a top exit, not a hazard.
- Avoid red/orange or spike-like silhouettes.

Initial prototype options:

- Use a stretched simple sprite if an existing suitable white/teal sprite is available.
- Use a simple Unity sprite/quad shape with `SpriteRenderer` tinting.
- If no suitable sprite exists, use a temporary simple rectangle visual for gameplay testing and replace it with custom art later.

### Task 4: Build Glow And Light Beams

Create visual-only children:

```text
Glow
LightBeams
```

Glow:

- Soft cyan aura around the core.
- Slightly larger than the core.
- No collider.

LightBeams:

- Downward translucent cyan beams.
- Should point from the top gate into the play area.
- No collider.
- Should not hide hazards, ball, aim arrow, or important level geometry.

### Task 5: Check Out-Of-Bounds Relationship

Confirm the top exit light gate is inside the playable area:

- The ball should clear the level when entering the core.
- The ball should not trigger out-of-bounds before goal clear.
- If needed, move the goal slightly downward or adjust out-of-bounds bounds in the target scene only after confirming the conflict.

## Verification

Compile-only fallback:

```powershell
& 'C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe' 'My project (2).sln' /t:Build /p:Configuration=Debug /p:Platform='Any CPU'
```

Unity Play Mode manual checks are required because this is a scene visual and collision authoring change.

## Manual Play Mode Checks

1. Launch the ball into the bright core.
   - Expected: existing level clear flow starts.
2. Launch the ball through only the decorative light beams.
   - Expected: level does not clear unless the core collider is touched.
3. Launch the ball near the top edge around the goal.
   - Expected: out-of-bounds does not beat goal clear.
4. Confirm the visual reads as a top exit light gate.
5. Confirm glow and beams do not obscure hazards, the ball, aim arrow, or the level route.
6. Confirm existing hazards, failure reset, and launch behavior are unchanged.

## Documentation Updates

After implementation:

- Add implementation status to `docs/specs/2026-06-04/top-exit-light-gate-goal-spec.md`.
- Record the target scene updated.
- Record verification performed and pending checks.

## Risks

- If the gate is too close to the top boundary, out-of-bounds may trigger before goal clear.
- If the glow or beams are too bright, they may hide gameplay hazards or make the goal collider feel unclear.
- If the collider covers the beams instead of only the core, players may clear the level without touching the real exit.
- If the core is too narrow or too high, the goal may feel unfair in a one-button launch game.
