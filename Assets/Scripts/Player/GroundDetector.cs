using UnityEngine;

namespace GravitySwitch.Player
{
    /// <summary>
    /// Detects walkable ground/ceiling surfaces for the player.
    /// Modular surface detection supporting layer masks, platform edges, and inverted gravity states.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class GroundDetector : MonoBehaviour
    {
        [Header("Detection Settings")]
        [Tooltip("Layer mask specifying what surfaces count as walkable ground/ceiling.")]
        [SerializeField] private LayerMask groundLayer = ~0;

        [Tooltip("Distance outside the collider boundary to probe for surface.")]
        [SerializeField] private float checkDistance = 0.20f;

        [Tooltip("Horizontal size factor (0.1 to 1.0) relative to collider width to prevent catching vertical walls.")]
        [Range(0.2f, 1.0f)]
        [SerializeField] private float widthFactor = 0.8f;

        [Header("Debug")]
        [Tooltip("Visualize surface check area in the Scene view.")]
        [SerializeField] private bool showGizmos = true;

        private Collider2D playerCollider;
        private GravityController gravityController;

        /// <summary>
        /// True if the player is currently contacting a walkable surface (floor or ceiling depending on gravity).
        /// </summary>
        public bool IsGrounded { get; private set; }

        /// <summary>
        /// The normal of the surface currently stood upon, if grounded.
        /// </summary>
        public Vector2 GroundNormal { get; private set; } = Vector2.up;

        private void Awake()
        {
            playerCollider = GetComponent<Collider2D>();
            gravityController = GetComponent<GravityController>();
        }

        private void FixedUpdate()
        {
            CheckGrounded();
        }

        /// <summary>
        /// Probes for a walkable surface along the current gravitational pull direction.
        /// </summary>
        public void CheckGrounded()
        {
            if (playerCollider == null)
            {
                playerCollider = GetComponent<Collider2D>();
                if (playerCollider == null)
                {
                    IsGrounded = false;
                    return;
                }
            }

            if (gravityController == null)
            {
                gravityController = GetComponent<GravityController>();
            }

            Vector2 gravDir = gravityController != null ? gravityController.GravityDirection : Vector2.down;
            Vector2 probeDirection = gravDir;
            Vector2 defaultNormal = -gravDir;

            Bounds bounds = playerCollider.bounds;
            Vector2 checkCenter;
            Vector2 checkSize;
            float castAngle = 0f;

            if (Mathf.Abs(gravDir.x) > Mathf.Abs(gravDir.y))
            {
                // Horizontal gravity (Left or Right wall)
                float probeX = gravDir.x > 0f ? bounds.max.x : bounds.min.x;
                checkCenter = new Vector2(probeX, bounds.center.y);
                checkSize = new Vector2(checkDistance, bounds.size.y * widthFactor);
            }
            else
            {
                // Vertical gravity (Down or Up)
                float probeY = gravDir.y > 0f ? bounds.max.y : bounds.min.y;
                checkCenter = new Vector2(bounds.center.x, probeY);
                checkSize = new Vector2(bounds.size.x * widthFactor, checkDistance);
            }

            // If oblique/radial gravity, orient box along radial direction
            if (Mathf.Abs(gravDir.x) > 0.05f && Mathf.Abs(gravDir.y) > 0.05f)
            {
                castAngle = Mathf.Atan2(gravDir.y, gravDir.x) * Mathf.Rad2Deg + 90f;
                checkCenter = (Vector2)bounds.center + gravDir * (bounds.extents.y * 0.8f);
                checkSize = new Vector2(bounds.size.x * widthFactor, checkDistance);
            }

            // Cast box slightly outside collider bounds along gravity direction
            RaycastHit2D hit = Physics2D.BoxCast(
                checkCenter,
                checkSize,
                castAngle,
                probeDirection,
                checkDistance,
                groundLayer
            );

            if (hit.collider != null && hit.collider != playerCollider && hit.collider.transform != transform && !hit.collider.transform.IsChildOf(transform) && !hit.collider.isTrigger)
            {
                IsGrounded = true;
                GroundNormal = hit.normal;
            }
            else
            {
                IsGrounded = false;
                GroundNormal = defaultNormal;
            }
        }

        private void OnDrawGizmosSelected()
        {
            if (!showGizmos) return;

            Collider2D col = playerCollider != null ? playerCollider : GetComponent<Collider2D>();
            if (col == null) return;

            GravityController gc = gravityController != null ? gravityController : GetComponent<GravityController>();
            Vector2 gravDir = gc != null ? gc.GravityDirection : Vector2.down;
            Vector2 probeDirection = gravDir;

            Bounds bounds = col.bounds;
            Vector2 checkCenter;
            Vector2 checkSize;

            if (Mathf.Abs(gravDir.x) > Mathf.Abs(gravDir.y))
            {
                float probeX = gravDir.x > 0f ? bounds.max.x : bounds.min.x;
                checkCenter = new Vector2(probeX, bounds.center.y);
                checkSize = new Vector2(checkDistance, bounds.size.y * widthFactor);
            }
            else
            {
                float probeY = gravDir.y > 0f ? bounds.max.y : bounds.min.y;
                checkCenter = new Vector2(bounds.center.x, probeY);
                checkSize = new Vector2(bounds.size.x * widthFactor, checkDistance);
            }

            Vector2 boxTarget = checkCenter + probeDirection * checkDistance;

            Gizmos.color = IsGrounded ? Color.green : Color.red;
            Gizmos.DrawWireCube(boxTarget, checkSize);
        }
    }
}
