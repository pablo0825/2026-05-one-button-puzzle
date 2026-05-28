using System.Collections;
using UnityEngine;

public class BallVisualFeedback : MonoBehaviour
{
    [SerializeField] private Transform visualRoot;
    [SerializeField] private TrailRenderer trailRenderer;
    [SerializeField] private float minChargeScale = 0.85f;
    [SerializeField] private float launchPulseScale = 1.15f;
    [SerializeField] private float launchPulseDuration = 0.15f;
    [SerializeField] private float maxShakeOffset = 0.05f;
    [SerializeField] private float shakeFrequency = 35f;

    private Vector3 originalScale = Vector3.one;
    private Vector3 originalLocalPosition;
    private Coroutine pulseCoroutine;
    private bool initialized;

    private void Awake()
    {
        Initialize();
    }

    public void SetCharge(float strength01)
    {
        EnsureInitialized();

        float scale = Mathf.Lerp(1f, minChargeScale, Mathf.Clamp01(strength01));
        visualRoot.localScale = originalScale * scale;
        ApplyChargeShake(strength01);
    }

    public void ClearCharge()
    {
        EnsureInitialized();

        visualRoot.localScale = originalScale;
        visualRoot.localPosition = originalLocalPosition;
    }

    public void StartFlight()
    {
        ClearCharge();
        StartLaunchPulse();

        if (trailRenderer != null)
        {
            trailRenderer.Clear();
            trailRenderer.emitting = true;
        }
    }

    public void ResetVisuals()
    {
        StopPulse();
        ClearCharge();

        if (trailRenderer != null)
        {
            trailRenderer.emitting = false;
            trailRenderer.Clear();
        }
    }

    private void Initialize()
    {
        if (visualRoot == null)
        {
            visualRoot = transform;
        }

        originalScale = visualRoot.localScale;
        originalLocalPosition = visualRoot.localPosition;
        initialized = true;
        ResetVisuals();
    }

    private void StartLaunchPulse()
    {
        StopPulse();
        EnsureInitialized();

        visualRoot.localScale = originalScale * launchPulseScale;
        pulseCoroutine = StartCoroutine(PlayLaunchPulse());
    }

    private IEnumerator PlayLaunchPulse()
    {
        float elapsed = 0f;
        Vector3 pulseScale = originalScale * launchPulseScale;

        while (elapsed < launchPulseDuration)
        {
            float t = elapsed / launchPulseDuration;
            visualRoot.localScale = Vector3.Lerp(pulseScale, originalScale, t);
            elapsed += Time.deltaTime;
            yield return null;
        }

        visualRoot.localScale = originalScale;
        pulseCoroutine = null;
    }

    private void StopPulse()
    {
        if (pulseCoroutine != null)
        {
            StopCoroutine(pulseCoroutine);
            pulseCoroutine = null;
        }
    }

    private void ApplyChargeShake(float strength01)
    {
        float clampedStrength = Mathf.Clamp01(strength01);
        float offset = maxShakeOffset * clampedStrength;
        float x = Mathf.Sin(Time.time * shakeFrequency) * offset;
        float y = Mathf.Cos(Time.time * shakeFrequency * 1.3f) * offset;
        visualRoot.localPosition = originalLocalPosition + new Vector3(x, y, 0f);
    }

    private void EnsureInitialized()
    {
        if (!initialized || visualRoot == null)
        {
            Initialize();
        }
    }
}
