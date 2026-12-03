using System;
using UnityEngine;
using GravitySwitch.Player;

namespace GravitySwitch.Gameplay
{
    /// <summary>
    /// Interactive puzzle switch, security keycard pickup, or energy door gate.
    /// Can unseal a physical blocker door or directly activate a linked Checkpoint / ExitDoor.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class DoorController : MonoBehaviour
    {
        [Header("Puzzle Switch / Keycard Settings")]
        [SerializeField] private bool isKeycardPickup = false;
        [SerializeField] private GameObject targetBlockerDoor;
        [SerializeField] private Checkpoint linkedCheckpoint;

        private bool isActivated = false;
        private SpriteRenderer switchRenderer;

        public event Action<DoorController> OnSwitchActivated;
        public bool IsActivated => isActivated;

        private void Awake()
        {
            Collider2D col = GetComponent<Collider2D>();
            if (col != null) col.isTrigger = true;
            switchRenderer = GetComponent<SpriteRenderer>();
        }

        public void ConfigureSwitch(GameObject blockerDoorToDisable, Checkpoint checkpointToTrigger = null, bool keycard = false)
        {
            targetBlockerDoor = blockerDoorToDisable;
            linkedCheckpoint = checkpointToTrigger;
            isKeycardPickup = keycard;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (isActivated) return;

            // Can be triggered by Player touch OR by a Player EnergyProjectile shot!
            bool isPlayer = other.CompareTag("Player") || other.GetComponent<PlayerController>() != null;
            EnergyProjectile proj = other.GetComponent<EnergyProjectile>();
            bool isPlayerShot = !isKeycardPickup && proj != null && proj.IsPlayerProjectile;

            if (isPlayer || isPlayerShot)
            {
                PlayerHealth ph = other.GetComponent<PlayerHealth>();
                if (ph == null && isPlayer) ph = other.GetComponentInParent<PlayerHealth>();
                ActivateSwitch(ph);
            }
        }

        public void ActivateSwitch(PlayerHealth playerHealth = null)
        {
            if (isActivated) return;
            isActivated = true;

            Audio.AudioManager.Instance?.PlayCheckpoint();

            if (targetBlockerDoor != null)
            {
                targetBlockerDoor.SetActive(false);
            }

            if (linkedCheckpoint != null && !linkedCheckpoint.IsActivated)
            {
                linkedCheckpoint.Activate(playerHealth);
            }

            if (switchRenderer != null)
            {
                switchRenderer.color = new Color32(0x55, 0xF2, 0xA6, 0xFF);
            }

            if (isKeycardPickup && Application.isPlaying)
            {
                gameObject.SetActive(false);
            }

            OnSwitchActivated?.Invoke(this);
        }
    }
}
