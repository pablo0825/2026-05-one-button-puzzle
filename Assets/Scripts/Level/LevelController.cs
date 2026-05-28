using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelController : MonoBehaviour
{
    [SerializeField] private BallLauncher ball;
    [SerializeField] private MovingHazard[] movingHazards;
    [SerializeField] private TMP_Text clearText;
    [SerializeField] private FailureWipeTransition failureWipeTransition;
    [SerializeField] private float failureResetDelay = 0.5f;
    [SerializeField] private float levelClearDelay = 3f;

    public LevelState CurrentState { get; private set; } = LevelState.Ready;

    private Coroutine resetCoroutine;
    private Coroutine levelProgressionCoroutine;

    private void Start()
    {
        EnsureFailureWipeTransition();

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
        if (CurrentState == LevelState.Ready || CurrentState == LevelState.Aiming)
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

        EnsureFailureWipeTransition();
        CurrentState = LevelState.Failed;
        StopActiveObjects();

        if (resetCoroutine != null)
        {
            StopCoroutine(resetCoroutine);
        }

        resetCoroutine = StartCoroutine(ResetAfterDelay());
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

        if (levelProgressionCoroutine == null)
        {
            levelProgressionCoroutine = StartCoroutine(LoadNextLevelAfterDelay());
        }
    }

    private IEnumerator ResetAfterDelay()
    {
        if (failureWipeTransition != null)
        {
            yield return failureWipeTransition.PlayCover();
        }
        else
        {
            yield return new WaitForSeconds(failureResetDelay);
        }

        resetCoroutine = null;
        ResetAttempt();

        if (failureWipeTransition != null)
        {
            yield return failureWipeTransition.PlayReveal();
        }
    }

    private IEnumerator LoadNextLevelAfterDelay()
    {
        yield return new WaitForSeconds(levelClearDelay);

        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
    }

    private void ResetAttempt()
    {
        levelProgressionCoroutine = null;

        if (clearText != null)
        {
            clearText.gameObject.SetActive(false);
        }

        if (ball != null)
        {
            ball.ResetBall();
        }

        if (movingHazards != null)
        {
            foreach (MovingHazard hazard in movingHazards)
            {
                if (hazard != null)
                {
                    hazard.ResetHazard();
                }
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

        if (movingHazards == null)
        {
            return;
        }

        foreach (MovingHazard hazard in movingHazards)
        {
            if (hazard != null)
            {
                hazard.StopMoving();
            }
        }
    }

    private void EnsureFailureWipeTransition()
    {
        if (failureWipeTransition != null)
        {
            return;
        }

        failureWipeTransition = FailureWipeTransition.CreateDefault();
    }
}
