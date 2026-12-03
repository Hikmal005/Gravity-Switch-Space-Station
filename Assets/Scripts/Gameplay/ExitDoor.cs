using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GravitySwitch.Gameplay
{
    /// <summary>
    /// Airlock exit door that marks level completion when reached by the player.
    /// Safely notifies LevelManager and initiates level transitions without duplicate firing.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class ExitDoor : MonoBehaviour
    {
        [Header("Level Navigation")]
        [Tooltip("Name of the scene to load upon exit.")]
        [SerializeField] private string nextSceneName = "";

        [Header("Security / Checkpoint Gate")]
        [Tooltip("If true, requires the green checkpoint to be activated before the door unseals.")]
        [SerializeField] private bool requireCheckpoint = true;

        [Tooltip("Specific checkpoint required to unseal this door. If null, auto-detects any checkpoint in the scene.")]
        [SerializeField] private Checkpoint requiredCheckpoint;

        [Header("Visual Feedback")]
        [Tooltip("Optional indicator sprite or light.")]
        [SerializeField] private SpriteRenderer doorRenderer;

        [Tooltip("2D light illuminating the airlock status.")]
        [SerializeField] private UnityEngine.Rendering.Universal.Light2D doorLight;

        [Tooltip("Door indicator color when sealed/locked.")]
        [SerializeField] private Color lockedColor = new Color32(0xFF, 0x34, 0x34, 0xFF); // Danger Red

        [Tooltip("Door indicator color when unsealed/ready.")]
        [SerializeField] private Color unlockedColor = new Color32(0x55, 0xF2, 0xA6, 0xFF); // Interactive Green

        public event Action OnPlayerReachedExit;
        public event Action<bool> OnLockStateChanged;

        private bool hasTriggered = false;
        private float lockedFeedbackCooldown = 0f;

        public string NextSceneName => nextSceneName;
        public bool HasTriggered => hasTriggered;
        public bool IsLocked => requireCheckpoint && (requiredCheckpoint != null ? !requiredCheckpoint.IsActivated : false);

        private void Awake()
        {
            Collider2D col = GetComponent<Collider2D>();
            if (col != null)
            {
                col.isTrigger = true;
            }

            if (doorRenderer == null)
            {
                doorRenderer = GetComponent<SpriteRenderer>();
            }

            if (doorLight == null)
            {
                doorLight = GetComponentInChildren<UnityEngine.Rendering.Universal.Light2D>();
            }
        }

        private void Start()
        {
            if (requireCheckpoint && requiredCheckpoint == null)
            {
                requiredCheckpoint = FindFirstObjectByType<Checkpoint>();
            }

            if (requiredCheckpoint != null)
            {
                requiredCheckpoint.OnCheckpointActivated += HandleCheckpointActivated;
            }

            Checkpoint.OnAnyCheckpointActivated += HandleAnyCheckpointActivated;
            UpdateVisuals();
        }

        private void OnDestroy()
        {
            if (requiredCheckpoint != null)
            {
                requiredCheckpoint.OnCheckpointActivated -= HandleCheckpointActivated;
            }
            Checkpoint.OnAnyCheckpointActivated -= HandleAnyCheckpointActivated;
        }

        private void Update()
        {
            if (lockedFeedbackCooldown > 0f)
            {
                lockedFeedbackCooldown -= Time.deltaTime;
            }
        }

        private void HandleCheckpointActivated(Checkpoint cp)
        {
            UpdateVisuals();
            OnLockStateChanged?.Invoke(false);
            Debug.Log("[ExitDoor] Green checkpoint activated! Airlock door UNSEALED.");
        }

        private void HandleAnyCheckpointActivated(Checkpoint cp)
        {
            if (requiredCheckpoint == null || requiredCheckpoint == cp)
            {
                UpdateVisuals();
                OnLockStateChanged?.Invoke(false);
            }
        }

        public void UpdateVisuals()
        {
            bool locked = IsLocked;
            Color stateColor = locked ? lockedColor : unlockedColor;

            if (doorRenderer != null)
            {
                doorRenderer.color = stateColor;
            }

            if (doorLight != null)
            {
                doorLight.color = stateColor;
                doorLight.intensity = locked ? 0.9f : 1.6f;
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (hasTriggered) return;

            // Check if player entered
            if (other.CompareTag("Player") || other.GetComponent<Player.PlayerController>() != null || other.GetComponentInParent<Player.PlayerController>() != null)
            {
                if (IsLocked)
                {
                    if (lockedFeedbackCooldown <= 0f)
                    {
                        lockedFeedbackCooldown = 1.0f;
                        Audio.AudioManager.Instance?.PlayHazardZap();
                        Debug.LogWarning("[ExitDoor] AIRLOCK SEALED: Green checkpoint beacon must be activated first!");
                        // Notify UI manager
                        UI.UIManager.Instance?.ShowLockedDoorFeedback();
                    }
                    return;
                }

                hasTriggered = true;
                Debug.Log($"[ExitDoor] Player reached airlock! Transitioning to: {nextSceneName}");

                // Register level completion and unlock next level in persistent progress manager
                LevelProgressManager.CompleteLevelFromScene(SceneManager.GetActiveScene().name);

                Audio.AudioManager.Instance?.PlayDoor();
                Audio.AudioManager.Instance?.PlayMissionComplete();
                OnPlayerReachedExit?.Invoke();

                StartCoroutine(TransitionRoutine());
            }
        }

        private IEnumerator TransitionRoutine()
        {
            // Give the player a moment (0.8s) to perceive the airlock cycle and level complete message
            yield return new WaitForSeconds(0.80f);

            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.LoadNextLevel(nextSceneName);
            }
            else if (!string.IsNullOrEmpty(nextSceneName))
            {
                SceneManager.LoadScene(nextSceneName);
            }
        }

        public void SetNextScene(string sceneName)
        {
            nextSceneName = sceneName;
        }

        public void SetRequiredCheckpoint(Checkpoint cp)
        {
            if (requiredCheckpoint != null)
            {
                requiredCheckpoint.OnCheckpointActivated -= HandleCheckpointActivated;
            }
            requiredCheckpoint = cp;
            requireCheckpoint = (cp != null);
            if (requiredCheckpoint != null)
            {
                requiredCheckpoint.OnCheckpointActivated += HandleCheckpointActivated;
            }
            UpdateVisuals();
        }
    }
}
