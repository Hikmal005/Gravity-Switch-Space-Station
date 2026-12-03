using UnityEngine;

namespace GravitySwitch.Gameplay
{
    /// <summary>
    /// PATROL ROBOT: Walks between patrol points, detects the player, increases pace when alerted,
    /// and deals contact damage.
    /// </summary>
    public class PatrolRobotAI : EnemyBase
    {
        public PatrolRobotAI()
        {
            archetype = EnemyArchetype.PatrolRobot;
        }

        protected override void Awake()
        {
            archetype = EnemyArchetype.PatrolRobot;
            base.Awake();
            healthController.SetMaxHealth(30f);
        }

        protected override void ExecuteAlertState(float deltaTime)
        {
            if (playerTransform == null)
            {
                ExecutePatrolState(deltaTime);
                return;
            }

            // Move horizontally toward player within patrol corridor bounds
            float minX = spawnOrigin.x + Mathf.Min(patrolOffsetA.x, patrolOffsetB.x) - 1.5f;
            float maxX = spawnOrigin.x + Mathf.Max(patrolOffsetA.x, patrolOffsetB.x) + 1.5f;
            float targetX = Mathf.Clamp(playerTransform.position.x, minX, maxX);

            Vector2 currentPos = transform.position;
            Vector2 targetPos = new Vector2(targetX, currentPos.y);
            Vector2 nextPos = Vector2.MoveTowards(currentPos, targetPos, moveSpeed * chaseSpeedMultiplier * deltaTime);

            float dx = playerTransform.position.x - currentPos.x;
            if (Mathf.Abs(dx) > 0.05f)
            {
                UpdateFacing(dx > 0f ? Vector2.right : Vector2.left);
            }

            transform.position = nextPos;
        }
    }
}
