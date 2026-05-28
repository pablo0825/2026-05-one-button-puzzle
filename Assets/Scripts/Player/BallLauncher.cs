using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class BallLauncher : MonoBehaviour
{
    [SerializeField] private LevelController levelController;
    [SerializeField] private AimArrow aimArrow;
    [SerializeField] private BallVisualFeedback visualFeedback;
    [SerializeField] private float cancelRadius = 0.4f;
    [SerializeField] private float maxDragDistance = 3f;
    [SerializeField] private float minLaunchForce = 4f;
    [SerializeField] private float maxLaunchForce = 12f;

    private Rigidbody2D rb;
    private Camera mainCamera;
    private Vector3 startPosition;
    private bool isDragging;
    private bool hasValidAim;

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
        hasValidAim = false;
        ResetVisualFeedback();
        levelController.BeginAiming();
    }

    private void OnMouseDrag()
    {
        if (!isDragging)
        {
            return;
        }

        Vector2 dragVector = GetDragVector();

        if (BallLaunchCalculator.IsCanceled(dragVector, cancelRadius))
        {
            hasValidAim = false;
            HideArrow();
            ClearChargeFeedback();
            levelController.CancelAiming();
            return;
        }

        levelController.BeginAiming();
        Vector2 launchDirection = BallLaunchCalculator.GetLaunchDirection(dragVector);
        float strength01 = BallLaunchCalculator.GetStrength01(dragVector.magnitude, cancelRadius, maxDragDistance);
        SetChargeFeedback(strength01);

        if (aimArrow != null)
        {
            aimArrow.Show(transform.position, launchDirection, strength01);
        }

        hasValidAim = true;
    }

    private void OnMouseUp()
    {
        if (!isDragging)
        {
            return;
        }

        isDragging = false;
        Vector2 dragVector = GetDragVector();

        if (!hasValidAim || BallLaunchCalculator.IsCanceled(dragVector, cancelRadius))
        {
            hasValidAim = false;
            HideArrow();
            ResetVisualFeedback();
            levelController.CancelAiming();
            return;
        }

        Vector2 launchDirection = BallLaunchCalculator.GetLaunchDirection(dragVector);
        float launchForce = BallLaunchCalculator.GetLaunchForce(
            dragVector.magnitude,
            cancelRadius,
            maxDragDistance,
            minLaunchForce,
            maxLaunchForce);

        HideArrow();
        hasValidAim = false;
        StartFlightFeedback();
        rb.velocity = launchDirection * launchForce;
        levelController.BallLaunched();
    }

    public void ResetBall()
    {
        isDragging = false;
        hasValidAim = false;
        transform.position = startPosition;
        StopBall();
        HideArrow();
        ResetVisualFeedback();
    }

    public void StopBall()
    {
        rb.velocity = Vector2.zero;
        rb.angularVelocity = 0f;
    }

    private Vector2 GetDragVector()
    {
        if (mainCamera == null)
        {
            return Vector2.zero;
        }

        Vector3 mouseWorld = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = transform.position.z;
        return mouseWorld - transform.position;
    }

    private void HideArrow()
    {
        if (aimArrow != null)
        {
            aimArrow.Hide();
        }
    }

    private void SetChargeFeedback(float strength01)
    {
        if (visualFeedback != null)
        {
            visualFeedback.SetCharge(strength01);
        }
    }

    private void ClearChargeFeedback()
    {
        if (visualFeedback != null)
        {
            visualFeedback.ClearCharge();
        }
    }

    private void StartFlightFeedback()
    {
        if (visualFeedback != null)
        {
            visualFeedback.StartFlight();
        }
    }

    private void ResetVisualFeedback()
    {
        if (visualFeedback != null)
        {
            visualFeedback.ResetVisuals();
        }
    }
}
