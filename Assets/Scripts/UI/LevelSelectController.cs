using System;
using UnityEngine;
using UnityEngine.UI;
using GravitySwitch.Gameplay;
using GravitySwitch.Audio;

namespace GravitySwitch.UI
{
    /// <summary>
    /// Controls the 30-Level Selection interface grouped into 6 themed chapters (5 levels per chapter).
    /// Supports chapter pagination (Previous/Next Chapter buttons or direct chapter selection),
    /// dynamic level card rebinding, lock/unlock states, completion stars, and back navigation.
    /// </summary>
    public class LevelSelectController : MonoBehaviour
    {
        [Header("Card References (5 Cards per Chapter Page)")]
        [SerializeField] private LevelSelectCard[] levelCards;
        [SerializeField] private Sprite[] previewSprites;

        [Header("Navigation & Chapter Pagination")]
        [SerializeField] private Button backButton;
        [SerializeField] private Button prevChapterButton;
        [SerializeField] private Button nextChapterButton;
        [SerializeField] private Text headerTitleText;
        [SerializeField] private Text headerStatusText;
        [SerializeField] private Text chapterIndicatorText;

        private int currentChapter = 1; // 1..6

        public int CurrentChapter => currentChapter;
        public event Action OnBackRequested;

        private void Awake()
        {
            if (backButton != null)
            {
                backButton.onClick.AddListener(HandleBackClicked);
            }
            if (prevChapterButton != null)
            {
                prevChapterButton.onClick.AddListener(PreviousChapter);
            }
            if (nextChapterButton != null)
            {
                nextChapterButton.onClick.AddListener(NextChapter);
            }
        }

        private void OnEnable()
        {
            LevelProgressManager.OnProgressChanged += RefreshAllCards;
            // Default to the chapter of the highest unlocked level
            int highest = LevelProgressManager.GetHighestUnlockedLevel();
            currentChapter = Mathf.Clamp(((highest - 1) / LevelProgressManager.LevelsPerChapter) + 1, 1, LevelProgressManager.MaxChapters);
            RefreshAllCards();
        }

        private void OnDisable()
        {
            LevelProgressManager.OnProgressChanged -= RefreshAllCards;
        }

        private void Update()
        {
            // Support left and right keyboard navigation
#if ENABLE_INPUT_SYSTEM
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (kb != null)
            {
                if (kb.leftArrowKey.wasPressedThisFrame || kb.aKey.wasPressedThisFrame)
                {
                    if (currentChapter > 1) PreviousChapter();
                }
                else if (kb.rightArrowKey.wasPressedThisFrame || kb.dKey.wasPressedThisFrame)
                {
                    if (currentChapter < LevelProgressManager.MaxChapters) NextChapter();
                }
                return;
            }
#else
            if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
            {
                if (currentChapter > 1) PreviousChapter();
            }
            else if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
            {
                if (currentChapter < LevelProgressManager.MaxChapters) NextChapter();
            }
#endif
        }

        public void SetChapter(int chapterNumber)
        {
            currentChapter = Mathf.Clamp(chapterNumber, 1, LevelProgressManager.MaxChapters);
            AudioManager.Instance?.PlayUIClick();
            RefreshAllCards();
        }

        public void NextChapter()
        {
            if (currentChapter < LevelProgressManager.MaxChapters)
            {
                SetChapter(currentChapter + 1);
            }
        }

        public void PreviousChapter()
        {
            if (currentChapter > 1)
            {
                SetChapter(currentChapter - 1);
            }
        }

        public void RefreshAllCards()
        {
            int startLevel = (currentChapter - 1) * LevelProgressManager.LevelsPerChapter + 1;
            int chapterCompleted = 0;

            if (levelCards != null)
            {
                for (int i = 0; i < levelCards.Length; i++)
                {
                    if (levelCards[i] != null)
                    {
                        int levelNum = startLevel + i;
                        if (LevelProgressManager.IsLevelCompleted(levelNum))
                        {
                            chapterCompleted++;
                        }
                        Sprite preview = null;
                        if (previewSprites != null && previewSprites.Length > 0)
                        {
                            preview = previewSprites[i % previewSprites.Length];
                        }
                        levelCards[i].ConfigureForLevel(levelNum, preview);
                    }
                }
            }

            string chapterTitle = LevelProgressManager.GetChapterTitle(currentChapter);

            if (headerTitleText != null)
            {
                headerTitleText.text = chapterTitle.ToUpperInvariant();
            }

            if (chapterIndicatorText != null)
            {
                // Clean geometric square indicators like Reference Image 2 (□ □ ■ ■ ■)
                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                for (int c = 1; c <= LevelProgressManager.MaxChapters; c++)
                {
                    if (c > 1) sb.Append("   ");
                    if (c == currentChapter)
                        sb.Append("<color=#00E5FF>■</color>");
                    else if (c < currentChapter)
                        sb.Append("<color=#FF2A4B>■</color>");
                    else
                        sb.Append("<color=#2E4C6D>□</color>");
                }
                chapterIndicatorText.text = sb.ToString();
            }

            if (headerStatusText != null)
            {
                headerStatusText.text = "";
            }

            // Chapter navigation button states
            if (prevChapterButton != null)
            {
                prevChapterButton.interactable = (currentChapter > 1);
            }

            if (nextChapterButton != null)
            {
                nextChapterButton.interactable = (currentChapter < LevelProgressManager.MaxChapters);
            }
        }

        private void HandleBackClicked()
        {
            AudioManager.Instance?.PlayUIClick();
            OnBackRequested?.Invoke();
        }
    }
}
