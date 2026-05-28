using NUnit.Framework;
using System.Reflection;
using TMPro;
using UnityEngine;

public class LevelControllerTests
{
    private GameObject levelControllerObject;
    private LevelController levelController;
    private TMP_Text clearText;

    [SetUp]
    public void SetUp()
    {
        levelControllerObject = new GameObject("LevelControllerTest");
        levelController = levelControllerObject.AddComponent<LevelController>();

        GameObject textObject = new GameObject("ClearTextTest");
        clearText = textObject.AddComponent<TextMeshProUGUI>();
        SetPrivateField(levelController, "clearText", clearText);
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(levelControllerObject);
        Object.DestroyImmediate(clearText.gameObject);
    }

    [Test]
    public void ClearLevel_ShowsLevelClearTextAndSetsClearedState()
    {
        levelController.ClearLevel();

        Assert.That(levelController.CurrentState, Is.EqualTo(LevelState.Cleared));
        Assert.IsTrue(clearText.gameObject.activeSelf);
        Assert.That(clearText.text, Is.EqualTo("Level Clear"));
    }

    [Test]
    public void ClearLevel_DoesNotLeavePlayerAbleToAim()
    {
        levelController.ClearLevel();

        Assert.IsFalse(levelController.CanAim());
    }

    [Test]
    public void FailAttempt_EntersFailedAndDisablesAiming()
    {
        levelController.FailAttempt();

        Assert.That(levelController.CurrentState, Is.EqualTo(LevelState.Failed));
        Assert.IsFalse(levelController.CanAim());
    }

    private static void SetPrivateField<T>(object target, string fieldName, T value)
    {
        FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
        field.SetValue(target, value);
    }
}
