using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class AnimatedSpikeTrapHitbox : MonoBehaviour
{
    [SerializeField] private AnimatedSpikeTrap trap = null;

    private void Awake()
    {
        EnsureTrapReference();
    }

    private void Reset()
    {
        EnsureTrapReference();
    }

    public void SetTrap(AnimatedSpikeTrap animatedSpikeTrap)
    {
        trap = animatedSpikeTrap;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        EnsureTrapReference();

        if (trap != null)
        {
            trap.HandleTriggerEnter(other);
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        EnsureTrapReference();

        if (trap != null)
        {
            trap.HandleTriggerStay(other);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        EnsureTrapReference();

        if (trap != null)
        {
            trap.HandleTriggerExit(other);
        }
    }

    private void EnsureTrapReference()
    {
        if (trap == null)
        {
            trap = GetComponentInParent<AnimatedSpikeTrap>();
        }
    }
}
