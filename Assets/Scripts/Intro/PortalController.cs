using System.Collections;
using UnityEngine;

public class PortalController : MonoBehaviour
{
    [Header("Reference")]
    [SerializeField] private RectTransform portal;

    [Header("Animace")]
    [SerializeField] private float duration = 2f;
    [SerializeField] private float rotation = 360f;
    [SerializeField] private float coverage = 1.15f;

    private Vector3 closedScale;
    private float closedAngle;

    private bool isAnimating;
    public bool IsAnimating => isAnimating;

    private void Awake()
    {
        if (portal == null)
        {
            Debug.LogError("PortalController: Chybí reference na portál.", this);
            enabled = false;
            return;
        }

        closedScale = portal.localScale;
        closedAngle = portal.localEulerAngles.z;

        portal.gameObject.SetActive(false);
    }

    public IEnumerator OpenPortalRoutine()
    {
        if (isAnimating)
            yield break;

        portal.gameObject.SetActive(true);

        if (SoundManager.Instance != null)
            SoundManager.Instance.PlaySound2D("PortalOpen");

        isAnimating = true;

        yield return Animate(
            closedScale,
            GetOpenScale(),
            closedAngle,
            closedAngle - rotation,
            false
        );

        isAnimating = false;
    }

    public IEnumerator ClosePortalRoutine()
    {
        if (isAnimating || !portal.gameObject.activeSelf)
            yield break;

        if (SoundManager.Instance != null)
            SoundManager.Instance.PlaySound2D("PortalClose");

        isAnimating = true;

        yield return Animate(
            portal.localScale,
            closedScale,
            closedAngle - rotation,
            closedAngle,
            true
        );

        isAnimating = false;
    }

    private IEnumerator Animate(
        Vector3 startScale,
        Vector3 targetScale,
        float startAngle,
        float targetAngle,
        bool hideAtEnd)
    {
        float elapsed = 0f;
        float safeDuration = Mathf.Max(0.01f, duration);

        while (elapsed < safeDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / safeDuration);
            float k = Mathf.SmoothStep(0f, 1f, t);

            portal.localScale = Vector3.Lerp(startScale, targetScale, k);

            float angle = Mathf.Lerp(startAngle, targetAngle, k);
            portal.localRotation = Quaternion.Euler(0f, 0f, angle);

            yield return null;
        }

        portal.localScale = targetScale;
        portal.localRotation = Quaternion.Euler(0f, 0f, targetAngle);

        if (hideAtEnd)
            portal.gameObject.SetActive(false);
    }

    private Vector3 GetOpenScale()
    {
        Rect parent = ((RectTransform)portal.parent).rect;

        float diagonal = new Vector2(parent.width, parent.height).magnitude;
        float imageSize = Mathf.Max(portal.rect.width, portal.rect.height);
        float scale = diagonal / imageSize * coverage;

        return new Vector3(scale, scale, closedScale.z);
    }
}