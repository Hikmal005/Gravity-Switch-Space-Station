using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace GravitySwitch.UI
{
    /// <summary>
    /// Provides smooth screen and panel transitions using unscaled time,
    /// featuring a futuristic spacecraft loading terminal with animated telemetry progress bar.
    /// </summary>
    public class SceneTransitionController : MonoBehaviour
    {
        private static SceneTransitionController instance;
        public static SceneTransitionController Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindFirstObjectByType<SceneTransitionController>();
                }
                return instance;
            }
        }

        [Header("Transition Overlay & Loading Screen")]
        [SerializeField] private CanvasGroup overlayCanvasGroup;
        [SerializeField] private Image overlayImage;
        [SerializeField] private Text loadingTitleText;
        [SerializeField] private Text loadingStatusText;
        [SerializeField] private Image loadingBarFill;
        [SerializeField] private RectTransform loadingSpinner;

        [Header("Defaults")]
        [SerializeField] private float defaultFadeDuration = 0.45f;

        private bool isTransitioning = false;
        public bool IsTransitioning => isTransitioning;

        private bool isSwitchingPanels = false;
        public bool IsSwitchingPanels => isSwitchingPanels;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            EnsureOverlay();
        }

        private void Start()
        {
            EnsureOverlay();

            if (overlayCanvasGroup != null && overlayCanvasGroup.gameObject.name == "Transition_Overlay")
            {
                overlayCanvasGroup.alpha = 1f;
                overlayCanvasGroup.blocksRaycasts = true;
                if (loadingBarFill != null) loadingBarFill.fillAmount = 1f;
                StartCoroutine(FadeRoutine(overlayCanvasGroup, 1f, 0f, defaultFadeDuration, () =>
                {
                    overlayCanvasGroup.blocksRaycasts = false;
                }));
            }
        }

        private void Update()
        {
            if (loadingSpinner != null && overlayCanvasGroup != null && overlayCanvasGroup.alpha > 0.01f)
            {
                loadingSpinner.Rotate(0f, 0f, -180f * Time.unscaledDeltaTime);
            }
        }

        private void EnsureOverlay()
        {
            if (overlayCanvasGroup == null || overlayCanvasGroup.gameObject.name != "Transition_Overlay")
            {
                Transform existing = transform.Find("Transition_Overlay");
                if (existing != null)
                {
                    overlayCanvasGroup = existing.GetComponent<CanvasGroup>();
                    overlayImage = existing.GetComponent<Image>();
                }
                else
                {
                    GameObject overlayGo = new GameObject("Transition_Overlay");
                    overlayGo.transform.SetParent(transform, false);

                    RectTransform rt = overlayGo.AddComponent<RectTransform>();
                    rt.anchorMin = Vector2.zero;
                    rt.anchorMax = Vector2.one;
                    rt.offsetMin = Vector2.zero;
                    rt.offsetMax = Vector2.zero;

                    overlayImage = overlayGo.AddComponent<Image>();
                    overlayImage.color = new Color32(0x08, 0x0F, 0x1C, 0xFF); // Deep Navy #080F1C

                    overlayCanvasGroup = overlayGo.AddComponent<CanvasGroup>();
                    overlayCanvasGroup.alpha = 0f;
                    overlayCanvasGroup.blocksRaycasts = false;
                }
            }

            if (overlayCanvasGroup != null)
            {
                overlayCanvasGroup.transform.SetAsLastSibling();
            }
        }

        public void TransitionToScene(string sceneName, float duration = -1f)
        {
            if (isTransitioning) return;
            if (duration <= 0f) duration = defaultFadeDuration;

            StartCoroutine(SceneTransitionRoutine(sceneName, duration));
        }

        private IEnumerator SceneTransitionRoutine(string sceneName, float duration)
        {
            isTransitioning = true;
            Time.timeScale = 1f; // Ensure time scale is unpaused
            EnsureOverlay();

            if (loadingTitleText != null)
            {
                loadingTitleText.text = FormatSceneDisplayName(sceneName);
            }
            if (loadingStatusText != null)
            {
                loadingStatusText.text = "LOADING";
            }
            if (loadingBarFill != null)
            {
                loadingBarFill.fillAmount = 0.05f;
            }

            if (overlayCanvasGroup != null)
            {
                overlayCanvasGroup.transform.SetAsLastSibling();
                overlayCanvasGroup.blocksRaycasts = true;

                float elapsed = 0f;
                while (elapsed < duration)
                {
                    elapsed += Time.unscaledDeltaTime;
                    float t = Mathf.Clamp01(elapsed / duration);
                    float smoothT = t * t * (3f - 2f * t);
                    overlayCanvasGroup.alpha = smoothT;
                    if (loadingBarFill != null)
                    {
                        loadingBarFill.fillAmount = Mathf.Lerp(0.05f, 0.45f, smoothT);
                    }
                    yield return null;
                }
                overlayCanvasGroup.alpha = 1f;
            }

            // Asynchronous Scene Loading to prevent frame freezes / hangs
            AsyncOperation asyncOp = null;
            try
            {
                asyncOp = SceneManager.LoadSceneAsync(sceneName);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[SceneTransitionController] LoadSceneAsync warning for '{sceneName}': {ex.Message}. Falling back to synchronous load.");
            }

            if (asyncOp != null)
            {
                while (!asyncOp.isDone)
                {
                    float p = Mathf.Clamp01(asyncOp.progress / 0.9f);
                    if (loadingBarFill != null)
                    {
                        loadingBarFill.fillAmount = Mathf.Lerp(0.45f, 1.0f, p);
                    }
                    yield return null;
                }
            }
            else
            {
                SceneManager.LoadScene(sceneName);
            }

            if (loadingBarFill != null) loadingBarFill.fillAmount = 1f;
            yield return new WaitForSecondsRealtime(0.12f);

            // Safe fade out in case controller is retained
            if (overlayCanvasGroup != null)
            {
                float fadeElapsed = 0f;
                while (fadeElapsed < duration)
                {
                    fadeElapsed += Time.unscaledDeltaTime;
                    float t = Mathf.Clamp01(fadeElapsed / duration);
                    float smoothT = t * t * (3f - 2f * t);
                    overlayCanvasGroup.alpha = 1f - smoothT;
                    yield return null;
                }
                overlayCanvasGroup.alpha = 0f;
                overlayCanvasGroup.blocksRaycasts = false;
            }

            isTransitioning = false;
        }

        private string FormatSceneDisplayName(string rawScene)
        {
            if (string.IsNullOrEmpty(rawScene)) return "SPACE STATION";
            if (rawScene.Contains("MainMenu")) return "MAIN MENU";
            int levelNum = Gameplay.LevelProgressManager.GetLevelIndexFromSceneName(rawScene);
            if (levelNum >= 1 && levelNum <= Gameplay.LevelProgressManager.MaxLevels)
            {
                var meta = Gameplay.LevelProgressManager.GetLevelMetadata(levelNum);
                return $"LEVEL {meta.LevelNumber:D2} — {meta.LevelTitle.ToUpperInvariant()}";
            }
            return rawScene.ToUpperInvariant();
        }

        public void SwitchPanels(CanvasGroup fromPanel, CanvasGroup toPanel, float duration = 0.25f, Action onComplete = null)
        {
            if (fromPanel == toPanel) return;
            if (isSwitchingPanels)
            {
                StopCoroutine("SwitchPanelsRoutine");
                isSwitchingPanels = false;
            }

            Audio.AudioManager.Instance?.PlayMenuTransition();
            StartCoroutine(SwitchPanelsRoutine(fromPanel, toPanel, duration, onComplete));
        }

        private IEnumerator SwitchPanelsRoutine(CanvasGroup fromPanel, CanvasGroup toPanel, float duration, Action onComplete)
        {
            isSwitchingPanels = true;

            if (fromPanel != null)
            {
                fromPanel.blocksRaycasts = false;
                yield return StartCoroutine(FadeRoutine(fromPanel, fromPanel.alpha, 0f, duration * 0.5f));
                fromPanel.gameObject.SetActive(false);
            }

            if (toPanel != null)
            {
                toPanel.gameObject.SetActive(true);
                toPanel.alpha = 0f;
                RectTransform toRt = toPanel.GetComponent<RectTransform>();
                if (toRt != null) toRt.localScale = new Vector3(0.975f, 0.975f, 1f);
                yield return StartCoroutine(FadeAndScaleRoutine(toPanel, toRt, 0f, 1f, duration * 0.5f));
                toPanel.blocksRaycasts = true;
            }

            isSwitchingPanels = false;
            onComplete?.Invoke();
        }

        private IEnumerator FadeAndScaleRoutine(CanvasGroup cg, RectTransform rt, float startAlpha, float targetAlpha, float duration)
        {
            if (cg == null) yield break;

            float elapsed = 0f;
            cg.alpha = startAlpha;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float smoothT = t * t * (3f - 2f * t);
                cg.alpha = Mathf.Lerp(startAlpha, targetAlpha, smoothT);
                if (rt != null)
                {
                    float s = Mathf.Lerp(0.975f, 1.0f, smoothT);
                    rt.localScale = new Vector3(s, s, 1f);
                }
                yield return null;
            }

            cg.alpha = targetAlpha;
            if (rt != null) rt.localScale = Vector3.one;
        }

        public Coroutine Fade(CanvasGroup cg, float startAlpha, float targetAlpha, float duration, Action onComplete = null)
        {
            return StartCoroutine(FadeRoutine(cg, startAlpha, targetAlpha, duration, onComplete));
        }

        private IEnumerator FadeRoutine(CanvasGroup cg, float startAlpha, float targetAlpha, float duration, Action onComplete = null)
        {
            if (cg == null) yield break;

            float elapsed = 0f;
            cg.alpha = startAlpha;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float smoothT = t * t * (3f - 2f * t);
                cg.alpha = Mathf.Lerp(startAlpha, targetAlpha, smoothT);
                yield return null;
            }

            cg.alpha = targetAlpha;
            onComplete?.Invoke();
        }
    }
}
