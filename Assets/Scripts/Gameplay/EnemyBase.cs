using System;
using UnityEngine;
using GravitySwitch.Player;

namespace GravitySwitch.Gameplay
{
    public enum EnemyState
    {
        Idle,
        Patrol,
        Alert,
        Attack,
        Damaged,
        Dead
    }

    public enum EnemyArchetype
    {
        PatrolRobot,
        SecurityDrone,
        AutoTurret,
        ShieldRobot,
        ExperimentalCreature,
        CamouflageEnemy
    }

    /// <summary>
    /// Base enemy state machine (Idle, Patrol, Alert, Attack, Damaged, Dead) with
    /// physics-safe movement, player range detection, contact damage, projectile firing,
    /// and integration with HealthController.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    [RequireComponent(typeof(HealthController))]
    public class EnemyBase : MonoBehaviour
    {
        [Header("Archetype & State")]
        [SerializeField] protected EnemyArchetype archetype = EnemyArchetype.PatrolRobot;
        [SerializeField] protected EnemyState currentState = EnemyState.Patrol;

        [Header("Locomotion & Patrol")]
        [SerializeField] protected float moveSpeed = 2.4f;
        [SerializeField] protected float chaseSpeedMultiplier = 1.45f;
        [SerializeField] protected Vector2 patrolOffsetA = new Vector2(-3.0f, 0f);
        [SerializeField] protected Vector2 patrolOffsetB = new Vector2(3.0f, 0f);

        [Header("Detection & Combat")]
        [SerializeField] protected float detectionRadius = 7.5f;
        [SerializeField] protected float attackRadius = 5.5f;
        [SerializeField] protected float contactDamage = 100f;
        [SerializeField] protected float attackInterval = 1.4f;
        [SerializeField] protected float projectileSpeed = 11f;

        protected HealthController healthController;
        protected SpriteRenderer spriteRenderer;
        protected Transform playerTransform;
        protected PlayerHealth playerHealth;

        protected Vector2 spawnOrigin;
        protected Vector2 targetPatrolPoint;
        protected bool movingToB = true;
        protected float attackTimer = 0f;
        protected float damagedStateTimer = 0f;
        protected Vector2 facingDir = Vector2.right;

        public EnemyState CurrentState => currentState;
        public EnemyArchetype Archetype => archetype;
        public HealthController Health => healthController;
        public Vector2 FacingDirection => facingDir;

        public void InitializeEnemy()
        {
            spawnOrigin = transform.position;
            targetPatrolPoint = spawnOrigin + patrolOffsetB;

            if (healthController == null)
            {
                healthController = GetComponent<HealthController>();
                if (healthController == null) healthController = gameObject.AddComponent<HealthController>();
            }

            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            }

            healthController.OnDamaged -= HandleDamaged;
            healthController.OnDamaged += HandleDamaged;
            healthController.OnDied -= HandleDied;
            healthController.OnDied += HandleDied;
        }

        protected virtual void Awake()
        {
            InitializeEnemy();
        }

        protected virtual void Start()
        {
            LocatePlayer();
        }

        protected virtual void OnDestroy()
        {
            if (healthController != null)
            {
                healthController.OnDamaged -= HandleDamaged;
                healthController.OnDied -= HandleDied;
            }
        }

        public void ConfigurePatrolBounds(Vector2 offsetA, Vector2 offsetB, float speed = 2.4f)
        {
            spawnOrigin = transform.position;
            patrolOffsetA = offsetA;
            patrolOffsetB = offsetB;
            moveSpeed = speed;
            targetPatrolPoint = spawnOrigin + patrolOffsetB;
            movingToB = true;
        }

        public void SetPlayerTarget(Transform player)
        {
            playerTransform = player;
            if (player != null)
            {
                playerHealth = player.GetComponent<PlayerHealth>();
            }
        }

        protected void LocatePlayer()
        {
            if (playerTransform != null) return;
            GameObject playerGo = GameObject.FindWithTag("Player");
            if (playerGo == null)
            {
                PlayerController pc = FindFirstObjectByType<PlayerController>();
                if (pc != null) playerGo = pc.gameObject;
            }
            if (playerGo != null)
            {
                playerTransform = playerGo.transform;
                playerHealth = playerGo.GetComponent<PlayerHealth>();
            }
        }

        protected virtual void Update()
        {
            if (currentState == EnemyState.Dead || (healthController != null && healthController.IsDead))
            {
                currentState = EnemyState.Dead;
                return;
            }

            LocatePlayer();

            if (attackTimer > 0f) attackTimer -= Time.deltaTime;

            if (currentState == EnemyState.Damaged)
            {
                damagedStateTimer -= Time.deltaTime;
                if (damagedStateTimer <= 0f)
                {
                    currentState = EnemyState.Alert;
                }
                return;
            }

            EvaluateBrain(Time.deltaTime);
        }

        public virtual void EvaluateBrain(float deltaTime)
        {
            if (healthController == null) InitializeEnemy();
            float distToPlayer = GetDistanceToPlayer();
            bool playerAlive = playerTransform != null && (playerHealth == null || !playerHealth.IsDead);

            if (playerAlive && distToPlayer <= attackRadius)
            {
                currentState = EnemyState.Attack;
                ExecuteAttackState(deltaTime);
            }
            else if (playerAlive && distToPlayer <= detectionRadius)
            {
                currentState = EnemyState.Alert;
                ExecuteAlertState(deltaTime);
            }
            else
            {
                currentState = (moveSpeed > 0.01f) ? EnemyState.Patrol : EnemyState.Idle;
                ExecutePatrolState(deltaTime);
            }
        }

        protected virtual void ExecutePatrolState(float deltaTime)
        {
            if (moveSpeed <= 0.01f) return;

            Vector2 currentPos = transform.position;
            Vector2 nextPos = Vector2.MoveTowards(currentPos, targetPatrolPoint, moveSpeed * deltaTime);
            Vector2 delta = nextPos - currentPos;

            if (Mathf.Abs(delta.x) > 0.0001f)
            {
                UpdateFacing(delta.x > 0f ? Vector2.right : Vector2.left);
            }

            transform.position = nextPos;

            if (Vector2.Distance(nextPos, targetPatrolPoint) <= 0.08f)
            {
                movingToB = !movingToB;
                targetPatrolPoint = spawnOrigin + (movingToB ? patrolOffsetB : patrolOffsetA);
            }
        }

        protected virtual void ExecuteAlertState(float deltaTime)
        {
            if (playerTransform == null) return;
            Vector2 dir = ((Vector2)playerTransform.position - (Vector2)transform.position).normalized;
            if (Mathf.Abs(dir.x) > 0.01f)
            {
                UpdateFacing(dir.x > 0f ? Vector2.right : Vector2.left);
            }
            ExecutePatrolState(deltaTime);
        }

        protected virtual void ExecuteAttackState(float deltaTime)
        {
            ExecuteAlertState(deltaTime);
        }

        protected void UpdateFacing(Vector2 newFacing)
        {
            facingDir = newFacing.normalized;
            if (healthController != null)
            {
                healthController.FacingDirection = facingDir;
            }
            if (spriteRenderer != null)
            {
                spriteRenderer.flipX = (facingDir.x < 0f);
            }
        }

        protected float GetDistanceToPlayer()
        {
            if (playerTransform == null) return float.MaxValue;
            return Vector2.Distance(transform.position, playerTransform.position);
        }

        protected EnergyProjectile FireEnemyProjectile(Vector2 direction)
        {
            if (direction.sqrMagnitude < 0.001f) direction = facingDir;
            direction.Normalize();

            GameObject projGo = new GameObject("Enemy_EnergyProjectile");
            projGo.transform.position = transform.position + (Vector3)(direction * 0.58f);
            // Elongated plasma bolt visual scale (0.85 x 0.65) while keeping gameplay collider radius 0.20f
            projGo.transform.localScale = new Vector3(0.85f, 0.65f, 1f);
            CircleCollider2D col = projGo.AddComponent<CircleCollider2D>();
            col.radius = 0.20f;
            col.isTrigger = true;

            EnergyProjectile proj = projGo.AddComponent<EnergyProjectile>();
            proj.Initialize(direction, projectileSpeed, contactDamage, false, gameObject, EnergyProjectile.EnemyOuterColor);
            Audio.AudioManager.Instance?.PlayHazardZap();
            return proj;
        }

        protected virtual void HandleDamaged(float current, float max)
        {
            if (current > 0f)
            {
                currentState = EnemyState.Damaged;
                damagedStateTimer = 0.08f;
            }
        }

        protected virtual void HandleDied()
        {
            currentState = EnemyState.Dead;
        }

        protected virtual void OnTriggerEnter2D(Collider2D other)
        {
            HandleContactDamage(other.gameObject);
        }

        protected virtual void OnCollisionEnter2D(Collision2D collision)
        {
            HandleContactDamage(collision.gameObject);
        }

        protected void HandleContactDamage(GameObject target)
        {
            if (currentState == EnemyState.Dead || contactDamage <= 0f) return;

            PlayerHealth ph = target.GetComponent<PlayerHealth>();
            if (ph == null) ph = target.GetComponentInParent<PlayerHealth>();

            if (ph != null && !ph.IsDead)
            {
                ph.TakeDamage(contactDamage);
            }
        }
    }
}
