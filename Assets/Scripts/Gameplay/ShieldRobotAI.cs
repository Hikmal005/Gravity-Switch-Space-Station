using UnityEngine;

namespace GravitySwitch.Gameplay
{
    /// <summary>
    /// SHIELD ROBOT: Armored unit protected from frontal attacks.
    /// Players must use gravity inversion (ceiling/walls) or flank behind its exposed weak point.
    /// </summary>
    public class ShieldRobotAI : EnemyBase
    {
        [SerializeField] private float turnCooldown = 0.85f;
        private float turnTimer = 0f;

        public ShieldRobotAI()
        {
            archetype = EnemyArchetype.ShieldRobot;
            moveSpeed = 1.8f;
            chaseSpeedMultiplier = 1.15f;
        }

        public void InitializeShieldRobot()
        {
            InitializeEnemy();
            healthController.SetMaxHealth(45f);
            healthController.HasFrontalShield = true;

            if (transform.Find("WeakPoint") == null)
            {
                GameObject wpGo = new GameObject("WeakPoint");
                wpGo.transform.SetParent(transform, false);
                wpGo.transform.localPosition = new Vector3(-0.45f, 0.1f, 0f);
                BoxCollider2D wpCol = wpGo.AddComponent<BoxCollider2D>();
                wpCol.size = new Vector2(0.45f, 0.85f);
                wpCol.isTrigger = true;
            }
        }

        protected override void Awake()
        {
            InitializeShieldRobot();
        }

        public override void EvaluateBrain(float deltaTime)
        {
            if (healthController == null || !healthController.HasFrontalShield)
            {
                InitializeShieldRobot();
            }
            base.EvaluateBrain(deltaTime);
        }

        protected override void Update()
        {
            if (turnTimer > 0f) turnTimer -= Time.deltaTime;
            base.Update();

            // Keep WeakPoint positioned on the rear side opposite to facingDir
            Transform wp = transform.Find("WeakPoint");
            if (wp != null)
            {
                float rearX = facingDir.x >= 0f ? -0.45f : 0.45f;
                wp.localPosition = new Vector3(rearX, 0.1f, 0f);
            }
        }

        protected override void ExecuteAlertState(float deltaTime)
        {
            if (playerTransform == null)
            {
                ExecutePatrolState(deltaTime);
                return;
            }

            float dx = playerTransform.position.x - transform.position.x;
            // Delayed turning gives the player a tactical window to flank or shoot from ceiling/rear
            if (Mathf.Abs(dx) > 0.4f && turnTimer <= 0f)
            {
                Vector2 desiredFacing = dx > 0f ? Vector2.right : Vector2.left;
                if (desiredFacing != facingDir)
                {
                    turnTimer = turnCooldown;
                    UpdateFacing(desiredFacing);
                }
            }

            Vector2 currentPos = transform.position;
            Vector2 targetPos = new Vector2(playerTransform.position.x, currentPos.y);
            transform.position = Vector2.MoveTowards(currentPos, targetPos, moveSpeed * deltaTime);
        }
    }
}
