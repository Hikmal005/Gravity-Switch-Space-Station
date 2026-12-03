using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GravitySwitch.Audio
{
    /// <summary>
    /// Central audio & acoustic atmosphere manager for Gravity Switch: Space Station.
    /// Manages sector-specific instrumental synth music with smooth crossfading,
    /// environmental ambience loops (Machinery, Reactor, Generators, Alarms),
    /// and polyphony-throttled sci-fi sound effects with independent Master, Music, SFX, and Ambience volume controls.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        private static AudioManager instance;
        public static AudioManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindFirstObjectByType<AudioManager>();
                    if (instance == null)
                    {
                        GameObject go = new GameObject("AudioManager");
                        instance = go.AddComponent<AudioManager>();
                    }
                }
                return instance;
            }
        }

        [Header("Audio Sources")]
        [SerializeField] private AudioSource musicSourceA;
        [SerializeField] private AudioSource musicSourceB;
        [SerializeField] private AudioSource ambienceSourceA;
        [SerializeField] private AudioSource ambienceSourceB;
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioSource footstepSource;

        [Header("Background Music Tracks (8 Original Tracks)")]
        [SerializeField] private AudioClip musicMainMenu;
        [SerializeField] private AudioClip musicTraining;
        [SerializeField] private AudioClip musicReactor;
        [SerializeField] private AudioClip musicPowerGrid;
        [SerializeField] private AudioClip musicQuantumCore;
        [SerializeField] private AudioClip musicEscapeBay;
        [SerializeField] private AudioClip cueMissionComplete;
        [SerializeField] private AudioClip cueGameOver;
        [SerializeField] private AudioClip ambientSpaceHum;

        [Header("Environmental Ambience Loops")]
        [SerializeField] private AudioClip ambienceMachinery;
        [SerializeField] private AudioClip ambienceReactor;
        [SerializeField] private AudioClip ambienceGenerator;
        [SerializeField] private AudioClip ambienceAlarm;

        [Header("Sound Effects")]
        [SerializeField] private AudioClip uiHoverSfx;
        [SerializeField] private AudioClip uiClickSfx;
        [SerializeField] private AudioClip uiDeniedSfx;
        [SerializeField] private AudioClip menuTransitionSfx;
        [SerializeField] private AudioClip footstepSfx;
        [SerializeField] private AudioClip jumpSfx;
        [SerializeField] private AudioClip landSfx;
        [SerializeField] private AudioClip gravitySwitchSfx;
        [SerializeField] private AudioClip gravityReadySfx;
        [SerializeField] private AudioClip hazardZapSfx;
        [SerializeField] private AudioClip doorAirlockSfx;
        [SerializeField] private AudioClip checkpointSfx;
        [SerializeField] private AudioClip playerDeathSfx;
        [SerializeField] private AudioClip missionCompleteSfx;

        [Header("Volume Balancing")]
        [Range(0f, 1f)] [SerializeField] private float musicVolume = 0.72f;
        [Range(0f, 1f)] [SerializeField] private float sfxVolume = 0.85f;
        [Range(0f, 1f)] [SerializeField] private float ambienceVolume = 0.55f;
        [Range(0f, 1f)] [SerializeField] private float footstepVolume = 0.42f;
        [SerializeField] private float crossfadeDuration = 1.5f;

        private bool activeMusicIsA = true;
        private bool activeAmbienceIsA = true;
        private Coroutine musicCrossfadeRoutine;
        private Coroutine ambienceCrossfadeRoutine;
        private AudioClip currentTargetMusicClip;
        private AudioClip currentTargetAmbienceClip;

        private readonly Dictionary<AudioClip, float> lastSfxPlayTimes = new Dictionary<AudioClip, float>();

        public float MasterVolume => AudioListener.volume;
        public float MusicVolume => musicVolume;
        public float SfxVolume => sfxVolume;
        public float AmbienceVolume => ambienceVolume;
        public AudioClip ActiveMusicClip => currentTargetMusicClip;
        public bool IsMusicPlaying
        {
            get
            {
                AudioSource src = activeMusicIsA ? musicSourceA : musicSourceB;
                return src != null && src.isPlaying;
            }
        }

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);

#if UNITY_EDITOR
            // Ensure Unity Editor Game View mute button is not accidentally muting all game audio
            if (UnityEditor.EditorUtility.audioMasterMute)
            {
                UnityEditor.EditorUtility.audioMasterMute = false;
            }
#endif
            AudioListener.pause = false;

            EnsureAudioSources();
            LoadAudioClipsIfMissing();
            ApplySavedVolumes();

            SceneManager.sceneLoaded -= HandleSceneLoaded;
            SceneManager.sceneLoaded += HandleSceneLoaded;
        }

        private void Start()
        {
            PlaySoundtrackForScene(SceneManager.GetActiveScene().name, immediate: true);
        }

        private void OnDestroy()
        {
            if (instance == this)
            {
                SceneManager.sceneLoaded -= HandleSceneLoaded;
            }
        }

        private void ApplySavedVolumes()
        {
            float savedMaster = PlayerPrefs.GetFloat("GS_SETTINGS_MASTER_VOL", 1.0f);
            float savedMusic = PlayerPrefs.GetFloat("GS_SETTINGS_MUSIC_VOL", 0.72f);
            float savedSfx = PlayerPrefs.GetFloat("GS_SETTINGS_SFX_VOL", 0.85f);
            float savedAmb = PlayerPrefs.GetFloat("GS_SETTINGS_AMBIENCE_VOL", 0.60f);

            // Guard against accidental 0 volume unless explicitly muted
            if (!PlayerPrefs.HasKey("GS_SETTINGS_MASTER_VOL") || savedMaster <= 0.01f) savedMaster = 1.0f;
            if (!PlayerPrefs.HasKey("GS_SETTINGS_MUSIC_VOL") || savedMusic <= 0.01f) savedMusic = 0.72f;

            AudioListener.volume = Mathf.Clamp01(savedMaster);
            musicVolume = Mathf.Clamp01(savedMusic);
            sfxVolume = Mathf.Clamp01(savedSfx);
            ambienceVolume = Mathf.Clamp01(savedAmb);
            RefreshActiveSourceVolumes();
        }

        private void EnsureAudioSources()
        {
            if (musicSourceA == null)
            {
                musicSourceA = CreateLoopSource("MusicSource_A", musicVolume);
            }
            if (musicSourceB == null)
            {
                musicSourceB = CreateLoopSource("MusicSource_B", 0f);
            }
            if (ambienceSourceA == null)
            {
                ambienceSourceA = CreateLoopSource("AmbienceSource_A", ambienceVolume);
            }
            if (ambienceSourceB == null)
            {
                ambienceSourceB = CreateLoopSource("AmbienceSource_B", 0f);
            }
            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
                sfxSource.loop = false;
                sfxSource.playOnAwake = false;
                sfxSource.volume = sfxVolume;
            }
            if (footstepSource == null)
            {
                footstepSource = gameObject.AddComponent<AudioSource>();
                footstepSource.loop = false;
                footstepSource.playOnAwake = false;
                footstepSource.volume = footstepVolume * sfxVolume;
            }
        }

        private AudioSource CreateLoopSource(string childName, float initialVol)
        {
            AudioSource src = gameObject.AddComponent<AudioSource>();
            src.loop = true;
            src.playOnAwake = false;
            src.spatialBlend = 0f; // Pure 2D stereo/mono output
            src.priority = 0;      // Highest priority so music is never virtualized/culled
            src.ignoreListenerPause = true;
            src.volume = initialVol;
            return src;
        }

        private void LoadAudioClipsIfMissing()
        {
#if UNITY_EDITOR
            // Music Tracks
            if (musicMainMenu == null)
                musicMainMenu = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Music/music_main_menu.wav");
            if (musicTraining == null)
                musicTraining = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Music/music_sector01_training.wav");
            if (musicReactor == null)
                musicReactor = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Music/music_sector02_reactor.wav");
            if (musicPowerGrid == null)
                musicPowerGrid = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Music/music_sector03_powergrid.wav");
            if (musicQuantumCore == null)
                musicQuantumCore = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Music/music_sector04_quantum.wav");
            if (musicEscapeBay == null)
                musicEscapeBay = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Music/music_sector05_escapebay.wav");
            if (cueMissionComplete == null)
                cueMissionComplete = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Music/music_mission_complete.wav");
            if (cueGameOver == null)
                cueGameOver = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Music/music_game_over.wav");
            if (ambientSpaceHum == null)
                ambientSpaceHum = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Music/ambient_space_hum.wav");

            // Ambience Loops
            if (ambienceMachinery == null)
                ambienceMachinery = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Ambience/sfx_ambience_machinery.wav");
            if (ambienceReactor == null)
                ambienceReactor = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Ambience/sfx_ambience_reactor.wav");
            if (ambienceGenerator == null)
                ambienceGenerator = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Ambience/sfx_ambience_generator.wav");
            if (ambienceAlarm == null)
                ambienceAlarm = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Ambience/sfx_ambience_alarm.wav");

            // Sound Effects
            if (uiHoverSfx == null)
                uiHoverSfx = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_ui_hover.wav");
            if (uiClickSfx == null)
                uiClickSfx = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_ui_click.wav");
            if (uiDeniedSfx == null)
                uiDeniedSfx = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_ui_denied.wav");
            if (menuTransitionSfx == null)
                menuTransitionSfx = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_menu_transition.wav");
            if (footstepSfx == null)
                footstepSfx = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_footstep.wav");
            if (jumpSfx == null)
                jumpSfx = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_jump.wav");
            if (landSfx == null)
                landSfx = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_land.wav");
            if (gravitySwitchSfx == null)
                gravitySwitchSfx = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_gravity_switch.wav");
            if (gravityReadySfx == null)
                gravityReadySfx = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_gravity_ready.wav");
            if (hazardZapSfx == null)
                hazardZapSfx = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_hazard_zap.wav");
            if (doorAirlockSfx == null)
                doorAirlockSfx = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_door_airlock.wav");
            if (checkpointSfx == null)
                checkpointSfx = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_checkpoint.wav");
            if (playerDeathSfx == null)
                playerDeathSfx = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_player_death.wav");
            if (missionCompleteSfx == null)
                missionCompleteSfx = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_mission_complete.wav");
#endif
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            PlaySoundtrackForScene(scene.name, immediate: false);
        }

        public void PlaySoundtrackForScene(string sceneName, bool immediate = false)
        {
            AudioClip targetMusic = musicMainMenu != null ? musicMainMenu : ambientSpaceHum;
            AudioClip targetAmbience = ambienceMachinery;

            if (!string.IsNullOrEmpty(sceneName))
            {
                int lvl = Gameplay.LevelProgressManager.GetLevelIndexFromSceneName(sceneName);
                int chapter = lvl > 0 ? (((lvl - 1) / 5) + 1) : 0;

                if (chapter == 1 || sceneName.Contains("01"))
                {
                    if (musicTraining != null) targetMusic = musicTraining;
                    if (ambienceMachinery != null) targetAmbience = ambienceMachinery;
                }
                else if (chapter == 2 || sceneName.Contains("02"))
                {
                    if (musicPowerGrid != null) targetMusic = musicPowerGrid;
                    if (ambienceGenerator != null) targetAmbience = ambienceGenerator;
                }
                else if (chapter == 3 || sceneName.Contains("03"))
                {
                    if (musicReactor != null) targetMusic = musicReactor;
                    if (ambienceReactor != null) targetAmbience = ambienceReactor;
                }
                else if (chapter == 4 || sceneName.Contains("04"))
                {
                    if (musicQuantumCore != null) targetMusic = musicQuantumCore;
                    if (ambienceGenerator != null) targetAmbience = ambienceGenerator;
                }
                else if (chapter == 5 || chapter == 6 || sceneName.Contains("05"))
                {
                    if (musicEscapeBay != null) targetMusic = musicEscapeBay;
                    if (ambienceAlarm != null) targetAmbience = ambienceAlarm;
                }
                else
                {
                    // MainMenu
                    if (musicMainMenu != null) targetMusic = musicMainMenu;
                    if (ambienceMachinery != null) targetAmbience = ambienceMachinery;
                }
            }

            CrossfadeMusicTo(targetMusic, immediate ? 0f : crossfadeDuration);
            CrossfadeAmbienceTo(targetAmbience, immediate ? 0f : crossfadeDuration);
        }

        public void CrossfadeMusicTo(AudioClip newClip, float duration = 1.5f)
        {
            if (newClip == null) return;
            EnsureAudioSources();

            if (newClip.loadState == AudioDataLoadState.Unloaded)
            {
                newClip.LoadAudioData();
            }

            AudioSource currentSrc = activeMusicIsA ? musicSourceA : musicSourceB;

            // Prevent duplicate restart if the same track is already playing or currently crossfading in
            if (currentTargetMusicClip == newClip && currentSrc != null && currentSrc.clip == newClip && currentSrc.isPlaying)
            {
                if (musicCrossfadeRoutine == null)
                {
                    currentSrc.volume = musicVolume;
                }
                return;
            }

            currentTargetMusicClip = newClip;

            if (duration <= 0.01f || (currentSrc != null && !currentSrc.isPlaying))
            {
                if (musicCrossfadeRoutine != null)
                {
                    StopCoroutine(musicCrossfadeRoutine);
                    musicCrossfadeRoutine = null;
                }
                AudioSource inactive = activeMusicIsA ? musicSourceB : musicSourceA;
                if (inactive != null)
                {
                    inactive.volume = 0f;
                    inactive.Stop();
                }
                if (currentSrc != null)
                {
                    currentSrc.clip = newClip;
                    currentSrc.volume = musicVolume;
                    currentSrc.loop = true;
                    currentSrc.Play();
                }
                return;
            }

            if (musicCrossfadeRoutine != null) StopCoroutine(musicCrossfadeRoutine);
            musicCrossfadeRoutine = StartCoroutine(CrossfadeMusicRoutine(newClip, duration));
        }

        private IEnumerator CrossfadeMusicRoutine(AudioClip newClip, float duration)
        {
            AudioSource fromSrc = activeMusicIsA ? musicSourceA : musicSourceB;
            AudioSource toSrc = activeMusicIsA ? musicSourceB : musicSourceA;
            activeMusicIsA = !activeMusicIsA;

            toSrc.clip = newClip;
            toSrc.volume = 0f;
            toSrc.loop = true;
            toSrc.Play();

            float startFromVol = fromSrc.isPlaying ? fromSrc.volume : 0f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                fromSrc.volume = Mathf.Lerp(startFromVol, 0f, t);
                toSrc.volume = Mathf.Lerp(0f, musicVolume, t);
                yield return null;
            }

            fromSrc.volume = 0f;
            fromSrc.Stop();
            toSrc.volume = musicVolume;
            musicCrossfadeRoutine = null;
        }

        public void CrossfadeAmbienceTo(AudioClip newClip, float duration = 1.5f)
        {
            if (newClip == null) return;
            EnsureAudioSources();

            if (newClip.loadState == AudioDataLoadState.Unloaded)
            {
                newClip.LoadAudioData();
            }

            AudioSource currentSrc = activeAmbienceIsA ? ambienceSourceA : ambienceSourceB;
            if (currentTargetAmbienceClip == newClip && currentSrc != null && currentSrc.clip == newClip && currentSrc.isPlaying)
            {
                if (ambienceCrossfadeRoutine == null)
                {
                    currentSrc.volume = ambienceVolume;
                }
                return;
            }

            currentTargetAmbienceClip = newClip;

            if (duration <= 0.01f || (currentSrc != null && !currentSrc.isPlaying))
            {
                if (ambienceCrossfadeRoutine != null)
                {
                    StopCoroutine(ambienceCrossfadeRoutine);
                    ambienceCrossfadeRoutine = null;
                }
                AudioSource inactive = activeAmbienceIsA ? ambienceSourceB : ambienceSourceA;
                if (inactive != null)
                {
                    inactive.volume = 0f;
                    inactive.Stop();
                }
                if (currentSrc != null)
                {
                    currentSrc.clip = newClip;
                    currentSrc.volume = ambienceVolume;
                    currentSrc.loop = true;
                    currentSrc.Play();
                }
                return;
            }

            if (ambienceCrossfadeRoutine != null) StopCoroutine(ambienceCrossfadeRoutine);
            ambienceCrossfadeRoutine = StartCoroutine(CrossfadeAmbienceRoutine(newClip, duration));
        }

        private IEnumerator CrossfadeAmbienceRoutine(AudioClip newClip, float duration)
        {
            AudioSource fromSrc = activeAmbienceIsA ? ambienceSourceA : ambienceSourceB;
            AudioSource toSrc = activeAmbienceIsA ? ambienceSourceB : ambienceSourceA;
            activeAmbienceIsA = !activeAmbienceIsA;

            toSrc.clip = newClip;
            toSrc.volume = 0f;
            toSrc.loop = true;
            toSrc.Play();

            float startFromVol = fromSrc.isPlaying ? fromSrc.volume : 0f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                fromSrc.volume = Mathf.Lerp(startFromVol, 0f, t);
                toSrc.volume = Mathf.Lerp(0f, ambienceVolume, t);
                yield return null;
            }

            fromSrc.volume = 0f;
            fromSrc.Stop();
            toSrc.volume = ambienceVolume;
            ambienceCrossfadeRoutine = null;
        }

        // ================= VOLUME CONTROLS =================

        public void SetMasterVolume(float volume)
        {
            AudioListener.volume = Mathf.Clamp01(volume);
        }

        public void SetMusicVolume(float volume)
        {
            musicVolume = Mathf.Clamp01(volume);
            RefreshActiveSourceVolumes();
        }

        public void SetSfxVolume(float volume)
        {
            sfxVolume = Mathf.Clamp01(volume);
            RefreshActiveSourceVolumes();
        }

        public void SetAmbienceVolume(float volume)
        {
            ambienceVolume = Mathf.Clamp01(volume);
            RefreshActiveSourceVolumes();
        }

        private void RefreshActiveSourceVolumes()
        {
            AudioSource activeMusic = activeMusicIsA ? musicSourceA : musicSourceB;
            if (activeMusic != null && musicCrossfadeRoutine == null)
            {
                activeMusic.volume = musicVolume;
            }

            AudioSource activeAmb = activeAmbienceIsA ? ambienceSourceA : ambienceSourceB;
            if (activeAmb != null && ambienceCrossfadeRoutine == null)
            {
                activeAmb.volume = ambienceVolume;
            }

            if (sfxSource != null)
            {
                sfxSource.volume = sfxVolume;
            }
            if (footstepSource != null)
            {
                footstepSource.volume = footstepVolume * sfxVolume;
            }
        }

        // ================= SOUND EFFECTS & CUES =================

        public void StartAmbientMusic()
        {
            PlaySoundtrackForScene(SceneManager.GetActiveScene().name, immediate: false);
        }

        public void PlayUIClick()
        {
            PlaySfxThrottled(uiClickSfx, 0.88f, 0.05f);
        }

        public void PlayUIHover()
        {
            PlaySfxThrottled(uiHoverSfx, 0.55f, 0.04f);
        }

        public void PlayUIDenied()
        {
            PlaySfxThrottled(uiDeniedSfx, 0.95f, 0.12f);
        }

        public void PlayMenuTransition()
        {
            PlaySfxThrottled(menuTransitionSfx, 0.72f, 0.12f);
        }

        public void PlayGravitySwitch()
        {
            PlaySfxThrottled(gravitySwitchSfx, 0.95f, 0.08f, Random.Range(0.96f, 1.04f));
        }

        public void PlayGravityReady()
        {
            PlaySfxThrottled(gravityReadySfx, 0.65f, 0.15f);
        }

        public void PlayJump()
        {
            PlaySfxThrottled(jumpSfx, 0.85f, 0.08f, Random.Range(0.95f, 1.05f));
        }

        public void PlayLand()
        {
            PlaySfxThrottled(landSfx, 0.78f, 0.10f, Random.Range(0.93f, 1.06f));
        }

        public void PlayFootstep()
        {
            if (footstepSource == null || footstepSfx == null) return;
            if (lastSfxPlayTimes.TryGetValue(footstepSfx, out float lastTime) && Time.unscaledTime - lastTime < 0.09f)
            {
                return;
            }
            lastSfxPlayTimes[footstepSfx] = Time.unscaledTime;
            footstepSource.pitch = Random.Range(0.92f, 1.08f);
            footstepSource.PlayOneShot(footstepSfx, footstepVolume * sfxVolume);
        }

        public void PlayHazardZap()
        {
            PlaySfxThrottled(hazardZapSfx, 0.90f, 0.12f);
        }

        public void PlayPlayerDeath()
        {
            PlaySfxThrottled(playerDeathSfx != null ? playerDeathSfx : hazardZapSfx, 0.95f, 0.25f);
            if (cueGameOver != null)
            {
                PlaySfxThrottled(cueGameOver, 0.75f, 0.40f);
            }
        }

        public void PlayCheckpoint()
        {
            PlaySfxThrottled(checkpointSfx, 0.92f, 0.15f);
        }

        public void PlayDoor()
        {
            PlaySfxThrottled(doorAirlockSfx, 0.95f, 0.20f);
        }

        public void PlayMissionComplete()
        {
            PlaySfxThrottled(missionCompleteSfx != null ? missionCompleteSfx : checkpointSfx, 0.90f, 0.30f);
            if (cueMissionComplete != null)
            {
                PlaySfxThrottled(cueMissionComplete, 0.82f, 0.50f);
            }
        }

        private void PlaySfxThrottled(AudioClip clip, float volumeScale, float minInterval, float pitch = 1.0f)
        {
            if (sfxSource == null || clip == null) return;

            float now = Time.unscaledTime;
            if (lastSfxPlayTimes.TryGetValue(clip, out float lastTime))
            {
                if (now - lastTime < minInterval) return;
            }

            lastSfxPlayTimes[clip] = now;
            sfxSource.pitch = pitch;
            sfxSource.PlayOneShot(clip, Mathf.Clamp01(sfxVolume * volumeScale));
        }
    }
}
