using UnityEngine;

public class AimArrow : MonoBehaviour
{
    [SerializeField] private Transform arrowVisual;
    [SerializeField] private SpriteRenderer arrowRenderer;
    [SerializeField] private Transform arrowBody;
    [SerializeField] private Transform arrowHead;
    [SerializeField] private SpriteRenderer arrowBodyRenderer;
    [SerializeField] private SpriteRenderer arrowHeadRenderer;
    [SerializeField] private float minArrowLength = 0.25f;
    [SerializeField] private float maxArrowLength = 2.5f;
    [SerializeField] private float minWidth = 0.18f;
    [SerializeField] private float maxWidth = 0.28f;
    [SerializeField] private float headBaseScale = 0.35f;
    [SerializeField] private float headMaxScale = 0.5f;
    [SerializeField] private float headSpacing = 0.05f;
    [SerializeField] private Color lowChargeColor = Color.white;
    [SerializeField] private Color highChargeColor = new Color(0.35f, 0.95f, 1f, 1f);

    private void Awake()
    {
        if (arrowRenderer == null && arrowVisual != null)
        {
            arrowRenderer = arrowVisual.GetComponent<SpriteRenderer>();
        }

        if (arrowBodyRenderer == null && arrowBody != null)
        {
            arrowBodyRenderer = arrowBody.GetComponent<SpriteRenderer>();
        }

        if (arrowHeadRenderer == null && arrowHead != null)
        {
            arrowHeadRenderer = arrowHead.GetComponent<SpriteRenderer>();
        }

        Hide();
    }

    public void Show(Vector2 origin, Vector2 direction, float strength01)
    {
        if (arrowVisual == null || direction.sqrMagnitude <= 0.0001f)
        {
            Hide();
            return;
        }

        arrowVisual.gameObject.SetActive(true);
        transform.position = origin;
        float clampedStrength = Mathf.Clamp01(strength01);

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        arrowVisual.rotation = Quaternion.Euler(0f, 0f, angle);

        float length = Mathf.Lerp(minArrowLength, maxArrowLength, clampedStrength);
        float currentWidth = Mathf.Lerp(minWidth, maxWidth, clampedStrength);
        Color chargeColor = Color.Lerp(lowChargeColor, highChargeColor, clampedStrength);

        if (HasTrueArrowParts())
        {
            ApplyTrueArrowVisuals(length, currentWidth, clampedStrength, chargeColor);
        }
        else
        {
            ApplySingleArrowVisuals(length, currentWidth, chargeColor);
        }
    }

    public void Hide()
    {
        if (arrowVisual != null)
        {
            arrowVisual.localScale = Vector3.one;
            arrowVisual.gameObject.SetActive(false);
        }

        if (arrowBody != null)
        {
            arrowBody.localPosition = Vector3.zero;
            arrowBody.localRotation = Quaternion.identity;
            arrowBody.localScale = GetScaleForTargetSize(arrowBodyRenderer, minArrowLength, minWidth);
            arrowBody.gameObject.SetActive(false);
        }

        if (arrowHead != null)
        {
            float headScale = GetUniformScaleForTargetSize(arrowHeadRenderer, headBaseScale);
            float headWidth = GetSpriteSize(arrowHeadRenderer).x * headScale;
            arrowHead.localPosition = new Vector3(minArrowLength * 0.5f + headSpacing + headWidth * 0.5f, 0f, 0f);
            arrowHead.localRotation = Quaternion.identity;
            arrowHead.localScale = new Vector3(headScale, headScale, 1f);
            arrowHead.gameObject.SetActive(false);
        }

        if (arrowRenderer != null)
        {
            arrowRenderer.enabled = true;
            arrowRenderer.color = lowChargeColor;
        }

        if (arrowBodyRenderer != null)
        {
            arrowBodyRenderer.color = lowChargeColor;
        }

        if (arrowHeadRenderer != null)
        {
            arrowHeadRenderer.color = lowChargeColor;
        }
    }

    private bool HasTrueArrowParts()
    {
        return arrowBody != null && arrowHead != null;
    }

    private void ApplyTrueArrowVisuals(float length, float currentWidth, float clampedStrength, Color chargeColor)
    {
        arrowBody.gameObject.SetActive(true);
        arrowHead.gameObject.SetActive(true);

        arrowBody.localPosition = Vector3.zero;
        arrowBody.localRotation = Quaternion.identity;
        arrowBody.localScale = GetScaleForTargetSize(arrowBodyRenderer, length, currentWidth);

        float targetHeadSize = Mathf.Lerp(headBaseScale, headMaxScale, clampedStrength);
        float currentHeadScale = GetUniformScaleForTargetSize(arrowHeadRenderer, targetHeadSize);
        float headWidth = GetSpriteSize(arrowHeadRenderer).x * currentHeadScale;
        arrowHead.localPosition = new Vector3(length * 0.5f + headSpacing + headWidth * 0.5f, 0f, 0f);
        arrowHead.localRotation = Quaternion.identity;
        arrowHead.localScale = new Vector3(currentHeadScale, currentHeadScale, 1f);

        if (arrowBodyRenderer != null)
        {
            arrowBodyRenderer.color = chargeColor;
        }

        if (arrowHeadRenderer != null)
        {
            arrowHeadRenderer.color = chargeColor;
        }

        if (arrowRenderer != null)
        {
            arrowRenderer.enabled = false;
            arrowRenderer.color = chargeColor;
        }
    }

    private void ApplySingleArrowVisuals(float length, float currentWidth, Color chargeColor)
    {
        arrowVisual.localScale = GetScaleForTargetSize(arrowRenderer, length, currentWidth);

        if (arrowRenderer != null)
        {
            arrowRenderer.enabled = true;
            arrowRenderer.color = chargeColor;
        }
    }

    private static Vector3 GetScaleForTargetSize(SpriteRenderer spriteRenderer, float targetWidth, float targetHeight)
    {
        Vector2 spriteSize = GetSpriteSize(spriteRenderer);
        return new Vector3(targetWidth / spriteSize.x, targetHeight / spriteSize.y, 1f);
    }

    private static float GetUniformScaleForTargetSize(SpriteRenderer spriteRenderer, float targetSize)
    {
        Vector2 spriteSize = GetSpriteSize(spriteRenderer);
        float largestSide = Mathf.Max(spriteSize.x, spriteSize.y);
        return targetSize / largestSide;
    }

    private static Vector2 GetSpriteSize(SpriteRenderer spriteRenderer)
    {
        if (spriteRenderer == null || spriteRenderer.sprite == null)
        {
            return Vector2.one;
        }

        return spriteRenderer.sprite.bounds.size;
    }
}
