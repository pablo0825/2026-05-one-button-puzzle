using NUnit.Framework;
using UnityEngine;

public class BallLaunchCalculatorTests
{
    [Test]
    public void IsCanceled_ReturnsTrue_WhenDragDistanceIsBelowCancelRadius()
    {
        Assert.IsTrue(BallLaunchCalculator.IsCanceled(new Vector2(0.2f, 0f), 0.4f));
    }

    [Test]
    public void GetLaunchDirection_ReturnsOppositeOfDragDirection()
    {
        Vector2 direction = BallLaunchCalculator.GetLaunchDirection(new Vector2(0f, -2f));

        Assert.That(direction.x, Is.EqualTo(0f).Within(0.0001f));
        Assert.That(direction.y, Is.EqualTo(1f).Within(0.0001f));
    }

    [Test]
    public void GetLaunchForce_IncreasesWithDragDistance()
    {
        float shortForce = BallLaunchCalculator.GetLaunchForce(0.6f, 0.4f, 3f, 4f, 12f);
        float longForce = BallLaunchCalculator.GetLaunchForce(2.5f, 0.4f, 3f, 4f, 12f);

        Assert.Greater(longForce, shortForce);
    }

    [Test]
    public void GetLaunchForce_ClampsToMaxForce()
    {
        float force = BallLaunchCalculator.GetLaunchForce(10f, 0.4f, 3f, 4f, 12f);

        Assert.That(force, Is.EqualTo(12f).Within(0.0001f));
    }
}
