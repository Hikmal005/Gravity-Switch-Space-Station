using System;
using UnityEngine;

namespace GravitySwitch.Gameplay
{
    /// <summary>
    /// Reusable health & damage handling component for enemies, destructible targets, and bosses.
    /// Supports configurable hit points, frontal/directional shield protection, weak point multipliers,
    /// damage flash feedback, and death events.
    /// </summary>
    public class HealthController : MonoBehaviour
    {
        [Header("Health Configuration")]
        [SerializeField] private float maxHealth = 30f;
        [SerializeField] private bool destroyOnDeath = true;
        [SerializeField] private float destroyDelay = 0.25f;

        [Header("Shield & Weak Point Rules")]
        [Tooltip("If true, blocks attacks coming from the entity's facing direction unless hitting weak point.")]
        [SerializeField] private bool hasFrontalShield = false;
        [SerializeField] private float weakPointMultiplier = 2.0f;

        [Header("Visual Feedback")]
        [SerializeField] private SpriteRenderer targetRenderer;
        [SerializeField] private Color damageFlashColor = Color.white;

        private float currentHealth = -1f;
        private bool isDead = false;
        private Color baseColor = Color.white;
        private float flashTimer = 0f;
        private Vector2 facingDirection = Vector2.right;

        public event Action<float, float> OnDamaged;
        public event Action OnBlocked;
        public event Action OnDied;

        public float CurrentHealth
        {
            get
            {
                if (currentHealth < 0f && !isDead) currentHealth = maxHealth;
                return currentHealth;
            }
        }
        public float MaxHealth => maxHealth;
        public float HealthRatio => maxHealth > 0f ? Mathf.Clamp01(CurrentHealth / maxHealth) : 0f;
        public bool IsDead => isDead;
        public bool HasFrontalShield { get => hasFrontalShield; set => hasFrontalShield = value; }
        public Vector2 FacingDirection { get => facingDirection; set => facingDirection = value.sqrMagnitude > 0.001f ? value.normalized : Vector2.right; }

        private void Awake()
        {
            currentHealth = maxHealth;
            if (targetRenderer == null)
            {
                targetRenderer = GetComponentInChildren<SpriteRenderer>();
            }
            if (targetRenderer != null)
            {
                baseColor = targetRenderer.color;
            }
        }

        public void SetMaxHealth(float newMax, bool healToFull = true)
        {
            maxHealth = Mathf.Max(1f, newMax);
            if (healToFull) currentHealth = maxHealth;
        }

        private void Update()
        {
            if (flashTimer > 0f)
            {
                flashTimer -= Time.deltaTime;
                if (flashTimer <= 0f && targetRenderer != null && !isDead)
                {
                    targetRenderer.color = baseColor;
                }
            }
        }

        /// <summary>
        /// Applies damage to this entity, checking frontal shield directionality if enabled.
        /// Returns true if damage was dealt, false if blocked or already dead.
        /// </summary>
        public bool ApplyDamage(float damageAmount, Vector2 hitOrigin, bool hitWeakPoint = false)
        {
            if (isDead || damageAmount <= 0f) return false;

            if (hasFrontalShield && !hitWeakPoint)
            {
                Vector2 dirToAttacker = (hitOrigin - (Vector2)transform.position).normalized;
                // If attacker is in front of the shield robot (dot > 0.15f), block frontal attack!
                if (Vector2.Dot(dirToAttacker, facingDirection) > 0.15f)
                {
                    Audio.AudioManager.Instance?.PlayUIDenied();
                    OnBlocked?.Invoke();
                    return false;
                }
            }

            if (currentHealth < 0f) currentHealth = maxHealth;
            float finalDamage = hitWeakPoint ? (damageAmount * weakPointMultiplier) : damageAmount;
            currentHealth = Mathf.Max(0f, currentHealth - finalDamage);

            if (targetRenderer != null)
            {
                targetRenderer.color = damageFlashColor;
                flashTimer = 0.10f;
            }

            OnDamaged?.Invoke(currentHealth, maxHealth);

            if (currentHealth <= 0f)
            {
                Kill();
            }
            return true;
        }

        public void Kill()
        {
            if (isDead) return;
            isDead = true;
            currentHealth = 0f;

            Audio.AudioManager.Instance?.PlayHazardZap();
            OnDied?.Invoke();

            if (destroyOnDeath)
            {
                if (Application.isPlaying)
                {
                    Destroy(gameObject, destroyDelay);
                }
            }
        }
    }
}
