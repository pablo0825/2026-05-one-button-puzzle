using UnityEngine;

public class GoalTrigger : MonoBehaviour
{
    [SerializeField] private LevelController levelController;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (levelController == null)
        {
            return;
        }

        if (other.GetComponent<BallLauncher>() != null)
        {
            levelController.ClearLevel();
        }
    }
}
