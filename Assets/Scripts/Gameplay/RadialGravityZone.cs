using System;
using UnityEngine;
using GravitySwitch.Player;

namespace GravitySwitch.Gameplay
{
    /// <summary>
    /// Trigger zone defining a radial gravity field where player is attracted toward (or repelled from)
    /// a focal center point. Enables circular traversal along curved surfaces and rotunda rings.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class RadialGravityZone : MonoBehaviour
    {
        [Header("Center Focus")]
        [Tooltip("Transform serving as the gravitational center of the circular chamber. If null, uses this transform.")]
        [SerializeField] private Transform centerPoint;

        [Header("Gravity Field Tuning")]
        [Tooltip("If true, gravity pulls toward the center (center - playerPos). If false, pulls outward toward outer ring.")]
        [SerializeField] private bool attractToCenter = true;

        [Tooltip("Multiplier applied to the player's custom gravity strength while inside this zone.")]
        [SerializeField] private float strengthMultiplier = 1.15f;

        [Tooltip("Radius threshold for dual-mode chambers with both an inner core and an outer perimeter ring.")]
        [SerializeField] private bool autoDualRingSupport = false;
        [SerializeField] private float dualRingThresholdRadius = 3.5f;

        [Header("Visual Telemetry")]
        [Tooltip("Color of the debug gizmo circle in editor.")]
        [SerializeField] private Color32 gizmoColor = new Color32(0x37, 0xD9, 0xFF, 0x88);

        // Active player tracking
        private GravityController360 activePlayerController;

        public Transform CenterPoint => centerPoint != null ? centerPoint : transform;
        public bool AttractToCenter => attractToCenter;

        private void Awake()
        {
            Collider2D col = GetComponent<Collider2D>();
            if (col != null)
            {
                col.isTrigger = true;
            }

            if (centerPoint == null)
            {
                centerPoint = transform;
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            GravityController360 gc360 = other.GetComponent<GravityController360>();
            if (gc360 == null)
            {
                gc360 = other.GetComponentInParent<GravityController360>();
            }

            if (gc360 != null)
            {
                activePlayerController = gc360;
                bool pullToCenter = DetermineAttractionMode(other.transform.position);
                gc360.SetRadialGravity(CenterPoint, pullToCenter, strengthMultiplier);
                Debug.Log($"[RadialGravityZone] Player entered radial gravity zone at {CenterPoint.position} (AttractToCenter: {pullToCenter})");
            }
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (activePlayerController == null)
            {
                activePlayerController = other.GetComponent<GravityController360>() ?? other.GetComponentInParent<GravityController360>();
            }

            if (activePlayerController != null && autoDualRingSupport)
            {
                bool pullToCenter = DetermineAttractionMode(other.transform.position);
                activePlayerController.SetRadialGravity(CenterPoint, pullToCenter, strengthMultiplier);
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            GravityController360 gc360 = other.GetComponent<GravityController360>();
            if (gc360 == null)
            {
                gc360 = other.GetComponentInParent<GravityController360>();
            }

            if (gc360 != null && gc360 == activePlayerController)
            {
                gc360.ClearRadialGravity();
                activePlayerController = null;
                Debug.Log($"[RadialGravityZone] Player exited radial gravity zone at {CenterPoint.position}");
            }
        }

        private bool DetermineAttractionMode(Vector2 playerPos)
        {
            if (!autoDualRingSupport)
            {
                return attractToCenter;
            }

            float dist = Vector2.Distance(playerPos, CenterPoint.position);
            // Inside threshold: pull towards inner core. Outside threshold: pull toward outer ring.
            return dist < dualRingThresholdRadius;
        }

        private void OnDrawGizmos()
        {
            Transform center = centerPoint != null ? centerPoint : transform;
            Gizmos.color = gizmoColor;

            Collider2D col = GetComponent<Collider2D>();
            if (col is CircleCollider2D circleCol)
            {
                Gizmos.DrawWireSphere(circleCol.bounds.center, circleCol.radius * transform.lossyScale.x);
            }
            else
            {
                Gizmos.DrawWireSphere(center.position, 6.0f);
            }

            // Draw radial vector arrows toward center
            for (int i = 0; i < 8; i++)
            {
                float angle = i * (Mathf.PI * 2f / 8f);
                Vector3 outerPoint = center.position + new Vector3(Mathf.Cos(angle) * 4.5f, Mathf.Sin(angle) * 4.5f, 0f);
                Gizmos.DrawLine(outerPoint, center.position);
            }
        }
    }
}

