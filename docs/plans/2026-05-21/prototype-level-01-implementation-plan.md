# Prototype Level 01 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Build the first Unity prototype level where the player drags a ball, releases to launch, passes through fixed wall gaps, avoids a moving hazard, and reaches a goal.

**Architecture:** Use small MonoBehaviour scripts with single responsibilities. `LevelController` owns level state and reset flow; ball, hazards, goal, and aiming arrow report events or expose reset methods without controlling the whole game.

**Tech Stack:** Unity 2022.3.30f1, C#, Rigidbody2D, Collider2D, TextMeshPro for the clear label.

---

## Source Spec

Implement from `docs/specs/2026-05-21/prototype-level-01-spec.md`.

## Planned Features

1. Ball launch
2. Drag aiming arrow
3. Fixed hazards
4. Moving hazards
5. Goal trigger
6. Level state and reset flow

## File Structure

- Create: `Assets/Scripts/Level/LevelState.cs`
  - Defines `Ready`, `Aiming`, `Launched`, `Failed`, and `Cleared`.
- Create: `Assets/Scripts/Prototype.Runtime.asmdef`
  - Defines the runtime assembly for prototype scripts.
- Create: `Assets/Tests/EditMode/Prototype.EditModeTests.asmdef`
  - Defines the EditMode test assembly and enables Unity Test Framework references.
- Create: `Assets/Scripts/Level/LevelController.cs`
  - Owns state transitions, failure delay, clear handling, and reset commands.
- Create: `Assets/Scripts/Player/BallLauncher.cs`
  - Handles mouse input, drag vector, cancel radius, and Rigidbody2D launch.
- Create: `Assets/Scripts/Player/AimArrow.cs`
  - Displays launch direction and approximate force while aiming.
- Create: `Assets/Scripts/Hazards/Hazard.cs`
  - Marks fixed or moving hazards and reports ball collision to `LevelController`.
- Create: `Assets/Scripts/Hazards/MovingHazard.cs`
  - Moves a hazard between two endpoint transforms and resets to its start point.
- Create: `Assets/Scripts/Goals/GoalTrigger.cs`
  - Reports successful ball contact to `LevelController`.
- Modify: `Assets/Scenes/SampleScene.unity`
  - Add ball, fixed walls, moving hazard, endpoint objects, goal, camera setup, and clear text.

## Scene Object Plan

- `LevelController`
  - Empty GameObject with `LevelController`.
- `Ball`
  - Circle Sprite or primitive, `Rigidbody2D`, `CircleCollider2D`, `BallLauncher`.
- `AimArrow`
  - Child object or separate sprite/line object controlled by `AimArrow`.
- `FixedWall_01`, `FixedWall_02`, `FixedWall_03`
  - Static wall objects with `BoxCollider2D` and `Hazard`.
- `MovingHazard`
  - Obstacle with `Rigidbody2D`, `BoxCollider2D`, `Hazard`, and `MovingHazard`.
- `MovePoint_Left`, `MovePoint_Right`
  - Empty GameObjects used as the moving hazard endpoints.
- `Goal`
  - Trigger object with `Collider2D` set to `Is Trigger` and `GoalTrigger`.
- `ClearText`
  - UI text hidden at scene start, shown after clear.

## Task 1: Create Level State

**Files:**
- Create: `Assets/Scripts/Level/LevelState.cs`

- [ ] **Step 1: Create folders**

In Unity Project window, create these folders:

```text
Assets/Scripts
Assets/Scripts/Level
Assets/Scripts/Player
Assets/Scripts/Hazards
Assets/Scripts/Goals
```

- [ ] **Step 2: Add `LevelState.cs`**

```csharp
public enum LevelState
{
    Ready,
    Aiming,
    Launched,
    Failed,
    Cleared
}
```

- [ ] **Step 3: Verify compile**

Return to Unity and wait for compilation. Expected: no Console errors.

## Task 2: Create Level Controller

**Files:**
- Create: `Assets/Scripts/Level/LevelController.cs`

- [ ] **Step 1: Add `LevelController.cs`**

```csharp
using System.Collections;
using UnityEngine;
using TMPro;

public class LevelController : MonoBehaviour
{
    [SerializeField] private BallLauncher ball;
    [SerializeField] private MovingHazard[] movingHazards;
    [SerializeField] private TMP_Text clearText;
    [SerializeField] private float failureResetDelay = 0.5f;

    public LevelState CurrentState { get; private set; } = LevelState.Ready;

    private void Start()
    {
        if (clearText != null)
        {
            clearText.gameObject.SetActive(false);
        }

        ResetAttempt();
    }

    public bool CanAim()
    {
        return CurrentState == LevelState.Ready || CurrentState == LevelState.Aiming;
    }

    public void BeginAiming()
    {
        if (CurrentState == LevelState.Ready)
        {
            CurrentState = LevelState.Aiming;
        }
    }

    public void CancelAiming()
    {
        if (CurrentState == LevelState.Aiming)
        {
            CurrentState = LevelState.Ready;
        }
    }

    public void BallLaunched()
    {
        if (CurrentState == LevelState.Aiming || CurrentState == LevelState.Ready)
        {
            CurrentState = LevelState.Launched;
        }
    }

    public void FailAttempt()
    {
        if (CurrentState == LevelState.Failed || CurrentState == LevelState.Cleared)
        {
            return;
        }

        CurrentState = LevelState.Failed;
        StopActiveObjects();
        StartCoroutine(ResetAfterDelay());
    }

    public void ClearLevel()
    {
        if (CurrentState == LevelState.Cleared)
        {
            return;
        }

        CurrentState = LevelState.Cleared;
        StopActiveObjects();

        if (clearText != null)
        {
            clearText.gameObject.SetActive(true);
            clearText.text = "Level Clear";
        }
    }

    private IEnumerator ResetAfterDelay()
    {
        yield return new WaitForSeconds(failureResetDelay);
        ResetAttempt();
    }

    private void ResetAttempt()
    {
        if (clearText != null)
        {
            clearText.gameObject.SetActive(false);
        }

        if (ball != null)
        {
            ball.ResetBall();
        }

        foreach (MovingHazard hazard in movingHazards)
        {
            if (hazard != null)
            {
                hazard.ResetHazard();
            }
        }

        CurrentState = LevelState.Ready;
    }

    private void StopActiveObjects()
    {
        if (ball != null)
        {
            ball.StopBall();
        }

        foreach (MovingHazard hazard in movingHazards)
        {
            if (hazard != null)
            {
                hazard.StopMoving();
            }
        }
    }
}
```

- [ ] **Step 2: Verify compile**

Expected initially: compile errors for missing `BallLauncher` and `MovingHazard`. These are resolved in later tasks.

## Task 3: Create Aim Arrow

**Files:**
- Create: `Assets/Scripts/Player/AimArrow.cs`

- [ ] **Step 1: Add `AimArrow.cs`**

```csharp
using UnityEngine;

public class AimArrow : MonoBehaviour
{
    [SerializeField] private Transform arrowVisual;
    [SerializeField] private float maxArrowLength = 2.5f;
    [SerializeField] private float width = 0.2f;

    private void Awake()
    {
        Hide();
    }

    public void Show(Vector2 origin, Vector2 direction, float strength01)
    {
        if (arrowVisual == null || direction.sqrMagnitude <= 0.0001f)
        {
            Hide();
            return;
        }

        arrowVisual.gameObject.SetActive(true);
        transform.position = origin;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        arrowVisual.rotation = Quaternion.Euler(0f, 0f, angle);

        float length = Mathf.Lerp(0.25f, maxArrowLength, Mathf.Clamp01(strength01));
        arrowVisual.localScale = new Vector3(length, width, 1f);
    }

    public void Hide()
    {
        if (arrowVisual != null)
        {
            arrowVisual.gameObject.SetActive(false);
        }
    }
}
```

- [ ] **Step 2: Verify compile**

Expected: remaining compile errors only from classes not yet created.

## Task 4: Create Ball Launcher

**Files:**
- Create: `Assets/Scripts/Player/BallLauncher.cs`

- [ ] **Step 1: Add `BallLauncher.cs`**

```csharp
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class BallLauncher : MonoBehaviour
{
    [SerializeField] private LevelController levelController;
    [SerializeField] private AimArrow aimArrow;
    [SerializeField] private float cancelRadius = 0.4f;
    [SerializeField] private float maxDragDistance = 3f;
    [SerializeField] private float minLaunchForce = 4f;
    [SerializeField] private float maxLaunchForce = 12f;

    private Rigidbody2D rb;
    private Camera mainCamera;
    private Vector3 startPosition;
    private bool isDragging;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCamera = Camera.main;
        startPosition = transform.position;
    }

    private void OnMouseDown()
    {
        if (levelController == null || !levelController.CanAim())
        {
            return;
        }

        isDragging = true;
        levelController.BeginAiming();
    }

    private void OnMouseDrag()
    {
        if (!isDragging)
        {
            return;
        }

        Vector2 dragVector = GetDragVector();
        float dragDistance = dragVector.magnitude;

        if (dragDistance < cancelRadius)
        {
            aimArrow.Hide();
            levelController.CancelAiming();
            return;
        }

        levelController.BeginAiming();
        Vector2 launchDirection = -dragVector.normalized;
        float strength01 = Mathf.InverseLerp(cancelRadius, maxDragDistance, dragDistance);
        aimArrow.Show(transform.position, launchDirection, strength01);
    }

    private void OnMouseUp()
    {
        if (!isDragging)
        {
            return;
        }

        isDragging = false;

        Vector2 dragVector = GetDragVector();
        float dragDistance = dragVector.magnitude;

        if (dragDistance < cancelRadius)
        {
            aimArrow.Hide();
            levelController.CancelAiming();
            return;
        }

        Vector2 launchDirection = -dragVector.normalized;
        float strength01 = Mathf.InverseLerp(cancelRadius, maxDragDistance, dragDistance);
        float launchForce = Mathf.Lerp(minLaunchForce, maxLaunchForce, strength01);

        aimArrow.Hide();
        rb.velocity = launchDirection * launchForce;
        levelController.BallLaunched();
    }

    public void ResetBall()
    {
        isDragging = false;
        transform.position = startPosition;
        StopBall();

        if (aimArrow != null)
        {
            aimArrow.Hide();
        }
    }

    public void StopBall()
    {
        rb.velocity = Vector2.zero;
        rb.angularVelocity = 0f;
    }

    private Vector2 GetDragVector()
    {
        Vector3 mouseWorld = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = transform.position.z;
        return mouseWorld - transform.position;
    }
}
```

- [ ] **Step 2: Verify compile**

Expected: remaining compile errors only from `MovingHazard`.

## Task 5: Create Hazard Scripts

**Files:**
- Create: `Assets/Scripts/Hazards/Hazard.cs`
- Create: `Assets/Scripts/Hazards/MovingHazard.cs`

- [ ] **Step 1: Add `Hazard.cs`**

```csharp
using UnityEngine;

public class Hazard : MonoBehaviour
{
    [SerializeField] private LevelController levelController;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.GetComponent<BallLauncher>() != null)
        {
            levelController.FailAttempt();
        }
    }
}
```

- [ ] **Step 2: Add `MovingHazard.cs`**

```csharp
using UnityEngine;

public class MovingHazard : MonoBehaviour
{
    [SerializeField] private Transform startPoint;
    [SerializeField] private Transform endPoint;
    [SerializeField] private float speed = 2f;

    private Transform currentTarget;
    private bool isMoving = true;

    private void Start()
    {
        ResetHazard();
    }

    private void Update()
    {
        if (!isMoving || startPoint == null || endPoint == null)
        {
            return;
        }

        transform.position = Vector3.MoveTowards(transform.position, currentTarget.position, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, currentTarget.position) < 0.01f)
        {
            currentTarget = currentTarget == endPoint ? startPoint : endPoint;
        }
    }

    public void ResetHazard()
    {
        if (startPoint == null || endPoint == null)
        {
            return;
        }

        transform.position = startPoint.position;
        currentTarget = endPoint;
        isMoving = true;
    }

    public void StopMoving()
    {
        isMoving = false;
    }

    private void OnDrawGizmos()
    {
        if (startPoint == null || endPoint == null)
        {
            return;
        }

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(startPoint.position, endPoint.position);
        Gizmos.DrawSphere(startPoint.position, 0.12f);
        Gizmos.DrawSphere(endPoint.position, 0.12f);
    }
}
```

- [ ] **Step 3: Verify compile**

Expected: no compile errors except missing `GoalTrigger` if it is referenced later.

## Task 6: Create Goal Trigger

**Files:**
- Create: `Assets/Scripts/Goals/GoalTrigger.cs`

- [ ] **Step 1: Add `GoalTrigger.cs`**

```csharp
using UnityEngine;

public class GoalTrigger : MonoBehaviour
{
    [SerializeField] private LevelController levelController;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<BallLauncher>() != null)
        {
            levelController.ClearLevel();
        }
    }
}
```

- [ ] **Step 2: Verify compile**

Expected: no Console compile errors.

## Task 7: Build Sample Scene

**Files:**
- Modify: `Assets/Scenes/SampleScene.unity`

- [ ] **Step 1: Configure camera**

Set Main Camera:

```text
Projection: Orthographic
Size: 5
Position: (0, 0, -10)
```

- [ ] **Step 2: Create `LevelController` object**

Create Empty GameObject named `LevelController`; attach `LevelController.cs`.

- [ ] **Step 3: Create `Ball`**

Create a 2D circle or sprite named `Ball`:

```text
Position: (0, -3.5, 0)
Rigidbody2D:
  Body Type: Dynamic
  Gravity Scale: 0
  Linear Drag: 0
  Angular Drag: 0
CircleCollider2D: enabled
BallLauncher: attached
```

- [ ] **Step 4: Create `AimArrow`**

Create Empty GameObject named `AimArrow`. Add child sprite or square named `ArrowVisual`.

```text
AimArrow script:
  Arrow Visual: ArrowVisual transform
ArrowVisual:
  Use a thin rectangle sprite
  Pivot should visually start near the ball if possible
  Initially inactive is acceptable
```

Assign `AimArrow` to `BallLauncher`.

- [ ] **Step 5: Create fixed walls**

Create three wall objects:

```text
FixedWall_01 Position: (-2.6, 0, 0), Scale: (1.2, 0.4, 1)
FixedWall_02 Position: (0, 0, 0), Scale: (1.2, 0.4, 1)
FixedWall_03 Position: (2.6, 0, 0), Scale: (1.2, 0.4, 1)
```

Each wall:

```text
BoxCollider2D: enabled
Hazard: attached
Rigidbody2D: none
```

- [ ] **Step 6: Create moving hazard and endpoints**

Create endpoint empty objects:

```text
MovePoint_Left Position: (-2.2, 1.6, 0)
MovePoint_Right Position: (2.2, 1.6, 0)
```

Create obstacle `MovingHazard`:

```text
Position: MovePoint_Left
Scale: (1.2, 0.3, 1)
Rigidbody2D:
  Body Type: Kinematic
  Gravity Scale: 0
BoxCollider2D: enabled
Hazard: attached
MovingHazard: attached
MovingHazard Start Point: MovePoint_Left
MovingHazard End Point: MovePoint_Right
MovingHazard Speed: 2
```

- [ ] **Step 7: Create goal**

Create `Goal`:

```text
Position: (0, 3.5, 0)
CircleCollider2D:
  Is Trigger: true
GoalTrigger: attached
```

- [ ] **Step 8: Create clear text**

Create Canvas and text object named `ClearText`.

```text
Text: Level Clear
Visible at start: false
```

Assign it to `LevelController.clearText`.

- [ ] **Step 9: Wire references**

In Inspector:

```text
LevelController.ball = Ball
LevelController.movingHazards = [MovingHazard]
LevelController.clearText = ClearText
BallLauncher.levelController = LevelController
BallLauncher.aimArrow = AimArrow
Hazard.levelController = LevelController for all hazards
GoalTrigger.levelController = LevelController
```

## Task 8: Manual Acceptance Tests

**Files:**
- Test scene: `Assets/Scenes/SampleScene.unity`

- [ ] **Step 1: Test launch direction**

Run Play Mode. Drag the ball downward and release.

Expected: ball launches upward.

- [ ] **Step 2: Test force scaling**

Run two attempts: one short valid drag and one long drag.

Expected: long drag launches faster.

- [ ] **Step 3: Test cancel radius**

Press the ball, drag slightly, return near the ball, release.

Expected: arrow hides and ball does not launch.

- [ ] **Step 4: Test fixed hazard failure**

Launch into a fixed wall.

Expected: ball stops, waits about `0.5` seconds, resets to start.

- [ ] **Step 5: Test moving hazard**

Watch the moving hazard.

Expected: it moves between endpoints and the yellow Scene gizmo line shows its path.

- [ ] **Step 6: Test moving hazard reset**

Launch into the moving hazard.

Expected: failure triggers, ball resets, moving hazard returns to the start endpoint.

- [ ] **Step 7: Test goal clear**

Launch through a gap and reach the goal.

Expected: `Level Clear` appears, ball stops, moving hazard stops, and player cannot relaunch.

## Self-Review

- Spec coverage: all six planned features map to tasks 1 through 8.
- Placeholder scan: no unfinished implementation tasks remain.
- Type consistency: `LevelState`, `LevelController`, `BallLauncher`, `AimArrow`, `Hazard`, `MovingHazard`, and `GoalTrigger` names are consistent across tasks.
- Scope check: no scoring, collection, multi-level flow, audio, save data, or mobile touch optimization is included.
