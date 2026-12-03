using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using GravitySwitch.VFX;

namespace GravitySwitch.Gameplay
{
    /// <summary>
    /// SECURITY DRONE: Redesigned compact futuristic flying security unit.
    /// Preserves all existing AI, movement speed (3.0), leash range (9.0), detection (9.0),
    /// attack radius (7.0), attack interval (1.6s), and health (25 HP) while providing
    /// high-contrast state animations and lightweight VFX:
    /// - IDLE/PATROL: Subtle hovering bob, slowly pulsing red optical sensor, small orange thruster particles.
    /// - ALERT: Brighter hostile red eye (#FF3030) and active orange warning lights (#FFB000).
    /// - ATTACK: Weapon barrel glows and briefly charges before firing, with a visible muzzle flash.
    /// - DAMAGED: Brief crisp white flash and small metallic/orange sparks.
    /// - DESTROYED: Short orange explosion, metallic debris particles, and energy dissipation.
    /// </summary>
    public class DroneAI : EnemyBase
    {
        [SerializeField] private float maxFollowLeash = 9.0f;

        [Header("Redesigned Drone Visuals (Serialized for Standalone & Editor)")]
        [SerializeField] private Sprite idleSprite;
        [SerializeField] private Sprite alertSprite;
        [SerializeField] private Sprite attackSprite;
        [SerializeField] private Sprite muzzleFlashSprite;

        private Transform visualChild;
        private SpriteRenderer eyeGlowRenderer;
        private SpriteRenderer warningLightsRenderer;
        private SpriteRenderer barrelChargeRenderer;
        private SpriteRenderer muzzleFlashRenderer;
        private Light2D dronePointLight;
        private ParticleSystem thrusterParticles;

        private float hoverPhaseOffset;
        private float muzzleFlashTimer = 0f;
        private float thrusterEmitTimer = 0f;
        private bool isChargingShot = false;
        private float chargeElapsed = 0f;
        private const float ChargeDuration = 0.24f;

        // Runtime fallback procedural sprites if none assigned
        private static Sprite cachedFallbackDroneIdle;
        private static Sprite cachedFallbackDroneAlert;
        private static Sprite cachedFallbackDroneAttack;

        public bool IsChargingAttack => isChargingShot;
        public Sprite IdleSprite => idleSprite;
        public Sprite AlertSprite => alertSprite;
        public Sprite AttackSprite => attackSprite;

        public DroneAI()
        {
            archetype = EnemyArchetype.SecurityDrone;
            moveSpeed = 3.0f;
            detectionRadius = 9.0f;
            attackRadius = 7.0f;
            attackInterval = 1.6f;
        }

        protected override void Awake()
        {
            archetype = EnemyArchetype.SecurityDrone;
            moveSpeed = 3.0f;
            detectionRadius = 9.0f;
            attackRadius = 7.0f;
            attackInterval = 1.6f;

            hoverPhaseOffset = (GetInstanceID() & 0xFF) * 0.17f;

            base.Awake();
            healthController.SetMaxHealth(25f);

            EnsureDroneSpritesAndVFX();
        }

        public void InitializeVisualsIfNeeded()
        {
            InitializeEnemy();
            healthController.SetMaxHealth(25f);
            EnsureDroneSpritesAndVFX();
        }

        private void EnsureDroneSpritesAndVFX()
        {
#if UNITY_EDITOR
            if (idleSprite == null)
                idleSprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Characters/Enemies/drone_idle.png");
            if (alertSprite == null)
                alertSprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Characters/Enemies/drone_alert.png");
            if (attackSprite == null)
                attackSprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Characters/Enemies/drone_attack.png");
            if (muzzleFlashSprite == null)
                muzzleFlashSprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/VFX/vfx_muzzle_flash.png");
#endif
            if (idleSprite == null) idleSprite = GetOrCreateRuntimeDroneSprite(0);
            if (alertSprite == null) alertSprite = GetOrCreateRuntimeDroneSprite(1);
            if (attackSprite == null) attackSprite = GetOrCreateRuntimeDroneSprite(2);
            if (muzzleFlashSprite == null) muzzleFlashSprite = GravityPulseVFX.GetOrCreateGlowDotSprite();

            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponentInChildren<SpriteRenderer>();
                if (spriteRenderer == null) spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
            }

            // Ensure untinted white color so the high-contrast metallic armor (#65758B / #B8C7D9),
            // red optical eye (#FF3030), and orange thrusters (#FF8A00) render with 100% clarity
            spriteRenderer.sprite = idleSprite;
            spriteRenderer.color = Color.white;
            spriteRenderer.sortingOrder = 6;

            // Keep collision hitbox compact (0.95 x 0.85) without enlarging for decorative thruster plumes
            BoxCollider2D box = GetComponent<BoxCollider2D>();
            if (box != null)
            {
                box.size = new Vector2(0.95f, 0.85f);
            }

            // 1. Pulsing Hostile Red Optical Sensor Overlay (#FF3030)
            Transform eyeTr = transform.Find("Drone_EyeGlow");
            GameObject eyeGo = eyeTr != null ? eyeTr.gameObject : new GameObject("Drone_EyeGlow");
            eyeGo.transform.SetParent(transform, false);
            eyeGo.transform.localPosition = new Vector3(0.03f, 0.01f, 0f);
            eyeGo.transform.localScale = new Vector3(0.35f, 0.35f, 1f);
            eyeGlowRenderer = eyeGo.GetComponent<SpriteRenderer>();
            if (eyeGlowRenderer == null) eyeGlowRenderer = eyeGo.AddComponent<SpriteRenderer>();
            eyeGlowRenderer.sprite = GravityPulseVFX.GetOrCreateGlowDotSprite();
            eyeGlowRenderer.color = new Color32(0xFF, 0x30, 0x30, 0x99);
            eyeGlowRenderer.sortingOrder = 7;

            // 2. Orange Warning Beacons Overlay (#FFB000)
            Transform warnTr = transform.Find("Drone_WarningGlow");
            GameObject warnGo = warnTr != null ? warnTr.gameObject : new GameObject("Drone_WarningGlow");
            warnGo.transform.SetParent(transform, false);
            warnGo.transform.localPosition = new Vector3(0f, 0.17f, 0f);
            warnGo.transform.localScale = new Vector3(0.55f, 0.22f, 1f);
            warningLightsRenderer = warnGo.GetComponent<SpriteRenderer>();
            if (warningLightsRenderer == null) warningLightsRenderer = warnGo.AddComponent<SpriteRenderer>();
            warningLightsRenderer.sprite = GravityPulseVFX.GetOrCreateGlowDotSprite();
            warningLightsRenderer.color = new Color32(0xFF, 0xB0, 0x00, 0x44);
            warningLightsRenderer.sortingOrder = 7;

            // 3. Weapon Barrel Charge Glow & Muzzle Flash (#FF8A00 / #FFF4D6)
            Transform barrelTr = transform.Find("Drone_BarrelMuzzle");
            GameObject barrelGo = barrelTr != null ? barrelTr.gameObject : new GameObject("Drone_BarrelMuzzle");
            barrelGo.transform.SetParent(transform, false);
            barrelGo.transform.localPosition = new Vector3(0.30f, -0.22f, 0f);
            barrelGo.transform.localScale = Vector3.zero;
            muzzleFlashRenderer = barrelGo.GetComponent<SpriteRenderer>();
            if (muzzleFlashRenderer == null) muzzleFlashRenderer = barrelGo.AddComponent<SpriteRenderer>();
            muzzleFlashRenderer.sprite = muzzleFlashSprite;
            muzzleFlashRenderer.color = new Color32(0xFF, 0xF4, 0xD6, 0xFF);
            muzzleFlashRenderer.sortingOrder = 9;

            // 4. Lightweight 2D Point Light for Hostile Readability in Dark Sectors
            Transform lightTr = transform.Find("Drone_HostileLight");
            GameObject lightGo = lightTr != null ? lightTr.gameObject : new GameObject("Drone_HostileLight");
            lightGo.transform.SetParent(transform, false);
            lightGo.transform.localPosition = Vector3.zero;
            dronePointLight = lightGo.GetComponent<Light2D>();
            if (dronePointLight == null) dronePointLight = lightGo.AddComponent<Light2D>();
            dronePointLight.lightType = Light2D.LightType.Point;
            dronePointLight.color = new Color32(0xFF, 0x55, 0x22, 0xFF);
            dronePointLight.pointLightInnerRadius = 0.35f;
            dronePointLight.pointLightOuterRadius = 2.4f;
            dronePointLight.intensity = 0.85f;

            // 5. Small Orange Thruster Particles (#FF8A00)
            Transform thrustTr = transform.Find("Drone_ThrusterParticles");
            GameObject thrustGo = thrustTr != null ? thrustTr.gameObject : new GameObject("Drone_ThrusterParticles");
            thrustGo.transform.SetParent(transform, false);
            thrustGo.transform.localPosition = new Vector3(0f, -0.22f, 0f);
            thrusterParticles = thrustGo.GetComponent<ParticleSystem>();
            if (thrusterParticles == null) thrusterParticles = thrustGo.AddComponent<ParticleSystem>();

            var main = thrusterParticles.main;
            main.playOnAwake = false;
            main.loop = false;
            main.startLifetime = 0.22f;
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.6f, 1.4f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.06f, 0.11f);
            main.maxParticles = 24;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = thrusterParticles.emission;
            emission.enabled = false;

            var psRenderer = thrusterParticles.GetComponent<ParticleSystemRenderer>();
            if (psRenderer != null)
            {
                psRenderer.sharedMaterial = GravityPulseVFX.GetSharedParticleMaterial();
                psRenderer.sortingOrder = 5;
            }
        }

        protected override void Update()
        {
            base.Update();

            if (currentState == EnemyState.Dead) return;

            UpdateVisualFeedback(Time.deltaTime);
        }

        private void UpdateVisualFeedback(float deltaTime)
        {
            float t = Time.time + hoverPhaseOffset;

            // 1. State-driven Sprite & Eye/Warning Light Feedback
            if (spriteRenderer != null)
            {
                if (isChargingShot || muzzleFlashTimer > 0f || currentState == EnemyState.Attack)
                {
                    if (attackSprite != null) spriteRenderer.sprite = attackSprite;
                }
                else if (currentState == EnemyState.Alert)
                {
                    if (alertSprite != null) spriteRenderer.sprite = alertSprite;
                }
                else
                {
                    if (idleSprite != null) spriteRenderer.sprite = idleSprite;
                }
            }

            // Flip barrel muzzle X offset with facing direction
            float dirSign = facingDir.x >= 0f ? 1f : -1f;
            if (eyeGlowRenderer != null)
            {
                eyeGlowRenderer.transform.localPosition = new Vector3(0.03f * dirSign, 0.01f, 0f);
                float eyePulse = (currentState == EnemyState.Alert || currentState == EnemyState.Attack)
                    ? 0.85f + Mathf.Sin(t * 14f) * 0.15f
                    : 0.45f + Mathf.Sin(t * 3.5f) * 0.20f;
                eyeGlowRenderer.color = new Color(1f, 0.19f, 0.19f, eyePulse);
            }

            if (warningLightsRenderer != null)
            {
                bool activeWarn = (currentState == EnemyState.Alert || currentState == EnemyState.Attack);
                float warnAlpha = activeWarn ? (0.65f + Mathf.Sin(t * 16f) * 0.25f) : 0.18f;
                warningLightsRenderer.color = new Color(1f, 0.69f, 0f, warnAlpha);
            }

            // 2. Charging & Muzzle Flash Animation on Weapon Barrel
            if (muzzleFlashRenderer != null)
            {
                muzzleFlashRenderer.transform.localPosition = new Vector3(0.28f * dirSign, -0.22f, 0f);

                if (muzzleFlashTimer > 0f)
                {
                    muzzleFlashTimer -= deltaTime;
                    float flashScale = Mathf.Lerp(0.25f, 0.75f, muzzleFlashTimer / 0.11f);
                    muzzleFlashRenderer.transform.localScale = new Vector3(flashScale, flashScale, 1f);
                    muzzleFlashRenderer.color = new Color32(0xFF, 0xF4, 0xD6, 0xFF);
                }
                else if (isChargingShot)
                {
                    float chargeNorm = Mathf.Clamp01(chargeElapsed / ChargeDuration);
                    float cScale = Mathf.Lerp(0.12f, 0.45f, chargeNorm);
                    muzzleFlashRenderer.transform.localScale = new Vector3(cScale, cScale, 1f);
                    muzzleFlashRenderer.color = Color.Lerp(new Color32(0xFF, 0x8A, 0x00, 0xCC), new Color32(0xFF, 0xF4, 0xD6, 0xFF), chargeNorm);
                }
                else
                {
                    muzzleFlashRenderer.transform.localScale = Vector3.zero;
                }
            }

            // 3. Subtle Thruster Particle Emission (#FF8A00 / #FFB000)
            if (Application.isPlaying && thrusterParticles != null)
            {
                thrusterEmitTimer += deltaTime;
                if (thrusterEmitTimer >= 0.06f)
                {
                    thrusterEmitTimer = 0f;
                    EmitThrusterJet(-0.32f);
                    EmitThrusterJet(0.32f);
                }
            }
        }

        private void EmitThrusterJet(float localXOffset)
        {
            if (thrusterParticles == null) return;
            Vector3 worldPos = transform.position + new Vector3(localXOffset, -0.18f, 0f);
            var ep = new ParticleSystem.EmitParams
            {
                position = worldPos,
                velocity = new Vector3(Random.Range(-0.25f, 0.25f), Random.Range(-1.4f, -0.7f), 0f),
                startSize = Random.Range(0.06f, 0.10f),
                startLifetime = 0.18f,
                startColor = (Random.value > 0.35f) ? new Color32(0xFF, 0x8A, 0x00, 0xEE) : new Color32(0xFF, 0xB0, 0x00, 0xEE)
            };
            thrusterParticles.Emit(ep, 1);
        }

        protected override void ExecutePatrolState(float deltaTime)
        {
            base.ExecutePatrolState(deltaTime);

            // Subtle vertical hovering oscillation during Idle/Patrol
            if (Application.isPlaying)
            {
                float hoverDelta = Mathf.Sin((Time.time + hoverPhaseOffset) * 3.8f) * 0.45f * deltaTime;
                transform.position += new Vector3(0f, hoverDelta, 0f);
            }
        }

        protected override void ExecuteAlertState(float deltaTime)
        {
            if (playerTransform == null) return;

            Vector2 toPlayer = (Vector2)playerTransform.position - (Vector2)transform.position;
            if (Mathf.Abs(toPlayer.x) > 0.05f)
            {
                UpdateFacing(toPlayer.x > 0f ? Vector2.right : Vector2.left);
            }

            // Hover toward player while staying within leash radius from spawnOrigin
            Vector2 desiredPos = Vector2.MoveTowards(transform.position, playerTransform.position, moveSpeed * deltaTime);
            Vector2 fromOrigin = desiredPos - spawnOrigin;
            if (fromOrigin.magnitude > maxFollowLeash)
            {
                desiredPos = spawnOrigin + fromOrigin.normalized * maxFollowLeash;
            }
            transform.position = desiredPos;
        }

        protected override void ExecuteAttackState(float deltaTime)
        {
            ExecuteAlertState(deltaTime);

            if (playerTransform == null) return;

            // Brief readable weapon barrel charge telegraph right before firing, preserving total attackInterval (1.6s)
            if (attackTimer <= ChargeDuration && attackTimer > 0f)
            {
                isChargingShot = true;
                chargeElapsed = ChargeDuration - attackTimer;
            }

            if (attackTimer <= 0f)
            {
                isChargingShot = false;
                chargeElapsed = 0f;
                attackTimer = attackInterval;
                muzzleFlashTimer = 0.11f;

                Vector2 aimDir = ((Vector2)playerTransform.position - (Vector2)transform.position).normalized;
                FireEnemyProjectile(aimDir);
            }
        }

        protected override void HandleDamaged(float current, float max)
        {
            base.HandleDamaged(current, max);
            if (Application.isPlaying)
            {
                SpawnDamagedSparks(transform.position);
            }
        }

        protected override void HandleDied()
        {
            base.HandleDied();
            if (Application.isPlaying)
            {
                SpawnDestructionExplosion(transform.position);
            }
        }

        private void SpawnDamagedSparks(Vector3 pos)
        {
            GameObject sparkGo = new GameObject("VFX_DroneDamagedSparks");
            sparkGo.transform.position = pos;
            ParticleSystem ps = sparkGo.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.playOnAwake = false;
            main.loop = false;
            main.startLifetime = 0.22f;
            main.maxParticles = 14;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = ps.emission;
            emission.enabled = false;

            var psRenderer = ps.GetComponent<ParticleSystemRenderer>();
            if (psRenderer != null)
            {
                psRenderer.sharedMaterial = GravityPulseVFX.GetSharedParticleMaterial();
                psRenderer.sortingOrder = 10;
            }

            for (int i = 0; i < 8; i++)
            {
                float angle = Random.Range(0f, Mathf.PI * 2f);
                Vector2 vel = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * Random.Range(1.8f, 4.2f);
                var ep = new ParticleSystem.EmitParams
                {
                    position = pos,
                    velocity = new Vector3(vel.x, vel.y, 0f),
                    startSize = Random.Range(0.07f, 0.13f),
                    startLifetime = Random.Range(0.14f, 0.24f),
                    startColor = (i % 2 == 0) ? new Color32(0xFF, 0xF4, 0xD6, 0xFF) : new Color32(0xFF, 0xB0, 0x00, 0xFF)
                };
                ps.Emit(ep, 1);
            }

            Destroy(sparkGo, 0.30f);
        }

        private void SpawnDestructionExplosion(Vector3 pos)
        {
            GameObject expGo = new GameObject("VFX_DroneDestroyedExplosion");
            expGo.transform.position = pos;

            // 1. Short Orange Explosion Core Flash
            SpriteRenderer flashSr = expGo.AddComponent<SpriteRenderer>();
            flashSr.sprite = muzzleFlashSprite != null ? muzzleFlashSprite : GravityPulseVFX.GetOrCreateGlowDotSprite();
            flashSr.color = new Color32(0xFF, 0x8A, 0x00, 0xEE);
            flashSr.sortingOrder = 11;
            expGo.transform.localScale = new Vector3(1.35f, 1.35f, 1f);

            // 2. Metallic Debris & Energy Dissipation Particles
            ParticleSystem ps = expGo.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.playOnAwake = false;
            main.loop = false;
            main.startLifetime = 0.42f;
            main.maxParticles = 28;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = ps.emission;
            emission.enabled = false;

            var psRenderer = ps.GetComponent<ParticleSystemRenderer>();
            if (psRenderer != null)
            {
                psRenderer.sharedMaterial = GravityPulseVFX.GetSharedParticleMaterial();
                psRenderer.sortingOrder = 10;
            }

            Color32[] debrisColors = new Color32[]
            {
                new Color32(0xFF, 0x8A, 0x00, 0xFF), // Thruster Orange #FF8A00
                new Color32(0xFF, 0xB0, 0x00, 0xFF), // Warning Amber #FFB000
                new Color32(0xB8, 0xC7, 0xD9, 0xFF), // Metallic Armor Highlight #B8C7D9
                new Color32(0x65, 0x75, 0x8B, 0xFF), // Main Metallic Armor #65758B
                new Color32(0xFF, 0x30, 0x30, 0xFF)  // Hostile Red Energy #FF3030
            };

            for (int i = 0; i < 18; i++)
            {
                float angle = (i / 18f) * Mathf.PI * 2f + Random.Range(-0.15f, 0.15f);
                Vector2 vel = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * Random.Range(2.0f, 5.4f);
                var ep = new ParticleSystem.EmitParams
                {
                    position = pos,
                    velocity = new Vector3(vel.x, vel.y, 0f),
                    startSize = Random.Range(0.09f, 0.18f),
                    startLifetime = Random.Range(0.24f, 0.42f),
                    startColor = debrisColors[i % debrisColors.Length]
                };
                ps.Emit(ep, 1);
            }

            Destroy(expGo, 0.45f);
        }

        private static Sprite GetOrCreateRuntimeDroneSprite(int mode)
        {
            if (mode == 0 && cachedFallbackDroneIdle != null) return cachedFallbackDroneIdle;
            if (mode == 1 && cachedFallbackDroneAlert != null) return cachedFallbackDroneAlert;
            if (mode == 2 && cachedFallbackDroneAttack != null) return cachedFallbackDroneAttack;

            int w = 64, h = 48;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            Color32 mainArmor = new Color32(0x65, 0x75, 0x8B, 0xFF);
            Color32 hiArmor   = new Color32(0xB8, 0xC7, 0xD9, 0xFF);
            Color32 eyeRed    = new Color32(0xFF, 0x30, 0x30, 0xFF);
            Color32 thruster  = new Color32(0xFF, 0x8A, 0x00, 0xFF);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = (x - 32f) / 26f;
                    float dy = (y - 26f) / 16f;
                    float d = dx * dx + dy * dy;
                    if (d <= 0.35f) tex.SetPixel(x, y, eyeRed);
                    else if (d <= 1.0f) tex.SetPixel(x, y, y > 32 ? hiArmor : mainArmor);
                    else if (y < 14 && (Mathf.Abs(x - 14) < 6 || Mathf.Abs(x - 50) < 6)) tex.SetPixel(x, y, thruster);
                    else tex.SetPixel(x, y, new Color(0, 0, 0, 0));
                }
            }
            tex.Apply();
            Sprite sp = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 64f);
            if (mode == 0) cachedFallbackDroneIdle = sp;
            else if (mode == 1) cachedFallbackDroneAlert = sp;
            else cachedFallbackDroneAttack = sp;
            return sp;
        }
    }
}
