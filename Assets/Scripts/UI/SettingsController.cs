using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using GravitySwitch.Audio;

namespace GravitySwitch.UI
{
    /// <summary>
    /// Fully functional settings controller managing Master/Music/SFX volumes,
    /// Fullscreen mode, and Screen Resolution with persistence in PlayerPrefs.
    /// </summary>
    public class SettingsController : MonoBehaviour
    {
        [Header("Volume Controls")]
        [SerializeField] private Slider masterVolumeSlider;
        [SerializeField] private Text masterVolumeText;
        [SerializeField] private Slider musicVolumeSlider;
        [SerializeField] private Text musicVolumeText;
        [SerializeField] private Slider sfxVolumeSlider;
        [SerializeField] private Text sfxVolumeText;
        [SerializeField] private Slider ambienceVolumeSlider;
        [SerializeField] private Text ambienceVolumeText;

        [Header("Display Controls")]
        [SerializeField] private Toggle fullscreenToggle;
        [SerializeField] private Dropdown resolutionDropdown;

        [Header("Navigation")]
        [SerializeField] private Button backButton;
        [SerializeField] private Button resetProgressButton;

        public event Action OnBackRequested;

        private bool isInitializing = false;

        private const string PrefMasterVol = "GS_SETTINGS_MASTER_VOL";
        private const string PrefMusicVol = "GS_SETTINGS_MUSIC_VOL";
        private const string PrefSfxVol = "GS_SETTINGS_SFX_VOL";
        private const string PrefAmbienceVol = "GS_SETTINGS_AMBIENCE_VOL";
        private const string PrefFullscreen = "GS_SETTINGS_FULLSCREEN";
        private const string PrefResolution = "GS_SETTINGS_RES_INDEX";

        private struct ResOption
        {
            public int width;
            public int height;
            public string label;
        }

        private readonly List<ResOption> availableResolutions = new List<ResOption>
        {
            new ResOption { width = 1920, height = 1080, label = "1920 x 1080 (16:9 FHD)" },
            new ResOption { width = 1600, height = 900,  label = "1600 x 900 (16:9 HD+)" },
            new ResOption { width = 1280, height = 720,  label = "1280 x 720 (16:9 HD)" }
        };

        private void Awake()
        {
            WireEvents();
        }

        private void OnEnable()
        {
            LoadAndApplySettings();
        }

        private void WireEvents()
        {
            if (masterVolumeSlider != null)
            {
                masterVolumeSlider.onValueChanged.AddListener(OnMasterVolumeChanged);
            }

            if (musicVolumeSlider != null)
            {
                musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
            }

            if (sfxVolumeSlider != null)
            {
                sfxVolumeSlider.onValueChanged.AddListener(OnSfxVolumeChanged);
            }

            if (ambienceVolumeSlider != null)
            {
                ambienceVolumeSlider.onValueChanged.AddListener(OnAmbienceVolumeChanged);
            }

            if (fullscreenToggle != null)
            {
                fullscreenToggle.onValueChanged.AddListener(OnFullscreenToggled);
            }

            if (resolutionDropdown != null)
            {
                PopulateResolutionDropdown();
                resolutionDropdown.onValueChanged.AddListener(OnResolutionSelected);
            }

            if (backButton != null)
            {
                backButton.onClick.AddListener(HandleBackClicked);
            }

            if (resetProgressButton != null)
            {
                resetProgressButton.onClick.AddListener(HandleResetProgressClicked);
            }
        }

        private void PopulateResolutionDropdown()
        {
            resolutionDropdown.ClearOptions();
            List<string> options = new List<string>();
            for (int i = 0; i < availableResolutions.Count; i++)
            {
                options.Add(availableResolutions[i].label);
            }
            resolutionDropdown.AddOptions(options);
        }

        public void LoadAndApplySettings()
        {
            isInitializing = true;
            try
            {
                // 1. Master Volume
                float masterVol = PlayerPrefs.GetFloat(PrefMasterVol, 1.0f);
                if (masterVolumeSlider != null) masterVolumeSlider.value = masterVol;
                ApplyMasterVolume(masterVol);

                // 2. Music Volume
                float musicVol = PlayerPrefs.GetFloat(PrefMusicVol, 0.75f);
                if (musicVolumeSlider != null) musicVolumeSlider.value = musicVol;
                ApplyMusicVolume(musicVol);

                // 3. SFX Volume
                float sfxVol = PlayerPrefs.GetFloat(PrefSfxVol, 0.85f);
                if (sfxVolumeSlider != null) sfxVolumeSlider.value = sfxVol;
                ApplySfxVolume(sfxVol);

                // 4. Ambience Volume
                float ambVol = PlayerPrefs.GetFloat(PrefAmbienceVol, 0.60f);
                if (ambienceVolumeSlider != null) ambienceVolumeSlider.value = ambVol;
                ApplyAmbienceVolume(ambVol);

                // 4. Fullscreen
                bool isFs = PlayerPrefs.GetInt(PrefFullscreen, Screen.fullScreen ? 1 : 0) == 1;
                if (fullscreenToggle != null) fullscreenToggle.isOn = isFs;
                Screen.fullScreen = isFs;

                // 5. Resolution
                int resIndex = PlayerPrefs.GetInt(PrefResolution, 0);
                if (resIndex >= 0 && resIndex < availableResolutions.Count)
                {
                    if (resolutionDropdown != null) resolutionDropdown.value = resIndex;
                }
            }
            finally
            {
                isInitializing = false;
            }
        }

        public void OnMasterVolumeChanged(float val)
        {
            ApplyMasterVolume(val);
            if (!isInitializing)
            {
                PlayerPrefs.SetFloat(PrefMasterVol, val);
            }
        }

        private void ApplyMasterVolume(float val)
        {
            AudioListener.volume = Mathf.Clamp01(val);
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetMasterVolume(val);
            }
            if (masterVolumeText != null)
            {
                masterVolumeText.text = $"{Mathf.RoundToInt(val * 100f)}%";
            }
        }

        public void OnMusicVolumeChanged(float val)
        {
            ApplyMusicVolume(val);
            if (!isInitializing)
            {
                PlayerPrefs.SetFloat(PrefMusicVol, val);
            }
        }

        private void ApplyMusicVolume(float val)
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetMusicVolume(val);
            }
            if (musicVolumeText != null)
            {
                musicVolumeText.text = $"{Mathf.RoundToInt(val * 100f)}%";
            }
        }

        public void OnSfxVolumeChanged(float val)
        {
            ApplySfxVolume(val);
            if (!isInitializing)
            {
                PlayerPrefs.SetFloat(PrefSfxVol, val);
            }
        }

        private void ApplySfxVolume(float val)
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetSfxVolume(val);
            }
            if (sfxVolumeText != null)
            {
                sfxVolumeText.text = $"{Mathf.RoundToInt(val * 100f)}%";
            }
        }

        public void OnAmbienceVolumeChanged(float val)
        {
            ApplyAmbienceVolume(val);
            if (!isInitializing)
            {
                PlayerPrefs.SetFloat(PrefAmbienceVol, val);
            }
        }

        private void ApplyAmbienceVolume(float val)
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetAmbienceVolume(val);
            }
            if (ambienceVolumeText != null)
            {
                ambienceVolumeText.text = $"{Mathf.RoundToInt(val * 100f)}%";
            }
        }

        public void OnFullscreenToggled(bool isFs)
        {
            if (isInitializing) return;
            Screen.fullScreen = isFs;
            PlayerPrefs.SetInt(PrefFullscreen, isFs ? 1 : 0);
            PlayerPrefs.Save();
            AudioManager.Instance?.PlayUIClick();
        }

        public void OnResolutionSelected(int index)
        {
            if (isInitializing) return;
            if (index >= 0 && index < availableResolutions.Count)
            {
                ResOption opt = availableResolutions[index];
                Screen.SetResolution(opt.width, opt.height, Screen.fullScreen);
                PlayerPrefs.SetInt(PrefResolution, index);
                PlayerPrefs.Save();
                AudioManager.Instance?.PlayUIClick();
                Debug.Log($"[SettingsController] Resolution changed to {opt.label}");
            }
        }

        private void HandleBackClicked()
        {
            PlayerPrefs.Save();
            AudioManager.Instance?.PlayUIClick();
            OnBackRequested?.Invoke();
        }

        private void HandleResetProgressClicked()
        {
            Gameplay.LevelProgressManager.ResetProgress();
            AudioManager.Instance?.PlayUIDenied();
            Debug.Log("[SettingsController] Reset Progress executed.");
        }
    }
}
