using NUnit.Framework;
using System.Reflection;
using UnityEngine;

public class BallVisualFeedbackTests
{
    private GameObject gameObject;
    private BallVisualFeedback feedback;
    private TrailRenderer trailRenderer;

    [SetUp]
    public void SetUp()
    {
        gameObject = new GameObject("BallVisualFeedbackTest");
        trailRenderer = gameObject.AddComponent<TrailRenderer>();
        feedback = gameObject.AddComponent<BallVisualFeedback>();
        SetPrivateField(feedback, "visualRoot", gameObject.transform);
        SetPrivateField(feedback, "trailRenderer", trailRenderer);
        SetPrivateField(feedback, "minChargeScale", 0.85f);
        feedback.ResetVisuals();
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(gameObject);
    }

    [Test]
    public void SetCharge_ScalesVisualRootTowardMinimumScale()
    {
        feedback.SetCharge(1f);

        Assert.That(gameObject.transform.localScale.x, Is.EqualTo(0.85f).Within(0.0001f));
        Assert.That(gameObject.transform.localScale.y, Is.EqualTo(0.85f).Within(0.0001f));
    }

    [Test]
    public void ClearCharge_RestoresOriginalScale()
    {
        feedback.SetCharge(1f);
        feedback.ClearCharge();

        Assert.That(gameObject.transform.localScale, Is.EqualTo(Vector3.one));
    }

    [Test]
    public void SetCharge_AppliesShakeOffset_WhenStrengthIsPositive()
    {
        feedback.SetCharge(1f);

        Assert.Greater(gameObject.transform.localPosition.magnitude, 0f);
    }

    [Test]
    public void ClearCharge_RestoresOriginalLocalPosition()
    {
        feedback.SetCharge(1f);
        feedback.ClearCharge();

        Assert.That(gameObject.transform.localPosition, Is.EqualTo(Vector3.zero));
    }

    [Test]
    public void StartFlight_EnablesTrailAndAppliesPulseScale()
    {
        feedback.SetCharge(1f);
        feedback.StartFlight();

        Assert.IsTrue(trailRenderer.emitting);
        Assert.That(gameObject.transform.localScale.x, Is.EqualTo(1.15f).Within(0.0001f));
        Assert.That(gameObject.transform.localScale.y, Is.EqualTo(1.15f).Within(0.0001f));
    }

    [Test]
    public void StartFlight_AppliesPulseScaleImmediately()
    {
        feedback.StartFlight();

        Assert.That(gameObject.transform.localScale.x, Is.EqualTo(1.15f).Within(0.0001f));
        Assert.That(gameObject.transform.localScale.y, Is.EqualTo(1.15f).Within(0.0001f));
    }

    [Test]
    public void ResetVisuals_DuringPulse_RestoresOriginalScale()
    {
        feedback.StartFlight();
        feedback.ResetVisuals();

        Assert.That(gameObject.transform.localScale, Is.EqualTo(Vector3.one));
        Assert.IsFalse(trailRenderer.emitting);
    }

    [Test]
    public void ResetVisuals_DisablesTrailAndRestoresScale()
    {
        feedback.SetCharge(1f);
        feedback.StartFlight();
        feedback.ResetVisuals();

        Assert.IsFalse(trailRenderer.emitting);
        Assert.That(gameObject.transform.localScale, Is.EqualTo(Vector3.one));
    }

    [Test]
    public void ResetVisuals_RestoresOriginalLocalPosition()
    {
        feedback.SetCharge(1f);
        feedback.ResetVisuals();

        Assert.That(gameObject.transform.localPosition, Is.EqualTo(Vector3.zero));
    }

    private static void SetPrivateField<T>(object target, string fieldName, T value)
    {
        FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
        field.SetValue(target, value);
    }
}
