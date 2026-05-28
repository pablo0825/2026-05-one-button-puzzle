using UnityEngine;

public static class BallLaunchCalculator
{
    public static bool IsCanceled(Vector2 dragVector, float cancelRadius)
    {
        return dragVector.magnitude < cancelRadius;
    }

    public static Vector2 GetLaunchDirection(Vector2 dragVector)
    {
        if (dragVector.sqrMagnitude <= 0.0001f)
        {
            return Vector2.zero;
        }

        return -dragVector.normalized;
    }

    public static float GetStrength01(float dragDistance, float cancelRadius, float maxDragDistance)
    {
        return Mathf.Clamp01(Mathf.InverseLerp(cancelRadius, maxDragDistance, dragDistance));
    }

    public static float GetLaunchForce(
        float dragDistance,
        float cancelRadius,
        float maxDragDistance,
        float minLaunchForce,
        float maxLaunchForce)
    {
        float strength01 = GetStrength01(dragDistance, cancelRadius, maxDragDistance);
        return Mathf.Lerp(minLaunchForce, maxLaunchForce, strength01);
    }
}
