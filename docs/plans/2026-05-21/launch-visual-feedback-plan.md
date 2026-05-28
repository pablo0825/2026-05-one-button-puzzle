# Launch Visual Feedback Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Improve launch feel by adding drag charge scale feedback and a flight trail without changing launch physics or level rules.

**Architecture:** Add a focused `BallVisualFeedback` MonoBehaviour for visual-only effects. `BallLauncher` continues to own input and physics, and calls visual feedback methods when aim strength changes, launch succeeds, launch cancels, or the ball resets.

**Tech Stack:** Unity 2022.3.30f1, C#, MonoBehaviour, Transform scale, TrailRenderer.

---

## Source Spec

Implement first phase from `docs/specs/2026-05-21/launch-visual-feedback-spec.md`.

## Planned Features

1. Drag charge feedback through ball visual scale.
2. Flight speed feedback through Unity `TrailRenderer`.

Out of this implementation:

- Launch impact ring.
- Screen shake.
- Sound effects.
- Launch force formula changes.

## File Structure

- Create: `Assets/Scripts/Player/BallVisualFeedback.cs`
  - Owns visual-only charge scale and trail control.
- Modify: `Assets/Scripts/Player/BallLauncher.cs`
  - Calls `BallVisualFeedback` when aiming, canceling, launching, and resetting.
- Modify: `Assets/Scenes/SampleScene.unity`
  - Add a `BallVisual` child for scale-only feedback, add `BallVisualFeedback` and `TrailRenderer` to `Ball`, then wire references.

## Task 1: Add Visual Feedback Script

**Files:**
- Create: `Assets/Scripts/Player/BallVisualFeedback.cs`

- [ ] **Step 1: Create the script**

```csharp
using UnityEngine;

public class BallVisualFeedback : MonoBehaviour
{
    [SerializeField] private Transform visualRoot;
    [SerializeField] private TrailRenderer trailRenderer;
    [SerializeField] private float minChargeScale = 0.85f;

    private Vector3 originalScale = Vector3.one;

    private void Awake()
    {
        if (visualRoot == null)
        {
            visualRoot = transform;
        }

        originalScale = visualRoot.localScale;
        ResetVisuals();
    }

    public void SetCharge(float strength01)
    {
        float scale = Mathf.Lerp(1f, minChargeScale, Mathf.Clamp01(strength01));
        visualRoot.localScale = originalScale * scale;
    }

    public void ClearCharge()
    {
        visualRoot.localScale = originalScale;
    }

    public void StartFlight()
    {
        ClearCharge();

        if (trailRenderer != null)
        {
            trailRenderer.Clear();
            trailRenderer.emitting = true;
        }
    }

    public void ResetVisuals()
    {
        ClearCharge();

        if (trailRenderer != null)
        {
            trailRenderer.emitting = false;
            trailRenderer.Clear();
        }
    }
}
```

- [ ] **Step 2: Verify compile**

Return to Unity and wait for compilation.

Expected: no Console errors.

## Task 2: Connect BallLauncher to Visual Feedback

**Files:**
- Modify: `Assets/Scripts/Player/BallLauncher.cs`

- [ ] **Step 1: Add serialized field**

Add this field near the existing `aimArrow` field:

```csharp
[SerializeField] private BallVisualFeedback visualFeedback;
```

- [ ] **Step 2: Clear visuals on mouse down**

In `OnMouseDown()`, after `hasValidAim = false;`, call:

```csharp
if (visualFeedback != null)
{
    visualFeedback.ResetVisuals();
}
```

- [ ] **Step 3: Clear charge when drag is canceled**

In `OnMouseDrag()`, inside the canceled branch, before `return;`, call:

```csharp
if (visualFeedback != null)
{
    visualFeedback.ClearCharge();
}
```

- [ ] **Step 4: Update charge during valid aim**

In `OnMouseDrag()`, after `strength01` is calculated, call:

```csharp
if (visualFeedback != null)
{
    visualFeedback.SetCharge(strength01);
}
```

- [ ] **Step 5: Reset visuals when mouse release cancels launch**

In `OnMouseUp()`, inside the canceled branch, before `return;`, call:

```csharp
if (visualFeedback != null)
{
    visualFeedback.ResetVisuals();
}
```

- [ ] **Step 6: Start trail when launch succeeds**

In `OnMouseUp()`, after `HideArrow();` and before `rb.velocity = ...`, call:

```csharp
if (visualFeedback != null)
{
    visualFeedback.StartFlight();
}
```

- [ ] **Step 7: Reset visuals when ball resets**

In `ResetBall()`, after `HideArrow();`, call:

```csharp
if (visualFeedback != null)
{
    visualFeedback.ResetVisuals();
}
```

- [ ] **Step 8: Verify compile**

Return to Unity and wait for compilation.

Expected: no Console errors.

## Task 3: Add Ball Visual and TrailRenderer in Unity

**Files:**
- Modify: `Assets/Scenes/SampleScene.unity`

- [ ] **Step 1: Create child visual**

Select `Ball`, then create a child circle:

```text
2D Object > Sprites > Circle
Name: BallVisual
Local Position: X 0, Y 0, Z 0
Local Scale: X 1, Y 1, Z 1
```

Disable the `SpriteRenderer` on the root `Ball` object so only `BallVisual` is visible.

Expected:

```text
Ball keeps Rigidbody2D, CircleCollider2D, BallLauncher.
BallVisual owns the visible circle sprite.
Scaling BallVisual does not resize the collider.
```

- [ ] **Step 2: Add component to Ball**

Select `Ball`, then add:

```text
Trail Renderer
```

- [ ] **Step 3: Configure Trail Renderer**

Use these first-pass values:

```text
Time: 0.2
Min Vertex Distance: 0.05
Start Width: 0.35
End Width: 0
Emitting: unchecked
```

- [ ] **Step 4: Set a simple material**

If the trail is invisible, assign a simple material:

```text
Sprites-Default
```

If `Sprites-Default` is not shown directly, create a new Material in `Assets/`:

```text
Name: BallTrailMaterial
Shader: Sprites/Default
Color: light blue or white with partial alpha
```

- [ ] **Step 5: Add BallVisualFeedback**

Select `Ball`, then add:

```text
BallVisualFeedback
```

- [ ] **Step 6: Wire BallVisualFeedback**

On `BallVisualFeedback`, set:

```text
Visual Root = BallVisual transform
Trail Renderer = Ball Trail Renderer
Min Charge Scale = 0.85
```

- [ ] **Step 7: Wire BallLauncher**

On `BallLauncher`, set:

```text
Visual Feedback = BallVisualFeedback
```

## Task 4: Manual Acceptance Tests

**Files:**
- Test scene: `Assets/Scenes/SampleScene.unity`

- [ ] **Step 1: Test valid drag charge**

Press Play. Drag the ball beyond `cancelRadius` but do not release.

Expected:

```text
The ball visually shrinks or compresses slightly.
Dragging farther increases the effect.
The arrow still points correctly.
```

- [ ] **Step 2: Test cancel charge**

While dragging, move the mouse back near the ball and release.

Expected:

```text
The ball returns to normal scale.
The ball does not launch.
No trail appears.
```

- [ ] **Step 3: Test launch trail**

Drag beyond `cancelRadius` and release.

Expected:

```text
The ball launches normally.
The ball returns to normal scale.
A short trail appears behind the ball.
```

- [ ] **Step 4: Test failure reset**

Launch into a fixed hazard, moving hazard, or out-of-bounds.

Expected:

```text
The trail stops and clears when the ball resets.
The ball returns to normal scale.
```

- [ ] **Step 5: Test goal clear**

Launch into the goal.

Expected:

```text
Level Clear still works.
Visual feedback does not change goal behavior.
```

## Self-Review

- Spec coverage: first-phase drag charge and flight speed feedback are covered.
- Scope check: no physics, launch force, hazard, goal, or boundary logic changes are included.
- Type consistency: `BallVisualFeedback`, `SetCharge`, `ClearCharge`, `StartFlight`, and `ResetVisuals` are used consistently.
- Unity setup: Trail Renderer starts with `Emitting` unchecked so canceled launch does not show a trail.
