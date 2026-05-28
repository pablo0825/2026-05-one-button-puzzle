using UnityEngine;

public class Hazard : MonoBehaviour
{
    [SerializeField] private LevelController levelController;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (levelController == null)
        {
            return;
        }

        if (collision.collider.GetComponent<BallLauncher>() != null)
        {
            levelController.FailAttempt();
        }
    }
}
