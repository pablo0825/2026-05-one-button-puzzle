using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MovingHazard : MonoBehaviour
{
    [SerializeField] private Transform startPoint;
    [SerializeField] private Transform endPoint;
    [SerializeField] private float speed = 2f;

    private Rigidbody2D rb;
    private Vector2 startPosition;
    private Vector2 endPosition;
    private Vector2 currentTarget;
    private bool isMoving = true;
    private bool hasCachedPath;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        EnsurePathCached();
        ResetHazard();
    }

    private void FixedUpdate()
    {
        if (!isMoving || startPoint == null || endPoint == null)
        {
            return;
        }

        Vector2 nextPosition = Vector2.MoveTowards(rb.position, currentTarget, speed * Time.fixedDeltaTime);
        rb.MovePosition(nextPosition);

        if (Vector2.Distance(rb.position, currentTarget) < 0.01f)
        {
            currentTarget = currentTarget == endPosition ? startPosition : endPosition;
        }
    }

    public void ResetHazard()
    {
        if (startPoint == null || endPoint == null)
        {
            return;
        }

        if (rb == null)
        {
            rb = GetComponent<Rigidbody2D>();
        }

        EnsurePathCached();
        rb.position = startPosition;
        rb.velocity = Vector2.zero;
        rb.angularVelocity = 0f;
        currentTarget = endPosition;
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

        Vector2 gizmoStart = Application.isPlaying && hasCachedPath ? startPosition : startPoint.position;
        Vector2 gizmoEnd = Application.isPlaying && hasCachedPath ? endPosition : endPoint.position;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(gizmoStart, gizmoEnd);
        Gizmos.DrawSphere(gizmoStart, 0.12f);
        Gizmos.DrawSphere(gizmoEnd, 0.12f);
    }

    private void EnsurePathCached()
    {
        if (hasCachedPath)
        {
            return;
        }

        if (startPoint == null || endPoint == null)
        {
            return;
        }

        startPosition = startPoint.position;
        endPosition = endPoint.position;
        hasCachedPath = true;
    }
}
