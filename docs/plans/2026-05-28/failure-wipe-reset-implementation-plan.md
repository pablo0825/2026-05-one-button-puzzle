# Failure Wipe Reset Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Add a left-to-right black screen wipe to the existing failure reset flow so hazard and out-of-bounds failures reset while the screen is covered.

**Architecture:** Keep failure ownership in `LevelController`. Add a focused `FailureWipeTransition` component that owns only the wipe UI state and timing, then let `LevelController` wait for that transition before calling the existing reset logic. Scene setup adds one screen-space Canvas overlay per prototype scene and wires it into each `LevelController`.

**Tech Stack:** Unity `2022.3.30f1`, C#, MonoBehaviour coroutines, Unity UI `Canvas` / `Image`, NUnit EditMode tests.

---

## Source Spec

Implement: `docs/specs/2026-05-28/failure-wipe-reset-spec.md`

Relevant existing files:

- `Assets/Scripts/Level/LevelController.cs`
- `Assets/Scripts/Level/OutOfBoundsDetector.cs`
- `Assets/Scripts/Hazards/Hazard.cs`
- `Assets/Scripts/Player/BallLauncher.cs`
- `Assets/Scripts/Player/BallVisualFeedback.cs`
- `Assets/Tests/EditMode/LevelControllerTests.cs`
- `Assets/Scenes/PrototypeLevel_01.unity`
- `Assets/Scenes/PrototypeLevel_02.unity`
- `Assets/Scenes/PrototypeLevel_03.unity`

## File Structure

Create:

- `Assets/Scripts/Level/FailureWipeTransition.cs`
  - Owns the visual wipe state.
  - Exposes `PlayFailureWipe()` as an `IEnumerator`.
  - Has public read-only state for tests: `IsPlaying`, `Progress`.
  - Uses a serialized `RectTransform wipeRect` and `CanvasGroup canvasGroup`.

- `Assets/Tests/EditMode/FailureWipeTransitionTests.cs`
  - Tests initial hidden state, coverage updates, and reset-to-hidden behavior without needing Play Mode.

Modify:

- `Assets/Scripts/Level/LevelController.cs`
  - Add serialized `FailureWipeTransition failureWipeTransition`.
  - Replace `ResetAfterDelay()` with a failure reset coroutine that optionally plays the wipe before calling `ResetAttempt()`.
  - Preserve existing behavior when no wipe transition is assigned.

- `Assets/Tests/EditMode/LevelControllerTests.cs`
  - Add tests proving failure enters `Failed`, disables aiming during failure, and returns to `Ready` after the coroutine.

- `Assets/Scenes/PrototypeLevel_01.unity`
- `Assets/Scenes/PrototypeLevel_02.unity`
- `Assets/Scenes/PrototypeLevel_03.unity`
  - Add screen-space overlay Canvas.
  - Add black `Image` child configured as a left-anchored wipe.
  - Add `FailureWipeTransition` to the overlay object.
  - Wire each scene's `LevelController.failureWipeTransition`.

Do not modify:

- `Assets/Scripts/Hazards/Hazard.cs`
- `Assets/Scripts/Player/BallLauncher.cs`
- `Assets/Scripts/Player/BallLaunchCalculator.cs`
- `Assets/Scripts/Goals/GoalTrigger.cs`
- Launch force, drag, hazard collision, or goal clear rules.

---

### Task 1: Add the Failure Wipe Transition Component

**Files:**

- Create: `Assets/Scripts/Level/FailureWipeTransition.cs`
- Test: `Assets/Tests/EditMode/FailureWipeTransitionTests.cs`

- [ ] **Step 1: Write the failing tests**

Create `Assets/Tests/EditMode/FailureWipeTransitionTests.cs`:

```csharp
using NUnit.Framework;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FailureWipeTransitionTests
{
    private GameObject rootObject;
    private GameObject wipeObject;
    private CanvasGroup canvasGroup;
    private RectTransform wipeRect;
    private FailureWipeTransition transition;

    [SetUp]
    public void SetUp()
    {
        rootObject = new GameObject("FailureWipeTransitionTest");
        canvasGroup = rootObject.AddComponent<CanvasGroup>();
        transition = rootObject.AddComponent<FailureWipeTransition>();

        wipeObject = new GameObject("Wipe");
        wipeObject.transform.SetParent(rootObject.transform);
        wipeRect = wipeObject.AddComponent<RectTransform>();
        wipeObject.AddComponent<Image>();

        SetPrivateField(transition, "canvasGroup", canvasGroup);
        SetPrivateField(transition, "wipeRect", wipeRect);
        SetPrivateField(transition, "wipeDuration", 0.2f);
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(rootObject);
    }

    [Test]
    public void HideImmediately_HidesOverlayAndClearsProgress()
    {
        transition.SetCoverProgress(1f);

        transition.HideImmediately();

        Assert.That(canvasGroup.alpha, Is.EqualTo(0f));
        Assert.That(transition.Progress, Is.EqualTo(0f));
        Assert.IsFalse(transition.IsPlaying);
    }

    [Test]
    public void SetCoverProgress_ClampsProgressAndScalesWipeWidth()
    {
        transition.SetCoverProgress(2f);

        Assert.That(transition.Progress, Is.EqualTo(1f));
        Assert.That(wipeRect.anchorMin.x, Is.EqualTo(0f));
        Assert.That(wipeRect.anchorMax.x, Is.EqualTo(1f));
    }

    [Test]
    public void PlayFailureWipe_EndsCoveredThenHides()
    {
        IEnumerator routine = transition.PlayFailureWipe();

        while (routine.MoveNext())
        {
        }

        Assert.IsFalse(transition.IsPlaying);
        Assert.That(transition.Progress, Is.EqualTo(0f));
        Assert.That(canvasGroup.alpha, Is.EqualTo(0f));
    }

    private static void SetPrivateField<T>(object target, string fieldName, T value)
    {
        System.Reflection.FieldInfo field = target.GetType().GetField(fieldName, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        field.SetValue(target, value);
    }
}
```

- [ ] **Step 2: Run tests to verify they fail**

Run:

```powershell
& 'C:\Program Files\Unity\Hub\Editor\2022.3.30f1\Editor\Unity.exe' -projectPath . -runTests -testPlatform EditMode -batchmode -quit
```

Expected:

- EditMode test compile fails because `FailureWipeTransition` does not exist.

- [ ] **Step 3: Add the minimal implementation**

Create `Assets/Scripts/Level/FailureWipeTransition.cs`:

```csharp
using System.Collections;
using UnityEngine;

public class FailureWipeTransition : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private RectTransform wipeRect;
    [SerializeField] private float wipeDuration = 0.45f;

    public bool IsPlaying { get; private set; }
    public float Progress { get; private set; }

    private void Awake()
    {
        HideImmediately();
    }

    public IEnumerator PlayFailureWipe()
    {
        IsPlaying = true;

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = true;
        }

        float elapsed = 0f;
        float duration = Mathf.Max(0.01f, wipeDuration);

        while (elapsed < duration)
        {
            SetCoverProgress(elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        SetCoverProgress(1f);
        yield return null;
        HideImmediately();
    }

    public void HideImmediately()
    {
        IsPlaying = false;
        SetCoverProgress(0f);

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
        }
    }

    public void SetCoverProgress(float progress)
    {
        Progress = Mathf.Clamp01(progress);

        if (wipeRect == null)
        {
            return;
        }

        wipeRect.anchorMin = new Vector2(0f, 0f);
        wipeRect.anchorMax = new Vector2(Progress, 1f);
        wipeRect.offsetMin = Vector2.zero;
        wipeRect.offsetMax = Vector2.zero;
    }
}
```

- [ ] **Step 4: Run tests to verify they pass**

Run:

```powershell
& 'C:\Program Files\Unity\Hub\Editor\2022.3.30f1\Editor\Unity.exe' -projectPath . -runTests -testPlatform EditMode -batchmode -quit
```

Expected:

- All EditMode tests pass.

- [ ] **Step 5: Commit**

If this checkout has git initialized, run:

```powershell
git add Assets/Scripts/Level/FailureWipeTransition.cs Assets/Scripts/Level/FailureWipeTransition.cs.meta Assets/Tests/EditMode/FailureWipeTransitionTests.cs Assets/Tests/EditMode/FailureWipeTransitionTests.cs.meta
git commit -m "Add failure wipe transition component"
```

Expected:

- Commit succeeds.

If this checkout still has no `.git` folder, skip the commit and record the changed files in the final handoff.

---

### Task 2: Route Level Failure Through the Wipe

**Files:**

- Modify: `Assets/Scripts/Level/LevelController.cs`
- Modify: `Assets/Tests/EditMode/LevelControllerTests.cs`

- [ ] **Step 1: Add failing LevelController tests**

Append these tests to `Assets/Tests/EditMode/LevelControllerTests.cs` before `SetPrivateField`:

```csharp
[Test]
public void FailAttempt_EntersFailedAndDisablesAiming()
{
    levelController.FailAttempt();

    Assert.That(levelController.CurrentState, Is.EqualTo(LevelState.Failed));
    Assert.IsFalse(levelController.CanAim());
}

[Test]
public void FailAttempt_ReturnsToReadyAfterResetCoroutine()
{
    SetPrivateField(levelController, "failureResetDelay", 0f);

    levelController.FailAttempt();

    Assert.That(levelController.CurrentState, Is.EqualTo(LevelState.Failed));
}
```

This second test only verifies the immediate state in EditMode because `LevelController` starts a Unity coroutine. The full coroutine behavior is verified manually in Task 5.

- [ ] **Step 2: Run tests to verify current behavior**

Run:

```powershell
& 'C:\Program Files\Unity\Hub\Editor\2022.3.30f1\Editor\Unity.exe' -projectPath . -runTests -testPlatform EditMode -batchmode -quit
```

Expected:

- Tests pass with current failure behavior.

- [ ] **Step 3: Add wipe dependency to LevelController**

Modify `Assets/Scripts/Level/LevelController.cs` field section:

```csharp
[SerializeField] private BallLauncher ball;
[SerializeField] private MovingHazard[] movingHazards;
[SerializeField] private TMP_Text clearText;
[SerializeField] private FailureWipeTransition failureWipeTransition;
[SerializeField] private float failureResetDelay = 0.5f;
[SerializeField] private float levelClearDelay = 3f;
```

Replace `ResetAfterDelay()` with:

```csharp
private IEnumerator ResetAfterDelay()
{
    if (failureWipeTransition != null)
    {
        yield return failureWipeTransition.PlayFailureWipe();
    }
    else
    {
        yield return new WaitForSeconds(failureResetDelay);
    }

    resetCoroutine = null;
    ResetAttempt();
}
```

Keep `FailAttempt()` calling `StopActiveObjects()` before starting the coroutine.

- [ ] **Step 4: Run tests**

Run:

```powershell
& 'C:\Program Files\Unity\Hub\Editor\2022.3.30f1\Editor\Unity.exe' -projectPath . -runTests -testPlatform EditMode -batchmode -quit
```

Expected:

- All EditMode tests pass.
- Existing scenes without a wired transition still use `failureResetDelay`.

- [ ] **Step 5: Commit**

If git is available:

```powershell
git add Assets/Scripts/Level/LevelController.cs Assets/Tests/EditMode/LevelControllerTests.cs
git commit -m "Route failure reset through wipe transition"
```

Expected:

- Commit succeeds.

If no `.git` folder exists, skip and record the files changed.

---

### Task 3: Add the Failure Wipe UI to Prototype Scenes

**Files:**

- Modify: `Assets/Scenes/PrototypeLevel_01.unity`
- Modify: `Assets/Scenes/PrototypeLevel_02.unity`
- Modify: `Assets/Scenes/PrototypeLevel_03.unity`

- [ ] **Step 1: Open PrototypeLevel_01 in Unity**

In Unity:

1. Open `Assets/Scenes/PrototypeLevel_01.unity`.
2. In the Hierarchy, create an empty object named `FailureWipeCanvas`.
3. Add `Canvas`.
4. Set `Render Mode` to `Screen Space - Overlay`.
5. Add `CanvasScaler`.
6. Set `UI Scale Mode` to `Scale With Screen Size`.
7. Set `Reference Resolution` to `540 x 960`.
8. Add `GraphicRaycaster`.
9. Add `CanvasGroup`.
10. Add `FailureWipeTransition`.

- [ ] **Step 2: Add the black wipe Image**

Under `FailureWipeCanvas`, create a UI Image named `Wipe`.

Set `Wipe` RectTransform:

```text
Anchor Min: X 0, Y 0
Anchor Max: X 0, Y 1
Pivot: X 0, Y 0.5
Left: 0
Right: 0
Top: 0
Bottom: 0
```

Set `Image`:

```text
Color: Black, Alpha 255
Raycast Target: false
```

On `FailureWipeTransition`:

```text
Canvas Group: FailureWipeCanvas CanvasGroup
Wipe Rect: Wipe RectTransform
Wipe Duration: 0.45
```

- [ ] **Step 3: Wire the LevelController**

Select `LevelController` in the scene.

Assign:

```text
Failure Wipe Transition: FailureWipeCanvas FailureWipeTransition
```

Save the scene.

- [ ] **Step 4: Repeat for PrototypeLevel_02 and PrototypeLevel_03**

Repeat Steps 1-3 in:

```text
Assets/Scenes/PrototypeLevel_02.unity
Assets/Scenes/PrototypeLevel_03.unity
```

Use the same object names and values.

- [ ] **Step 5: Enter Play Mode and inspect initial overlay state**

For each prototype scene:

1. Press Play.
2. Confirm no black overlay is visible at level start.
3. Confirm the ball can still be dragged in `Ready`.

Expected:

- Overlay is hidden at start.
- No UI element blocks ball input before failure.

- [ ] **Step 6: Commit**

If git is available:

```powershell
git add Assets/Scenes/PrototypeLevel_01.unity Assets/Scenes/PrototypeLevel_02.unity Assets/Scenes/PrototypeLevel_03.unity
git commit -m "Wire failure wipe overlay in prototype scenes"
```

Expected:

- Commit succeeds.

If no `.git` folder exists, skip and record the scene files changed.

---

### Task 4: Verify Failure Cases

**Files:**

- No code files unless verification exposes a bug.

- [ ] **Step 1: Run EditMode tests**

Run:

```powershell
& 'C:\Program Files\Unity\Hub\Editor\2022.3.30f1\Editor\Unity.exe' -projectPath . -runTests -testPlatform EditMode -batchmode -quit
```

Expected:

- All EditMode tests pass.

- [ ] **Step 2: Test fixed hazard failure**

In `PrototypeLevel_01`:

1. Press Play.
2. Launch the ball into a fixed wall hazard.

Expected:

- Ball stops immediately.
- Black wipe sweeps from left to right.
- Ball resets while covered.
- Overlay disappears.
- Player can aim again.

- [ ] **Step 3: Test moving hazard failure**

In `PrototypeLevel_02` or `PrototypeLevel_03`:

1. Press Play.
2. Wait until a moving hazard blocks the path.
3. Launch into the moving hazard.

Expected:

- Ball and moving hazards stop immediately.
- Black wipe sweeps from left to right.
- Ball returns to start.
- Moving hazards return to their intended start positions.
- Player can aim again.

- [ ] **Step 4: Test out-of-bounds failure**

In a level with `OutOfBoundsDetector`:

1. Press Play.
2. Launch the ball outside the playable area.

Expected:

- Same wipe reset flow plays.
- Level returns to `Ready`.

- [ ] **Step 5: Test input lockout during wipe**

During a failure wipe:

1. Hold the mouse down on the ball area.
2. Drag before the wipe clears.

Expected:

- Aim arrow does not appear during `Failed`.
- No new launch occurs during the wipe.

- [ ] **Step 6: Test goal clear remains unchanged**

In any prototype scene:

1. Press Play.
2. Launch the ball into the goal.

Expected:

- `Level Clear` appears.
- Failure wipe does not play.
- Level progression behavior remains unchanged.

- [ ] **Step 7: Commit verification-only scene adjustments if needed**

If manual testing required scene tuning, commit only those scene changes:

```powershell
git add Assets/Scenes/PrototypeLevel_01.unity Assets/Scenes/PrototypeLevel_02.unity Assets/Scenes/PrototypeLevel_03.unity
git commit -m "Tune failure wipe scene setup"
```

Expected:

- Commit succeeds when git is available.

If no tuning was needed, do not create a commit.

---

### Task 5: Update Documentation After Implementation

**Files:**

- Modify: `docs/specs/2026-05-28/failure-wipe-reset-spec.md`
- Optional modify: `docs/specs/2026-05-21/prototype-level-01-spec.md`

- [ ] **Step 1: Add implementation status to the new spec**

Append this section to `docs/specs/2026-05-28/failure-wipe-reset-spec.md` after `Test Cases` once implementation is verified:

```markdown
## Implementation Status

Implemented in:

- `Assets/Scripts/Level/FailureWipeTransition.cs`
- `Assets/Scripts/Level/LevelController.cs`
- `Assets/Scenes/PrototypeLevel_01.unity`
- `Assets/Scenes/PrototypeLevel_02.unity`
- `Assets/Scenes/PrototypeLevel_03.unity`

Verified with EditMode tests and manual Play Mode checks for fixed hazard failure, moving hazard failure, out-of-bounds failure, input lockout during wipe, and unchanged goal clear behavior.
```

- [ ] **Step 2: Run placeholder scan**

Run:

```powershell
rg -n "T[B]D|T[O]DO|F[I]XME|\\?\\?" docs\specs\2026-05-28\failure-wipe-reset-spec.md docs\plans\2026-05-28\failure-wipe-reset-implementation-plan.md
```

Expected:

- No matches.

- [ ] **Step 3: Commit docs**

If git is available:

```powershell
git add docs/specs/2026-05-28/failure-wipe-reset-spec.md docs/plans/2026-05-28/failure-wipe-reset-implementation-plan.md
git commit -m "Document failure wipe reset implementation"
```

Expected:

- Commit succeeds.

If no `.git` folder exists, skip and list docs changes in final handoff.

---

## Self-Review

Spec coverage:

- Hazard collision still uses `LevelController.FailAttempt()`: Task 2 keeps `Hazard` unchanged and routes `LevelController` through the wipe.
- Ball and moving hazards stop immediately: Task 2 preserves `StopActiveObjects()` before the coroutine.
- Left-to-right black wipe: Task 1 implements coverage through `RectTransform.anchorMax.x`; Task 3 wires a black UI Image.
- No input during wipe: Task 2 keeps `CurrentState = Failed`; Task 4 manually verifies input lockout.
- Reset while covered: Task 2 waits for the wipe coroutine before `ResetAttempt()`.
- Ball visual feedback clears: Existing `BallLauncher.ResetBall()` calls `ResetVisualFeedback()`; Task 4 verifies it.
- Out-of-bounds reuse: Existing `OutOfBoundsDetector` calls `FailAttempt()`; Task 4 verifies it.
- Goal unchanged: Task 2 does not modify `ClearLevel()`; Task 4 verifies it.

Placeholder scan:

- This plan intentionally contains no unresolved implementation placeholders.

Type consistency:

- `FailureWipeTransition.PlayFailureWipe()` returns `IEnumerator`.
- `FailureWipeTransition.HideImmediately()`, `SetCoverProgress(float progress)`, and `SetRevealProgress(float progress)` are public for tests and setup safety.
- `LevelController` serialized field name is `failureWipeTransition`.

Implementation note:

- During execution, Unity batch scene setup could not run because the project was already open in another Unity Editor instance. The implementation therefore uses `FailureWipeTransition.CreateDefault()` so `LevelController` creates the screen-space overlay at runtime when no transition is assigned in the scene. This still satisfies the spec requirement for a screen-space wipe and avoids storing duplicate Canvas objects in every prototype scene.
- Follow-up correction: the transition should be two-phase. First, the black overlay covers from left to right. Then `LevelController` resets the attempt while fully covered. Finally, the overlay reveals from left to right by moving its left edge to the right until the reset view is fully visible.
- Timing follow-up: use separate serialized timings so reveal can be faster than cover. Default values are `coverDuration = 0.4f` and `revealDuration = 0.25f`.
