using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FailureWipeTransition : MonoBehaviour
{
    private const string DefaultTransitionName = "FailureWipeCanvas";
    private const string DefaultWipeName = "Wipe";

    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private RectTransform wipeRect;
    [SerializeField] private float coverDuration = 0.4f;
    [SerializeField] private float revealDuration = 0.25f;

    public bool IsPlaying { get; private set; }
    public float Progress { get; private set; }

    private void Awake()
    {
        HideImmediately();
    }

    public static FailureWipeTransition CreateDefault()
    {
        GameObject canvasObject = new GameObject(DefaultTransitionName);
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000;

        CanvasScaler canvasScaler = canvasObject.AddComponent<CanvasScaler>();
        canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasScaler.referenceResolution = new Vector2(540f, 960f);
        canvasScaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        canvasScaler.matchWidthOrHeight = 0.5f;

        canvasObject.AddComponent<GraphicRaycaster>();
        CanvasGroup group = canvasObject.AddComponent<CanvasGroup>();
        FailureWipeTransition transition = canvasObject.AddComponent<FailureWipeTransition>();

        GameObject wipeObject = new GameObject(DefaultWipeName);
        wipeObject.transform.SetParent(canvasObject.transform, false);

        RectTransform rect = wipeObject.AddComponent<RectTransform>();
        rect.pivot = new Vector2(0f, 0.5f);

        Image image = wipeObject.AddComponent<Image>();
        image.color = Color.black;
        image.raycastTarget = false;

        transition.canvasGroup = group;
        transition.wipeRect = rect;
        transition.HideImmediately();
        return transition;
    }

    public IEnumerator PlayCover()
    {
        IsPlaying = true;
        ShowOverlay();

        yield return PlayProgress(coverDuration, SetCoverProgress);
        ShowFullyCovered();
    }

    public IEnumerator PlayReveal()
    {
        IsPlaying = true;
        ShowOverlay();
        ShowFullyCovered();

        yield return PlayProgress(revealDuration, SetRevealProgress);
        HideImmediately();
    }

    public IEnumerator PlayFailureWipe()
    {
        yield return PlayCover();
        yield return null;
        yield return PlayReveal();
    }

    public void ShowFullyCovered()
    {
        IsPlaying = true;
        ShowOverlay();
        SetCoverProgress(1f);
    }

    public void HideImmediately()
    {
        IsPlaying = false;
        SetCoverProgress(0f);

        if (canvasGroup == null)
        {
            return;
        }

        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;
        canvasGroup.interactable = false;
    }

    public void SetCoverProgress(float progress)
    {
        Progress = Mathf.Clamp01(progress);

        if (wipeRect == null)
        {
            return;
        }

        wipeRect.anchorMin = new Vector2(0f, 0f);
        wipeRect.anchorMax = new Vector2(Progress, 1f);
        wipeRect.offsetMin = Vector2.zero;
        wipeRect.offsetMax = Vector2.zero;
    }

    public void SetRevealProgress(float progress)
    {
        Progress = Mathf.Clamp01(progress);

        if (wipeRect == null)
        {
            return;
        }

        wipeRect.anchorMin = new Vector2(Progress, 0f);
        wipeRect.anchorMax = new Vector2(1f, 1f);
        wipeRect.offsetMin = Vector2.zero;
        wipeRect.offsetMax = Vector2.zero;
    }

    private void ShowOverlay()
    {
        if (canvasGroup == null)
        {
            return;
        }

        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;
        canvasGroup.interactable = false;
    }

    private IEnumerator PlayProgress(float durationSeconds, System.Action<float> applyProgress)
    {
        float elapsed = 0f;
        float duration = Mathf.Max(0.01f, durationSeconds);

        while (elapsed < duration)
        {
            applyProgress(elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        applyProgress(1f);
    }
}
