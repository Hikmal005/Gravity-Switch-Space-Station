using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif
using GravitySwitch.Player;
using GravitySwitch.Gameplay;

namespace GravitySwitch.UI
{
    /// <summary>
    /// Central manager for the futuristic spacecraft Gameplay HUD, animated gravity compass,
    /// cooldown telemetry bar, Pause menu, Mission Complete debrief, Game Over alert, and Victory screen.
    /// Completely decoupled from player physics simulation.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        [Header("HUD Telemetry")]
        [SerializeField] private GameObject hudRoot;
        [SerializeField] private Text sectorTitleText;
        [SerializeField] private Text objectiveStatusText;
        [SerializeField] private Text gravityStatusText;
        [SerializeField] private Text cooldownIndicatorText;
        [SerializeField] private Text controlHintsText;

        [Header("Animated Gravity Compass & Cooldown Bar")]
        [SerializeField] private RectTransform gravityCompassRect;
        [SerializeField] private Image gravityCompassImage;
        [SerializeField] private Image cooldownFillImage;

        [Header("Pause Menu")]
        [SerializeField] private GameObject pauseMenuRoot;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button pauseSettingsButton;
        [SerializeField] private Button mainMenuButton;
        [SerializeField] private GameObject pauseSettingsPanel;
        [SerializeField] private SettingsController pauseSettingsController;

        [Header("Level Complete")]
        [SerializeField] private GameObject levelCompleteRoot;
        [SerializeField] private Text levelCompleteText;
        [SerializeField] private Image levelCompleteProgressFill;

        [Header("Victory Screen")]
        [SerializeField] private GameObject victoryRoot;
        [SerializeField] private Text victoryTitleText;
        [SerializeField] private Text victorySubtitleText;
        [SerializeField] private Button victoryRestartButton;
        [SerializeField] private Button victoryMainMenuButton;
        [SerializeField] private Button victoryQuitButton;

        [Header("Game Over / Critical Hazard Overlay")]
        [SerializeField] private GameObject deathOverlayRoot;
        [SerializeField] private Text deathText;

        // Runtime dependencies
        private GravityController gravityController;
        private PlayerHealth playerHealth;
        private RotatingRoomController rotatingRoom;
        private bool isPaused = false;
        private bool isVictory = false;
        private float currentCompassAngle = 0f;
        private float targetCompassAngle = 0f;
        private Coroutine alertCoroutine;
        private Coroutine introBannerCoroutine;
        private CanvasGroup deathOverlayCanvasGroup;
        private CanvasGroup levelCompleteCanvasGroup;
        private RectTransform scanlineSweepRect;

        // Color Palette (Cyan & Crimson Red Accent System)
        private static readonly Color32 ElectricCyan  = new Color32(0x00, 0xE5, 0xFF, 0xFF); // #00E5FF
        private static readonly Color32 CoolWhite     = new Color32(0xF0, 0xF8, 0xFF, 0xFF); // #F0F8FF
        private static readonly Color32 WarningOrange = new Color32(0xFF, 0x2A, 0x4B, 0xFF); // #FF2A4B
        private static readonly Color32 EmergencyRed  = new Color32(0xFF, 0x2A, 0x4B, 0xFF); // #FF2A4B
        private static readonly Color32 EnergyViolet  = new Color32(0x00, 0xE5, 0xFF, 0xFF); // #00E5FF

        public bool IsPaused => isPaused;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            Time.timeScale = 1f;

            WireButtons();
            HideAllModals();
        }

        private void Start()
        {
            LocatePlayer();
            UpdateSectorTitle();
            SetupRuntimeUIEffects();

            if (objectiveStatusText != null)
            {
                objectiveStatusText.text = "";
            }

            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.OnVictory += ShowVictoryScreen;
            }

            ExitDoor[] exitDoors = FindObjectsByType<ExitDoor>(FindObjectsSortMode.None);
            foreach (ExitDoor door in exitDoors)
            {
                door.OnPlayerReachedExit += ShowLevelComplete;
            }

            Checkpoint.OnAnyCheckpointActivated += HandleCheckpointActivated;

            if (gameObject.activeInHierarchy)
            {
                introBannerCoroutine = StartCoroutine(PlayMissionIntroRoutine());
            }
        }

        private void SetupRuntimeUIEffects()
        {
            if (deathOverlayRoot != null)
            {
                deathOverlayCanvasGroup = deathOverlayRoot.GetComponent<CanvasGroup>();
                if (deathOverlayCanvasGroup == null)
                    deathOverlayCanvasGroup = deathOverlayRoot.AddComponent<CanvasGroup>();
            }

            if (levelCompleteRoot != null)
            {
                levelCompleteCanvasGroup = levelCompleteRoot.GetComponent<CanvasGroup>();
                if (levelCompleteCanvasGroup == null)
                    levelCompleteCanvasGroup = levelCompleteRoot.AddComponent<CanvasGroup>();
            }

            // Subtle holographic scanline sweep bar inside Top-Right Gravity HUD Pod
            if (gravityCompassRect != null && gravityCompassRect.parent != null && scanlineSweepRect == null)
            {
                Transform existingScan = gravityCompassRect.parent.Find("Holographic_Scanline");
                if (existingScan == null)
                {
                    GameObject scanGo = new GameObject("Holographic_Scanline");
                    scanGo.transform.SetParent(gravityCompassRect.parent, false);
                    scanlineSweepRect = scanGo.AddComponent<RectTransform>();
                    scanlineSweepRect.anchorMin = new Vector2(0.04f, 0.5f);
                    scanlineSweepRect.anchorMax = new Vector2(0.96f, 0.5f);
                    scanlineSweepRect.sizeDelta = new Vector2(0f, 2f);
                    Image scanImg = scanGo.AddComponent<Image>();
                    scanImg.color = new Color32(0x00, 0xD9, 0xFF, 0x22);
                    scanImg.raycastTarget = false;
                }
                else
                {
                    scanlineSweepRect = existingScan.GetComponent<RectTransform>();
                }
            }
        }

        private IEnumerator PlayMissionIntroRoutine()
        {
            GameObject introGo = new GameObject("Cinematic_Mission_Intro");
            introGo.transform.SetParent(transform, false);
            RectTransform rt = introGo.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.76f);
            rt.anchorMax = new Vector2(0.5f, 0.76f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(680f, 64f);

            Image bg = introGo.AddComponent<Image>();
            bg.color = new Color32(0x08, 0x0F, 0x1C, 0xD8);
            bg.raycastTarget = false;

            CanvasGroup cg = introGo.AddComponent<CanvasGroup>();
            cg.alpha = 0f;
            cg.blocksRaycasts = false;

            GameObject txtGo = new GameObject("IntroText");
            txtGo.transform.SetParent(introGo.transform, false);
            RectTransform trt = txtGo.AddComponent<RectTransform>();
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = Vector2.zero;
            trt.offsetMax = Vector2.zero;

            Text txt = txtGo.AddComponent<Text>();
            txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (txt.font == null) txt.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            string sectorTitle = sectorTitleText != null ? sectorTitleText.text : "LEVEL 01";
            txt.text = $"<color=#00E5FF>◆</color>  {sectorTitle}  <color=#FF2A4B>◆</color>";
            txt.fontSize = 20;
            txt.fontStyle = FontStyle.Bold;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.color = CoolWhite;
            txt.supportRichText = true;
            txt.raycastTarget = false;

            // Fade in (0.3s)
            float t = 0f;
            while (t < 0.3f)
            {
                t += Time.unscaledDeltaTime;
                cg.alpha = Mathf.Clamp01(t / 0.3f);
                yield return null;
            }
            cg.alpha = 1f;

            yield return new WaitForSecondsRealtime(1.35f);

            // Fade out (0.45s)
            t = 0f;
            while (t < 0.45f)
            {
                t += Time.unscaledDeltaTime;
                cg.alpha = 1f - Mathf.Clamp01(t / 0.45f);
                yield return null;
            }

            if (introGo != null) Destroy(introGo);
        }

        private void OnDestroy()
        {
            Checkpoint.OnAnyCheckpointActivated -= HandleCheckpointActivated;

            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.OnVictory -= ShowVictoryScreen;
            }

            if (playerHealth != null)
            {
                playerHealth.OnPlayerDied -= HandlePlayerDied;
                playerHealth.OnPlayerRespawned -= HandlePlayerRespawned;
            }
        }

        private void LocatePlayer()
        {
            GameObject playerGo = GameObject.FindWithTag("Player");
            if (playerGo == null)
            {
                PlayerController pc = FindFirstObjectByType<PlayerController>();
                if (pc != null) playerGo = pc.gameObject;
            }

            if (playerGo != null)
            {
                gravityController = playerGo.GetComponent<GravityController>();
                playerHealth = playerGo.GetComponent<PlayerHealth>();

                if (playerHealth != null)
                {
                    playerHealth.OnPlayerDied += HandlePlayerDied;
                    playerHealth.OnPlayerRespawned += HandlePlayerRespawned;
                }
            }
        }

        private void WireButtons()
        {
            if (resumeButton != null) resumeButton.onClick.AddListener(ResumeGame);
            if (restartButton != null) restartButton.onClick.AddListener(RestartCurrentLevel);
            if (mainMenuButton != null) mainMenuButton.onClick.AddListener(ReturnToMainMenu);

            if (pauseSettingsButton != null)
            {
                pauseSettingsButton.onClick.AddListener(OpenPauseSettings);
            }

            if (pauseSettingsController != null)
            {
                pauseSettingsController.OnBackRequested += ClosePauseSettings;
            }

            if (victoryRestartButton != null) victoryRestartButton.onClick.AddListener(() =>
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene("Level01");
            });

            if (victoryMainMenuButton != null) victoryMainMenuButton.onClick.AddListener(ReturnToMainMenu);
            if (victoryQuitButton != null) victoryQuitButton.onClick.AddListener(QuitGame);
        }

        private void Update()
        {
            HandleShortcuts();
            UpdateHUD();
        }

        private void HandleShortcuts()
        {
            if (isVictory) return;

            bool pausePressed = false;

#if ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null)
            {
                if (keyboard.escapeKey.wasPressedThisFrame) pausePressed = true;
            }
#else
            if (Input.GetKeyDown(KeyCode.Escape)) pausePressed = true;
#endif

            if (pausePressed)
            {
                if (pauseSettingsPanel != null && pauseSettingsPanel.activeSelf)
                {
                    ClosePauseSettings();
                }
                else
                {
                    TogglePause();
                }
            }
        }

        private void UpdateSectorTitle()
        {
            if (sectorTitleText == null) return;

            string sceneName = SceneManager.GetActiveScene().name;
            int levelNum = LevelProgressManager.GetLevelIndexFromSceneName(sceneName);
            if (levelNum >= 1 && levelNum <= LevelProgressManager.MaxLevels)
            {
                LevelMetadata meta = LevelProgressManager.GetLevelMetadata(levelNum);
                sectorTitleText.text = $"LEVEL {meta.LevelNumber:D2} — {meta.LevelTitle.ToUpperInvariant()}";
            }
            else
            {
                sectorTitleText.text = sceneName.ToUpperInvariant();
            }
        }

        public void ShowLockedDoorFeedback()
        {
            if (cooldownIndicatorText != null)
            {
                if (alertCoroutine != null) StopCoroutine(alertCoroutine);
                alertCoroutine = StartCoroutine(LockedDoorAlertRoutine());
            }
        }

        private IEnumerator LockedDoorAlertRoutine()
        {
            if (cooldownIndicatorText == null) yield break;

            cooldownIndicatorText.text = "LOCKED";
            cooldownIndicatorText.color = EmergencyRed;

            yield return new WaitForSeconds(2.0f);
            alertCoroutine = null;
        }

        private void HandleCheckpointActivated(Checkpoint cp)
        {
            if (objectiveStatusText != null)
            {
                objectiveStatusText.text = "";
            }

            if (cooldownIndicatorText != null)
            {
                if (alertCoroutine != null) StopCoroutine(alertCoroutine);
                alertCoroutine = StartCoroutine(CheckpointUnlockedAlertRoutine());
            }
        }

        private IEnumerator CheckpointUnlockedAlertRoutine()
        {
            if (cooldownIndicatorText == null) yield break;

            cooldownIndicatorText.text = "UNLOCKED";
            cooldownIndicatorText.color = ElectricCyan;

            yield return new WaitForSeconds(2.5f);
            alertCoroutine = null;
        }

        private void UpdateHUD()
        {
            if (gravityController == null)
            {
                LocatePlayer();
                if (gravityController == null) return;
            }

            // 1. Gravity State Readout & Animated Vector Compass
            Color activeVectorColor = ElectricCyan;
            if (gravityController.Is360Active)
            {
                if (gravityController.IsRadialActive)
                {
                    if (gravityStatusText != null)
                        gravityStatusText.text = "<color=#00E5FF>RADIAL</color>";
                    Vector2 gDir = gravityController.GravityDirection;
                    targetCompassAngle = Mathf.Atan2(gDir.y, gDir.x) * Mathf.Rad2Deg + 90f;
                    activeVectorColor = ElectricCyan;
                }
                else
                {
                    switch (gravityController.CardinalDirection)
                    {
                        case CardinalGravity.Up:
                            if (gravityStatusText != null)
                                gravityStatusText.text = "<color=#FF2A4B>UP ↑</color>";
                            targetCompassAngle = 180f;
                            activeVectorColor = EmergencyRed;
                            break;
                        case CardinalGravity.Left:
                            if (gravityStatusText != null)
                                gravityStatusText.text = "<color=#FF2A4B>LEFT ←</color>";
                            targetCompassAngle = -90f;
                            activeVectorColor = EmergencyRed;
                            break;
                        case CardinalGravity.Right:
                            if (gravityStatusText != null)
                                gravityStatusText.text = "<color=#FF2A4B>RIGHT →</color>";
                            targetCompassAngle = 90f;
                            activeVectorColor = EmergencyRed;
                            break;
                        case CardinalGravity.Down:
                        default:
                            if (gravityStatusText != null)
                                gravityStatusText.text = "<color=#00E5FF>DOWN ↓</color>";
                            targetCompassAngle = 0f;
                            activeVectorColor = ElectricCyan;
                            break;
                    }
                }
            }
            else
            {
                if (gravityController.IsInverted)
                {
                    if (gravityStatusText != null)
                        gravityStatusText.text = "<color=#FF2A4B>UP ↑</color>";
                    targetCompassAngle = 180f;
                    activeVectorColor = EmergencyRed;
                }
                else
                {
                    if (gravityStatusText != null)
                        gravityStatusText.text = "<color=#00E5FF>DOWN ↓</color>";
                    targetCompassAngle = 0f;
                    activeVectorColor = ElectricCyan;
                }
            }

            if (gravityCompassRect != null)
            {
                currentCompassAngle = Mathf.LerpAngle(currentCompassAngle, targetCompassAngle, Time.unscaledDeltaTime * 14f);
                gravityCompassRect.localRotation = Quaternion.Euler(0f, 0f, currentCompassAngle);
                float compassPulse = gravityController.CanSwitch ? (1.0f + 0.045f * Mathf.Sin(Time.unscaledTime * 4.5f)) : 0.94f;
                gravityCompassRect.localScale = new Vector3(compassPulse, compassPulse, 1f);
            }
            if (gravityCompassImage != null)
            {
                gravityCompassImage.color = Color.Lerp(gravityCompassImage.color, activeVectorColor, Time.unscaledDeltaTime * 12f);
            }
            if (scanlineSweepRect != null)
            {
                float scanY = Mathf.PingPong(Time.unscaledTime * 36f, 64f) - 32f;
                scanlineSweepRect.anchoredPosition = new Vector2(0f, scanY);
            }

            // 2. Cooldown Bar & Clean Status Readout
            float cooldownTotal = Mathf.Max(0.01f, gravityController.SwitchCooldown);
            float remaining = gravityController.CooldownRemaining;
            float readinessRatio = gravityController.CanSwitch ? 1f : Mathf.Clamp01(1f - (remaining / cooldownTotal));

            if (cooldownFillImage != null)
            {
                cooldownFillImage.fillAmount = readinessRatio;
                cooldownFillImage.color = gravityController.CanSwitch ? ElectricCyan : EmergencyRed;
            }

            if (cooldownIndicatorText != null && alertCoroutine == null)
            {
                if (gravityController.CanSwitch)
                {
                    cooldownIndicatorText.text = "READY";
                    cooldownIndicatorText.color = ElectricCyan;
                }
                else
                {
                    cooldownIndicatorText.text = $"{remaining:F1}s";
                    cooldownIndicatorText.color = EmergencyRed;
                }
            }
        }

        public void TogglePause()
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }

        public void PauseGame()
        {
            if (isVictory) return;

            isPaused = true;
            Time.timeScale = 0f;
            if (pauseSettingsPanel != null) pauseSettingsPanel.SetActive(false);
            if (pauseMenuRoot != null) pauseMenuRoot.SetActive(true);
        }

        public void ResumeGame()
        {
            isPaused = false;
            Time.timeScale = 1f;
            if (pauseSettingsPanel != null) pauseSettingsPanel.SetActive(false);
            if (pauseMenuRoot != null) pauseMenuRoot.SetActive(false);
        }

        public void OpenPauseSettings()
        {
            if (pauseSettingsPanel != null)
            {
                pauseSettingsPanel.SetActive(true);
            }
        }

        public void ClosePauseSettings()
        {
            if (pauseSettingsPanel != null)
            {
                pauseSettingsPanel.SetActive(false);
            }
        }

        public void RestartCurrentLevel()
        {
            Time.timeScale = 1f;
            string currentScene = SceneManager.GetActiveScene().name;
            SceneManager.LoadScene(currentScene);
        }

        public void ReturnToMainMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("MainMenu");
        }

        public void QuitGame()
        {
            Debug.Log("[UIManager] Quitting game application.");
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        public void ShowLevelComplete()
        {
            if (levelCompleteRoot != null)
            {
                levelCompleteRoot.SetActive(true);
                if (levelCompleteText != null)
                {
                    levelCompleteText.text = "LEVEL COMPLETE";
                }
                if (gameObject.activeInHierarchy)
                {
                    StartCoroutine(AnimateLevelCompleteRoutine());
                }
            }
        }

        private IEnumerator AnimateLevelCompleteRoutine()
        {
            RectTransform rt = levelCompleteRoot.GetComponent<RectTransform>();
            float elapsed = 0f;
            float dur = 0.72f;
            while (elapsed < dur && levelCompleteRoot != null && levelCompleteRoot.activeSelf)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / dur);
                float ease = 1f - Mathf.Pow(1f - t, 3f);
                if (levelCompleteCanvasGroup != null)
                    levelCompleteCanvasGroup.alpha = Mathf.Clamp01(t * 3.5f);
                if (rt != null)
                    rt.localScale = Vector3.Lerp(new Vector3(0.92f, 0.92f, 1f), Vector3.one, ease);
                if (levelCompleteProgressFill != null)
                    levelCompleteProgressFill.fillAmount = ease;
                yield return null;
            }
        }

        public void ShowVictoryScreen()
        {
            isVictory = true;
            Time.timeScale = 0f;

            Audio.AudioManager.Instance?.PlayMissionComplete();

            HideAllModals();
            if (hudRoot != null) hudRoot.SetActive(false);
            if (victoryRoot != null)
            {
                victoryRoot.SetActive(true);
                if (victoryTitleText != null) victoryTitleText.text = "VICTORY";
                if (victorySubtitleText != null)
                {
                    victorySubtitleText.text = "";
                }
            }
        }

        private void HandlePlayerDied()
        {
            if (deathOverlayRoot != null)
            {
                deathOverlayRoot.SetActive(true);
                if (deathText != null)
                {
                    deathText.text = "<color=#FF2A4B>GAME OVER</color>";
                }
                if (gameObject.activeInHierarchy)
                {
                    StartCoroutine(FadeDeathOverlayRoutine(0f, 1f, 0.16f));
                }
            }
        }

        private void HandlePlayerRespawned()
        {
            if (deathOverlayRoot != null)
            {
                if (gameObject.activeInHierarchy && deathOverlayRoot.activeSelf)
                {
                    StartCoroutine(FadeDeathOverlayRoutine(1f, 0f, 0.22f, () =>
                    {
                        if (deathOverlayRoot != null) deathOverlayRoot.SetActive(false);
                    }));
                }
                else
                {
                    deathOverlayRoot.SetActive(false);
                }
            }
        }

        private IEnumerator FadeDeathOverlayRoutine(float fromAlpha, float toAlpha, float duration, System.Action onComplete = null)
        {
            if (deathOverlayCanvasGroup == null && deathOverlayRoot != null)
            {
                deathOverlayCanvasGroup = deathOverlayRoot.GetComponent<CanvasGroup>();
                if (deathOverlayCanvasGroup == null)
                    deathOverlayCanvasGroup = deathOverlayRoot.AddComponent<CanvasGroup>();
            }

            if (deathOverlayCanvasGroup != null)
            {
                float elapsed = 0f;
                deathOverlayCanvasGroup.alpha = fromAlpha;
                while (elapsed < duration)
                {
                    elapsed += Time.unscaledDeltaTime;
                    deathOverlayCanvasGroup.alpha = Mathf.Lerp(fromAlpha, toAlpha, Mathf.Clamp01(elapsed / duration));
                    yield return null;
                }
                deathOverlayCanvasGroup.alpha = toAlpha;
            }
            onComplete?.Invoke();
        }

        private void HideAllModals()
        {
            if (pauseMenuRoot != null) pauseMenuRoot.SetActive(false);
            if (pauseSettingsPanel != null) pauseSettingsPanel.SetActive(false);
            if (levelCompleteRoot != null) levelCompleteRoot.SetActive(false);
            if (victoryRoot != null) victoryRoot.SetActive(false);
            if (deathOverlayRoot != null) deathOverlayRoot.SetActive(false);
        }
    }
}
