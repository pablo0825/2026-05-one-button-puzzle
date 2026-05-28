using NUnit.Framework;
using System.Reflection;
using UnityEngine;

public class FailureWipeTransitionTests
{
    private GameObject rootObject;
    private GameObject wipeObject;
    private CanvasGroup canvasGroup;
    private RectTransform wipeRect;
    private FailureWipeTransition transition;

    [SetUp]
    public void SetUp()
    {
        rootObject = new GameObject("FailureWipeTransitionTest");
        canvasGroup = rootObject.AddComponent<CanvasGroup>();
        transition = rootObject.AddComponent<FailureWipeTransition>();

        wipeObject = new GameObject("Wipe");
        wipeObject.transform.SetParent(rootObject.transform);
        wipeRect = wipeObject.AddComponent<RectTransform>();

        SetPrivateField(transition, "canvasGroup", canvasGroup);
        SetPrivateField(transition, "wipeRect", wipeRect);
        SetPrivateField(transition, "coverDuration", 0.2f);
        SetPrivateField(transition, "revealDuration", 0.1f);
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(rootObject);
    }

    [Test]
    public void HideImmediately_HidesOverlayAndClearsProgress()
    {
        transition.SetCoverProgress(1f);

        transition.HideImmediately();

        Assert.That(canvasGroup.alpha, Is.EqualTo(0f));
        Assert.That(transition.Progress, Is.EqualTo(0f));
        Assert.IsFalse(transition.IsPlaying);
    }

    [Test]
    public void SetCoverProgress_ClampsProgressAndExtendsRightEdge()
    {
        transition.SetCoverProgress(2f);

        Assert.That(transition.Progress, Is.EqualTo(1f));
        Assert.That(wipeRect.anchorMin.x, Is.EqualTo(0f));
        Assert.That(wipeRect.anchorMin.y, Is.EqualTo(0f));
        Assert.That(wipeRect.anchorMax.x, Is.EqualTo(1f));
        Assert.That(wipeRect.anchorMax.y, Is.EqualTo(1f));
    }

    [Test]
    public void SetRevealProgress_ClampsProgressAndMovesLeftEdgeRight()
    {
        transition.SetRevealProgress(0.5f);

        Assert.That(transition.Progress, Is.EqualTo(0.5f));
        Assert.That(wipeRect.anchorMin.x, Is.EqualTo(0.5f));
        Assert.That(wipeRect.anchorMin.y, Is.EqualTo(0f));
        Assert.That(wipeRect.anchorMax.x, Is.EqualTo(1f));
        Assert.That(wipeRect.anchorMax.y, Is.EqualTo(1f));
    }

    [Test]
    public void ShowFullyCovered_ShowsOverlayAndCoversScreen()
    {
        transition.ShowFullyCovered();

        Assert.That(canvasGroup.alpha, Is.EqualTo(1f));
        Assert.That(transition.Progress, Is.EqualTo(1f));
        Assert.That(wipeRect.anchorMin.x, Is.EqualTo(0f));
        Assert.That(wipeRect.anchorMax.x, Is.EqualTo(1f));
        Assert.IsTrue(transition.IsPlaying);
    }

    private static void SetPrivateField<T>(object target, string fieldName, T value)
    {
        FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
        field.SetValue(target, value);
    }
}
