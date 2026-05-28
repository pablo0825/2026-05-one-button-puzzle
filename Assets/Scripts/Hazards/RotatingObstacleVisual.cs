using UnityEngine;

public class RotatingObstacleVisual : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 180f;

    private void Update()
    {
        RotateBy(Time.deltaTime);
    }

    public void RotateBy(float deltaTime)
    {
        transform.Rotate(0f, 0f, rotationSpeed * deltaTime);
    }

    public void SetRotationSpeed(float speed)
    {
        rotationSpeed = speed;
    }
}
