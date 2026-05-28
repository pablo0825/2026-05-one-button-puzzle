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
