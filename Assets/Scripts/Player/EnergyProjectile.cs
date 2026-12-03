using UnityEngine;
using GravitySwitch.Player;
using GravitySwitch.VFX;

namespace GravitySwitch.Gameplay
{
    /// <summary>
    /// High-visibility elongated plasma bolt fired by the player's Energy Blaster or enemy drones/turrets.
    /// Redesigned for instant readability against dark backgrounds, metallic platforms, cyan lighting,
    /// and red emergency lights — without relying on bloom or post-processing:
    /// - Enemy Projectile Palette:
    ///   - Core: #FFF4D6 (Bright opaque white-yellow core)
    ///   - Inner Energy: #FFB000
    ///   - Outer Energy: #FF4500
    ///   - Trail: #FF3030
    /// - Player Projectile Palette:
    ///   - Core: #E5F4FF
    ///   - Inner/Outer Energy: #00D9FF (Electric Cyan)
    /// - Preserves gameplay collision radius (0.20f / 0.22f) while rendering a clear directional bolt,
    ///   TrailRenderer, muzzle flash, impact flash, and impact spark particles at sortingOrder >= 9.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class EnergyProjectile : MonoBehaviour
    {
        public static readonly Color32 EnemyCoreColor   = new Color32(0xFF, 0xF4, 0xD6, 0xFF); // #FFF4D6
        public static readonly Color32 EnemyInnerColor  = new Color32(0xFF, 0xB0, 0x00, 0xFF); // #FFB000
        public static readonly Color32 EnemyOuterColor  = new Color32(0xFF, 0x45, 0x00, 0xFF); // #FF4500
        public static readonly Color32 EnemyTrailColor  = new Color32(0xFF, 0x30, 0x30, 0xFF); // #FF3030
        public static readonly Color32 PlayerCyanColor  = new Color32(0x00, 0xD9, 0xFF, 0xFF); // #00D9FF

        [Header("Projectile Settings")]
        [SerializeField] private float speed = 18f;
        [SerializeField] private float damage = 15f;
        [SerializeField] private float maxLifetime = 2.8f;
        [SerializeField] private bool isPlayerProjectile = true;
        [SerializeField] private Color projectileColor = new Color32(0x00, 0xD9, 0xFF, 0xFF);

        [Header("Visual References")]
        [SerializeField] private Sprite enemyPlasmaSprite;
        [SerializeField] private Sprite playerPlasmaSprite;

        private Vector2 moveDirection = Vector2.right;
        private float lifeTimer = 0f;
        private GameObject ownerObject;
        private SpriteRenderer spriteRenderer;
        private SpriteRenderer coreOverlayRenderer;
        private TrailRenderer trailRenderer;

        private static Sprite cachedRuntimeEnemyBoltSprite;
        private static Sprite cachedRuntimePlayerBoltSprite;

        public float Damage { get => damage; set => damage = value; }
        public float Speed { get => speed; set => speed = value; }
        public bool IsPlayerProjectile { get => isPlayerProjectile; set => isPlayerProjectile = value; }
        public Vector2 MoveDirection => moveDirection;
        public TrailRenderer Trail => trailRenderer;

        private void Awake()
        {
            Collider2D col = GetComponent<Collider2D>();
            if (col != null) col.isTrigger = true;

            spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer == null)
            {
                spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
            }
            spriteRenderer.sortingOrder = 9;

            EnsureVisualComponents();
        }

        private void EnsureVisualComponents()
        {
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
                if (spriteRenderer == null)
                {
                    spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
                }
            }
            spriteRenderer.sortingOrder = 9;

#if UNITY_EDITOR
            if (enemyPlasmaSprite == null)
                enemyPlasmaSprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/VFX/projectile_enemy_plasma.png");
            if (playerPlasmaSprite == null)
                playerPlasmaSprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/VFX/projectile_player_plasma.png");
#endif
            if (enemyPlasmaSprite == null) enemyPlasmaSprite = GetOrCreateRuntimePlasmaBoltSprite(false);
            if (playerPlasmaSprite == null) playerPlasmaSprite = GetOrCreateRuntimePlasmaBoltSprite(true);

            // Inner bright opaque core overlay so the bolt remains 100% readable even with bloom disabled
            Transform coreTr = transform.Find("Projectile_BrightCore");
            GameObject coreGo = coreTr != null ? coreTr.gameObject : new GameObject("Projectile_BrightCore");
            coreGo.transform.SetParent(transform, false);
            coreGo.transform.localPosition = new Vector3(0.06f, 0f, 0f);
            coreGo.transform.localScale = new Vector3(0.55f, 0.38f, 1f);

            coreOverlayRenderer = coreGo.GetComponent<SpriteRenderer>();
            if (coreOverlayRenderer == null) coreOverlayRenderer = coreGo.AddComponent<SpriteRenderer>();
            coreOverlayRenderer.sprite = GravityPulseVFX.GetOrCreateGlowDotSprite();
            coreOverlayRenderer.sortingOrder = 10;

            // Directional Glowing TrailRenderer
            trailRenderer = GetComponent<TrailRenderer>();
            if (trailRenderer == null)
            {
                trailRenderer = gameObject.AddComponent<TrailRenderer>();
            }
            trailRenderer.time = 0.14f;
            trailRenderer.minVertexDistance = 0.05f;
            trailRenderer.startWidth = 0.22f;
            trailRenderer.endWidth = 0.02f;
            trailRenderer.sharedMaterial = GravityPulseVFX.GetSharedParticleMaterial();
            trailRenderer.sortingOrder = 8;
            trailRenderer.Clear();

            ApplyVisualStyle(isPlayerProjectile);
        }

        private void ApplyVisualStyle(bool firedByPlayer)
        {
            if (spriteRenderer == null) return;

            if (firedByPlayer)
            {
                spriteRenderer.sprite = playerPlasmaSprite;
                // Multi-layered sprite already has white core + cyan inner/outer energy, so keep tint white
                spriteRenderer.color = Color.white;
                projectileColor = PlayerCyanColor;

                if (coreOverlayRenderer != null)
                {
                    coreOverlayRenderer.color = new Color32(0xE5, 0xF4, 0xFF, 0xFF);
                }

                ConfigureTrailGradient(PlayerCyanColor, new Color32(0x00, 0x77, 0xFF, 0xFF));
            }
            else
            {
                spriteRenderer.sprite = enemyPlasmaSprite;
                // Keep SpriteRenderer white so the baked #FFF4D6 core, #FFB000 inner energy, and #FF4500 outer energy stay crisp and bright!
                spriteRenderer.color = Color.white;
                projectileColor = EnemyOuterColor;

                if (coreOverlayRenderer != null)
                {
                    coreOverlayRenderer.color = EnemyCoreColor; // #FFF4D6
                }

                ConfigureTrailGradient(EnemyInnerColor, EnemyTrailColor); // #FFB000 -> #FF3030
            }
        }

        private void ConfigureTrailGradient(Color32 startCol, Color32 tailCol)
        {
            if (trailRenderer == null) return;
            Gradient g = new Gradient();
            g.SetKeys(
                new GradientColorKey[]
                {
                    new GradientColorKey(startCol, 0f),
                    new GradientColorKey(tailCol, 0.45f),
                    new GradientColorKey(tailCol, 1f)
                },
                new GradientAlphaKey[]
                {
                    new GradientAlphaKey(0.88f, 0f),
                    new GradientAlphaKey(0.45f, 0.55f),
                    new GradientAlphaKey(0f, 1f)
                }
            );
            trailRenderer.colorGradient = g;
        }

        public void Initialize(Vector2 direction, float projectileSpeed, float projectileDamage, bool firedByPlayer, GameObject owner = null, Color? customColor = null)
        {
            moveDirection = direction.sqrMagnitude > 0.001f ? direction.normalized : Vector2.right;
            speed = projectileSpeed;
            damage = projectileDamage;
            isPlayerProjectile = firedByPlayer;
            ownerObject = owner;
            lifeTimer = 0f;

            EnsureVisualComponents();
            ApplyVisualStyle(firedByPlayer);

            float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);

            if (trailRenderer != null)
            {
                trailRenderer.Clear();
            }

            if (Application.isPlaying)
            {
                SpawnMuzzleFlash(transform.position, angle, firedByPlayer);
            }
        }

        private void Update()
        {
            transform.position += (Vector3)(moveDirection * (speed * Time.deltaTime));

            lifeTimer += Time.deltaTime;
            if (lifeTimer >= maxLifetime)
            {
                if (Application.isPlaying) Destroy(gameObject);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            HandleCollision(other);
        }

        public bool HandleCollision(Collider2D other)
        {
            if (other == null) return false;
            if (ownerObject != null && (other.gameObject == ownerObject || other.transform.IsChildOf(ownerObject.transform)))
            {
                return false;
            }

            // Ignore other projectiles
            if (other.GetComponent<EnergyProjectile>() != null) return false;

            if (isPlayerProjectile)
            {
                // Ignore Player
                if (other.CompareTag("Player") || other.GetComponent<PlayerController>() != null) return false;

                // Check Enemy / Boss HealthController
                HealthController targetHealth = other.GetComponent<HealthController>();
                bool hitWeakPoint = other.gameObject.name.Contains("WeakPoint");
                if (targetHealth == null)
                {
                    targetHealth = other.GetComponentInParent<HealthController>();
                }

                if (targetHealth != null && !targetHealth.IsDead)
                {
                    targetHealth.ApplyDamage(damage, transform.position, hitWeakPoint);
                    SpawnHitEffect(transform.position);
                    if (Application.isPlaying) Destroy(gameObject);
                    return true;
                }
            }
            else
            {
                // Enemy projectile hitting Player
                PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
                if (playerHealth == null) playerHealth = other.GetComponentInParent<PlayerHealth>();

                if (playerHealth != null && !playerHealth.IsDead)
                {
                    playerHealth.TakeDamage(damage);
                    SpawnHitEffect(transform.position);
                    if (Application.isPlaying) Destroy(gameObject);
                    return true;
                }

                // Ignore other enemies
                if (other.GetComponent<HealthController>() != null || other.GetComponentInParent<HealthController>() != null)
                {
                    return false;
                }
            }

            // Solid environment wall/floor hit
            if (!other.isTrigger)
            {
                SpawnHitEffect(transform.position);
                if (Application.isPlaying) Destroy(gameObject);
                return true;
            }

            return false;
        }

        private void SpawnMuzzleFlash(Vector3 pos, float angleDeg, bool playerShot)
        {
            GameObject flashGo = new GameObject("VFX_ProjectileMuzzleFlash");
            flashGo.transform.position = pos;
            flashGo.transform.rotation = Quaternion.Euler(0f, 0f, angleDeg);
            flashGo.transform.localScale = new Vector3(0.45f, 0.35f, 1f);

            SpriteRenderer sr = flashGo.AddComponent<SpriteRenderer>();
            sr.sprite = GravityPulseVFX.GetOrCreateGlowDotSprite();
            sr.color = playerShot ? new Color32(0x00, 0xD9, 0xFF, 0xEE) : EnemyInnerColor;
            sr.sortingOrder = 11;

            Destroy(flashGo, 0.08f);
        }

        private void SpawnHitEffect(Vector3 pos)
        {
            if (!Application.isPlaying) return;

            GameObject fxGo = new GameObject("VFX_ProjectileHit");
            fxGo.transform.position = pos;

            // 1. Crisp Impact Flash Sprite
            SpriteRenderer impactFlashSr = fxGo.AddComponent<SpriteRenderer>();
            impactFlashSr.sprite = GravityPulseVFX.GetOrCreateGlowDotSprite();
            impactFlashSr.color = isPlayerProjectile ? new Color32(0xE5, 0xF4, 0xFF, 0xEE) : EnemyCoreColor;
            impactFlashSr.sortingOrder = 11;
            fxGo.transform.localScale = new Vector3(0.65f, 0.65f, 1f);

            // 2. Small Energy Impact Particles
            ParticleSystem ps = fxGo.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.playOnAwake = false;
            main.loop = false;
            main.startLifetime = 0.22f;
            main.startSpeed = new ParticleSystem.MinMaxCurve(1.8f, 4.2f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.16f);
            main.maxParticles = 14;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = ps.emission;
            emission.enabled = false;

            var psRenderer = ps.GetComponent<ParticleSystemRenderer>();
            if (psRenderer != null)
            {
                psRenderer.sharedMaterial = GravityPulseVFX.GetSharedParticleMaterial();
                psRenderer.sortingOrder = 11;
            }

            Color32 primaryImpactCol = isPlayerProjectile ? PlayerCyanColor : EnemyInnerColor;
            Color32 secondaryImpactCol = isPlayerProjectile ? new Color32(0xE5, 0xF4, 0xFF, 0xFF) : EnemyOuterColor;

            for (int i = 0; i < 8; i++)
            {
                float a = (i / 8f) * Mathf.PI * 2f;
                Vector2 v = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * Random.Range(1.8f, 3.8f);
                var ep = new ParticleSystem.EmitParams
                {
                    startColor = (i % 2 == 0) ? primaryImpactCol : secondaryImpactCol,
                    startSize = Random.Range(0.09f, 0.14f),
                    startLifetime = 0.20f,
                    velocity = new Vector3(v.x, v.y, 0f)
                };
                ps.Emit(ep, 1);
            }

            Destroy(fxGo, 0.25f);
        }

        private static Sprite GetOrCreateRuntimePlasmaBoltSprite(bool isPlayer)
        {
            if (isPlayer && cachedRuntimePlayerBoltSprite != null) return cachedRuntimePlayerBoltSprite;
            if (!isPlayer && cachedRuntimeEnemyBoltSprite != null) return cachedRuntimeEnemyBoltSprite;

            int w = 48, h = 20;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;

            Color32 core  = isPlayer ? new Color32(0xE5, 0xF4, 0xFF, 0xFF) : EnemyCoreColor;
            Color32 inner = isPlayer ? PlayerCyanColor : EnemyInnerColor;
            Color32 outer = isPlayer ? new Color32(0x00, 0x77, 0xFF, 0xFF) : EnemyOuterColor;

            for (int y = 0; y < h; y++)
            {
                float ny = (y - 9.5f) / 9.5f;
                for (int x = 0; x < w; x++)
                {
                    float nx = (float)x / (w - 1);
                    float halfHeight = Mathf.Sin(Mathf.Pow(nx, 0.65f) * Mathf.PI);
                    float d = Mathf.Abs(ny) / Mathf.Max(0.15f, halfHeight);

                    if (d <= 0.38f && nx > 0.22f && nx < 0.90f)
                        tex.SetPixel(x, y, core);
                    else if (d <= 0.68f && nx > 0.12f && nx < 0.94f)
                        tex.SetPixel(x, y, inner);
                    else if (d <= 1.0f && nx > 0.04f)
                        tex.SetPixel(x, y, new Color(outer.r / 255f, outer.g / 255f, outer.b / 255f, Mathf.Clamp01(1.1f - d)));
                    else
                        tex.SetPixel(x, y, new Color(0, 0, 0, 0));
                }
            }
            tex.Apply();

            Sprite sp = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 64f);
            if (isPlayer) cachedRuntimePlayerBoltSprite = sp;
            else cachedRuntimeEnemyBoltSprite = sp;
            return sp;
        }
    }
}
