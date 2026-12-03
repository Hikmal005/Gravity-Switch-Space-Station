using System.Collections;
using UnityEngine;
using GravitySwitch.Player;
using GravitySwitch.Gameplay;

namespace GravitySwitch.VFX
{
    /// <summary>
    /// Complete Gravity Reversal & Player Movement Visual Effects System:
    /// 1. Gravity Reversal:
    ///    - Cyan (Normal) or Violet (Inverted) energy burst around the player.
    ///    - Dual expanding circular shockwaves with subtle RGB chromatic distortion offset.
    ///    - Brief directional particle burst aligned with the new gravity pull vector.
    ///    - Smooth screen pulse via CameraFollow.
    ///    - Short energy trail following the player during polarity shift.
    /// 2. Player Movement:
    ///    - Small metallic dust particles kicked up during ground movement.
    ///    - Landing impact particles on surface touchdown.
    ///    - Subtle motion trail during fast movement or freefall.
    ///    - Backpack thruster energy light animation.
    /// All particle systems use a shared valid URP Sprite-Unlit material (zero magenta artifacts).
    /// </summary>
    public class GravityPulseVFX : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Sprite ringSprite;

        [Header("Shockwave Tuning")]
        [SerializeField] private float duration = 0.34f;
        [SerializeField] private float maxScale = 2.85f;
        [SerializeField] private Color normalRingColor = new Color32(0x00, 0xD9, 0xFF, 0xEE);   // Electric Cyan #00D9FF
        [SerializeField] private Color invertedRingColor = new Color32(0x94, 0x66, 0xFF, 0xEE); // Energy Violet #9466FF

        private GravityController gravityController;
        private PlayerController playerController;
        private GroundDetector groundDetector;
        private SpriteRenderer playerSpriteRenderer;

        // Child VFX components created dynamically if missing
        private TrailRenderer energyTrail;
        private ParticleSystem burstParticles;
        private ParticleSystem moveDustParticles;
        private ParticleSystem landImpactParticles;
        private Transform backpackCoreTransform;
        private SpriteRenderer backpackGlowRenderer;

        private bool wasGroundedLastFrame = true;
        private float trailActiveTimer = 0f;
        private float dustEmitTimer = 0f;

        private static Material cachedVfxMaterial;
        private static Texture2D cachedGlowDotTex;
        private static Sprite cachedGlowDotSprite;

        public static Material GetSharedParticleMaterial()
        {
            if (cachedVfxMaterial != null) return cachedVfxMaterial;

            Shader shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            if (shader == null) shader = Shader.Find("Sprites/Default");
            if (shader == null) shader = Shader.Find("UI/Default");

            cachedVfxMaterial = new Material(shader);
            cachedVfxMaterial.name = "SciFi_SharedParticleMat";
            cachedVfxMaterial.mainTexture = GetOrCreateGlowDotTexture();
            return cachedVfxMaterial;
        }

        public static Texture2D GetOrCreateGlowDotTexture()
        {
            if (cachedGlowDotTex != null) return cachedGlowDotTex;

            int size = 32;
            cachedGlowDotTex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            cachedGlowDotTex.filterMode = FilterMode.Bilinear;
            cachedGlowDotTex.wrapMode = TextureWrapMode.Clamp;

            float center = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(center, center)) / center;
                    float t = Mathf.Clamp01(1f - d);
                    float alpha = t * t * (3f - 2f * t);
                    cachedGlowDotTex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }
            cachedGlowDotTex.Apply();
            return cachedGlowDotTex;
        }

        public static Sprite GetOrCreateGlowDotSprite()
        {
            if (cachedGlowDotSprite != null) return cachedGlowDotSprite;
            Texture2D tex = GetOrCreateGlowDotTexture();
            cachedGlowDotSprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 64f);
            return cachedGlowDotSprite;
        }

        private void Awake()
        {
            gravityController = GetComponent<GravityController>();
            playerController = GetComponent<PlayerController>();
            groundDetector = GetComponent<GroundDetector>();
            playerSpriteRenderer = GetComponent<SpriteRenderer>();

            if (ringSprite == null)
            {
#if UNITY_EDITOR
                ringSprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/VFX/vfx_gravity_ring.png");
#endif
                if (ringSprite == null)
                {
                    ringSprite = GetOrCreateGlowDotSprite();
                }
            }

            SetupPlayerVFXModules();
        }

        private void OnEnable()
        {
            if (gravityController != null)
            {
                gravityController.OnGravityChanged += HandleGravityChanged;
                gravityController.OnGravityStateChanged += HandleGravityPolarityChanged;
            }
        }

        private void OnDisable()
        {
            if (gravityController != null)
            {
                gravityController.OnGravityChanged -= HandleGravityChanged;
                gravityController.OnGravityStateChanged -= HandleGravityPolarityChanged;
            }
        }

        private void SetupPlayerVFXModules()
        {
            Material mat = GetSharedParticleMaterial();

            // 1. Short Energy & Motion Trail
            Transform trailTr = transform.Find("VFX_EnergyTrail");
            GameObject trailGo = trailTr != null ? trailTr.gameObject : new GameObject("VFX_EnergyTrail");
            trailGo.transform.SetParent(transform, false);
            trailGo.transform.localPosition = Vector3.zero;

            energyTrail = trailGo.GetComponent<TrailRenderer>();
            if (energyTrail == null) energyTrail = trailGo.AddComponent<TrailRenderer>();
            energyTrail.time = 0.22f;
            energyTrail.minVertexDistance = 0.08f;
            energyTrail.startWidth = 0.34f;
            energyTrail.endWidth = 0.02f;
            energyTrail.sharedMaterial = mat;
            energyTrail.sortingOrder = 4;
            SetTrailGradient(normalRingColor);
            energyTrail.emitting = false;

            // 2. Directional Gravity Burst Particles
            burstParticles = CreateBurstParticleChild("VFX_GravityBurstParticles", 24, 0.32f, 3.8f, 0.14f);

            // 3. Movement Metallic Dust Particles
            moveDustParticles = CreateBurstParticleChild("VFX_MoveDustParticles", 20, 0.38f, 1.2f, 0.11f);

            // 4. Landing Impact Particles
            landImpactParticles = CreateBurstParticleChild("VFX_LandingParticles", 20, 0.30f, 2.2f, 0.13f);

            // 5. Backpack Thruster Core Energy Glow
            Transform bpTr = transform.Find("VFX_BackpackEnergyCore");
            GameObject bpGo = bpTr != null ? bpTr.gameObject : new GameObject("VFX_BackpackEnergyCore");
            bpGo.transform.SetParent(transform, false);
            backpackCoreTransform = bpGo.transform;
            backpackCoreTransform.localPosition = new Vector3(-0.26f, 0.08f, 0f);
            backpackCoreTransform.localScale = new Vector3(0.32f, 0.42f, 1f);

            backpackGlowRenderer = bpGo.GetComponent<SpriteRenderer>();
            if (backpackGlowRenderer == null) backpackGlowRenderer = bpGo.AddComponent<SpriteRenderer>();
            backpackGlowRenderer.sprite = GetOrCreateGlowDotSprite();
            backpackGlowRenderer.color = new Color(0f, 0.85f, 1f, 0.65f);
            backpackGlowRenderer.sortingOrder = 4;
        }

        private ParticleSystem CreateBurstParticleChild(string childName, int maxCount, float lifetime, float speed, float size)
        {
            Transform existing = transform.Find(childName);
            GameObject go = existing != null ? existing.gameObject : new GameObject(childName);
            go.transform.SetParent(transform, false);
            go.transform.localPosition = Vector3.zero;

            ParticleSystem ps = go.GetComponent<ParticleSystem>();
            if (ps == null) ps = go.AddComponent<ParticleSystem>();

            var main = ps.main;
            main.playOnAwake = false;
            main.loop = false;
            main.startLifetime = lifetime;
            main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.45f, speed);
            main.startSize = new ParticleSystem.MinMaxCurve(size * 0.6f, size);
            main.maxParticles = maxCount;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = ps.emission;
            emission.enabled = false;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.18f;

            var colOverLife = ps.colorOverLifetime;
            colOverLife.enabled = true;
            Gradient grad = new Gradient();
            grad.SetKeys(
                new GradientColorKey[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new GradientAlphaKey[] { new GradientAlphaKey(0.85f, 0f), new GradientAlphaKey(0.6f, 0.5f), new GradientAlphaKey(0f, 1f) }
            );
            colOverLife.color = new ParticleSystem.MinMaxGradient(grad);

            var psRenderer = ps.GetComponent<ParticleSystemRenderer>();
            if (psRenderer != null)
            {
                psRenderer.sharedMaterial = GetSharedParticleMaterial();
                psRenderer.sortingOrder = 6;
            }

            return ps;
        }

        private void SetTrailGradient(Color baseCol)
        {
            if (energyTrail == null) return;
            Gradient g = new Gradient();
            g.SetKeys(
                new GradientColorKey[] { new GradientColorKey(baseCol, 0f), new GradientColorKey(baseCol, 1f) },
                new GradientAlphaKey[] { new GradientAlphaKey(0.50f, 0f), new GradientAlphaKey(0.0f, 1f) }
            );
            energyTrail.colorGradient = g;
        }

        private void Update()
        {
            UpdateBackpackAndMovementVFX();
        }

        private void UpdateBackpackAndMovementVFX()
        {
            bool isInverted = gravityController != null && gravityController.IsInverted;
            bool isGrounded = groundDetector != null && groundDetector.IsGrounded;
            float moveX = playerController != null ? Mathf.Abs(playerController.HorizontalInput) : 0f;
            float velY = playerController != null ? Mathf.Abs(playerController.VerticalVelocity) : 0f;
            bool facingLeft = playerSpriteRenderer != null && playerSpriteRenderer.flipX;

            Color activeEnergyCol = isInverted ? invertedRingColor : normalRingColor;

            // 1. Update Backpack Thruster Core Position & Pulsing Animation
            if (backpackCoreTransform != null && backpackGlowRenderer != null)
            {
                float backX = facingLeft ? 0.24f : -0.24f;
                float backY = isInverted ? -0.08f : 0.08f;
                backpackCoreTransform.localPosition = new Vector3(backX, backY, 0f);

                float pulse = 0.65f + 0.35f * Mathf.Sin(Time.time * 10f);
                float scaleBoost = (!isGrounded || trailActiveTimer > 0f) ? 1.35f : 1.0f;
                backpackCoreTransform.localScale = new Vector3(0.32f * scaleBoost, 0.42f * scaleBoost * (0.9f + 0.2f * pulse), 1f);

                Color bpCol = activeEnergyCol;
                bpCol.a = (!isGrounded || trailActiveTimer > 0f) ? 0.78f : (0.45f * pulse);
                backpackGlowRenderer.color = bpCol;
            }

            // 2. Energy & Fast-Movement Motion Trail
            if (trailActiveTimer > 0f)
            {
                trailActiveTimer -= Time.deltaTime;
            }
            if (energyTrail != null)
            {
                bool fastMoving = (!isGrounded && velY > 5.0f) || (moveX > 0.8f && !isGrounded);
                energyTrail.emitting = (trailActiveTimer > 0f) || fastMoving;
            }

            // 3. Landing Impact Particles
            if (!wasGroundedLastFrame && isGrounded)
            {
                SpawnLandingImpactParticles(isInverted, activeEnergyCol);
            }
            wasGroundedLastFrame = isGrounded;

            // 4. Ground Movement Metallic Dust Particles
            if (isGrounded && moveX > 0.2f)
            {
                dustEmitTimer -= Time.deltaTime;
                if (dustEmitTimer <= 0f)
                {
                    dustEmitTimer = 0.11f;
                    SpawnMovementDustmote(isInverted);
                }
            }
        }

        private void SpawnMovementDustmote(bool isInverted)
        {
            if (moveDustParticles == null) return;
            Vector3 feetOffset = isInverted ? new Vector3(0f, 0.68f, 0f) : new Vector3(0f, -0.68f, 0f);
            moveDustParticles.transform.position = transform.position + feetOffset;

            var emitParams = new ParticleSystem.EmitParams
            {
                startColor = new Color32(0xA8, 0xC6, 0xDF, 0x99),
                startSize = Random.Range(0.06f, 0.11f),
                startLifetime = 0.32f,
                velocity = new Vector3(Random.Range(-0.8f, 0.8f), isInverted ? -0.45f : 0.45f, 0f)
            };
            moveDustParticles.Emit(emitParams, 2);
        }

        private void SpawnLandingImpactParticles(bool isInverted, Color accentCol)
        {
            if (landImpactParticles == null) return;
            Vector3 feetOffset = isInverted ? new Vector3(0f, 0.68f, 0f) : new Vector3(0f, -0.68f, 0f);
            landImpactParticles.transform.position = transform.position + feetOffset;

            for (int i = 0; i < 8; i++)
            {
                float side = (i % 2 == 0) ? 1f : -1f;
                float speedX = side * Random.Range(0.9f, 2.4f);
                float speedY = (isInverted ? -1f : 1f) * Random.Range(0.2f, 0.9f);
                Color pCol = (i % 3 == 0) ? accentCol : new Color(0.85f, 0.94f, 1f, 0.75f);

                var emitParams = new ParticleSystem.EmitParams
                {
                    startColor = pCol,
                    startSize = Random.Range(0.08f, 0.14f),
                    startLifetime = 0.28f,
                    velocity = new Vector3(speedX, speedY, 0f)
                };
                landImpactParticles.Emit(emitParams, 1);
            }
        }

        private void HandleGravityChanged(GravityState newState)
        {
            TriggerGravityReversalVFX(newState == GravityState.Inverted);
        }

        private void HandleGravityPolarityChanged(bool isInverted)
        {
            // Handled via HandleGravityChanged for binary shifts; ensures 360 compatibility
        }

        public void TriggerGravityReversalVFX(bool isInverted)
        {
            Color primaryColor = isInverted ? invertedRingColor : normalRingColor;
            Color chromaticColor = isInverted ? normalRingColor : invertedRingColor;

            SetTrailGradient(primaryColor);
            trailActiveTimer = 0.36f;

            // 1. Directional Gravity Burst Particles
            if (burstParticles != null)
            {
                burstParticles.transform.position = transform.position;
                Vector2 pullDir = gravityController != null ? gravityController.GravityDirection : (isInverted ? Vector2.up : Vector2.down);

                for (int i = 0; i < 12; i++)
                {
                    float angle = (i / 12f) * Mathf.PI * 2f;
                    Vector2 radial = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * Random.Range(1.6f, 3.2f);
                    Vector2 dirVel = radial + pullDir * 1.4f;

                    var ep = new ParticleSystem.EmitParams
                    {
                        startColor = (i % 2 == 0) ? primaryColor : new Color(0.9f, 0.97f, 1f, 0.85f),
                        startSize = Random.Range(0.09f, 0.16f),
                        startLifetime = 0.30f,
                        velocity = new Vector3(dirVel.x, dirVel.y, 0f)
                    };
                    burstParticles.Emit(ep, 1);
                }
            }

            // 2. Smooth Camera Screen Pulse
            if (Camera.main != null)
            {
                CameraFollow cf = Camera.main.GetComponent<CameraFollow>();
                if (cf != null)
                {
                    cf.TriggerGravityScreenPulse(-0.15f);
                }
            }

            // 3. Dual Expanding Shockwave + Subtle Chromatic Distortion Offset
            if (gameObject.activeInHierarchy)
            {
                StartCoroutine(SpawnShockwaveAndChromaticRoutine(transform.position, primaryColor, chromaticColor));
            }
        }

        private IEnumerator SpawnShockwaveAndChromaticRoutine(Vector3 origin, Color primaryCol, Color chromaticCol)
        {
            // Main Shockwave Ring
            GameObject pulseGo = new GameObject("VFX_GravityPulse_Primary");
            pulseGo.transform.position = origin;
            SpriteRenderer srPrimary = pulseGo.AddComponent<SpriteRenderer>();
            srPrimary.sprite = ringSprite;
            srPrimary.color = primaryCol;
            srPrimary.sortingOrder = 10;

            // Subtle Chromatic Distortion Ring (slightly offset & faster expansion)
            GameObject chromaGo = new GameObject("VFX_GravityPulse_Chromatic");
            chromaGo.transform.position = origin + new Vector3(0.06f, -0.04f, 0f);
            SpriteRenderer srChroma = chromaGo.AddComponent<SpriteRenderer>();
            srChroma.sprite = ringSprite;
            Color cInit = chromaticCol;
            cInit.a = 0.45f;
            srChroma.color = cInit;
            srChroma.sortingOrder = 9;

            float elapsed = 0f;
            Vector3 startScale = Vector3.one * 0.42f;
            Vector3 endScale = Vector3.one * maxScale;
            Vector3 chromaEndScale = Vector3.one * (maxScale * 1.12f);

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float scaleT = 1f - Mathf.Pow(1f - t, 3f);

                if (pulseGo != null)
                {
                    pulseGo.transform.localScale = Vector3.Lerp(startScale, endScale, scaleT);
                    Color c = primaryCol;
                    c.a = Mathf.Lerp(primaryCol.a, 0f, t);
                    srPrimary.color = c;
                }

                if (chromaGo != null)
                {
                    chromaGo.transform.localScale = Vector3.Lerp(startScale, chromaEndScale, scaleT);
                    Color cc = chromaticCol;
                    cc.a = Mathf.Lerp(0.45f, 0f, t);
                    srChroma.color = cc;
                }

                yield return null;
            }

            if (pulseGo != null) Destroy(pulseGo);
            if (chromaGo != null) Destroy(chromaGo);
        }
    }
}
