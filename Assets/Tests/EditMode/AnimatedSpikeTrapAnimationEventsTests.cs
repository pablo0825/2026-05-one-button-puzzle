using NUnit.Framework;
using UnityEngine;

public class AnimatedSpikeTrapAnimationEventsTests
{
    private GameObject trapObject;
    private AnimatedSpikeTrap trap;
    private GameObject visualObject;
    private AnimatedSpikeTrapAnimationEvents animationEvents;

    [SetUp]
    public void SetUp()
    {
        trapObject = new GameObject("AnimatedSpikeTrapTest");
        trap = trapObject.AddComponent<AnimatedSpikeTrap>();

        visualObject = new GameObject("VisualTest");
        visualObject.transform.SetParent(trapObject.transform);
        animationEvents = visualObject.AddComponent<AnimatedSpikeTrapAnimationEvents>();
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(trapObject);
    }

    [Test]
    public void SetFrame2_ForwardsToParentTrap()
    {
        animationEvents.SetFrame2();

        Assert.IsTrue(trap.IsDangerous);
    }

    [Test]
    public void SetFrame5_ForwardsToParentTrap()
    {
        trap.SetFrame2();

        animationEvents.SetFrame5();

        Assert.IsFalse(trap.IsDangerous);
    }
}
