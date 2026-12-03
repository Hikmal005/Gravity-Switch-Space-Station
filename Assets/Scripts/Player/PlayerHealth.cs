using System;
using System.Collections;
using UnityEngine;

namespace GravitySwitch.Player
{
    /// <summary>
    /// Manages player health, death response, checkpoint registration, and safe respawning.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(PlayerController))]
    [RequireComponent(typeof(GravityController))]
    public class PlayerHealth : MonoBehaviour
    {
        [Header("Health & Respawn Tuning")]
        [Tooltip("Maximum hit points before suit breach / death.")]
        [SerializeField] private float maxHealth = 100f;

        [Tooltip("Brief invulnerability window in seconds after taking non-lethal damage.")]
        [SerializeField] private float invulnerabilityDuration = 0.55f;

        [Tooltip("Delay in seconds before respawning at the checkpoint after death.")]
        [SerializeField] private float respawnDelay = 0.6f;

        [Tooltip("Optional death particle effect or flash color.")]
        [SerializeField] private Color deathFlashColor = new Color32(0xFF, 0x34, 0x34, 0xFF);

        // Dependencies
        private Rigidbody2D rb;
        private PlayerController playerController;
        private GravityController gravityController;
        private SpriteRenderer spriteRenderer;

        // State tracking
        private float currentHealth = 100f;
        private float invulnerabilityTimer = 0f;
        private Vector2 activeCheckpointPosition;
        private bool hasCheckpoint = false;
        private bool isDead = false;
        private Color originalSpriteColor = Color.white;

        // Events
        public event Action<float, float> OnHealthChanged;
        public event Action OnPlayerDied;
        public event Action OnPlayerRespawned;

        public float CurrentHealth => currentHealth;
        public float MaxHealth => maxHealth;
        public bool IsDead => isDead;
        public bool HasCheckpoint => hasCheckpoint;
        public Vector2 ActiveCheckpoint => activeCheckpointPosition;

        private void Awake()
        {
            InitializeComponents();
            currentHealth = maxHealth;
        }

        private void Update()
        {
            if (invulnerabilityTimer > 0f)
            {
                invulnerabilityTimer -= Time.deltaTime;
            }
        }

        private void Reset()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            if (rb == null) rb = GetComponent<Rigidbody2D>();
            if (playerController == null) playerController = GetComponent<PlayerController>();
            if (gravityController == null) gravityController = GetComponent<GravityController>();
            if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();

            if (spriteRenderer != null)
            {
                originalSpriteColor = spriteRenderer.color;
            }

            if (activeCheckpointPosition == Vector2.zero)
            {
                activeCheckpointPosition = transform.position;
            }
        }

        /// <summary>
        /// Registers a new active checkpoint position.
        /// </summary>
        public void SetCheckpoint(Vector2 newCheckpointPos)
        {
            activeCheckpointPosition = newCheckpointPos;
            hasCheckpoint = true;
            Debug.Log($"[PlayerHealth] Checkpoint registered at {newCheckpointPos}");
        }

        /// <summary>
        /// Applies damage to the player. Triggers death if health reaches 0.
        /// </summary>
        public void TakeDamage(float amount)
        {
            if (isDead || amount <= 0f) return;
            if (invulnerabilityTimer > 0f && amount < maxHealth) return;

            currentHealth = Mathf.Max(0f, currentHealth - amount);
            invulnerabilityTimer = invulnerabilityDuration;
            OnHealthChanged?.Invoke(currentHealth, maxHealth);

            if (currentHealth <= 0f)
            {
                Die();
            }
            else
            {
                Audio.AudioManager.Instance?.PlayHazardZap();
                if (gameObject.activeInHierarchy)
                {
                    StartCoroutine(DamageFlashRoutine());
                }
            }
        }

        public void HealFull()
        {
            currentHealth = maxHealth;
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }

        private IEnumerator DamageFlashRoutine()
        {
            if (spriteRenderer != null)
            {
                spriteRenderer.color = deathFlashColor;
                yield return new WaitForSeconds(0.12f);
                if (!isDead && spriteRenderer != null)
                {
                    spriteRenderer.color = originalSpriteColor;
                }
            }
        }

        /// <summary>
        /// Triggers player death if not already dead.
        /// </summary>
        public void Die()
        {
            if (isDead) return;

            InitializeComponents();
            isDead = true;
            currentHealth = 0f;
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
            Debug.Log("[PlayerHealth] Player touched a deadly hazard!");

            Audio.AudioManager.Instance?.PlayPlayerDeath();
            OnPlayerDied?.Invoke();
            if (gameObject.activeInHierarchy)
            {
                StartCoroutine(RespawnRoutine());
            }
        }

        private IEnumerator RespawnRoutine()
        {
            InitializeComponents();

            // 1. Disable player inputs and control
            if (playerController != null) playerController.enabled = false;
            if (gravityController != null) gravityController.enabled = false;

            // 2. Halt velocity immediately
            if (rb != null)
            {
#if UNITY_6000_0_OR_NEWER
                rb.linearVelocity = Vector2.zero;
#else
                rb.velocity = Vector2.zero;
#endif
                rb.angularVelocity = 0f;
            }

            // 3. Play death visual feedback (flash danger red)
            if (spriteRenderer != null)
            {
                spriteRenderer.color = deathFlashColor;
            }

            yield return new WaitForSeconds(respawnDelay);

            // 4. Safe respawn execution
            // Teleport to active checkpoint or level start
            transform.position = new Vector3(activeCheckpointPosition.x, activeCheckpointPosition.y, transform.position.z);

            // Reset velocity again at spawn
            if (rb != null)
            {
#if UNITY_6000_0_OR_NEWER
                rb.linearVelocity = Vector2.zero;
#else
                rb.velocity = Vector2.zero;
#endif
            }

            // Restore normal downward gravity
            if (gravityController != null)
            {
                gravityController.SetGravityState(GravityState.Normal, false);
            }

            // Restore visual color
            if (spriteRenderer != null)
            {
                spriteRenderer.color = originalSpriteColor;
            }

            // 5. Re-enable controllers
            if (playerController != null) playerController.enabled = true;
            if (gravityController != null) gravityController.enabled = true;

            isDead = false;
            currentHealth = maxHealth;
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
            Debug.Log("[PlayerHealth] Player safely respawned in Normal gravity.");
            OnPlayerRespawned?.Invoke();
        }
    }
}

