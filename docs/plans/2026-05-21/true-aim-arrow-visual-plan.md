# True Aim Arrow Visual Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Upgrade the current rectangle aim indicator into a true arrow made from an arrow body and arrow head, so drag strength reads more clearly.

**Architecture:** Keep all arrow visual behavior inside `AimArrow`. `BallLauncher` continues to call `AimArrow.Show(origin, direction, strength01)` and does not know whether the arrow is a single rectangle or a body/head setup.

**Tech Stack:** Unity 2022.3.30f1, C#, `Transform`, `SpriteRenderer`, EditMode NUnit tests.

---

## Planned Feature

This plan implements the true arrow upgrade from `docs/specs/2026-05-21/launch-visual-feedback-spec.md`.

The final Unity hierarchy should support:

```text
AimArrow
+-- ArrowVisual
    +-- ArrowBody
    +-- ArrowHead
```

The implementation must preserve the existing launch behavior:

- No launch force changes.
- No launch direction changes.
- No collision, hazard, goal, boundary, or level state changes.
- No trajectory prediction.
- No particle effect or complex animation.

## File Structure

- Modify: `Assets/Scripts/Player/AimArrow.cs`
  - Add optional `arrowBody`, `arrowHead`, `arrowBodyRenderer`, and `arrowHeadRenderer` fields.
  - Keep current `arrowVisual` fallback so the scene does not break before manual setup is finished.
- Modify: `Assets/Tests/EditMode/AimArrowTests.cs`
  - Add tests for body/head scaling, head position, color, and hide reset.
- Manual Unity setup:
  - Create `ArrowBody` and `ArrowHead` child objects under `ArrowVisual`.
  - Assign transforms and renderers in the `AimArrow` component.

## Task 1: Add True Arrow Fields

**Files:**

- Modify: `Assets/Scripts/Player/AimArrow.cs`

- [x] **Step 1: Replace the serialized field block**

Replace the current field block with:

```csharp
[SerializeField] private Transform arrowVisual;
[SerializeField] private SpriteRenderer arrowRenderer;
[SerializeField] private Transform arrowBody;
[SerializeField] private Transform arrowHead;
[SerializeField] private SpriteRenderer arrowBodyRenderer;
[SerializeField] private SpriteRenderer arrowHeadRenderer;
[SerializeField] private float minArrowLength = 0.25f;
[SerializeField] private float maxArrowLength = 2.5f;
[SerializeField] private float minWidth = 0.18f;
[SerializeField] private float maxWidth = 0.28f;
[SerializeField] private float headBaseScale = 0.35f;
[SerializeField] private float headMaxScale = 0.5f;
[SerializeField] private float headSpacing = 0.05f;
[SerializeField] private Color lowChargeColor = Color.white;
[SerializeField] private Color highChargeColor = new Color(0.35f, 0.95f, 1f, 1f);
```

- [x] **Step 2: Update `Awake` fallback lookup**

Replace `Awake()` with:

```csharp
private void Awake()
{
    if (arrowRenderer == null && arrowVisual != null)
    {
        arrowRenderer = arrowVisual.GetComponent<SpriteRenderer>();
    }

    if (arrowBodyRenderer == null && arrowBody != null)
    {
        arrowBodyRenderer = arrowBody.GetComponent<SpriteRenderer>();
    }

    if (arrowHeadRenderer == null && arrowHead != null)
    {
        arrowHeadRenderer = arrowHead.GetComponent<SpriteRenderer>();
    }

    Hide();
}
```

## Task 2: Add True Arrow Layout Logic

**Files:**

- Modify: `Assets/Scripts/Player/AimArrow.cs`

- [x] **Step 1: Add a helper for true arrow availability**

Add this method under `Hide()` or near the private helpers:

```csharp
private bool HasTrueArrowParts()
{
    return arrowBody != null && arrowHead != null;
}
```

- [x] **Step 2: Add true arrow visual update helper**

Add this method:

```csharp
private void ApplyTrueArrowVisuals(float length, float currentWidth, float clampedStrength, Color chargeColor)
{
    arrowBody.gameObject.SetActive(true);
    arrowHead.gameObject.SetActive(true);

    arrowBody.localPosition = Vector3.zero;
    arrowBody.localRotation = Quaternion.identity;
    arrowBody.localScale = new Vector3(length, currentWidth, 1f);

    float currentHeadScale = Mathf.Lerp(headBaseScale, headMaxScale, clampedStrength);
    arrowHead.localPosition = new Vector3(length + headSpacing, 0f, 0f);
    arrowHead.localRotation = Quaternion.identity;
    arrowHead.localScale = new Vector3(currentHeadScale, currentHeadScale, 1f);

    if (arrowBodyRenderer != null)
    {
        arrowBodyRenderer.color = chargeColor;
    }

    if (arrowHeadRenderer != null)
    {
        arrowHeadRenderer.color = chargeColor;
    }

    if (arrowRenderer != null)
    {
        arrowRenderer.enabled = false;
        arrowRenderer.color = chargeColor;
    }
}
```

- [x] **Step 3: Add single rectangle fallback helper**

Add this method:

```csharp
private void ApplySingleArrowVisuals(float length, float currentWidth, Color chargeColor)
{
    arrowVisual.localScale = new Vector3(length, currentWidth, 1f);

    if (arrowRenderer != null)
    {
        arrowRenderer.enabled = true;
        arrowRenderer.color = chargeColor;
    }
}
```

## Task 3: Route `Show` Through True Arrow Or Fallback

**Files:**

- Modify: `Assets/Scripts/Player/AimArrow.cs`

- [x] **Step 1: Replace the final scale/color block in `Show`**

Replace this block:

```csharp
float length = Mathf.Lerp(minArrowLength, maxArrowLength, clampedStrength);
float currentWidth = Mathf.Lerp(minWidth, maxWidth, clampedStrength);
arrowVisual.localScale = new Vector3(length, currentWidth, 1f);

if (arrowRenderer != null)
{
    arrowRenderer.color = Color.Lerp(lowChargeColor, highChargeColor, clampedStrength);
}
```

with:

```csharp
float length = Mathf.Lerp(minArrowLength, maxArrowLength, clampedStrength);
float currentWidth = Mathf.Lerp(minWidth, maxWidth, clampedStrength);
Color chargeColor = Color.Lerp(lowChargeColor, highChargeColor, clampedStrength);

if (HasTrueArrowParts())
{
    ApplyTrueArrowVisuals(length, currentWidth, clampedStrength, chargeColor);
}
else
{
    ApplySingleArrowVisuals(length, currentWidth, chargeColor);
}
```

- [x] **Step 2: Confirm `BallLauncher.cs` remains unchanged**

The call should still be:

```csharp
aimArrow.Show(transform.position, launchDirection, strength01);
```

Do not add new parameters to `Show`.

## Task 4: Reset Body And Head On Hide

**Files:**

- Modify: `Assets/Scripts/Player/AimArrow.cs`

- [x] **Step 1: Replace `Hide()`**

Replace the current `Hide()` method with:

```csharp
public void Hide()
{
    if (arrowVisual != null)
    {
        arrowVisual.localScale = Vector3.one;
        arrowVisual.gameObject.SetActive(false);
    }

    if (arrowBody != null)
    {
        arrowBody.localPosition = Vector3.zero;
        arrowBody.localRotation = Quaternion.identity;
        arrowBody.localScale = new Vector3(minArrowLength, minWidth, 1f);
        arrowBody.gameObject.SetActive(false);
    }

    if (arrowHead != null)
    {
        arrowHead.localPosition = new Vector3(minArrowLength + headSpacing, 0f, 0f);
        arrowHead.localRotation = Quaternion.identity;
        arrowHead.localScale = new Vector3(headBaseScale, headBaseScale, 1f);
        arrowHead.gameObject.SetActive(false);
    }

    if (arrowRenderer != null)
    {
        arrowRenderer.enabled = true;
        arrowRenderer.color = lowChargeColor;
    }

    if (arrowBodyRenderer != null)
    {
        arrowBodyRenderer.color = lowChargeColor;
    }

    if (arrowHeadRenderer != null)
    {
        arrowHeadRenderer.color = lowChargeColor;
    }
}
```

## Task 5: Update EditMode Tests

**Files:**

- Modify: `Assets/Tests/EditMode/AimArrowTests.cs`

- [x] **Step 1: Add true arrow test fields**

Add these fields to the test class:

```csharp
private GameObject arrowBodyObject;
private GameObject arrowHeadObject;
private SpriteRenderer arrowBodyRenderer;
private SpriteRenderer arrowHeadRenderer;
```

- [x] **Step 2: Create true arrow objects in `SetUp`**

After creating `arrowVisualObject`, add:

```csharp
arrowBodyObject = new GameObject("ArrowBodyTest");
arrowBodyObject.transform.SetParent(arrowVisualObject.transform);
arrowBodyRenderer = arrowBodyObject.AddComponent<SpriteRenderer>();

arrowHeadObject = new GameObject("ArrowHeadTest");
arrowHeadObject.transform.SetParent(arrowVisualObject.transform);
arrowHeadRenderer = arrowHeadObject.AddComponent<SpriteRenderer>();
```

- [x] **Step 3: Assign true arrow private fields**

After the existing `SetPrivateField` calls, add:

```csharp
SetPrivateField(aimArrow, "arrowBody", arrowBodyObject.transform);
SetPrivateField(aimArrow, "arrowHead", arrowHeadObject.transform);
SetPrivateField(aimArrow, "arrowBodyRenderer", arrowBodyRenderer);
SetPrivateField(aimArrow, "arrowHeadRenderer", arrowHeadRenderer);
SetPrivateField(aimArrow, "headBaseScale", 0.35f);
SetPrivateField(aimArrow, "headMaxScale", 0.5f);
SetPrivateField(aimArrow, "headSpacing", 0.05f);
```

- [x] **Step 4: Add body/head behavior test**

Add this test:

```csharp
[Test]
public void Show_WithTrueArrowParts_UpdatesBodyAndHead()
{
    aimArrow.Show(Vector2.zero, Vector2.right, 1f);

    Assert.That(arrowBodyObject.transform.localScale.x, Is.EqualTo(2.5f).Within(0.0001f));
    Assert.That(arrowBodyObject.transform.localScale.y, Is.EqualTo(0.28f).Within(0.0001f));
    Assert.That(arrowHeadObject.transform.localPosition.x, Is.EqualTo(2.55f).Within(0.0001f));
    Assert.That(arrowHeadObject.transform.localScale.x, Is.EqualTo(0.5f).Within(0.0001f));
    Assert.That(arrowBodyRenderer.color, Is.EqualTo(Color.cyan));
    Assert.That(arrowHeadRenderer.color, Is.EqualTo(Color.cyan));
}
```

- [x] **Step 5: Add hide reset test**

Add this test:

```csharp
[Test]
public void Hide_WithTrueArrowParts_ResetsBodyAndHead()
{
    aimArrow.Show(Vector2.zero, Vector2.right, 1f);
    aimArrow.Hide();

    Assert.That(arrowBodyObject.transform.localScale.x, Is.EqualTo(0.25f).Within(0.0001f));
    Assert.That(arrowBodyObject.transform.localScale.y, Is.EqualTo(0.18f).Within(0.0001f));
    Assert.That(arrowHeadObject.transform.localPosition.x, Is.EqualTo(0.3f).Within(0.0001f));
    Assert.That(arrowHeadObject.transform.localScale.x, Is.EqualTo(0.35f).Within(0.0001f));
    Assert.That(arrowBodyRenderer.color, Is.EqualTo(Color.white));
    Assert.That(arrowHeadRenderer.color, Is.EqualTo(Color.white));
    Assert.IsFalse(arrowBodyObject.activeSelf);
    Assert.IsFalse(arrowHeadObject.activeSelf);
}
```

## Task 6: Manual Unity Setup

**Files:**

- Scene object: `AimArrow`

- [ ] **Step 1: Create child objects**

In the Hierarchy:

```text
AimArrow
+-- ArrowVisual
    +-- ArrowBody
    +-- ArrowHead
```

- [ ] **Step 2: Configure `ArrowBody`**

Use a square or rectangle sprite:

```text
ArrowBody
Transform Position: 0, 0, 0
Transform Rotation: 0, 0, 0
SpriteRenderer Color: white or pale blue
```

- [ ] **Step 3: Configure `ArrowHead`**

Use a triangle or arrowhead sprite. If no triangle sprite exists yet, create one from Unity's sprite tools or use a simple imported triangle sprite.

```text
ArrowHead
Transform Position: 0.3, 0, 0
Transform Rotation: 0, 0, 0
SpriteRenderer Color: white or pale blue
```

- [ ] **Step 4: Assign Inspector references**

On the `AimArrow` component:

```text
Arrow Visual = ArrowVisual
Arrow Body = ArrowBody
Arrow Head = ArrowHead
Arrow Body Renderer = ArrowBody SpriteRenderer
Arrow Head Renderer = ArrowHead SpriteRenderer
Min Arrow Length = 0.25
Max Arrow Length = 2.5
Min Width = 0.18
Max Width = 0.28
Head Base Scale = 0.35
Head Max Scale = 0.5
Head Spacing = 0.05
Low Charge Color = white or pale blue
High Charge Color = cyan or light blue
```

## Task 7: Verification

**Files:**

- Test: `Assets/Tests/EditMode/AimArrowTests.cs`
- Manual: Unity Play Mode

- [ ] **Step 1: Run EditMode tests**

Run in Unity Test Runner:

```text
Window > General > Test Runner > EditMode > Run All
```

Expected:

```text
AimArrowTests pass.
BallLaunchCalculatorTests pass.
BallVisualFeedbackTests pass.
```

- [ ] **Step 2: Manual drag test**

Enter Play Mode:

```text
Short valid drag:
Expected: true arrow appears with short body, small head, low-charge color.

Long valid drag:
Expected: arrow body becomes longer and slightly thicker; arrow head stays at the front and becomes slightly larger.

Drag back onto ball:
Expected: whole arrow hides.

Release valid drag:
Expected: whole arrow hides and ball launches exactly as before.
```

- [ ] **Step 3: Regression test**

Confirm:

```text
Fixed hazard still resets level.
Moving hazard still resets level.
Goal still clears level.
Out-of-bounds still resets level.
Ball launch direction still matches the arrow direction.
```

## Self-Review

- Spec coverage: this plan covers `ArrowBody`, `ArrowHead`, shared color interpolation, body length, body width, head position, head scaling, and hide reset.
- Scope control: this plan does not change `BallLauncher`, launch force, launch direction, collisions, hazards, goal, boundaries, level state, particles, sound, or trajectory prediction.
- Compatibility: existing single `ArrowVisual` fallback remains usable while the scene is being updated manually.
