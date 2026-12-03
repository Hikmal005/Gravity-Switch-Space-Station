using UnityEngine;
using GravitySwitch.Player;

namespace GravitySwitch.Gameplay
{
    /// <summary>
    /// Checkpoint beacon that saves the player's respawn position upon contact.
    /// Provides audio/visual feedback when activated.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class Checkpoint : MonoBehaviour
    {
        [Header("Spawn Calibration")]
        [Tooltip("Custom respawn position transform. If null, uses checkpoint transform position.")]
        [SerializeField] private Transform customSpawnPoint;

        [Tooltip("Offset added to the respawn position to guarantee the player does not spawn embedded in geometry.")]
        [SerializeField] private Vector2 spawnOffset = new Vector2(0f, 0.5f);

        [Header("Visual Feedback")]
        [Tooltip("Renderer displaying the beacon light.")]
        [SerializeField] private SpriteRenderer beaconRenderer;

        [Tooltip("Unactivated beacon color.")]
        [SerializeField] private Color inactiveColor = new Color32(0x20, 0x55, 0x40, 0xFF);

        [Tooltip("Activated beacon glow color.")]
        [SerializeField] private Color activeColor = new Color32(0x55, 0xF2, 0xA6, 0xFF); // Interactive Green

        [Tooltip("Optional 2D Point light on the beacon.")]
        [SerializeField] private UnityEngine.Rendering.Universal.Light2D beaconLight;

        public static event System.Action<Checkpoint> OnAnyCheckpointActivated;
        public event System.Action<Checkpoint> OnCheckpointActivated;

        public bool IsActivated { get; private set; } = false;

        public Vector2 RespawnPosition
        {
            get
            {
                if (customSpawnPoint != null)
                {
                    return (Vector2)customSpawnPoint.position + spawnOffset;
                }
                return (Vector2)transform.position + spawnOffset;
            }
        }

        private void Awake()
        {
            Collider2D col = GetComponent<Collider2D>();
            if (col != null)
            {
                col.isTrigger = true;
            }

            if (beaconRenderer == null)
            {
                beaconRenderer = GetComponent<SpriteRenderer>();
            }

            if (beaconLight == null)
            {
                beaconLight = GetComponentInChildren<UnityEngine.Rendering.Universal.Light2D>();
            }

            UpdateVisuals();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (IsActivated) return;

            PlayerHealth health = other.GetComponent<PlayerHealth>();
            if (health == null)
            {
                health = other.GetComponentInParent<PlayerHealth>();
            }

            if (health != null)
            {
                Activate(health);
            }
        }

        public void Activate(PlayerHealth health)
        {
            IsActivated = true;
            if (health != null)
            {
                health.SetCheckpoint(RespawnPosition);
            }
            UpdateVisuals();
            Audio.AudioManager.Instance?.PlayCheckpoint();
            Debug.Log($"[Checkpoint] Beacon activated at {RespawnPosition}! Airlock doors unsealed.");

            OnCheckpointActivated?.Invoke(this);
            OnAnyCheckpointActivated?.Invoke(this);
        }

        private void UpdateVisuals()
        {
            if (beaconRenderer != null)
            {
                beaconRenderer.color = IsActivated ? activeColor : inactiveColor;
            }

            if (beaconLight != null)
            {
                beaconLight.color = IsActivated ? activeColor : new Color32(0x37, 0xD9, 0xFF, 0xFF);
                beaconLight.intensity = IsActivated ? 1.4f : 0.6f;
            }
        }
    }
}

