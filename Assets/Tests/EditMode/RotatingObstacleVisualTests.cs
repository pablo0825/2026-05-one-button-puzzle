using NUnit.Framework;
using UnityEngine;

public class RotatingObstacleVisualTests
{
    private GameObject obstacleObject;
    private RotatingObstacleVisual rotatingVisual;

    [SetUp]
    public void SetUp()
    {
        obstacleObject = new GameObject("RotatingObstacleVisualTest");
        rotatingVisual = obstacleObject.AddComponent<RotatingObstacleVisual>();
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(obstacleObject);
    }

    [Test]
    public void RotateBy_RotatesAroundZAxisUsingRotationSpeed()
    {
        rotatingVisual.SetRotationSpeed(180f);

        rotatingVisual.RotateBy(0.5f);

        Assert.That(obstacleObject.transform.eulerAngles.z, Is.EqualTo(90f).Within(0.001f));
    }
}
