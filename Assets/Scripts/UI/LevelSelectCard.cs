using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using GravitySwitch.Gameplay;
using GravitySwitch.Audio;

namespace GravitySwitch.UI
{
    /// <summary>
    /// Controller for an individual futuristic spacecraft mission selection card.
    /// Displays environment thumbnail, sector designation, difficulty tier bars,
    /// star commendations, status badge, and handles launch or locked denial feedback.
    /// </summary>
    public class LevelSelectCard : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        [Header("Level Configuration")]
        [SerializeField] private int levelNumber = 1;
        [SerializeField] private string levelTitle = "TRAINING MODULE";
        [SerializeField] private string sceneName = "Level01";
        [TextArea(2, 3)]
        [SerializeField] private string levelDescription = "Learn the basics of gravity switching.";

        [Header("UI Bindings")]
        [SerializeField] private Text levelNumberText;
        [SerializeField] private Text levelTitleText;
        [SerializeField] private Text descriptionText;
        [SerializeField] private Image previewImage;
        [SerializeField] private Image cardFrameImage;
        [SerializeField] private Image lockIconImage;
        [SerializeField] private Text statusBadgeText;
        [SerializeField] private Button launchButton;
        [SerializeField] private Text launchButtonText;

        [Header("Difficulty & Accent Indicators")]
        [SerializeField] private Text difficultyText;
        [SerializeField] private Image[] difficultyBarImages;
        [SerializeField] private Image headerAccentImage;

        [Header("Star Rating")]
        [SerializeField] private Image[] starImages;
        [SerializeField] private Sprite starFilledSprite;
        [SerializeField] private Sprite starEmptySprite;

        [Header("Lock / Overlay Assets")]
        [SerializeField] private Sprite lockSprite;
        [SerializeField] private Sprite unlockSprite;
        [SerializeField] private GameObject lockedOverlay;

        // Sci-Fi Cyan & Crimson Red Accent Palette (Reference Image 1 & 2)
        private static readonly Color32 PrimaryAccent   = new Color32(0x00, 0xE5, 0xFF, 0xFF); // #00E5FF (Cyan)
        private static readonly Color32 PrimaryText     = new Color32(0xF0, 0xF8, 0xFF, 0xFF); // #F0F8FF (Ice White)
        private static readonly Color32 SecondaryText   = new Color32(0x7A, 0x94, 0xB0, 0xFF); // #7A94B0 (Muted Steel)
        private static readonly Color32 BorderColor     = new Color32(0x1E, 0x3F, 0x66, 0xFF); // #1E3F66 (Tech Border)
        private static readonly Color32 SuccessColor    = new Color32(0x00, 0xE5, 0xFF, 0xFF); // #00E5FF (Cyan)
        private static readonly Color32 WarningColor    = new Color32(0xFF, 0x2A, 0x4B, 0xFF); // #FF2A4B (Crimson Red)
        private static readonly Color32 DangerColor     = new Color32(0xFF, 0x2A, 0x4B, 0xFF); // #FF2A4B (Crimson Red)
        private static readonly Color32 NeutralGray     = new Color32(0x4A, 0x60, 0x7A, 0xFF);

        // Aliases for compatibility
        private static readonly Color32 ElectricCyan  = PrimaryAccent;
        private static readonly Color32 CoolWhite     = PrimaryText;
        private static readonly Color32 WarningOrange = WarningColor;
        private static readonly Color32 EmergencyRed  = DangerColor;
        private static readonly Color32 MetallicSlate = BorderColor;
        private static readonly Color32 MutedSlate    = SecondaryText;

        public int LevelNumber => levelNumber;
        public string SceneName => sceneName;

        private bool isUnlocked = false;
        private bool isCompleted = false;
        private Vector3 originalScale;
        private Vector3 targetScale;
        private RectTransform rectTransform;
        private Vector2 originalPosition;
        private Vector2 targetPosition;
        private Coroutine shakeCoroutine;

        public event Action<LevelSelectCard> OnCardClicked;

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            if (rectTransform != null)
            {
                originalScale = rectTransform.localScale;
                originalPosition = rectTransform.anchoredPosition;
            }
            else
            {
                originalScale = transform.localScale;
            }
            targetScale = originalScale;
            targetPosition = originalPosition;

            if (launchButton != null)
            {
                launchButton.onClick.AddListener(HandleLaunchClicked);
            }
        }

        private void OnEnable()
        {
            if (rectTransform != null)
            {
                rectTransform.localScale = originalScale;
                rectTransform.anchoredPosition = originalPosition;
            }
            targetScale = originalScale;
            targetPosition = originalPosition;
            RefreshDisplay();
        }

        private void Update()
        {
            Transform tr = rectTransform != null ? rectTransform : transform;
            if (Vector3.Distance(tr.localScale, targetScale) > 0.001f)
            {
                tr.localScale = Vector3.Lerp(tr.localScale, targetScale, Time.unscaledDeltaTime * 15f);
            }

            if (rectTransform != null && shakeCoroutine == null)
            {
                if (Vector2.Distance(rectTransform.anchoredPosition, targetPosition) > 0.05f)
                {
                    rectTransform.anchoredPosition = Vector2.Lerp(rectTransform.anchoredPosition, targetPosition, Time.unscaledDeltaTime * 15f);
                }
            }
        }

        public void SetupCardData(int levelNum, string title, string scene, string desc, Sprite preview, Sprite starFull, Sprite starEmpty, Sprite lockIcon, Sprite unlockIcon)
        {
            levelNumber = levelNum;
            levelTitle = title;
            sceneName = scene;
            levelDescription = desc;

            if (preview != null && previewImage != null) previewImage.sprite = preview;
            starFilledSprite = starFull;
            starEmptySprite = starEmpty;
            lockSprite = lockIcon;
            unlockSprite = unlockIcon;

            RefreshDisplay();
        }

        public static string GetDifficultyLabel(int sectorNum)
        {
            if (LevelProgressManager.IsBossLevel(sectorNum)) return "Difficulty: Boss";
            int chapter = ((Mathf.Max(1, sectorNum) - 1) / 5) + 1;
            switch (chapter)
            {
                case 1: return "Difficulty: Normal";
                case 2: return "Difficulty: Hard";
                case 3: return "Difficulty: Expert";
                case 4: return "Difficulty: Hard";
                case 5: return "Difficulty: Extreme";
                case 6: return "Difficulty: Master";
                default: return "Difficulty: Normal";
            }
        }

        public static Color32 GetDifficultyColor(int sectorNum)
        {
            if (LevelProgressManager.IsBossLevel(sectorNum)) return DangerColor;
            int chapter = ((Mathf.Max(1, sectorNum) - 1) / 5) + 1;
            switch (chapter)
            {
                case 1: return PrimaryAccent;
                case 2: return WarningColor;
                case 3: return WarningColor;
                case 4: return DangerColor;
                case 5: return DangerColor;
                case 6: return DangerColor;
                default: return PrimaryAccent;
            }
        }

        public void ConfigureForLevel(int levelNum, Sprite previewSprite = null)
        {
            LevelMetadata meta = LevelProgressManager.GetLevelMetadata(levelNum);
            levelNumber = meta.LevelNumber;
            levelTitle = meta.LevelTitle;
            sceneName = meta.SceneName;
            levelDescription = meta.Description;
            if (previewSprite != null && previewImage != null)
            {
                previewImage.sprite = previewSprite;
            }
            RefreshDisplay();
        }

        public void RefreshDisplay()
        {
            isUnlocked = LevelProgressManager.IsLevelUnlocked(levelNumber);
            isCompleted = LevelProgressManager.IsLevelCompleted(levelNumber);
            int starsEarned = LevelProgressManager.GetStars(levelNumber);
            Color32 diffColor = GetDifficultyColor(levelNumber);

            if (levelNumberText != null)
            {
                levelNumberText.text = $"{levelNumber:D2}";
                levelNumberText.color = isUnlocked ? diffColor : NeutralGray;
            }

            if (levelTitleText != null)
            {
                levelTitleText.text = levelTitle.ToUpperInvariant();
                levelTitleText.color = isUnlocked ? PrimaryText : SecondaryText;
            }

            // No small descriptions or verbose subtitles anywhere
            if (descriptionText != null)
            {
                descriptionText.text = "";
            }

            if (difficultyText != null)
            {
                difficultyText.text = "";
            }

            if (difficultyBarImages != null && difficultyBarImages.Length > 0)
            {
                int activeBarCount = Mathf.Clamp(((levelNumber - 1) / 6) + 1, 1, 5);
                if (LevelProgressManager.IsBossLevel(levelNumber)) activeBarCount = 5;
                for (int i = 0; i < difficultyBarImages.Length; i++)
                {
                    if (difficultyBarImages[i] == null) continue;
                    bool activeBar = i < activeBarCount;
                    if (!isUnlocked)
                    {
                        difficultyBarImages[i].color = activeBar ? new Color32(0x30, 0x44, 0x5A, 0x88) : new Color32(0x12, 0x1E, 0x2E, 0x66);
                    }
                    else
                    {
                        difficultyBarImages[i].color = activeBar ? diffColor : new Color32(0x16, 0x29, 0x47, 0xAA);
                    }
                }
            }

            if (headerAccentImage != null)
            {
                headerAccentImage.color = isUnlocked ? diffColor : BorderColor;
            }

            if (lockedOverlay != null)
            {
                lockedOverlay.SetActive(!isUnlocked);
            }

            if (lockIconImage != null)
            {
                lockIconImage.sprite = isUnlocked ? unlockSprite : lockSprite;
                lockIconImage.color = isUnlocked ? PrimaryAccent : DangerColor;
            }

            if (statusBadgeText != null)
            {
                statusBadgeText.text = "";
            }

            // Stars
            if (starImages != null && starImages.Length > 0)
            {
                for (int i = 0; i < starImages.Length; i++)
                {
                    if (starImages[i] == null) continue;
                    bool filled = isCompleted && (i < starsEarned);
                    starImages[i].sprite = filled ? starFilledSprite : starEmptySprite;
                    starImages[i].color = filled ? PrimaryAccent : new Color32(0x1E, 0x3F, 0x66, 0x88);
                }
            }

            // Launch Button: Direct single word "START" or "LOCKED"
            if (launchButton != null)
            {
                launchButton.interactable = isUnlocked;
            }

            if (launchButtonText != null)
            {
                if (!isUnlocked)
                {
                    launchButtonText.text = "LOCKED";
                    launchButtonText.color = DangerColor;
                }
                else
                {
                    launchButtonText.text = "START";
                    launchButtonText.color = PrimaryAccent;
                }
            }

            if (cardFrameImage != null)
            {
                cardFrameImage.color = isUnlocked ? Color.white : new Color32(0x60, 0x74, 0x88, 0xAA);
            }
        }

        public void HandleLaunchClicked()
        {
            if (!isUnlocked)
            {
                TriggerLockedFeedback();
                return;
            }

            AudioManager.Instance?.PlayUIClick();
            OnCardClicked?.Invoke(this);

            if (SceneTransitionController.Instance != null)
            {
                SceneTransitionController.Instance.TransitionToScene(sceneName);
            }
            else
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
            }
        }

        public void TriggerLockedFeedback()
        {
            AudioManager.Instance?.PlayUIDenied();

            if (shakeCoroutine != null) StopCoroutine(shakeCoroutine);
            shakeCoroutine = StartCoroutine(CardShakeRoutine());
        }

        private IEnumerator CardShakeRoutine()
        {
            if (rectTransform == null) yield break;

            if (cardFrameImage != null) cardFrameImage.color = EmergencyRed;

            float duration = 0.28f;
            float elapsed = 0f;
            float intensity = 10f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float xOffset = Mathf.Sin(elapsed * 50f) * intensity * (1f - (elapsed / duration));
                rectTransform.anchoredPosition = originalPosition + new Vector2(xOffset, 0f);
                yield return null;
            }

            rectTransform.anchoredPosition = originalPosition;
            if (cardFrameImage != null) cardFrameImage.color = isUnlocked ? CoolWhite : new Color32(0x55, 0x6B, 0x80, 0x99);
            shakeCoroutine = null;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            targetScale = originalScale * 1.03f;
            targetPosition = originalPosition + new Vector2(0f, 8f);
            if (cardFrameImage != null && isUnlocked)
            {
                cardFrameImage.color = ElectricCyan;
            }
            AudioManager.Instance?.PlayUIHover();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            targetScale = originalScale;
            targetPosition = originalPosition;
            if (cardFrameImage != null)
            {
                cardFrameImage.color = isUnlocked ? CoolWhite : new Color32(0x55, 0x6B, 0x80, 0x99);
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.rawPointerPress != null && eventData.rawPointerPress.GetComponent<Button>() != null)
            {
                return;
            }

            HandleLaunchClicked();
        }
    }
}
