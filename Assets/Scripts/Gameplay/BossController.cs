using System;
using System.Collections;
using UnityEngine;
using GravitySwitch.Player;

namespace GravitySwitch.Gameplay
{
    public enum BossType
    {
        SecurityGuardian_L10,
        ReactorSentinel_L15,
        ExperimentX_L20,
        DefenseCore_L25,
        Nova07Overlord_L30
    }

    /// <summary>
    /// Controls the 5 major boss encounters (Levels 10, 15, 20, 25, and 30).
    /// Features configurable multi-phase health thresholds, clear visual attack telegraphs,
    /// exposed weak points, tactical gravity advantages, defeat animation, and automatic
    /// exit door / checkpoint unlocking upon defeat.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    [RequireComponent(typeof(HealthController))]
    public class BossController : MonoBehaviour
    {
        [Header("Boss Identity")]
        [SerializeField] private BossType bossType = BossType.SecurityGuardian_L10;
        [SerializeField] private string bossDisplayName = "SECURITY GUARDIAN";
        [SerializeField] private int totalPhases = 2;

        [Header("Combat & Telegraph Tuning")]
        [SerializeField] private float telegraphDuration = 0.65f;
        [SerializeField] private float baseAttackCooldown = 2.0f;
        [SerializeField] private float moveSpeed = 3.2f;
        [SerializeField] private Vector2 arenaOffsetA = new Vector2(-5.5f, 0f);
        [SerializeField] private Vector2 arenaOffsetB = new Vector2(5.5f, 0f);

        [Header("Linked Level Progression")]
        [SerializeField] private Checkpoint linkedCheckpointToActivate;
        [SerializeField] private ExitDoor linkedExitDoorToUnseal;

        private HealthController healthController;
        private SpriteRenderer spriteRenderer;
        private Transform playerTransform;
        private PlayerHealth playerHealth;

        private int currentPhase = 1;
        private bool isTelegraphing = false;
        private bool isDefeated = false;
        private float attackCooldownTimer = 1.5f;
        private Vector2 arenaOrigin;
        private Vector2 currentTargetPos;
        private bool movingToB = true;
        private Color baseColor = Color.white;

        public event Action<int> OnPhaseChanged;
        public event Action OnBossTelegraphStarted;
        public event Action OnBossAttackExecuted;
        public event Action<BossController> OnBossDefeated;

        public BossType Type { get => bossType; set => ConfigureBossArchetype(value); }
        public string BossDisplayName => bossDisplayName;
        public int CurrentPhase => currentPhase;
        public int TotalPhases => totalPhases;
        public bool IsTelegraphing => isTelegraphing;
        public bool IsDefeated => isDefeated;
        public HealthController Health => healthController;

        private void Awake()
        {
            arenaOrigin = transform.position;
            currentTargetPos = arenaOrigin + arenaOffsetB;

            healthController = GetComponent<HealthController>();
            if (healthController == null) healthController = gameObject.AddComponent<HealthController>();

            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            if (spriteRenderer != null) baseColor = spriteRenderer.color;

            EnsureWeakPointCollider();
            ConfigureBossArchetype(bossType);

            healthController.OnDamaged += HandleBossDamaged;
            healthController.OnDied += HandleBossDied;
        }

        private void Start()
        {
            LocatePlayer();
        }

        private void OnDestroy()
        {
            if (healthController != null)
            {
                healthController.OnDamaged -= HandleBossDamaged;
                healthController.OnDied -= HandleBossDied;
            }
        }

        private void EnsureWeakPointCollider()
        {
            if (transform.Find("WeakPoint") == null)
            {
                GameObject wp = new GameObject("WeakPoint");
                wp.transform.SetParent(transform, false);
                wp.transform.localPosition = new Vector3(0f, 0.75f, 0f);
                CircleCollider2D col = wp.AddComponent<CircleCollider2D>();
                col.radius = 0.55f;
                col.isTrigger = true;
            }
        }

        public void ConfigureBossArchetype(BossType type)
        {
            bossType = type;
            if (healthController == null) healthController = GetComponent<HealthController>();
            if (healthController != null)
            {
                healthController.OnDamaged -= HandleBossDamaged;
                healthController.OnDamaged += HandleBossDamaged;
                healthController.OnDied -= HandleBossDied;
                healthController.OnDied += HandleBossDied;
            }
            EnsureWeakPointCollider();

            switch (type)
            {
                case BossType.SecurityGuardian_L10:
                    bossDisplayName = "SECURITY GUARDIAN";
                    totalPhases = 2;
                    moveSpeed = 2.8f;
                    baseAttackCooldown = 2.1f;
                    if (healthController != null)
                    {
                        healthController.SetMaxHealth(120f);
                        healthController.HasFrontalShield = true;
                    }
                    break;

                case BossType.ReactorSentinel_L15:
                    bossDisplayName = "REACTOR SENTINEL";
                    totalPhases = 2;
                    moveSpeed = 3.2f;
                    baseAttackCooldown = 1.9f;
                    if (healthController != null)
                    {
                        healthController.SetMaxHealth(150f);
                        healthController.HasFrontalShield = false;
                    }
                    break;

                case BossType.ExperimentX_L20:
                    bossDisplayName = "EXPERIMENT X";
                    totalPhases = 2;
                    moveSpeed = 5.0f;
                    baseAttackCooldown = 1.7f;
                    if (healthController != null)
                    {
                        healthController.SetMaxHealth(165f);
                        healthController.HasFrontalShield = false;
                    }
                    break;

                case BossType.DefenseCore_L25:
                    bossDisplayName = "DEFENSE CORE";
                    totalPhases = 3;
                    moveSpeed = 0f; // Stationary core
                    baseAttackCooldown = 1.65f;
                    if (healthController != null)
                    {
                        healthController.SetMaxHealth(195f);
                        healthController.HasFrontalShield = false;
                    }
                    break;

                case BossType.Nova07Overlord_L30:
                    bossDisplayName = "NOVA-07 OVERLORD";
                    totalPhases = 3;
                    moveSpeed = 3.8f;
                    baseAttackCooldown = 1.5f;
                    if (healthController != null)
                    {
                        healthController.SetMaxHealth(240f);
                        healthController.HasFrontalShield = false;
                    }
                    break;
            }
        }

        public void LinkExitAndCheckpoint(Checkpoint cp, ExitDoor door)
        {
            linkedCheckpointToActivate = cp;
            linkedExitDoorToUnseal = door;
        }

        private void LocatePlayer()
        {
            if (playerTransform != null) return;
            GameObject pGo = GameObject.FindWithTag("Player");
            if (pGo != null)
            {
                playerTransform = pGo.transform;
                playerHealth = pGo.GetComponent<PlayerHealth>();
            }
        }

        private void Update()
        {
            if (isDefeated || (healthController != null && healthController.IsDead)) return;

            LocatePlayer();
            UpdateBossMovement(Time.deltaTime);

            if (!isTelegraphing)
            {
                attackCooldownTimer -= Time.deltaTime;
                if (attackCooldownTimer <= 0f)
                {
                    float phaseSpeedup = 1f - (currentPhase - 1) * 0.18f;
                    attackCooldownTimer = Mathf.Max(0.8f, baseAttackCooldown * phaseSpeedup);
                    if (gameObject.activeInHierarchy)
                    {
                        StartCoroutine(TelegraphAndAttackRoutine());
                    }
                }
            }
        }

        private void UpdateBossMovement(float deltaTime)
        {
            if (moveSpeed <= 0.01f) return;

            float effectiveSpeed = moveSpeed * (1f + (currentPhase - 1) * 0.22f);
            Vector2 pos = transform.position;
            Vector2 next = Vector2.MoveTowards(pos, currentTargetPos, effectiveSpeed * deltaTime);
            transform.position = next;

            if (Mathf.Abs(next.x - pos.x) > 0.001f && healthController != null)
            {
                Vector2 dir = (next.x > pos.x) ? Vector2.right : Vector2.left;
                healthController.FacingDirection = dir;
                if (spriteRenderer != null) spriteRenderer.flipX = (dir.x < 0f);
            }

            if (Vector2.Distance(next, currentTargetPos) <= 0.1f)
            {
                movingToB = !movingToB;
                Vector2 offset = movingToB ? arenaOffsetB : arenaOffsetA;

                // Experiment X and Overlord shift vertically between floor and ceiling in later phases
                if ((bossType == BossType.ExperimentX_L20 || bossType == BossType.Nova07Overlord_L30) && currentPhase >= 2)
                {
                    offset.y = movingToB ? 3.2f : -1.2f;
                }

                currentTargetPos = arenaOrigin + offset;
            }
        }

        private IEnumerator TelegraphAndAttackRoutine()
        {
            isTelegraphing = true;
            OnBossTelegraphStarted?.Invoke();

            // Clear amber warning telegraph flash before firing so attacks are fair and avoidable
            if (spriteRenderer != null)
            {
                spriteRenderer.color = new Color32(0xFF, 0xAD, 0x42, 0xFF);
            }

            yield return new WaitForSeconds(telegraphDuration);

            if (!isDefeated && (healthController == null || !healthController.IsDead))
            {
                if (spriteRenderer != null) spriteRenderer.color = baseColor;
                ExecuteBossAttackPattern();
            }

            isTelegraphing = false;
        }

        public void ExecuteBossAttackPattern()
        {
            OnBossAttackExecuted?.Invoke();
            Vector2 aimToPlayer = playerTransform != null
                ? ((Vector2)playerTransform.position - (Vector2)transform.position).normalized
                : Vector2.left;

            if (aimToPlayer.sqrMagnitude < 0.01f) aimToPlayer = Vector2.left;

            switch (bossType)
            {
                case BossType.SecurityGuardian_L10:
                    // Fires horizontal burst; flipping to ceiling dodges floor salvo
                    FireBossBolt(new Vector2(aimToPlayer.x >= 0f ? 1f : -1f, 0f), 11f);
                    if (currentPhase >= 2)
                    {
                        FireBossBolt(aimToPlayer, 12f);
                    }
                    break;

                case BossType.ReactorSentinel_L15:
                    // Twin spread bolts
                    FireBossBolt(RotateVec(aimToPlayer, -12f), 12f);
                    FireBossBolt(RotateVec(aimToPlayer, 12f), 12f);
                    if (currentPhase >= 2)
                    {
                        FireBossBolt(aimToPlayer, 13.5f);
                    }
                    break;

                case BossType.ExperimentX_L20:
                    // Fast 3-way fan that rewards wall/ceiling gravity switching
                    FireBossBolt(aimToPlayer, 14f);
                    FireBossBolt(RotateVec(aimToPlayer, 22f), 13f);
                    FireBossBolt(RotateVec(aimToPlayer, -22f), 13f);
                    break;

                case BossType.DefenseCore_L25:
                    // Radial cardinal cross or diagonal pattern based on phase (leaves safe lanes)
                    int spokes = currentPhase + 3;
                    float baseAngle = (currentPhase % 2 == 0) ? 45f : 0f;
                    for (int i = 0; i < spokes; i++)
                    {
                        float deg = baseAngle + i * (360f / spokes);
                        Vector2 dir = new Vector2(Mathf.Cos(deg * Mathf.Deg2Rad), Mathf.Sin(deg * Mathf.Deg2Rad));
                        FireBossBolt(dir, 10.5f);
                    }
                    break;

                case BossType.Nova07Overlord_L30:
                    // 3-phase escalating assault with safe gravity inversion gaps
                    FireBossBolt(aimToPlayer, 14f);
                    if (currentPhase >= 2)
                    {
                        FireBossBolt(RotateVec(aimToPlayer, 18f), 13f);
                        FireBossBolt(RotateVec(aimToPlayer, -18f), 13f);
                    }
                    if (currentPhase >= 3)
                    {
                        FireBossBolt(Vector2.up, 11f);
                        FireBossBolt(Vector2.down, 11f);
                    }
                    break;
            }
        }

        private Vector2 RotateVec(Vector2 v, float degrees)
        {
            float rad = degrees * Mathf.Deg2Rad;
            float cos = Mathf.Cos(rad);
            float sin = Mathf.Sin(rad);
            return new Vector2(v.x * cos - v.y * sin, v.x * sin + v.y * cos);
        }

        private EnergyProjectile FireBossBolt(Vector2 dir, float speed)
        {
            GameObject boltGo = new GameObject("Boss_EnergyBolt");
            boltGo.transform.position = transform.position + (Vector3)(dir.normalized * 0.9f);
            boltGo.transform.localScale = new Vector3(0.95f, 0.72f, 1f);
            CircleCollider2D col = boltGo.AddComponent<CircleCollider2D>();
            col.radius = 0.24f;
            col.isTrigger = true;

            EnergyProjectile proj = boltGo.AddComponent<EnergyProjectile>();
            proj.Initialize(dir, speed, 35f, false, gameObject, EnergyProjectile.EnemyOuterColor);
            Audio.AudioManager.Instance?.PlayHazardZap();
            return proj;
        }

        private void HandleBossDamaged(float current, float max)
        {
            float ratio = max > 0f ? (current / max) : 0f;
            int targetPhase = 1;

            if (totalPhases == 2)
            {
                if (ratio <= 0.50f) targetPhase = 2;
            }
            else if (totalPhases >= 3)
            {
                if (ratio <= 0.33f) targetPhase = 3;
                else if (ratio <= 0.66f) targetPhase = 2;
            }

            if (targetPhase > currentPhase)
            {
                currentPhase = targetPhase;
                OnPhaseChanged?.Invoke(currentPhase);
                Debug.Log($"[BossController] {bossDisplayName} entered PHASE {currentPhase}/{totalPhases}!");
            }
        }

        private void HandleBossDied()
        {
            if (isDefeated) return;
            isDefeated = true;

            Debug.Log($"[BossController] {bossDisplayName} DEFEATED! Unsealing sector exit!");
            Audio.AudioManager.Instance?.PlayMissionComplete();

            // Automatically activate linked checkpoint / unseal exit door
            if (linkedCheckpointToActivate != null && !linkedCheckpointToActivate.IsActivated)
            {
                linkedCheckpointToActivate.Activate(playerHealth);
            }
            else
            {
                Checkpoint anyCp = FindFirstObjectByType<Checkpoint>();
                if (anyCp != null && !anyCp.IsActivated)
                {
                    anyCp.Activate(playerHealth);
                }
            }

            if (linkedExitDoorToUnseal != null)
            {
                linkedExitDoorToUnseal.UpdateVisuals();
            }

            OnBossDefeated?.Invoke(this);
        }
    }
}
