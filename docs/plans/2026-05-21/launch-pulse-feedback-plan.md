# Launch Pulse Feedback Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Add a short visual pulse on valid launch so releasing the ball feels more powerful without changing physics or collision.

**Architecture:** Extend the existing `BallVisualFeedback` component. `BallLauncher` already calls `StartFlight()` on valid launch, so the pulse should start inside `BallVisualFeedback.StartFlight()` and affect only the `visualRoot` child object.

**Tech Stack:** Unity 2022.3.30f1, C#, MonoBehaviour, Coroutine, Transform scale.

---

## Source Spec

Implement second phase from `docs/specs/2026-05-21/launch-visual-feedback-spec.md`.

## Planned Feature

1. Launch moment feedback through ball visual pulse.

Out of this implementation:

- Impact ring.
- Particles.
- Screen shake.
- Sound effects.
- Collider scaling.
- Launch force changes.

## File Structure

- Modify: `Assets/Scripts/Player/BallVisualFeedback.cs`
  - Add a short launch pulse coroutine.
- Modify: `Assets/Tests/EditMode/BallVisualFeedbackTests.cs`
  - Add tests that verify `StartFlight()` starts from pulse scale and reset restores normal scale.
- Modify: `Assets/Scenes/SampleScene.unity`
  - Optionally tune `Pulse Scale` and `Pulse Duration` on `BallVisualFeedback`.

## Task 1: Add Pulse Tests

**Files:**
- Modify: `Assets/Tests/EditMode/BallVisualFeedbackTests.cs`

- [ ] **Step 1: Add test for pulse scale**

Add this test:

```csharp
[Test]
public void StartFlight_AppliesPulseScaleImmediately()
{
    feedback.StartFlight();

    Assert.That(gameObject.transform.localScale.x, Is.EqualTo(1.15f).Within(0.0001f));
    Assert.That(gameObject.transform.localScale.y, Is.EqualTo(1.15f).Within(0.0001f));
}
```

- [ ] **Step 2: Add test for reset during pulse**

Add this test:

```csharp
[Test]
public void ResetVisuals_DuringPulse_RestoresOriginalScale()
{
    feedback.StartFlight();
    feedback.ResetVisuals();

    Assert.That(gameObject.transform.localScale, Is.EqualTo(Vector3.one));
    Assert.IsFalse(trailRenderer.emitting);
}
```

- [ ] **Step 3: Run tests and verify red**

Run EditMode tests from Unity Test Runner:

```text
Window > General > Test Runner > EditMode > Run All
```

Expected before implementation:

```text
StartFlight_AppliesPulseScaleImmediately fails because StartFlight currently restores scale to 1.0 only.
```

## Task 2: Implement Pulse in BallVisualFeedback

**Files:**
- Modify: `Assets/Scripts/Player/BallVisualFeedback.cs`

- [ ] **Step 1: Add serialized pulse fields**

Add fields near `minChargeScale`:

```csharp
[SerializeField] private float launchPulseScale = 1.15f;
[SerializeField] private float launchPulseDuration = 0.15f;
```

Add a coroutine field:

```csharp
private Coroutine pulseCoroutine;
```

- [ ] **Step 2: Update StartFlight**

Change `StartFlight()` to:

```csharp
public void StartFlight()
{
    ClearCharge();
    StartLaunchPulse();

    if (trailRenderer != null)
    {
        trailRenderer.Clear();
        trailRenderer.emitting = true;
    }
}
```

- [ ] **Step 3: Stop pulse during reset**

At the start of `ResetVisuals()`, before `ClearCharge();`, add:

```csharp
StopPulse();
```

- [ ] **Step 4: Add pulse helpers**

Add these private methods:

```csharp
private void StartLaunchPulse()
{
    StopPulse();
    visualRoot.localScale = originalScale * launchPulseScale;
    pulseCoroutine = StartCoroutine(PlayLaunchPulse());
}

private IEnumerator PlayLaunchPulse()
{
    float elapsed = 0f;
    Vector3 pulseScale = originalScale * launchPulseScale;

    while (elapsed < launchPulseDuration)
    {
        float t = elapsed / launchPulseDuration;
        visualRoot.localScale = Vector3.Lerp(pulseScale, originalScale, t);
        elapsed += Time.deltaTime;
        yield return null;
    }

    visualRoot.localScale = originalScale;
    pulseCoroutine = null;
}

private void StopPulse()
{
    if (pulseCoroutine != null)
    {
        StopCoroutine(pulseCoroutine);
        pulseCoroutine = null;
    }
}
```

- [ ] **Step 5: Add namespace**

Add this at the top if needed:

```csharp
using System.Collections;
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
Launch Pulse Scale = 1.15
Launch Pulse Duration = 0.15
```

Keep:

```text
Visual Root = BallVisual
Trail Renderer = Ball Trail Renderer
Min Charge Scale = 0.85
```

## Task 4: Manual Acceptance Tests

**Files:**
- Test scene: `Assets/Scenes/SampleScene.unity`

- [ ] **Step 1: Test valid launch pulse**

Press Play, drag past `cancelRadius`, and release.

Expected:

```text
BallVisual quickly expands and returns to normal.
Trail still appears.
Launch direction and force are unchanged.
```

- [ ] **Step 2: Test canceled launch**

Press Play, drag back inside the cancel radius, and release.

Expected:

```text
No pulse plays.
No trail appears.
Ball remains at normal scale.
```

- [ ] **Step 3: Test failure reset during pulse or flight**

Launch into a hazard or out of bounds.

Expected:

```text
Ball resets to normal scale.
Trail clears.
No pulse scale remains after reset.
```

- [ ] **Step 4: Test clear**

Launch into the goal.

Expected:

```text
Level Clear still works.
Pulse does not affect collision or goal logic.
```

## Self-Review

- Spec coverage: second-phase launch moment feedback is covered.
- Scope check: no impact ring, particles, sound, screen shake, force changes, or collider scaling are included.
- Type consistency: `StartFlight()` remains the single call from `BallLauncher`; pulse is internal to `BallVisualFeedback`.
- Safety: only `visualRoot.localScale` changes, so the root ball collider is not scaled.
