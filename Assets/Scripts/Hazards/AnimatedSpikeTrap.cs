using UnityEngine;

public class AnimatedSpikeTrap : MonoBehaviour
{
    [SerializeField] private LevelController levelController = null;
    [SerializeField] private Collider2D spikeHitbox = null;

    private Collider2D overlappingBall;

    public bool IsDangerous { get; private set; }

    private void Awake()
    {
        ConfigureReferences();
    }

    private void OnEnable()
    {
        ConfigureReferences();
    }

    private void Reset()
    {
        FindReferences();
        ConfigureReferences();
    }

    private void ConfigureReferences()
    {
        FindReferences();
        ConfigureHitbox();
    }

    private void FindReferences()
    {
        if (levelController == null)
        {
            levelController = FindObjectOfType<LevelController>();
        }

        if (spikeHitbox == null)
        {
            Transform hitboxTransform = transform.Find("SpikeHitbox");
            if (hitboxTransform != null)
            {
                spikeHitbox = hitboxTransform.GetComponent<Collider2D>();
            }
        }

        if (spikeHitbox == null)
        {
            spikeHitbox = GetComponentInChildren<Collider2D>();
        }
    }

    private void ConfigureHitbox()
    {
        if (spikeHitbox == null)
        {
            return;
        }

        spikeHitbox.isTrigger = true;

        if (spikeHitbox.gameObject == gameObject)
        {
            return;
        }

        AnimatedSpikeTrapHitbox relay = spikeHitbox.GetComponent<AnimatedSpikeTrapHitbox>();
        if (relay == null)
        {
            relay = spikeHitbox.gameObject.AddComponent<AnimatedSpikeTrapHitbox>();
        }

        relay.SetTrap(this);
    }

    public void HandleTriggerEnter(Collider2D other)
    {
        if (!IsBall(other))
        {
            return;
        }

        overlappingBall = other;
        FailIfDangerous();
    }

    public void HandleTriggerStay(Collider2D other)
    {
        if (!IsBall(other))
        {
            return;
        }

        overlappingBall = other;
        FailIfDangerous();
    }

    public void HandleTriggerExit(Collider2D other)
    {
        if (overlappingBall == other)
        {
            overlappingBall = null;
        }
    }

    public void SetFrame(int frameNumber)
    {
        IsDangerous = frameNumber == 2 || frameNumber == 3 || frameNumber == 4;

        if (IsDangerous && overlappingBall != null)
        {
            FailAttempt();
        }
    }

    public void SetFrame1()
    {
        SetFrame(1);
    }

    public void SetFrame2()
    {
        SetFrame(2);
    }

    public void SetFrame3()
    {
        SetFrame(3);
    }

    public void SetFrame4()
    {
        SetFrame(4);
    }

    public void SetFrame5()
    {
        SetFrame(5);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        HandleTriggerEnter(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        HandleTriggerStay(other);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        HandleTriggerExit(other);
    }

    private void FailIfDangerous()
    {
        if (IsDangerous)
        {
            FailAttempt();
        }
    }

    private void FailAttempt()
    {
        if (levelController != null)
        {
            levelController.FailAttempt();
        }
    }

    private static bool IsBall(Collider2D other)
    {
        return other != null && other.GetComponentInParent<BallLauncher>() != null;
    }
}
