using UnityEngine;

namespace GravitySwitch.Gameplay
{
    /// <summary>
    /// Smooth orthographic camera follow script for 2D side-view platformers.
    /// Clamps position within configurable room boundaries.
    /// </summary>
    public class CameraFollow : MonoBehaviour
    {
        [Header("Target Tracking")]
        [Tooltip("Transform to track. If unassigned, automatically finds Player.")]
        [SerializeField] private Transform target;

        [Tooltip("Smoothing time for camera motion damping.")]
        [SerializeField] private float smoothTime = 0.15f;

        [Tooltip("Target offset relative to player.")]
        [SerializeField] private Vector2 targetOffset = new Vector2(0f, 0.5f);

        [Header("Camera Bounds")]
        [Tooltip("Enable clamping camera within scene boundaries.")]
        [SerializeField] private bool useBounds = true;

        [SerializeField] private Vector2 minBounds = new Vector2(-15f, 0f);
        [SerializeField] private Vector2 maxBounds = new Vector2(15f, 10f);

        private Vector3 velocity = Vector3.zero;
        private Camera cam;
        private float baseOrthoSize = 6.0f;
        private float pulseOffset = 0f;
        private float pulseVelocity = 0f;

        public void SetTarget(Transform newTarget) => target = newTarget;

        public void TriggerGravityScreenPulse(float amplitude = -0.16f)
        {
            pulseOffset = amplitude;
        }
        public void SetBounds(Vector2 min, Vector2 max)
        {
            minBounds = min;
            maxBounds = max;
            useBounds = true;
        }

        private void Awake()
        {
            cam = GetComponent<Camera>();
            if (cam != null)
            {
                baseOrthoSize = cam.orthographicSize;
            }
        }

        private void Start()
        {
            if (target == null)
            {
                GameObject player = GameObject.FindWithTag("Player");
                if (player == null)
                {
                    Player.PlayerController pc = FindFirstObjectByType<Player.PlayerController>();
                    if (pc != null) player = pc.gameObject;
                }

                if (player != null)
                {
                    target = player.transform;
                }
            }

            if (target != null)
            {
                Vector3 initialPos = new Vector3(target.position.x + targetOffset.x, target.position.y + targetOffset.y, transform.position.z);
                if (useBounds)
                {
                    initialPos.x = Mathf.Clamp(initialPos.x, minBounds.x, maxBounds.x);
                    initialPos.y = Mathf.Clamp(initialPos.y, minBounds.y, maxBounds.y);
                }
                transform.position = initialPos;
            }
        }

        private void LateUpdate()
        {
            if (target == null) return;

            Vector3 targetPosition = new Vector3(
                target.position.x + targetOffset.x,
                target.position.y + targetOffset.y,
                transform.position.z
            );

            if (useBounds)
            {
                targetPosition.x = Mathf.Clamp(targetPosition.x, minBounds.x, maxBounds.x);
                targetPosition.y = Mathf.Clamp(targetPosition.y, minBounds.y, maxBounds.y);
            }

            transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);

            if (cam != null && cam.orthographic)
            {
                pulseOffset = Mathf.SmoothDamp(pulseOffset, 0f, ref pulseVelocity, 0.14f);
                cam.orthographicSize = baseOrthoSize + pulseOffset;
            }
        }
    }
}

