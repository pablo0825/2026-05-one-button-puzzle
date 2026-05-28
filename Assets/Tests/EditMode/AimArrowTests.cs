using NUnit.Framework;
using System.Reflection;
using UnityEngine;

public class AimArrowTests
{
    private GameObject aimArrowObject;
    private GameObject arrowVisualObject;
    private GameObject arrowBodyObject;
    private GameObject arrowHeadObject;
    private AimArrow aimArrow;
    private SpriteRenderer arrowRenderer;
    private SpriteRenderer arrowBodyRenderer;
    private SpriteRenderer arrowHeadRenderer;

    [SetUp]
    public void SetUp()
    {
        aimArrowObject = new GameObject("AimArrowTest");
        arrowVisualObject = new GameObject("ArrowVisualTest");
        arrowVisualObject.transform.SetParent(aimArrowObject.transform);
        arrowRenderer = arrowVisualObject.AddComponent<SpriteRenderer>();

        arrowBodyObject = new GameObject("ArrowBodyTest");
        arrowBodyObject.transform.SetParent(arrowVisualObject.transform);
        arrowBodyRenderer = arrowBodyObject.AddComponent<SpriteRenderer>();

        arrowHeadObject = new GameObject("ArrowHeadTest");
        arrowHeadObject.transform.SetParent(arrowVisualObject.transform);
        arrowHeadRenderer = arrowHeadObject.AddComponent<SpriteRenderer>();

        aimArrow = aimArrowObject.AddComponent<AimArrow>();

        SetPrivateField(aimArrow, "arrowVisual", arrowVisualObject.transform);
        SetPrivateField(aimArrow, "arrowRenderer", arrowRenderer);
        SetPrivateField(aimArrow, "arrowBody", arrowBodyObject.transform);
        SetPrivateField(aimArrow, "arrowHead", arrowHeadObject.transform);
        SetPrivateField(aimArrow, "arrowBodyRenderer", arrowBodyRenderer);
        SetPrivateField(aimArrow, "arrowHeadRenderer", arrowHeadRenderer);
        SetPrivateField(aimArrow, "minArrowLength", 0.25f);
        SetPrivateField(aimArrow, "maxArrowLength", 2.5f);
        SetPrivateField(aimArrow, "minWidth", 0.18f);
        SetPrivateField(aimArrow, "maxWidth", 0.28f);
        SetPrivateField(aimArrow, "headBaseScale", 0.35f);
        SetPrivateField(aimArrow, "headMaxScale", 0.5f);
        SetPrivateField(aimArrow, "headSpacing", 0.05f);
        SetPrivateField(aimArrow, "lowChargeColor", Color.white);
        SetPrivateField(aimArrow, "highChargeColor", Color.cyan);
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(aimArrowObject);
    }

    [Test]
    public void Show_IncreasesWidthAndChangesColor_WithChargeStrength()
    {
        aimArrow.Show(Vector2.zero, Vector2.right, 1f);

        Assert.That(arrowBodyObject.transform.localScale.x, Is.EqualTo(2.5f).Within(0.0001f));
        Assert.That(arrowBodyObject.transform.localScale.y, Is.EqualTo(0.28f).Within(0.0001f));
        Assert.That(arrowBodyRenderer.color, Is.EqualTo(Color.cyan));
    }

    [Test]
    public void Hide_ResetsWidthAndColor()
    {
        aimArrow.Show(Vector2.zero, Vector2.right, 1f);
        aimArrow.Hide();

        Assert.That(arrowBodyObject.transform.localScale.x, Is.EqualTo(0.25f).Within(0.0001f));
        Assert.That(arrowBodyObject.transform.localScale.y, Is.EqualTo(0.18f).Within(0.0001f));
        Assert.That(arrowBodyRenderer.color, Is.EqualTo(Color.white));
        Assert.IsFalse(arrowVisualObject.activeSelf);
    }

    [Test]
    public void Show_WithTrueArrowParts_UpdatesBodyAndHead()
    {
        aimArrow.Show(Vector2.zero, Vector2.right, 1f);

        Assert.That(arrowBodyObject.transform.localScale.x, Is.EqualTo(2.5f).Within(0.0001f));
        Assert.That(arrowBodyObject.transform.localScale.y, Is.EqualTo(0.28f).Within(0.0001f));
        Assert.That(arrowBodyObject.transform.localPosition.x, Is.EqualTo(0f).Within(0.0001f));
        Assert.That(arrowHeadObject.transform.localPosition.x, Is.EqualTo(1.55f).Within(0.0001f));
        Assert.That(arrowHeadObject.transform.localScale.x, Is.EqualTo(0.5f).Within(0.0001f));
        Assert.That(arrowBodyRenderer.color, Is.EqualTo(Color.cyan));
        Assert.That(arrowHeadRenderer.color, Is.EqualTo(Color.cyan));
        Assert.IsFalse(arrowRenderer.enabled);
    }

    [Test]
    public void Hide_WithTrueArrowParts_ResetsBodyAndHead()
    {
        aimArrow.Show(Vector2.zero, Vector2.right, 1f);
        aimArrow.Hide();

        Assert.That(arrowBodyObject.transform.localScale.x, Is.EqualTo(0.25f).Within(0.0001f));
        Assert.That(arrowBodyObject.transform.localScale.y, Is.EqualTo(0.18f).Within(0.0001f));
        Assert.That(arrowBodyObject.transform.localPosition.x, Is.EqualTo(0f).Within(0.0001f));
        Assert.That(arrowHeadObject.transform.localPosition.x, Is.EqualTo(0.35f).Within(0.0001f));
        Assert.That(arrowHeadObject.transform.localScale.x, Is.EqualTo(0.35f).Within(0.0001f));
        Assert.That(arrowBodyRenderer.color, Is.EqualTo(Color.white));
        Assert.That(arrowHeadRenderer.color, Is.EqualTo(Color.white));
        Assert.IsFalse(arrowBodyObject.activeSelf);
        Assert.IsFalse(arrowHeadObject.activeSelf);
    }

    private static void SetPrivateField<T>(object target, string fieldName, T value)
    {
        FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
        field.SetValue(target, value);
    }
}
