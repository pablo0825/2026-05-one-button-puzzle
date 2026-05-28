# Aim Arrow Charge Feedback Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Add color and subtle width changes to the aim arrow while the player is dragging with a valid aim.

**Architecture:** Keep the feature inside `AimArrow` because the arrow already receives `strength01` from `BallLauncher.Show(...)`. Do not change launch force, launch direction, ball feedback, hazard behavior, goal behavior, boundary behavior, or level state.

**Tech Stack:** Unity 2022.3.30f1, C#, `Transform`, `SpriteRenderer`, serialized Inspector fields.

---

## Planned Feature

This plan implements phase 4 from `docs/specs/2026-05-21/launch-visual-feedback-spec.md`:

- Aim arrow color changes from low-charge color to high-charge color.
- Aim arrow width increases slightly with charge strength.
- Arrow visual state resets when hidden.

## File Structure

- Modify: `Assets/Scripts/Player/AimArrow.cs`
  - Owns arrow length, width, color, show, and hide behavior.
  - Adds optional `SpriteRenderer` support for color interpolation.
- No change: `Assets/Scripts/Player/BallLauncher.cs`
  - Already passes `strength01` into `AimArrow.Show(...)`.
- No new scene object is required.
  - Inspector tuning may be needed after the script compiles.

## Task 1: Add Arrow Color And Width Fields

**Files:**

- Modify: `Assets/Scripts/Player/AimArrow.cs`

- [ ] **Step 1: Add serialized fields**

Replace the field block at the top of `AimArrow` with:

```csharp
[SerializeField] private Transform arrowVisual;
[SerializeField] private SpriteRenderer arrowRenderer;
[SerializeField] private float minArrowLength = 0.25f;
[SerializeField] private float maxArrowLength = 2.5f;
[SerializeField] private float minWidth = 0.18f;
[SerializeField] private float maxWidth = 0.28f;
[SerializeField] private Color lowChargeColor = Color.white;
[SerializeField] private Color highChargeColor = new Color(0.35f, 0.95f, 1f, 1f);
```

- [ ] **Step 2: Add renderer fallback in `Awake`**

Update `Awake` so the script can find the renderer automatically when the field is not assigned:

```csharp
private void Awake()
{
    if (arrowRenderer == null && arrowVisual != null)
    {
        arrowRenderer = arrowVisual.GetComponent<SpriteRenderer>();
    }

    Hide();
}
```

- [ ] **Step 3: Expected Inspector result**

After Unity recompiles, the `AimArrow` component should show:

```text
Arrow Visual
Arrow Renderer
Min Arrow Length
Max Arrow Length
Min Width
Max Width
Low Charge Color
High Charge Color
```

## Task 2: Apply Charge Feedback In `Show`

**Files:**

- Modify: `Assets/Scripts/Player/AimArrow.cs`

- [ ] **Step 1: Clamp strength once**

Inside `Show(...)`, after `transform.position = origin;`, add:

```csharp
float clampedStrength = Mathf.Clamp01(strength01);
```

- [ ] **Step 2: Use clamped strength for length and width**

Replace the current length/scale code:

```csharp
float length = Mathf.Lerp(minArrowLength, maxArrowLength, Mathf.Clamp01(strength01));
arrowVisual.localScale = new Vector3(length, width, 1f);
```

with:

```csharp
float length = Mathf.Lerp(minArrowLength, maxArrowLength, clampedStrength);
float currentWidth = Mathf.Lerp(minWidth, maxWidth, clampedStrength);
arrowVisual.localScale = new Vector3(length, currentWidth, 1f);
```

- [ ] **Step 3: Apply color**

After setting `localScale`, add:

```csharp
if (arrowRenderer != null)
{
    arrowRenderer.color = Color.Lerp(lowChargeColor, highChargeColor, clampedStrength);
}
```

## Task 3: Reset Arrow Visual State On Hide

**Files:**

- Modify: `Assets/Scripts/Player/AimArrow.cs`

- [ ] **Step 1: Reset scale and color in `Hide`**

Replace `Hide()` with:

```csharp
public void Hide()
{
    if (arrowVisual != null)
    {
        arrowVisual.localScale = new Vector3(minArrowLength, minWidth, 1f);
        arrowVisual.gameObject.SetActive(false);
    }

    if (arrowRenderer != null)
    {
        arrowRenderer.color = lowChargeColor;
    }
}
```

- [ ] **Step 2: Confirm no launch logic changed**

Check that `BallLauncher.cs` is unchanged. `AimArrow.Show(transform.position, launchDirection, strength01);` should still be the only call needed during drag.

## Task 4: Manual Unity Setup And Test

**Files:**

- Scene object: `AimArrow`

- [ ] **Step 1: Assign renderer if needed**

In Unity Inspector:

```text
AimArrow object > AimArrow component
Arrow Visual = ArrowVisual child
Arrow Renderer = ArrowVisual child's SpriteRenderer
Min Width = 0.18
Max Width = 0.28
Low Charge Color = White or pale blue
High Charge Color = Cyan or light blue
```

- [ ] **Step 2: Drag test**

Enter Play Mode and test:

```text
Drag slightly beyond cancel range:
Expected: arrow appears thin and low-charge colored.

Drag farther:
Expected: arrow becomes longer, slightly wider, and closer to high-charge color.

Drag back onto the ball:
Expected: arrow hides.

Release to launch:
Expected: arrow hides; ball launch direction and speed stay the same as before.
```

- [ ] **Step 3: Regression check**

Also confirm:

```text
Fixed wall still resets level.
Moving hazard still resets level.
Goal still clears level.
Out-of-bounds still resets level.
```

## Self-Review

- Spec coverage: color interpolation, subtle width increase, and reset on hide are covered.
- Scope control: no force formula, direction, physics, collision, goal, hazard, boundary, or UI power bar changes are included.
- Risk: if `ArrowVisual` does not use a `SpriteRenderer`, color will not change until the correct renderer is assigned or supported.
