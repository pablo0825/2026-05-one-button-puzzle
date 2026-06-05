using NUnit.Framework;
using System.Reflection;
using UnityEngine;

public class AnimatedSpikeTrapTests
{
    private GameObject levelControllerObject;
    private LevelController levelController;
    private GameObject trapObject;
    private AnimatedSpikeTrap trap;
    private GameObject hitboxObject;
    private Collider2D hitbox;
    private GameObject ballObject;
    private Collider2D ballCollider;

    [SetUp]
    public void SetUp()
    {
        levelControllerObject = new GameObject("LevelControllerTest");
        levelController = levelControllerObject.AddComponent<LevelController>();

        trapObject = new GameObject("AnimatedSpikeTrapTest");
        trap = trapObject.AddComponent<AnimatedSpikeTrap>();

        hitboxObject = new GameObject("SpikeHitboxTest");
        hitboxObject.transform.SetParent(trapObject.transform);
        hitbox = hitboxObject.AddComponent<BoxCollider2D>();

        SetPrivateField(trap, "levelController", levelController);
        SetPrivateField(trap, "spikeHitbox", hitbox);

        ballObject = new GameObject("BallTest");
        ballObject.AddComponent<Rigidbody2D>();
        ballObject.AddComponent<BallLauncher>();
        ballCollider = ballObject.AddComponent<CircleCollider2D>();
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(ballObject);
        Object.DestroyImmediate(trapObject);
        Object.DestroyImmediate(levelControllerObject);
    }

    [Test]
    public void SetFrame1_MakesTrapSafe()
    {
        trap.SetFrame2();

        trap.SetFrame1();

        Assert.IsFalse(trap.IsDangerous);
    }

    [Test]
    public void SetFrame5_MakesTrapSafe()
    {
        trap.SetFrame3();

        trap.SetFrame5();

        Assert.IsFalse(trap.IsDangerous);
    }

    [TestCase(2)]
    [TestCase(3)]
    [TestCase(4)]
    public void SetFrame_MakesVisibleSpikeFramesDangerous(int frameNumber)
    {
        trap.SetFrame(frameNumber);

        Assert.IsTrue(trap.IsDangerous);
    }

    [Test]
    public void SafeFrame_DoesNotFailWhenBallOverlaps()
    {
        trap.SetFrame1();

        trap.SendMessage("OnTriggerEnter2D", ballCollider, SendMessageOptions.DontRequireReceiver);

        Assert.That(levelController.CurrentState, Is.EqualTo(LevelState.Ready));
    }

    [Test]
    public void DangerousFrame_FailsWhenBallOverlaps()
    {
        trap.SetFrame2();

        trap.SendMessage("OnTriggerEnter2D", ballCollider, SendMessageOptions.DontRequireReceiver);

        Assert.That(levelController.CurrentState, Is.EqualTo(LevelState.Failed));
    }

    [Test]
    public void DangerousFrame_FailsWhenBallLauncherIsOnColliderParent()
    {
        Object.DestroyImmediate(ballObject.GetComponent<BallLauncher>());

        GameObject ballRoot = new GameObject("BallRootTest");
        ballRoot.AddComponent<Rigidbody2D>();
        ballRoot.AddComponent<BallLauncher>();
        ballObject.transform.SetParent(ballRoot.transform);

        try
        {
            trap.SetFrame2();

            trap.SendMessage("OnTriggerEnter2D", ballCollider, SendMessageOptions.DontRequireReceiver);

            Assert.That(levelController.CurrentState, Is.EqualTo(LevelState.Failed));
        }
        finally
        {
            ballObject.transform.SetParent(null);
            Object.DestroyImmediate(ballRoot);
        }
    }

    [Test]
    public void SetFrameSafeToDangerous_FailsWhenBallAlreadyOverlapping()
    {
        trap.SetFrame1();
        trap.SendMessage("OnTriggerEnter2D", ballCollider, SendMessageOptions.DontRequireReceiver);

        trap.SetFrame2();

        Assert.That(levelController.CurrentState, Is.EqualTo(LevelState.Failed));
    }

    [Test]
    public void Awake_AddsHitboxRelayToAssignedChildHitbox()
    {
        trap.SendMessage("Awake", SendMessageOptions.DontRequireReceiver);

        Assert.IsNotNull(hitboxObject.GetComponent<AnimatedSpikeTrapHitbox>());
    }

    [Test]
    public void Awake_FindsSpikeHitboxChildWhenHitboxIsNotAssigned()
    {
        SetPrivateField<Collider2D>(trap, "spikeHitbox", null);
        hitboxObject.name = "SpikeHitbox";

        trap.SendMessage("Awake", SendMessageOptions.DontRequireReceiver);

        Assert.IsNotNull(hitboxObject.GetComponent<AnimatedSpikeTrapHitbox>());
    }

    private static void SetPrivateField<T>(object target, string fieldName, T value)
    {
        FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
        field.SetValue(target, value);
    }
}
