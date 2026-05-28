# Level Progression Implementation Plan

## Goal

After a valid level clear, show `Level Clear`, wait about 3 seconds, then automatically load the next scene from Unity Build Settings.

## Source Spec

- `docs/specs/2026-05-27/features/level-progression-spec.md`

## Scope

Modify level flow only.

Do:

- Add clear delay configuration to `LevelController`.
- Start a single level progression coroutine after `ClearLevel()`.
- Load the next Build Settings scene if one exists.
- Stay on the clear screen if there is no next scene.
- Add focused EditMode tests where practical.
- Configure scenes in Unity Build Settings manually.

Do not:

- Change `GoalTrigger`.
- Change launch force, aim arrow, hazard, boundary, or reset rules.
- Add level select, scoring, stars, save data, fade animation, or buttons.

## Files

- Modify: `Assets/Scripts/Level/LevelController.cs`
- Add or modify: `Assets/Tests/EditMode/LevelControllerTests.cs`
- Manual Unity setup: `File > Build Settings > Scenes In Build`

## Task 1: Add Scene Progression Fields

Modify `Assets/Scripts/Level/LevelController.cs`.

Add this using statement:

```csharp
using UnityEngine.SceneManagement;
```

Add serialized fields and coroutine storage:

```csharp
[SerializeField] private float levelClearDelay = 3f;

private Coroutine levelProgressionCoroutine;
```

Keep the existing `failureResetDelay` unchanged.

Status: Completed.

## Task 2: Start Progression On Clear

Modify `ClearLevel()` in `Assets/Scripts/Level/LevelController.cs`.

After showing `Level Clear`, start the level progression coroutine:

```csharp
if (levelProgressionCoroutine == null)
{
    levelProgressionCoroutine = StartCoroutine(LoadNextLevelAfterDelay());
}
```

The existing early return for `CurrentState == LevelState.Cleared` must remain so repeated goal triggers do not start multiple coroutines.

Status: Completed.

## Task 3: Add Next Scene Coroutine

Add this method to `LevelController`:

```csharp
private IEnumerator LoadNextLevelAfterDelay()
{
    yield return new WaitForSeconds(levelClearDelay);

    int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
    if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
    {
        SceneManager.LoadScene(nextSceneIndex);
    }
}
```

This keeps the final scene on the `Level Clear` screen because no next scene exists.

Status: Completed.

## Task 4: Reset Coroutine State On Attempt Reset

In `ResetAttempt()`, clear the progression coroutine reference:

```csharp
levelProgressionCoroutine = null;
```

This is mainly defensive. In normal flow, `ResetAttempt()` should not run after clear.

Status: Completed.

## Task 5: Add EditMode Tests

Create `Assets/Tests/EditMode/LevelControllerTests.cs`.

Recommended tests:

```csharp
using NUnit.Framework;
using System.Reflection;
using TMPro;
using UnityEngine;

public class LevelControllerTests
{
    private GameObject levelControllerObject;
    private LevelController levelController;
    private TMP_Text clearText;

    [SetUp]
    public void SetUp()
    {
        levelControllerObject = new GameObject("LevelControllerTest");
        levelController = levelControllerObject.AddComponent<LevelController>();

        GameObject textObject = new GameObject("ClearTextTest");
        clearText = textObject.AddComponent<TextMeshProUGUI>();
        SetPrivateField(levelController, "clearText", clearText);
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(levelControllerObject);
        Object.DestroyImmediate(clearText.gameObject);
    }

    [Test]
    public void ClearLevel_ShowsLevelClearTextAndSetsClearedState()
    {
        levelController.ClearLevel();

        Assert.That(levelController.CurrentState, Is.EqualTo(LevelState.Cleared));
        Assert.IsTrue(clearText.gameObject.activeSelf);
        Assert.That(clearText.text, Is.EqualTo("Level Clear"));
    }

    [Test]
    public void ClearLevel_DoesNotLeavePlayerAbleToAim()
    {
        levelController.ClearLevel();

        Assert.IsFalse(levelController.CanAim());
    }

    private static void SetPrivateField<T>(object target, string fieldName, T value)
    {
        FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
        field.SetValue(target, value);
    }
}
```

These tests verify clear state behavior without trying to load scenes in EditMode.

Status: Completed. Command-line Unity test output was not produced in this environment, so tests still need confirmation in Unity Test Runner.

## Task 6: Unity Build Settings Setup

In Unity:

```text
File > Build Settings
```

Add prototype scenes in intended order:

```text
PrototypeLevel01
PrototypeLevel02
PrototypeLevel03
```

The order matters. Auto progression loads the scene directly after the current scene index.

If the current first level is still `SampleScene`, either:

- Rename it to `PrototypeLevel01`, or
- Put `SampleScene` first, followed by `PrototypeLevel02` and `PrototypeLevel03`.

Status: Completed with current scene names: `PrototypeLevel_01`, `PrototypeLevel_02`, `PrototypeLevel_03`.

## Task 7: Manual Play Test

Run from Level 01.

Test:

```text
Clear Level 01.
Expected: Level Clear appears, waits about 3 seconds, then Level 02 loads.
```

Then:

```text
Clear Level 02.
Expected: Level Clear appears, waits about 3 seconds, then Level 03 loads.
```

Then:

```text
Clear final level.
Expected: Level Clear appears and stays on the current scene.
```

Regression tests:

```text
Hit fixed hazard -> reset, no scene load.
Hit moving hazard -> reset, no scene load.
Leave bounds -> reset, no scene load.
Cancel aim -> no scene load.
```

## Completion Criteria

- Valid clear shows `Level Clear`.
- Player cannot aim after clear.
- Next scene loads after about 3 seconds when it exists.
- Final scene does not attempt to load a missing scene.
- Failure reset behavior remains unchanged.
- Build Settings scene order is configured.
