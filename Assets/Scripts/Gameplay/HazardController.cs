using UnityEngine;
using GravitySwitch.Player;

namespace GravitySwitch.Gameplay
{
    public enum HazardType
    {
        LaserBarrier,
        ElectricFloor,
        FallingDebris,
        SpikeTrap,
        FallingPlatform,
        GravityMine,
        MovingPlatform,
        TimedLaser,
        MagneticField,
        ZeroGravityZone
    }

    /// <summary>
    /// Deadly obstacle that eliminates the player upon contact and triggers respawn.
    /// Supports Laser Barriers, Electric Floors, and Falling Debris.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class HazardController : MonoBehaviour
    {
        [Header("Hazard Configuration")]
        [Tooltip("The category of hazard represented by this object.")]
        [SerializeField] private HazardType hazardType = HazardType.LaserBarrier;

        public HazardType Type => hazardType;

        [Header("Visual Feedback")]
        [Tooltip("Enable subtle intensity pulsing for visual feedback.")]
        [SerializeField] private bool enablePulse = true;

        [SerializeField] private float pulseSpeed = 4f;

        private SpriteRenderer spriteRenderer;
        private Color baseColor = Color.white;
        private ParticleSystem hazardParticleSystem;
        private float sparkTimer;

        private void Awake()
        {
            Collider2D col = GetComponent<Collider2D>();
            if (col != null)
            {
                col.isTrigger = true;
            }

            spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                baseColor = spriteRenderer.color;
            }

            SetupHazardVFX();
            sparkTimer = Random.Range(0.2f, 1.1f);
        }

        private void SetupHazardVFX()
        {
            Transform existing = transform.Find("Hazard_Arc_VFX");
            GameObject vfxGo = existing != null ? existing.gameObject : new GameObject("Hazard_Arc_VFX");
            vfxGo.transform.SetParent(transform, false);
            vfxGo.transform.localPosition = Vector3.zero;

            hazardParticleSystem = vfxGo.GetComponent<ParticleSystem>();
            if (hazardParticleSystem == null)
            {
                hazardParticleSystem = vfxGo.AddComponent<ParticleSystem>();
            }

            var main = hazardParticleSystem.main;
            main.playOnAwake = false;
            main.loop = false;
            main.startLifetime = 0.26f;
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.8f, 2.2f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.07f, 0.14f);
            main.maxParticles = 16;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = hazardParticleSystem.emission;
            emission.enabled = false;

            var colOverLife = hazardParticleSystem.colorOverLifetime;
            colOverLife.enabled = true;
            Gradient grad = new Gradient();
            grad.SetKeys(
                new GradientColorKey[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new GradientAlphaKey[] { new GradientAlphaKey(0.9f, 0f), new GradientAlphaKey(0f, 1f) }
            );
            colOverLife.color = new ParticleSystem.MinMaxGradient(grad);

            var psRenderer = hazardParticleSystem.GetComponent<ParticleSystemRenderer>();
            if (psRenderer != null)
            {
                psRenderer.sharedMaterial = VFX.GravityPulseVFX.GetSharedParticleMaterial();
                psRenderer.sortingOrder = 6;
            }
        }

        private void Update()
        {
            if (enablePulse && spriteRenderer != null)
            {
                float pulse = 0.82f + Mathf.PingPong(Time.time * pulseSpeed, 0.36f);
                spriteRenderer.color = new Color(baseColor.r * pulse, baseColor.g * pulse, baseColor.b * pulse, baseColor.a);
            }

            if (hazardParticleSystem != null)
            {
                sparkTimer -= Time.deltaTime;
                if (sparkTimer <= 0f)
                {
                    sparkTimer = (hazardType == HazardType.ElectricFloor) ? Random.Range(0.28f, 0.65f) : Random.Range(0.45f, 0.95f);
                    EmitHazardSparks();
                }
            }
        }

        private void EmitHazardSparks()
        {
            Vector2 boundsSize = spriteRenderer != null ? spriteRenderer.size : Vector2.one;
            Color sparkCol = (hazardType == HazardType.ElectricFloor)
                ? new Color32(0x00, 0xD9, 0xFF, 0xEE)  // Electric Cyan Arc
                : new Color32(0xFF, 0x40, 0x57, 0xEE); // Emergency Red Plasma Spark

            int count = (hazardType == HazardType.ElectricFloor) ? 3 : 2;
            for (int i = 0; i < count; i++)
            {
                Vector3 localOffset = new Vector3(
                    Random.Range(-boundsSize.x * 0.42f, boundsSize.x * 0.42f),
                    Random.Range(-boundsSize.y * 0.38f, boundsSize.y * 0.38f),
                    0f
                );

                var ep = new ParticleSystem.EmitParams
                {
                    position = transform.TransformPoint(localOffset),
                    startColor = (i == 0) ? new Color(0.95f, 0.98f, 1f, 0.9f) : (Color)sparkCol,
                    startSize = Random.Range(0.08f, 0.14f),
                    startLifetime = Random.Range(0.18f, 0.28f),
                    velocity = new Vector3(Random.Range(-1.2f, 1.2f), Random.Range(0.4f, 1.8f), 0f)
                };
                hazardParticleSystem.Emit(ep, 1);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            HandleContact(other.gameObject);
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            HandleContact(other.gameObject);
        }

        private void HandleContact(GameObject target)
        {
            PlayerHealth health = target.GetComponent<PlayerHealth>();
            if (health == null)
            {
                health = target.GetComponentInParent<PlayerHealth>();
            }

            if (health != null && !health.IsDead)
            {
                health.Die();
            }
        }
    }
}

