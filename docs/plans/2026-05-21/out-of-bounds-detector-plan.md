# Out-of-Bounds Detector Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Add an invisible portrait gameplay boundary that fails and resets the attempt when the launched ball leaves the playable area.

**Architecture:** Implement a single `OutOfBoundsDetector` MonoBehaviour. It reads `LevelController.CurrentState`, checks the ball position only during `Launched`, and calls the existing `LevelController.FailAttempt()` flow when the ball exits a rectangular boundary.

**Tech Stack:** Unity 2022.3.30f1, C#, MonoBehaviour, Gizmos.

---

## Source Spec

Implement from `docs/specs/2026-05-21/out-of-bounds-detector-spec.md`.

## Planned Feature

1. Out-of-bounds failure detection

## File Structure

- Create: `Assets/Scripts/Level/OutOfBoundsDetector.cs`
  - Owns boundary checking and Scene-view Gizmo drawing.
- Modify: `Assets/Scenes/SampleScene.unity`
  - Add `OutOfBoundsDetector` GameObject and wire Inspector references.

## Task 1: Create Out-of-Bounds Detector Script

**Files:**
- Create: `Assets/Scripts/Level/OutOfBoundsDetector.cs`

- [ ] **Step 1: Add script**

```csharp
using UnityEngine;

public class OutOfBoundsDetector : MonoBehaviour
{
    [SerializeField] private LevelController levelController;
    [SerializeField] private Transform ball;
    [SerializeField] private Vector2 boundaryCenter = Vector2.zero;
    [SerializeField] private Vector2 boundarySize = new Vector2(6.2f, 10.8f);

    private bool hasTriggered;

    private void Update()
    {
        if (levelController == null || ball == null)
        {
            return;
        }

        if (levelController.CurrentState != LevelState.Launched)
        {
            hasTriggered = false;
            return;
        }

        if (hasTriggered)
        {
            return;
        }

        if (!IsInsideBoundary(ball.position))
        {
            hasTriggered = true;
            levelController.FailAttempt();
        }
    }

    private bool IsInsideBoundary(Vector2 position)
    {
        Vector2 halfSize = boundarySize * 0.5f;
        return position.x >= boundaryCenter.x - halfSize.x
            && position.x <= boundaryCenter.x + halfSize.x
            && position.y >= boundaryCenter.y - halfSize.y
            && position.y <= boundaryCenter.y + halfSize.y;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(boundaryCenter, boundarySize);
    }
}
```

- [ ] **Step 2: Verify compile**

Return to Unity and wait for compilation.

Expected: no Console errors.

## Task 2: Add Scene Object

**Files:**
- Modify: `Assets/Scenes/SampleScene.unity`

- [ ] **Step 1: Create GameObject**

In the Hierarchy:

```text
Create Empty
Name: OutOfBoundsDetector
```

- [ ] **Step 2: Add component**

Add component:

```text
OutOfBoundsDetector
```

- [ ] **Step 3: Wire Inspector references**

Set:

```text
Level Controller = LevelController
Ball = Ball
Boundary Center = X 0, Y 0
Boundary Size = X 6.2, Y 10.8
```

- [ ] **Step 4: Confirm Gizmo**

In Scene view, confirm a cyan rectangular boundary appears around the portrait level.

Expected: the boundary appears in Scene view only and is invisible in Game view.

## Task 3: Manual Acceptance Tests

**Files:**
- Test scene: `Assets/Scenes/SampleScene.unity`

- [ ] **Step 1: Test side exit**

Run Play Mode and launch the ball out the left or right side of the boundary.

Expected: the attempt fails, waits about `0.5` seconds, then resets.

- [ ] **Step 2: Test top exit**

Run Play Mode and launch the ball above the boundary.

Expected: the attempt fails and resets through the existing `LevelController` flow.

- [ ] **Step 3: Test idle state**

Run Play Mode and do not launch the ball.

Expected: the detector does not trigger while the level is in `Ready`.

- [ ] **Step 4: Test clear state**

Reach the goal.

Expected: `Level Clear` remains active and out-of-bounds detection does not override `Cleared`.

## Self-Review

- Spec coverage: detects out-of-bounds only during `Launched`, shows Scene-view Gizmo, and reuses existing failure reset flow.
- Scope check: no physical walls, no bounce behavior, no Scene reload, and no player-visible boundary were added.
- Verification: manual Play Mode test confirmed the feature works.
