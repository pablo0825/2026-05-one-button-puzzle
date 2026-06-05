using UnityEngine;

public class AnimatedSpikeTrapAnimationEvents : MonoBehaviour
{
    [SerializeField] private AnimatedSpikeTrap trap = null;

    private void Awake()
    {
        if (trap == null)
        {
            trap = GetComponentInParent<AnimatedSpikeTrap>();
        }
    }

    private void Reset()
    {
        trap = GetComponentInParent<AnimatedSpikeTrap>();
    }

    public void SetFrame(int frameNumber)
    {
        EnsureTrapReference();

        if (trap != null)
        {
            trap.SetFrame(frameNumber);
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

    private void EnsureTrapReference()
    {
        if (trap == null)
        {
            trap = GetComponentInParent<AnimatedSpikeTrap>();
        }
    }
}
