using UnityEngine;

namespace GravitySwitch.Gameplay
{
    /// <summary>
    /// Smoothly oscillates a hazard (Laser barrier, spike trap, platform) between two points.
    /// Provides dynamic moving obstacles for advanced levels.
    /// </summary>
    public class MovingHazard : MonoBehaviour
    {
        [Header("Movement Path")]
        [Tooltip("Relative offset from starting position to destination.")]
        [SerializeField] private Vector2 moveOffset = new Vector2(0f, 3f);

        [Tooltip("Speed of oscillation in units/second.")]
        [SerializeField] private float speed = 2.5f;

        [Tooltip("Delay in seconds when reaching each end.")]
        [SerializeField] private float pauseAtEnds = 0.2f;

        [Tooltip("Start phase offset (0 to 1) for staggered movement timing.")]
        [SerializeField] private float phaseOffset = 0f;

        private Vector2 startPos;
        private Vector2 targetPos;
        private float travelDistance;

        public Vector2 MoveOffset { get => moveOffset; set => moveOffset = value; }
        public float Speed { get => speed; set => speed = value; }
        public float PauseAtEnds { get => pauseAtEnds; set => pauseAtEnds = value; }
        public float PhaseOffset { get => phaseOffset; set => phaseOffset = value; }

        private void Start()
        {
            startPos = transform.position;
            targetPos = startPos + moveOffset;
            travelDistance = moveOffset.magnitude;
        }

        private void Update()
        {
            if (travelDistance <= 0.001f || speed <= 0f) return;

            // Smooth ping-pong cycle with ease in/out
            float duration = (travelDistance / speed) + pauseAtEnds;
            float totalCycle = duration * 2f;
            float time = (Time.time + phaseOffset * totalCycle) % totalCycle;

            float t;
            if (time < duration)
            {
                // Moving from start to target
                float activeTime = Mathf.Max(0f, time - pauseAtEnds * 0.5f);
                float moveDuration = travelDistance / speed;
                t = Mathf.Clamp01(activeTime / moveDuration);
            }
            else
            {
                // Moving from target back to start
                float returnTime = time - duration;
                float activeTime = Mathf.Max(0f, returnTime - pauseAtEnds * 0.5f);
                float moveDuration = travelDistance / speed;
                t = 1f - Mathf.Clamp01(activeTime / moveDuration);
            }

            // Smooth step interpolation for organic fluid mechanical movement
            float smoothT = Mathf.SmoothStep(0f, 1f, t);
            transform.position = Vector2.Lerp(startPos, targetPos, smoothT);
        }

        private void OnDrawGizmosSelected()
        {
            Vector2 origin = Application.isPlaying ? startPos : (Vector2)transform.position;
            Gizmos.color = Color.red;
            Gizmos.DrawLine(origin, origin + moveOffset);
            Gizmos.DrawWireSphere(origin + moveOffset, 0.2f);
        }
    }
}

