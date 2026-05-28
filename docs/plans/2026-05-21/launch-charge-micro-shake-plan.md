# Launch Charge Micro-Shake Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Add subtle visual-only shaking while the player is validly dragging the ball, increasing the sense of stored power without affecting aim, physics, or collision.

**Architecture:** Extend the existing `BallVisualFeedback` component. `BallLauncher` already calls `SetCharge(strength01)` during valid aiming and reset/clear methods when aiming ends, so micro-shake should run inside `BallVisualFeedback` using `visualRoot.localPosition`.

**Tech Stack:** Unity 2022.3.30f1, C#, MonoBehaviour, Transform local position, smooth `sin`/`cos` pseudo-shake.

---

## Source Spec

Implement third phase from `docs/specs/2026-05-21/launch-visual-feedback-spec.md`.

## Planned Feature

1. Drag charge micro-shake during valid aiming.

Out of this implementation:

- Camera shake.
- Phone vibration.
- Large random jitter.
- Collider movement.
- Physics or launch force changes.

## File Structure

- Modify: `Assets/Scripts/Player/BallVisualFeedback.cs`
  - Add micro-shake fields and apply local position offset during valid charge.
- Modify: `Assets/Tests/EditMode/BallVisualFeedbackTests.cs`
  - Add tests that verify charge shake changes only local position and reset restores it.
- Modify: `Assets/Scenes/SampleScene.unity`
  - Tune `Max Shake Offset` and `Shake Frequency` on `BallVisualFeedback`.

## Task 1: Add Micro-Shake Tests

**Files:**
- Modify: `Assets/Tests/EditMode/BallVisualFeedbackTests.cs`

- [ ] **Step 1: Add test for shake during charge**

Add this test:

```csharp
[Test]
public void SetCharge_AppliesShakeOffset_WhenStrengthIsPositive()
{
    feedback.SetCharge(1f);

    Assert.That(gameObject.transform.localPosition, Is.Not.EqualTo(Vector3.zero));
}
```

- [ ] **Step 2: Add test for reset local position**

Add this test:

```csharp
[Test]
public void ResetVisuals_RestoresOriginalLocalPosition()
{
    feedback.SetCharge(1f);
    feedback.ResetVisuals();

    Assert.That(gameObject.transform.localPosition, Is.EqualTo(Vector3.zero));
}
```

- [ ] **Step 3: Add test for clear charge local position**

Add this test:

```csharp
[Test]
public void ClearCharge_RestoresOriginalLocalPosition()
{
    feedback.SetCharge(1f);
    feedback.ClearCharge();

    Assert.That(gameObject.transform.localPosition, Is.EqualTo(Vector3.zero));
}
```

- [ ] **Step 4: Run tests and verify red**

Run EditMode tests from Unity Test Runner:

```text
Window > General > Test Runner > EditMode > Run All
```

Expected before implementation:

```text
SetCharge_AppliesShakeOffset_WhenStrengthIsPositive fails because SetCharge currently changes scale only.
```

## Task 2: Implement Micro-Shake in BallVisualFeedback

**Files:**
- Modify: `Assets/Scripts/Player/BallVisualFeedback.cs`

- [ ] **Step 1: Add serialized shake fields**

Add fields near the pulse fields:

```csharp
[SerializeField] private float maxShakeOffset = 0.05f;
[SerializeField] private float shakeFrequency = 35f;
```

Add original local position storage:

```csharp
private Vector3 originalLocalPosition;
```

- [ ] **Step 2: Capture original local position**

In `Initialize()`, after `originalScale = visualRoot.localScale;`, add:

```csharp
originalLocalPosition = visualRoot.localPosition;
```

- [ ] **Step 3: Update SetCharge to apply shake**

In `SetCharge(float strength01)`, after setting scale, add:

```csharp
ApplyChargeShake(strength01);
```

- [ ] **Step 4: Reset local position when charge clears**

In `ClearCharge()`, after restoring scale, add:

```csharp
visualRoot.localPosition = originalLocalPosition;
```

- [ ] **Step 5: Add shake helper**

Add this private method:

```csharp
private void ApplyChargeShake(float strength01)
{
    float clampedStrength = Mathf.Clamp01(strength01);
    float offset = maxShakeOffset * clampedStrength;
    float x = Mathf.Sin(Time.time * shakeFrequency) * offset;
    float y = Mathf.Cos(Time.time * shakeFrequency * 1.3f) * offset;
    visualRoot.localPosition = originalLocalPosition + new Vector3(x, y, 0f);
}
```

- [ ] **Step 6: Verify compile**

Return to Unity and wait for compilation.

Expected: no Console errors.

## Task 3: Tune Inspector Values

**Files:**
- Modify: `Assets/Scenes/SampleScene.unity`

- [ ] **Step 1: Select Ball**

Select root `Ball`.

- [ ] **Step 2: Tune BallVisualFeedback**

On `BallVisualFeedback`, set:

```text
Max Shake Offset = 0.04
Shake Frequency = 35
```

Keep existing values:

```text
Visual Root = BallVisual
Trail Renderer = Ball Trail Renderer
Min Charge Scale = 0.85
Launch Pulse Scale = 1.15
Launch Pulse Duration = 0.15
```

## Task 4: Manual Acceptance Tests

**Files:**
- Test scene: `Assets/Scenes/SampleScene.unity`

- [ ] **Step 1: Test no shake below cancel radius**

Press Play. Press the ball and move the mouse only slightly, staying inside `cancelRadius`.

Expected:

```text
BallVisual does not shake.
BallVisual remains centered on Ball.
```

- [ ] **Step 2: Test valid charge shake**

Drag beyond `cancelRadius` and hold.

Expected:

```text
BallVisual shakes subtly.
Shake becomes slightly stronger with longer drag.
Arrow direction remains readable.
```

- [ ] **Step 3: Test cancel clears shake**

Drag beyond `cancelRadius`, then move back near the ball and release.

Expected:

```text
Shake stops.
BallVisual returns to center.
Ball does not launch.
```

- [ ] **Step 4: Test launch clears shake**

Drag beyond `cancelRadius` and release.

Expected:

```text
Shake stops as launch pulse starts.
Trail still appears.
Launch physics are unchanged.
```

- [ ] **Step 5: Test failure reset**

Launch into a hazard or out of bounds.

Expected:

```text
After reset, BallVisual is centered and normal scale.
No shake remains.
```

## Self-Review

- Spec coverage: third-phase drag charge micro-shake is covered.
- Scope check: no camera shake, phone vibration, random jitter, physics changes, force changes, or collider movement are included.
- Type consistency: existing `SetCharge`, `ClearCharge`, and `ResetVisuals` remain the control points for charge visuals.
- Safety: only `visualRoot.localPosition` changes, so root `Ball` position and `CircleCollider2D` are not moved.
