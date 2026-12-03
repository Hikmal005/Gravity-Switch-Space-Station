using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using GravitySwitch.Gameplay;
using GravitySwitch.Audio;

namespace GravitySwitch.UI
{
    /// <summary>
    /// Comprehensive Main Menu Controller coordinating the primary spacecraft command console,
    /// Level Select screen, Settings panel, Credits terminal, and seamless audio/visual feedback.
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        [Header("Menu Panels")]
        [SerializeField] private GameObject mainPanel;
        [SerializeField] private CanvasGroup mainPanelGroup;
        [SerializeField] private GameObject levelSelectPanel;
        [SerializeField] private CanvasGroup levelSelectPanelGroup;
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private CanvasGroup settingsPanelGroup;
        [SerializeField] private GameObject creditsPanel;
        [SerializeField] private CanvasGroup creditsPanelGroup;

        [Header("Main Menu Buttons")]
        [SerializeField] private Button playButton;
        [SerializeField] private Button levelSelectButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button creditsButton;
        [SerializeField] private Button creditsBackButton;
        [SerializeField] private Button quitButton;

        [Header("Controllers")]
        [SerializeField] private LevelSelectController levelSelectController;
        [SerializeField] private SettingsController settingsController;

        [Header("Typography & Labels")]
        [SerializeField] private Text titleText;
        [SerializeField] private Text subtitleText;
        [SerializeField] private Text playButtonText;
        [SerializeField] private Text stationStatusText;

        private void Awake()
        {
            Time.timeScale = 1f;

            WireButtons();
            WireSubControllers();
        }

        private void OnEnable()
        {
            LevelProgressManager.OnProgressChanged += UpdateMenuLabels;
            UpdateMenuLabels();
        }

        private void OnDisable()
        {
            LevelProgressManager.OnProgressChanged -= UpdateMenuLabels;
        }

        private void Start()
        {
            UpdateMenuLabels();
            ShowMainPanelInstant();

            // Ensure background ambient music plays
            AudioManager.Instance?.StartAmbientMusic();
        }

        private void WireButtons()
        {
            if (playButton != null)
            {
                playButton.onClick.AddListener(OnPlayClicked);
            }

            if (levelSelectButton != null)
            {
                levelSelectButton.onClick.AddListener(OnLevelSelectClicked);
            }

            if (settingsButton != null)
            {
                settingsButton.onClick.AddListener(OnSettingsClicked);
            }

            if (creditsButton != null)
            {
                creditsButton.onClick.AddListener(OnCreditsClicked);
            }

            if (creditsBackButton != null)
            {
                creditsBackButton.onClick.AddListener(ReturnToMainPanel);
            }

            if (quitButton != null)
            {
                quitButton.onClick.AddListener(OnQuitClicked);
            }
        }

        private void WireSubControllers()
        {
            if (levelSelectController != null)
            {
                levelSelectController.OnBackRequested += ReturnToMainPanel;
            }

            if (settingsController != null)
            {
                settingsController.OnBackRequested += ReturnToMainPanel;
            }
        }

        private void UpdateMenuLabels()
        {
            if (titleText != null)
            {
                titleText.text = "GRAVITY SWITCH\n<size=30><color=#00E5FF>SPACE STATION</color></size>";
            }

            if (subtitleText != null)
            {
                subtitleText.text = "";
            }

            if (stationStatusText != null)
            {
                stationStatusText.text = "";
            }

            if (playButtonText != null)
            {
                playButtonText.text = "START";
                playButtonText.color = new Color32(0x00, 0xE5, 0xFF, 0xFF); // Primary Cyan #00E5FF
            }
        }

        public void OnPlayClicked()
        {
            if (playButton != null) playButton.interactable = false;

            int highestUnlocked = LevelProgressManager.GetHighestUnlockedLevel();
            string targetScene = LevelProgressManager.GetSceneNameForLevel(highestUnlocked);
            Debug.Log($"[MainMenuController] Commencing mission. Loading {targetScene}...");

            AudioManager.Instance?.PlayUIClick();

            if (SceneTransitionController.Instance != null)
            {
                SceneTransitionController.Instance.TransitionToScene(targetScene);
            }
            else
            {
                SceneManager.LoadScene(targetScene);
            }
        }

        public void OnLevelSelectClicked()
        {
            SwitchToPanel(levelSelectPanel, levelSelectPanelGroup);
            if (levelSelectController != null)
            {
                levelSelectController.RefreshAllCards();
            }
        }

        public void OnSettingsClicked()
        {
            SwitchToPanel(settingsPanel, settingsPanelGroup);
        }

        public void OnCreditsClicked()
        {
            AudioManager.Instance?.PlayUIClick();
            SwitchToPanel(creditsPanel, creditsPanelGroup);
        }

        public void ReturnToMainPanel()
        {
            UpdateMenuLabels();
            SwitchToPanel(mainPanel, mainPanelGroup);
        }

        public void OnQuitClicked()
        {
            AudioManager.Instance?.PlayUIClick();
            Debug.Log("[MainMenuController] Quitting application.");
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void ShowMainPanelInstant()
        {
            if (mainPanel != null) mainPanel.SetActive(true);
            if (mainPanelGroup != null)
            {
                mainPanelGroup.alpha = 1f;
                mainPanelGroup.blocksRaycasts = true;
            }

            if (levelSelectPanel != null) levelSelectPanel.SetActive(false);
            if (settingsPanel != null) settingsPanel.SetActive(false);
            if (creditsPanel != null) creditsPanel.SetActive(false);
        }

        private void SwitchToPanel(GameObject targetPanel, CanvasGroup targetGroup)
        {
            if (targetPanel == null) return;
            CanvasGroup currentGroup = GetCurrentActiveGroup();
            if (currentGroup == targetGroup) return;

            if (SceneTransitionController.Instance != null && currentGroup != null && targetGroup != null)
            {
                SceneTransitionController.Instance.SwitchPanels(currentGroup, targetGroup, 0.25f);
            }
            else
            {
                if (mainPanel != null) mainPanel.SetActive(targetPanel == mainPanel);
                if (levelSelectPanel != null) levelSelectPanel.SetActive(targetPanel == levelSelectPanel);
                if (settingsPanel != null) settingsPanel.SetActive(targetPanel == settingsPanel);
                if (creditsPanel != null) creditsPanel.SetActive(targetPanel == creditsPanel);

                if (targetGroup != null)
                {
                    targetGroup.alpha = 1f;
                    targetGroup.blocksRaycasts = true;
                }
            }
        }

        private CanvasGroup GetCurrentActiveGroup()
        {
            if (mainPanel != null && mainPanel.activeSelf) return mainPanelGroup;
            if (levelSelectPanel != null && levelSelectPanel.activeSelf) return levelSelectPanelGroup;
            if (settingsPanel != null && settingsPanel.activeSelf) return settingsPanelGroup;
            if (creditsPanel != null && creditsPanel.activeSelf) return creditsPanelGroup;
            return null;
        }
    }
}
