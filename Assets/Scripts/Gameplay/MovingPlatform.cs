using UnityEngine;

namespace GravitySwitch.Gameplay
{
    /// <summary>
    /// Moving Platform that smoothly transports the player between waypoints.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class MovingPlatform : MonoBehaviour
    {
        [SerializeField] private Vector2 moveOffset = new Vector2(4.0f, 0f);
        [SerializeField] private float speed = 2.2f;
        [SerializeField] private float phaseOffset = 0f;

        private Vector2 startPos;
        private Vector2 lastPos;

        public Vector2 MoveOffset { get => moveOffset; set => moveOffset = value; }
        public float Speed { get => speed; set => speed = value; }

        private void Awake()
        {
            startPos = transform.position;
            lastPos = startPos;
        }

        private void FixedUpdate()
        {
            float dist = moveOffset.magnitude;
            if (dist < 0.01f) return;

            float t = Mathf.PingPong((Time.time + phaseOffset) * speed / dist, 1f);
            float smoothT = t * t * (3f - 2f * t);
            Vector2 nextPos = Vector2.Lerp(startPos, startPos + moveOffset, smoothT);
            transform.position = nextPos;
            lastPos = nextPos;
        }
    }
}
