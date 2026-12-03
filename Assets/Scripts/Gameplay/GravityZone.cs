using System.Collections;
using UnityEngine;
using GravitySwitch.Player;

namespace GravitySwitch.Gameplay
{
    public enum GravityZoneMode
    {
        MagneticField,
        ZeroGravityZone,
        GravityDistortion,
        GravityMineField
    }

    /// <summary>
    /// Environmental gravity & hazard zone supporting:
    /// - MagneticField: Forces the player's personal cardinal gravity toward a specific direction on entry.
    /// - ZeroGravityZone: Dampens gravitational pull inside the zone for controlled microgravity floating.
    /// - GravityDistortion: Periodically flips or rotates the zone's magnetic pull direction.
    /// - GravityMineField: Attracts or repels the player Rigidbody2D radially; inner core contact deals damage.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class GravityZone : MonoBehaviour
    {
        [Header("Zone Mode")]
        [SerializeField] private GravityZoneMode zoneMode = GravityZoneMode.MagneticField;

        [Header("Magnetic / Directional Settings")]
        [SerializeField] private CardinalGravity forcedGravity = CardinalGravity.Up;
        [SerializeField] private float distortionCycleInterval = 2.8f;

        [Header("Zero-G & Mine Force Settings")]
        [SerializeField] private bool attractPlayer = true;
        [SerializeField] private float forceMagnitude = 16f;
        [SerializeField] private float mineExplosionRadius = 0.75f;
        [SerializeField] private float mineDamage = 100f;

        private float distortionTimer = 0f;
        private SpriteRenderer zoneRenderer;

        public GravityZoneMode Mode { get => zoneMode; set => zoneMode = value; }
        public CardinalGravity ForcedGravity { get => forcedGravity; set => forcedGravity = value; }
        public bool AttractPlayer { get => attractPlayer; set => attractPlayer = value; }

        private void Awake()
        {
            Collider2D col = GetComponent<Collider2D>();
            if (col != null) col.isTrigger = true;
            zoneRenderer = GetComponent<SpriteRenderer>();
        }

        public void ConfigureZone(GravityZoneMode mode, CardinalGravity dir = CardinalGravity.Up, bool attract = true, float force = 16f)
        {
            zoneMode = mode;
            forcedGravity = dir;
            attractPlayer = attract;
            forceMagnitude = force;
        }

        private void Update()
        {
            if (zoneMode == GravityZoneMode.GravityDistortion)
            {
                distortionTimer += Time.deltaTime;
                if (distortionTimer >= distortionCycleInterval)
                {
                    distortionTimer = 0f;
                    forcedGravity = (forcedGravity == CardinalGravity.Up) ? CardinalGravity.Down : CardinalGravity.Up;
                    if (zoneRenderer != null)
                    {
                        zoneRenderer.color = (forcedGravity == CardinalGravity.Up)
                            ? new Color32(0x94, 0x66, 0xFF, 0x66)
                            : new Color32(0x00, 0xD9, 0xFF, 0x66);
                    }
                }
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            ApplyZoneEntry(other.gameObject);
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            ApplyZoneStay(other.gameObject);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            ApplyZoneExit(other.gameObject);
        }

        public void ApplyZoneEntry(GameObject target)
        {
            GravityController360 gc360 = target.GetComponent<GravityController360>();
            if (gc360 == null) gc360 = target.GetComponentInParent<GravityController360>();

            if (zoneMode == GravityZoneMode.MagneticField || zoneMode == GravityZoneMode.GravityDistortion)
            {
                if (gc360 != null)
                {
                    gc360.ResetCooldown();
                    gc360.SetCardinalGravity(forcedGravity, true);
                }
                else
                {
                    GravityController gc = target.GetComponent<GravityController>();
                    if (gc != null)
                    {
                        gc.ResetCooldown();
                        gc.SetGravityState(forcedGravity == CardinalGravity.Up ? GravityState.Inverted : GravityState.Normal, true);
                    }
                }
            }
        }

        public void ApplyZoneStay(GameObject target)
        {
            Rigidbody2D rb = target.GetComponent<Rigidbody2D>();
            if (rb == null) rb = target.GetComponentInParent<Rigidbody2D>();
            if (rb == null || !target.CompareTag("Player")) return;

            if (zoneMode == GravityZoneMode.ZeroGravityZone)
            {
                // Counteract 75% of normal gravity acceleration for smooth zero-G float control
                GravityController gc = target.GetComponent<GravityController>();
                Vector2 pullDir = gc != null ? gc.GravityDirection : Vector2.down;
                rb.AddForce(-pullDir * (18.5f * rb.mass), ForceMode2D.Force);
            }
            else if (zoneMode == GravityZoneMode.GravityMineField)
            {
                Vector2 toMine = (Vector2)transform.position - rb.position;
                float dist = toMine.magnitude;

                if (dist <= mineExplosionRadius)
                {
                    PlayerHealth ph = target.GetComponent<PlayerHealth>();
                    if (ph != null && !ph.IsDead)
                    {
                        ph.TakeDamage(mineDamage);
                    }
                }
                else if (dist > 0.05f)
                {
                    Vector2 dir = attractPlayer ? toMine.normalized : -toMine.normalized;
                    float falloff = Mathf.Clamp01(1f - (dist / 6.0f));
                    rb.AddForce(dir * (forceMagnitude * falloff * rb.mass), ForceMode2D.Force);
                }
            }
        }

        public void ApplyZoneExit(GameObject target)
        {
            // Clean exit
        }
    }
}
