using UnityEngine;

namespace GravitySwitch.VFX
{
    /// <summary>
    /// Spawns subtle floating atmospheric dust motes drifting across the station corridor.
    /// Assigns a valid Sprites/Default material and soft radial particle texture to prevent
    /// missing-material magenta artifacts in URP 2D.
    /// </summary>
    public class StationDustSpawner : MonoBehaviour
    {
        [SerializeField] private Color dustColor = new Color(0.0f, 0.85f, 1.0f, 0.32f);
        private ParticleSystem ps;
        private ParticleSystem steamPs;
        private ParticleSystem sparkPs;
        private float steamTimer = 1.2f;
        private float sparkTimer = 2.0f;
        private static Material cachedParticleMaterial;
        private static Texture2D cachedSoftDotTex;

        private void Awake()
        {
            ps = GetComponent<ParticleSystem>();
            if (ps == null)
            {
                ps = gameObject.AddComponent<ParticleSystem>();
            }
            ConfigureParticleSystem();
            SetupSteamAndSparkSystems();
        }

        private void SetupSteamAndSparkSystems()
        {
            Material mat = GetOrCreateParticleMaterial();

            // 1. Ventilation Pipe Steam Jets
            Transform steamTr = transform.Find("Vent_Steam_VFX");
            GameObject steamGo = steamTr != null ? steamTr.gameObject : new GameObject("Vent_Steam_VFX");
            steamGo.transform.SetParent(transform, false);
            steamPs = steamGo.GetComponent<ParticleSystem>();
            if (steamPs == null) steamPs = steamGo.AddComponent<ParticleSystem>();

            var sMain = steamPs.main;
            sMain.playOnAwake = false;
            sMain.loop = false;
            sMain.startLifetime = 1.35f;
            sMain.startSpeed = 1.4f;
            sMain.startSize = new ParticleSystem.MinMaxCurve(0.28f, 0.58f);
            sMain.maxParticles = 32;
            sMain.simulationSpace = ParticleSystemSimulationSpace.World;
            var sEm = steamPs.emission;
            sEm.enabled = false;
            var sCol = steamPs.colorOverLifetime;
            sCol.enabled = true;
            Gradient sGrad = new Gradient();
            sGrad.SetKeys(
                new GradientColorKey[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new GradientAlphaKey[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.32f, 0.2f), new GradientAlphaKey(0f, 1f) }
            );
            sCol.color = new ParticleSystem.MinMaxGradient(sGrad);
            var sRen = steamPs.GetComponent<ParticleSystemRenderer>();
            if (sRen != null)
            {
                sRen.sharedMaterial = mat;
                sRen.sortingOrder = -5;
            }

            // 2. Ambient Machinery Electrical Sparks
            Transform sparkTr = transform.Find("Ambient_Sparks_VFX");
            GameObject sparkGo = sparkTr != null ? sparkTr.gameObject : new GameObject("Ambient_Sparks_VFX");
            sparkGo.transform.SetParent(transform, false);
            sparkPs = sparkGo.GetComponent<ParticleSystem>();
            if (sparkPs == null) sparkPs = sparkGo.AddComponent<ParticleSystem>();

            var kMain = sparkPs.main;
            kMain.playOnAwake = false;
            kMain.loop = false;
            kMain.startLifetime = 0.35f;
            kMain.startSpeed = 2.6f;
            kMain.startSize = new ParticleSystem.MinMaxCurve(0.06f, 0.12f);
            kMain.maxParticles = 24;
            kMain.simulationSpace = ParticleSystemSimulationSpace.World;
            var kEm = sparkPs.emission;
            kEm.enabled = false;
            var kCol = sparkPs.colorOverLifetime;
            kCol.enabled = true;
            Gradient kGrad = new Gradient();
            kGrad.SetKeys(
                new GradientColorKey[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new GradientAlphaKey[] { new GradientAlphaKey(0.95f, 0f), new GradientAlphaKey(0f, 1f) }
            );
            kCol.color = new ParticleSystem.MinMaxGradient(kGrad);
            var kRen = sparkPs.GetComponent<ParticleSystemRenderer>();
            if (kRen != null)
            {
                kRen.sharedMaterial = mat;
                kRen.sortingOrder = -4;
            }
        }

        private void Update()
        {
            if (Camera.main == null) return;
            Vector3 camPos = Camera.main.transform.position;

            // Emit subtle ventilation steam puffs near ceiling conduits (Y ~ 9.6)
            if (steamPs != null)
            {
                steamTimer -= Time.deltaTime;
                if (steamTimer <= 0f)
                {
                    steamTimer = Random.Range(1.4f, 2.6f);
                    Vector3 ventPos = new Vector3(camPos.x + Random.Range(-9f, 9f), 9.6f, 0f);
                    for (int i = 0; i < 4; i++)
                    {
                        var ep = new ParticleSystem.EmitParams
                        {
                            position = ventPos + new Vector3(Random.Range(-0.25f, 0.25f), 0f, 0f),
                            startColor = new Color(0.82f, 0.92f, 1.0f, 0.28f),
                            startSize = Random.Range(0.32f, 0.62f),
                            startLifetime = Random.Range(1.0f, 1.45f),
                            velocity = new Vector3(Random.Range(-0.35f, 0.35f), Random.Range(-1.4f, -0.7f), 0f)
                        };
                        steamPs.Emit(ep, 1);
                    }
                }
            }

            // Emit subtle background conduit electrical sparks
            if (sparkPs != null)
            {
                sparkTimer -= Time.deltaTime;
                if (sparkTimer <= 0f)
                {
                    sparkTimer = Random.Range(1.8f, 3.4f);
                    Vector3 conduitPos = new Vector3(camPos.x + Random.Range(-8f, 8f), Random.Range(7.8f, 9.8f), 0f);
                    for (int i = 0; i < 5; i++)
                    {
                        var ep = new ParticleSystem.EmitParams
                        {
                            position = conduitPos,
                            startColor = (i % 2 == 0) ? new Color(0f, 0.85f, 1f, 0.88f) : new Color(1f, 0.68f, 0.26f, 0.88f),
                            startSize = Random.Range(0.06f, 0.11f),
                            startLifetime = Random.Range(0.22f, 0.36f),
                            velocity = new Vector3(Random.Range(-1.8f, 1.8f), Random.Range(-2.2f, 0.6f), 0f)
                        };
                        sparkPs.Emit(ep, 1);
                    }
                }
            }
        }

        public void SetDustColor(Color col)
        {
            dustColor = col;
            if (ps != null)
            {
                var main = ps.main;
                main.startColor = new ParticleSystem.MinMaxGradient(dustColor);
            }
        }

        private void ConfigureParticleSystem()
        {
            var main = ps.main;
            main.loop = true;
            main.startLifetime = 6.5f;
            main.startSpeed = 0.25f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.18f);
            main.maxParticles = 60;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startColor = new ParticleSystem.MinMaxGradient(dustColor);

            var emission = ps.emission;
            emission.rateOverTime = 9f;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(36f, 12f, 1f);

            var vel = ps.velocityOverLifetime;
            vel.enabled = true;
            vel.x = new ParticleSystem.MinMaxCurve(-0.18f, 0.18f);
            vel.y = new ParticleSystem.MinMaxCurve(-0.10f, 0.10f);
            vel.z = new ParticleSystem.MinMaxCurve(0f, 0f);

            var colOverLife = ps.colorOverLifetime;
            colOverLife.enabled = true;
            Gradient grad = new Gradient();
            grad.SetKeys(
                new GradientColorKey[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new GradientAlphaKey[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.25f), new GradientAlphaKey(1f, 0.75f), new GradientAlphaKey(0f, 1f) }
            );
            colOverLife.color = new ParticleSystem.MinMaxGradient(grad);

            var renderer = ps.GetComponent<ParticleSystemRenderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = GetOrCreateParticleMaterial();
                renderer.sortingOrder = 5;
            }
        }

        private static Material GetOrCreateParticleMaterial()
        {
            if (cachedParticleMaterial != null) return cachedParticleMaterial;

            Shader shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            if (shader == null) shader = Shader.Find("Sprites/Default");
            if (shader == null) shader = Shader.Find("UI/Default");

            cachedParticleMaterial = new Material(shader);
            cachedParticleMaterial.name = "StationDust_ParticleMat";
            cachedParticleMaterial.mainTexture = GetOrCreateSoftDotTexture();
            return cachedParticleMaterial;
        }

        private static Texture2D GetOrCreateSoftDotTexture()
        {
            if (cachedSoftDotTex != null) return cachedSoftDotTex;

            int size = 32;
            cachedSoftDotTex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            cachedSoftDotTex.filterMode = FilterMode.Bilinear;
            cachedSoftDotTex.wrapMode = TextureWrapMode.Clamp;

            float center = (size - 1) * 0.5f;
            float maxR = center;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                    float t = Mathf.Clamp01(1f - (d / maxR));
                    float alpha = t * t * (3f - 2f * t);
                    cachedSoftDotTex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }
            cachedSoftDotTex.Apply();
            return cachedSoftDotTex;
        }
    }
}
