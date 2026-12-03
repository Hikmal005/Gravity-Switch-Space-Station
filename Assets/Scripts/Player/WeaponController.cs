using System;
using UnityEngine;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif
using GravitySwitch.Gameplay;

namespace GravitySwitch.Player
{
    /// <summary>
    /// Energy Blaster combat controller for the astronaut.
    /// Aims toward the mouse cursor (or facing direction fallback), fires EnergyProjectile bolts
    /// on Left Mouse Button, and enforces weapon unlocking starting in Level 5.
    /// </summary>
    public class WeaponController : MonoBehaviour
    {
        [Header("Weapon Configuration")]
        [SerializeField] private bool isUnlocked = false;
        [SerializeField] private float projectileDamage = 15f;
        [SerializeField] private float fireCooldown = 0.24f;
        [SerializeField] private float projectileSpeed = 20f;
        [SerializeField] private GameObject projectilePrefab;
        [SerializeField] private Transform firePoint;

        private float cooldownTimer = 0f;
        private SpriteRenderer playerSpriteRenderer;
        private PlayerHealth playerHealth;

        public event Action OnWeaponUnlocked;
        public event Action<EnergyProjectile> OnWeaponFired;

        public bool IsUnlocked => isUnlocked;
        public float ProjectileDamage { get => projectileDamage; set => projectileDamage = value; }
        public float FireCooldown { get => fireCooldown; set => fireCooldown = value; }
        public bool CanFire => isUnlocked && cooldownTimer <= 0f && (playerHealth == null || !playerHealth.IsDead);

        private void Awake()
        {
            playerSpriteRenderer = GetComponentInChildren<SpriteRenderer>();
            playerHealth = GetComponent<PlayerHealth>();
        }

        private void Start()
        {
            int levelNum = LevelProgressManager.GetLevelIndexFromSceneName(SceneManager.GetActiveScene().name);
            if (levelNum > 5)
            {
                // Automatically unlocked in Levels 6..30
                isUnlocked = true;
            }
            else if (levelNum >= 1 && levelNum < 5)
            {
                // Strictly locked in Levels 1..4
                isUnlocked = false;
            }
            else if (levelNum == 5)
            {
                // In Level 5, starts locked until picked up at the Energy Blaster pedestal (or if already unlocked)
                isUnlocked = LevelProgressManager.IsWeaponUnlockedForLevel(5);
            }
        }

        private void Update()
        {
            if (cooldownTimer > 0f)
            {
                cooldownTimer -= Time.deltaTime;
                if (cooldownTimer < 0f) cooldownTimer = 0f;
            }

            if (!isUnlocked) return;
            if (UI.UIManager.Instance != null && UI.UIManager.Instance.IsPaused) return;
            if (playerHealth != null && playerHealth.IsDead) return;

            bool firePressed = false;
#if ENABLE_INPUT_SYSTEM
            Mouse mouse = Mouse.current;
            if (mouse != null && mouse.leftButton.isPressed)
            {
                firePressed = true;
            }
            Keyboard kb = Keyboard.current;
            if (kb != null && kb.fKey.wasPressedThisFrame)
            {
                firePressed = true;
            }
#else
            if (Input.GetMouseButton(0) || Input.GetKeyDown(KeyCode.F))
            {
                firePressed = true;
            }
#endif
            if (firePressed && CanFire)
            {
                Vector2 aimDir = GetAimDirection();
                Fire(aimDir);
            }
        }

        public void UnlockWeapon()
        {
            isUnlocked = true;
            LevelProgressManager.UnlockBlasterWeapon();
            Audio.AudioManager.Instance?.PlayCheckpoint();
            OnWeaponUnlocked?.Invoke();
            Debug.Log("[WeaponController] Energy Blaster UNLOCKED!");
        }

        public void SetUnlockedState(bool unlocked)
        {
            isUnlocked = unlocked;
        }

        public Vector2 GetAimDirection()
        {
            Camera cam = Camera.main;
            if (cam != null)
            {
                Vector3 mouseScreenPos = Vector3.zero;
#if ENABLE_INPUT_SYSTEM
                if (Mouse.current != null)
                {
                    mouseScreenPos = Mouse.current.position.ReadValue();
                }
#else
                mouseScreenPos = Input.mousePosition;
#endif
                mouseScreenPos.z = Mathf.Abs(cam.transform.position.z - transform.position.z);
                Vector3 worldMouse = cam.ScreenToWorldPoint(mouseScreenPos);
                Vector2 diff = (Vector2)(worldMouse - transform.position);
                if (diff.sqrMagnitude > 0.01f)
                {
                    return diff.normalized;
                }
            }

            bool facingLeft = playerSpriteRenderer != null && playerSpriteRenderer.flipX;
            return facingLeft ? Vector2.left : Vector2.right;
        }

        public EnergyProjectile Fire(Vector2 aimDirection)
        {
            if (!CanFire) return null;

            cooldownTimer = fireCooldown;
            if (aimDirection.sqrMagnitude < 0.001f) aimDirection = Vector2.right;
            aimDirection.Normalize();

            Vector3 spawnPos = firePoint != null
                ? firePoint.position
                : transform.position + (Vector3)(aimDirection * 0.65f);

            GameObject projGo;
            if (projectilePrefab != null)
            {
                projGo = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);
            }
            else
            {
                projGo = new GameObject("Player_EnergyProjectile");
                projGo.transform.position = spawnPos;
                projGo.transform.localScale = new Vector3(0.80f, 0.60f, 1f);
                CircleCollider2D col = projGo.AddComponent<CircleCollider2D>();
                col.radius = 0.22f;
                col.isTrigger = true;
                projGo.AddComponent<EnergyProjectile>();
            }

            EnergyProjectile proj = projGo.GetComponent<EnergyProjectile>();
            if (proj == null) proj = projGo.AddComponent<EnergyProjectile>();

            proj.Initialize(aimDirection, projectileSpeed, projectileDamage, true, gameObject, new Color32(0x00, 0xD9, 0xFF, 0xFF));
            Audio.AudioManager.Instance?.PlayUIClick();
            OnWeaponFired?.Invoke(proj);
            return proj;
        }
    }
}
