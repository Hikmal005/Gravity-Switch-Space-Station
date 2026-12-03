using UnityEngine;

namespace GravitySwitch.Gameplay
{
    /// <summary>
    /// AUTO TURRET: Stationary defense enemy that detects the player within range and fires
    /// aimed energy projectiles at regular intervals.
    /// </summary>
    public class TurretAI : EnemyBase
    {
        public TurretAI()
        {
            archetype = EnemyArchetype.AutoTurret;
            moveSpeed = 0f;
            detectionRadius = 11.0f;
            attackRadius = 10.0f;
            attackInterval = 1.35f;
            projectileSpeed = 12.5f;
            currentState = EnemyState.Idle;
        }

        protected override void Awake()
        {
            archetype = EnemyArchetype.AutoTurret;
            moveSpeed = 0f;
            detectionRadius = 11.0f;
            attackRadius = 10.0f;
            attackInterval = 1.35f;
            projectileSpeed = 12.5f;
            base.Awake();
            healthController.SetMaxHealth(35f);
            currentState = EnemyState.Idle;
        }

        protected override void ExecutePatrolState(float deltaTime)
        {
            // Turret is stationary
            currentState = EnemyState.Idle;
        }

        protected override void ExecuteAlertState(float deltaTime)
        {
            if (playerTransform == null) return;
            Vector2 dir = ((Vector2)playerTransform.position - (Vector2)transform.position).normalized;
            if (Mathf.Abs(dir.x) > 0.01f)
            {
                UpdateFacing(dir.x > 0f ? Vector2.right : Vector2.left);
            }
        }

        protected override void ExecuteAttackState(float deltaTime)
        {
            ExecuteAlertState(deltaTime);

            if (playerTransform != null && attackTimer <= 0f)
            {
                attackTimer = attackInterval;
                Vector2 aimDir = ((Vector2)playerTransform.position - (Vector2)transform.position).normalized;
                FireEnemyProjectile(aimDir);
            }
        }
    }
}
