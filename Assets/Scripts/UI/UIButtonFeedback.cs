using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using GravitySwitch.Audio;

namespace GravitySwitch.UI
{
    /// <summary>
    /// Adds futuristic spacecraft hover slide, glow, scale feedback, icon tinting,
    /// click audio, and locked denial shake to any UI Button or interactive element.
    /// </summary>
    public class UIButtonFeedback : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler
    {
        [Header("Audio Feedback")]
        [SerializeField] private bool playSound = true;

        [Header("Visual Feedback (Sci-Fi Cyan & Red Accents)")]
        [SerializeField] private Graphic targetGraphic;
        [SerializeField] private Graphic borderGlowGraphic;
        [SerializeField] private Graphic accentBarGraphic;
        [SerializeField] private Graphic iconGraphic;
        [SerializeField] private Color normalBorderColor  = new Color32(0xFF, 0xFF, 0xFF, 0xFF); // Full brightness sprite
        [SerializeField] private Color hoverBorderColor   = new Color32(0xFF, 0xFF, 0xFF, 0xFF); // Full brightness hover sprite
        [SerializeField] private Color pressedBorderColor = new Color32(0xFF, 0xFF, 0xFF, 0xFF); // Full brightness pressed sprite

        [Header("Scale & Slide Animation")]
        [SerializeField] private bool animateScale = true;
        [SerializeField] private float hoverScale = 1.02f;
        [SerializeField] private float pressedScale = 0.98f;
        [SerializeField] private Vector2 hoverSlideOffset = new Vector2(4f, 0f);
        [SerializeField] private float animSpeed = 16f;

        private Vector3 originalScale;
        private Vector3 targetScale;
        private Vector2 originalAnchoredPosition;
        private Vector2 targetAnchoredPosition;
        private bool isPointerOver = false;
        private bool isPointerDown = false;
        private Coroutine shakeCoroutine;
        private RectTransform rectTransform;
        private Button buttonComponent;

        public bool IsLocked { get; set; } = false;
        public bool IsPointerDown => isPointerDown;

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            if (rectTransform != null)
            {
                originalScale = rectTransform.localScale;
                originalAnchoredPosition = rectTransform.anchoredPosition;
            }
            else
            {
                originalScale = transform.localScale;
            }

            targetScale = originalScale;
            targetAnchoredPosition = originalAnchoredPosition;
            buttonComponent = GetComponent<Button>();

            if (targetGraphic == null && buttonComponent != null)
            {
                targetGraphic = buttonComponent.targetGraphic;
            }
        }

        private void OnEnable()
        {
            if (rectTransform != null)
            {
                rectTransform.localScale = originalScale;
                rectTransform.anchoredPosition = originalAnchoredPosition;
            }
            targetScale = originalScale;
            targetAnchoredPosition = originalAnchoredPosition;
            isPointerOver = false;
            isPointerDown = false;
            UpdateVisualState(Color.white, new Color32(0x00, 0xE5, 0xFF, 0xFF));
        }

        private void Update()
        {
            if (!animateScale) return;

            Transform tr = rectTransform != null ? rectTransform : transform;
            if (Vector3.Distance(tr.localScale, targetScale) > 0.001f)
            {
                tr.localScale = Vector3.Lerp(tr.localScale, targetScale, Time.unscaledDeltaTime * animSpeed);
            }

            if (rectTransform != null && shakeCoroutine == null)
            {
                if (Vector2.Distance(rectTransform.anchoredPosition, targetAnchoredPosition) > 0.05f)
                {
                    rectTransform.anchoredPosition = Vector2.Lerp(rectTransform.anchoredPosition, targetAnchoredPosition, Time.unscaledDeltaTime * animSpeed);
                }
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (buttonComponent != null && !buttonComponent.interactable && !IsLocked) return;

            isPointerOver = true;
            targetScale = originalScale * hoverScale;
            targetAnchoredPosition = originalAnchoredPosition + hoverSlideOffset;
            UpdateVisualState(Color.white, new Color32(0xFF, 0x2A, 0x4B, 0xFF)); // Crimson Red accent bar on hover

            if (playSound)
            {
                AudioManager.Instance?.PlayUIHover();
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            isPointerOver = false;
            isPointerDown = false;
            targetScale = originalScale;
            targetAnchoredPosition = originalAnchoredPosition;
            UpdateVisualState(Color.white, new Color32(0x00, 0xE5, 0xFF, 0xFF));
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (buttonComponent != null && !buttonComponent.interactable && !IsLocked) return;

            isPointerDown = true;
            targetScale = originalScale * pressedScale;
            UpdateVisualState(Color.white, new Color32(0xFF, 0x2A, 0x4B, 0xFF));
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            isPointerDown = false;
            targetScale = isPointerOver ? (originalScale * hoverScale) : originalScale;
            targetAnchoredPosition = isPointerOver ? (originalAnchoredPosition + hoverSlideOffset) : originalAnchoredPosition;
            UpdateVisualState(Color.white,
                              isPointerOver ? new Color32(0xFF, 0x2A, 0x4B, 0xFF) : new Color32(0x00, 0xE5, 0xFF, 0xFF));
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (IsLocked)
            {
                TriggerLockedShake();
                return;
            }

            if (buttonComponent != null && !buttonComponent.interactable) return;

            if (playSound)
            {
                AudioManager.Instance?.PlayUIClick();
            }
        }

        public void TriggerLockedShake()
        {
            if (shakeCoroutine != null) StopCoroutine(shakeCoroutine);
            shakeCoroutine = StartCoroutine(ShakeRoutine());

            if (playSound)
            {
                AudioManager.Instance?.PlayUIDenied();
            }
        }

        private IEnumerator ShakeRoutine()
        {
            if (rectTransform == null) yield break;

            Color emergencyRed = new Color32(0xFF, 0x40, 0x57, 0xFF);
            UpdateVisualState(emergencyRed, emergencyRed);

            float duration = 0.28f;
            float elapsed = 0f;
            float intensity = 8f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float xOffset = Mathf.Sin(elapsed * 50f) * intensity * (1f - (elapsed / duration));
                rectTransform.anchoredPosition = originalAnchoredPosition + new Vector2(xOffset, 0f);
                yield return null;
            }

            rectTransform.anchoredPosition = originalAnchoredPosition;
            UpdateVisualState(isPointerOver ? hoverBorderColor : normalBorderColor, new Color32(0x00, 0xD9, 0xFF, 0xCC));
            shakeCoroutine = null;
        }

        private void UpdateVisualState(Color borderCol, Color accentCol)
        {
            if (borderGlowGraphic != null)
            {
                borderGlowGraphic.color = borderCol;
            }
            if (accentBarGraphic != null)
            {
                accentBarGraphic.color = accentCol;
            }
            if (iconGraphic != null)
            {
                iconGraphic.color = isPointerOver ? new Color32(0xE5, 0xF4, 0xFF, 0xFF) : accentCol;
            }
        }

        public void SetBorderGraphic(Graphic graphic, Graphic accentBar = null, Graphic icon = null, Vector2 slideOffset = default)
        {
            borderGlowGraphic = graphic;
            accentBarGraphic = accentBar;
            iconGraphic = icon;
            hoverSlideOffset = slideOffset;
            UpdateVisualState(Color.white, new Color32(0x00, 0xE5, 0xFF, 0xFF));
        }
    }
}
