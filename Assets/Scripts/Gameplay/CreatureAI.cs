using UnityEngine;

namespace GravitySwitch.Gameplay
{
    /// <summary>
    /// Handles both EXPERIMENTAL CREATURE (fast chaser using contact attacks) and
    /// CAMOUFLAGE ENEMY (cloaked stalker that becomes visible when approaching or attacking).
    /// </summary>
    public class CreatureAI : EnemyBase
    {
        [Header("Creature / Camouflage Settings")]
        [SerializeField] private bool isCamouflagedVariant = false;
        [SerializeField] private float stealthedAlpha = 0.12f;
        [SerializeField] private float revealedAlpha = 1.0f;

        private float currentAlpha = 1.0f;

        public bool IsCamouflagedVariant
        {
            get => isCamouflagedVariant;
            set
            {
                isCamouflagedVariant = value;
                archetype = value ? EnemyArchetype.CamouflageEnemy : EnemyArchetype.ExperimentalCreature;
            }
        }

        public float CurrentVisibilityAlpha => currentAlpha;

        protected override void Awake()
        {
            archetype = isCamouflagedVariant ? EnemyArchetype.CamouflageEnemy : EnemyArchetype.ExperimentalCreature;
            moveSpeed = isCamouflagedVariant ? 3.2f : 4.4f;
            chaseSpeedMultiplier = 1.65f;
            detectionRadius = 8.5f;
            attackRadius = 3.2f;
            base.Awake();
            healthController.SetMaxHealth(isCamouflagedVariant ? 25f : 30f);

            if (isCamouflagedVariant)
            {
                SetAlpha(stealthedAlpha);
            }
        }

        public override void EvaluateBrain(float deltaTime)
        {
            base.EvaluateBrain(deltaTime);

            if (isCamouflagedVariant)
            {
                bool shouldReveal = (currentState == EnemyState.Alert || currentState == EnemyState.Attack || currentState == EnemyState.Damaged);
                float targetAlpha = shouldReveal ? revealedAlpha : stealthedAlpha;
                SetAlpha(Mathf.MoveTowards(currentAlpha, targetAlpha, deltaTime * 3.5f));
            }
        }

        protected override void ExecuteAlertState(float deltaTime)
        {
            if (playerTransform == null)
            {
                ExecutePatrolState(deltaTime);
                return;
            }

            Vector2 currentPos = transform.position;
            float dx = playerTransform.position.x - currentPos.x;
            if (Mathf.Abs(dx) > 0.05f)
            {
                UpdateFacing(dx > 0f ? Vector2.right : Vector2.left);
            }

            Vector2 targetPos = new Vector2(playerTransform.position.x, currentPos.y);
            transform.position = Vector2.MoveTowards(currentPos, targetPos, moveSpeed * chaseSpeedMultiplier * deltaTime);
        }

        protected override void ExecuteAttackState(float deltaTime)
        {
            // High-speed lunge toward player
            if (playerTransform == null) return;
            Vector2 currentPos = transform.position;
            Vector2 targetPos = new Vector2(playerTransform.position.x, currentPos.y);
            transform.position = Vector2.MoveTowards(currentPos, targetPos, moveSpeed * (chaseSpeedMultiplier * 1.25f) * deltaTime);
        }

        private void SetAlpha(float a)
        {
            currentAlpha = a;
            if (spriteRenderer != null)
            {
                Color c = spriteRenderer.color;
                c.a = a;
                spriteRenderer.color = c;
            }
        }
    }
}
