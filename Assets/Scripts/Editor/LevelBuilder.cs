#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using GravitySwitch.Player;
using GravitySwitch.Gameplay;
using GravitySwitch.UI;
using GravitySwitch.VFX;
using GravitySwitch.Audio;

namespace GravitySwitch.EditorTools
{
    /// <summary>
    /// Comprehensive 30-level and environment builder for Gravity Switch: Space Station.
    /// Builds MainMenu and all 30 unique playable levels across 6 themed chapters
    /// (plus legacy scene aliases for 100% compatibility).
    /// All rotating room mechanics are permanently removed; stationary architecture is combined
    /// with 2-way (L1-L2) and 4-way UP/DOWN/LEFT/RIGHT gravity manipulation (L3-L30),
    /// Energy Blaster combat (unlocked in L5), 6 enemy archetypes, 10 hazards, puzzle switches/keycards,
    /// and 5 multi-phase boss battles (Levels 10, 15, 20, 25, and 30).
    /// </summary>
    public static class LevelBuilder
    {
        private static Sprite floorSprite;
        private static Sprite ceilingSprite;
        private static Sprite wallSprite;
        private static Sprite platformSprite;
        private static Sprite doorSprite;
        private static Sprite laserSprite;
        private static Sprite electricSprite;
        private static Sprite checkpointSprite;
        private static Sprite reactorSprite;
        private static Sprite escapePodSprite;
        private static Sprite signSprite;
        private static Sprite ringSprite;
        private static Sprite bgStarsSprite;
        private static Sprite bgMachinerySprite;
        private static Sprite astronautIdleSprite;

        // UI & Sci-Fi Menu Assets
        private static Sprite panelFrameSprite;
        private static Sprite btnNormalSprite;
        private static Sprite btnGlowSprite;
        private static Sprite btnPressSprite;
        private static Sprite previewLevel01Sprite;
        private static Sprite previewLevel02Sprite;
        private static Sprite previewLevel03Sprite;
        private static Sprite previewLevel04Sprite;
        private static Sprite previewLevel05Sprite;
        private static Sprite planetSprite;
        private static Sprite windowFrameSprite;
        private static Sprite lockIconSprite;
        private static Sprite unlockIconSprite;
        private static Sprite starFilledSprite;
        private static Sprite starEmptySprite;
        private static Sprite spikeTrapSprite;
        private static Sprite terminalSprite;
        private static Sprite logoEmblemSprite;
        private static Sprite iconPlaySprite;
        private static Sprite iconSectorsSprite;
        private static Sprite iconSettingsSprite;
        private static Sprite iconCreditsSprite;
        private static Sprite iconQuitSprite;
        private static Sprite iconGravityArrowSprite;

        // Modular Architectural Decoration Sprites
        private static Sprite supportPillarSprite;
        private static Sprite pipesCablesSprite;
        private static Sprite ventilationFanSprite;
        private static Sprite gravityGeneratorSprite;
        private static Sprite observationWindowSprite;

        // Redesigned Security Drone & Plasma Projectile Sprites
        private static Sprite droneIdleSprite;
        private static Sprite droneAlertSprite;
        private static Sprite droneAttackSprite;
        private static Sprite muzzleFlashSprite;
        private static Sprite enemyPlasmaSprite;
        private static Sprite playerPlasmaSprite;

        private static GameObject playerPrefab;
        private static int groundLayer;
        private static int hazardLayer;
        private static int exitLayer;

        [MenuItem("GravitySwitch/Build All Levels and Prefabs", priority = 1)]
        public static void BuildAll()
        {
            // 1. Ensure Art and Audio are fully generated
            DarkSciFiAssetGenerator.GenerateAllSprites();
            SciFiAudioGenerator.GenerateAllAudio();
            AssetDatabase.Refresh();

            LoadAssetsAndLayers();
            CreateEnvironmentPrefabs();
            UpdatePlayerPrefab();

            BuildMainMenuScene();
            BuildAll30Levels();

            ConfigureBuildSettings();

            // Always ensure MainMenu is the active open scene and default PlayMode scene
            SetPlayModeStartSceneToMainMenu();
            EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[GravitySwitch] All 30 levels across 6 chapters, main menu, modular prefabs, enemies, bosses, lighting, and audio built successfully!");

            // Run QA Validation
            QATestRunner.RunFullTestSuite();
        }

        [MenuItem("GravitySwitch/Build Main Menu and UI Prefabs", priority = 3)]
        public static void BuildMainMenuAndUIPrefabs()
        {
            DarkSciFiAssetGenerator.GenerateAllSprites();
            AssetDatabase.Refresh();
            LoadAssetsAndLayers();
            BuildMainMenuScene();
            SetPlayModeStartSceneToMainMenu();
            EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[GravitySwitch] Main Menu and UI Prefabs successfully rebuilt with Modern Industrial Sci-Fi design system!");
            QATestRunner.RunFullTestSuite();
        }

        [InitializeOnLoadMethod]
        public static void EnsurePlayModeStartScene()
        {
            SetPlayModeStartSceneToMainMenu();
            if (EditorUtility.audioMasterMute)
            {
                EditorUtility.audioMasterMute = false;
            }
        }

        public static void SetPlayModeStartSceneToMainMenu()
        {
            SceneAsset mainMenuAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Scenes/MainMenu.unity");
            if (mainMenuAsset != null)
            {
                EditorSceneManager.playModeStartScene = mainMenuAsset;
            }
        }

        [MenuItem("GravitySwitch/Run QA Tests", priority = 2)]
        public static void RunQATests()
        {
            QATestRunner.RunFullTestSuite();
        }

        private static void LoadAssetsAndLayers()
        {
            floorSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Tiles/tile_floor_industrial.png");
            ceilingSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Tiles/tile_ceiling_conduit.png");
            wallSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Tiles/tile_wall_bulkhead.png");
            platformSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Tiles/tile_platform.png");
            doorSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Props/door_airlock.png");
            checkpointSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Props/checkpoint_beacon.png");
            reactorSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Props/prop_reactor_core.png");
            escapePodSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Props/prop_escape_pod.png");
            signSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Props/prop_sign_tutorial.png");
            ringSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Props/prop_circular_ring.png");
            laserSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Hazards/laser_barrier.png");
            electricSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Hazards/electric_floor.png");
            bgStarsSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Background/bg_layer1_stars.png");
            bgMachinerySprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Background/bg_layer2_machinery.png");
            astronautIdleSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Characters/Astronaut/astronaut_idle.png");

            panelFrameSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/panel_frame_scifi.png");
            btnNormalSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/btn_scifi_normal.png");
            btnGlowSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/btn_scifi_glow.png");
            btnPressSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/btn_scifi_pressed.png");
            previewLevel01Sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/card_preview_level01.png");
            previewLevel02Sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/card_preview_level02.png");
            previewLevel03Sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/card_preview_level03.png");
            previewLevel04Sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/card_preview_level04.png");
            previewLevel05Sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/card_preview_level05.png");
            planetSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Background/planet_gas_giant.png");
            windowFrameSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Background/station_window_frame.png");
            lockIconSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/icon_lock.png");
            unlockIconSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/icon_unlock.png");
            starFilledSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/icon_star_filled.png");
            starEmptySprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/icon_star_empty.png");
            spikeTrapSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Hazards/trap_spikes.png");
            terminalSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Props/prop_terminal_console.png");
            logoEmblemSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/logo_gravity_switch.png");
            iconPlaySprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/icon_play.png");
            iconSectorsSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/icon_sectors.png");
            iconSettingsSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/icon_settings.png");
            iconCreditsSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/icon_credits.png");
            iconQuitSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/icon_quit.png");
            iconGravityArrowSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/icon_gravity_arrow.png");

            supportPillarSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Props/prop_support_pillar.png");
            pipesCablesSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Props/prop_pipes_cables.png");
            ventilationFanSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Props/prop_ventilation_fan.png");
            gravityGeneratorSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Props/prop_gravity_generator.png");
            observationWindowSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Props/prop_observation_window.png");

            droneIdleSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Characters/Enemies/drone_idle.png");
            droneAlertSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Characters/Enemies/drone_alert.png");
            droneAttackSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Characters/Enemies/drone_attack.png");
            muzzleFlashSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/VFX/vfx_muzzle_flash.png");
            enemyPlasmaSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/VFX/projectile_enemy_plasma.png");
            playerPlasmaSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/VFX/projectile_player_plasma.png");

            playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Player/Player.prefab");

            groundLayer = LayerMask.NameToLayer("Ground");
            if (groundLayer == -1) groundLayer = 0;

            hazardLayer = LayerMask.NameToLayer("Hazard");
            if (hazardLayer == -1) hazardLayer = 0;

            exitLayer = LayerMask.NameToLayer("Exit");
            if (exitLayer == -1) exitLayer = 0;
        }

        private static void UpdatePlayerPrefab()
        {
            string prefabPath = "Assets/Prefabs/Player/Player.prefab";
            GameObject playerGo = PrefabUtility.LoadPrefabContents(prefabPath);

            // Ensure proper Player tag
            playerGo.tag = "Player";

            // SpriteRenderer
            SpriteRenderer sr = playerGo.GetComponent<SpriteRenderer>();
            if (sr != null && astronautIdleSprite != null)
            {
                sr.sprite = astronautIdleSprite;
                sr.color = Color.white;
                sr.sortingOrder = 5;
            }

            // PlayerHealth
            PlayerHealth health = playerGo.GetComponent<PlayerHealth>();
            if (health == null)
            {
                health = playerGo.AddComponent<PlayerHealth>();
            }

            // GravityController360: Supports binary UP/DOWN (L1-L2) and 4-direction UP/DOWN/LEFT/RIGHT (L3-L30)
            GravityController existingGc = playerGo.GetComponent<GravityController>();
            if (existingGc != null && !(existingGc is GravityController360))
            {
                if (health != null) Object.DestroyImmediate(health);
                Object.DestroyImmediate(existingGc);
                playerGo.AddComponent<GravityController360>();
                health = playerGo.AddComponent<PlayerHealth>();
            }
            GravityController360 gc360 = playerGo.GetComponent<GravityController360>();
            if (gc360 == null)
            {
                gc360 = playerGo.AddComponent<GravityController360>();
            }

            // WeaponController: Energy Blaster (locked L1-L4, unlocked L5+)
            WeaponController wc = playerGo.GetComponent<WeaponController>();
            if (wc == null)
            {
                wc = playerGo.AddComponent<WeaponController>();
            }

            // PlayerAnimation: Explicitly serialize all 7 animation states
            PlayerAnimation pa = playerGo.GetComponent<PlayerAnimation>();
            if (pa == null)
            {
                pa = playerGo.AddComponent<PlayerAnimation>();
            }
            SerializedObject sPa = new SerializedObject(pa);
            sPa.FindProperty("idleSprite").objectReferenceValue = astronautIdleSprite;
            sPa.FindProperty("idleBreathSprite").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Characters/Astronaut/astronaut_idle2.png");
            sPa.FindProperty("jumpSprite").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Characters/Astronaut/astronaut_jump.png");
            sPa.FindProperty("fallSprite").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Characters/Astronaut/astronaut_fall.png");
            sPa.FindProperty("landingSprite").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Characters/Astronaut/astronaut_land.png");
            sPa.FindProperty("flipSprite").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Characters/Astronaut/astronaut_flip.png");
            sPa.FindProperty("deathSprite").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Characters/Astronaut/astronaut_death.png");
            SerializedProperty runProp = sPa.FindProperty("runSprites");
            runProp.arraySize = 4;
            for (int i = 0; i < 4; i++)
            {
                runProp.GetArrayElementAtIndex(i).objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/Art/Characters/Astronaut/astronaut_run{i + 1}.png");
            }
            sPa.ApplyModifiedPropertiesWithoutUndo();

            // GravityPulseVFX: Explicitly serialize shockwave ring sprite
            GravityPulseVFX pulseVfx = playerGo.GetComponent<GravityPulseVFX>();
            if (pulseVfx == null)
            {
                pulseVfx = playerGo.AddComponent<GravityPulseVFX>();
            }
            SerializedObject sPulse = new SerializedObject(pulseVfx);
            sPulse.FindProperty("ringSprite").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/VFX/vfx_gravity_ring.png");
            sPulse.ApplyModifiedPropertiesWithoutUndo();

            // Astronaut Chest Lamp (Point Light 2D)
            Transform lightTrans = playerGo.transform.Find("Suit_Chest_Light");
            GameObject lightGo = lightTrans != null ? lightTrans.gameObject : new GameObject("Suit_Chest_Light");
            lightGo.transform.SetParent(playerGo.transform, false);
            lightGo.transform.localPosition = new Vector3(0f, 0.2f, 0f);

            Light2D chestLight = lightGo.GetComponent<Light2D>();
            if (chestLight == null) chestLight = lightGo.AddComponent<Light2D>();
            chestLight.lightType = Light2D.LightType.Point;
            chestLight.color = new Color32(0x37, 0xD9, 0xFF, 0xFF); // Cyan
            chestLight.pointLightInnerRadius = 0.5f;
            chestLight.pointLightOuterRadius = 3.5f;
            chestLight.intensity = 0.85f;

            PrefabUtility.SaveAsPrefabAsset(playerGo, prefabPath);
            PrefabUtility.UnloadPrefabContents(playerGo);
            playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            Debug.Log("[GravitySwitch] Player prefab updated with 4-way GravityController360, WeaponController, Dark Sci-Fi visuals, light, and VFX.");
        }

        private static void CreateEnvironmentPrefabs()
        {
            EnsureDirectory("Assets/Prefabs/Environment");
            EnsureDirectory("Assets/Prefabs/Hazards");
            EnsureDirectory("Assets/Prefabs/Enemies");
            EnsureDirectory("Assets/Prefabs/Bosses");

            // 1. Exit Door Prefab
            GameObject doorGo = new GameObject("ExitDoor");
            doorGo.layer = exitLayer;
            SpriteRenderer doorSr = doorGo.AddComponent<SpriteRenderer>();
            doorSr.sprite = doorSprite;
            doorSr.sortingOrder = 3;
            BoxCollider2D doorCol = doorGo.AddComponent<BoxCollider2D>();
            doorCol.size = new Vector2(1.2f, 1.8f);
            doorCol.isTrigger = true;
            doorGo.AddComponent<ExitDoor>();

            GameObject doorLightGo = new GameObject("Airlock_Light");
            doorLightGo.transform.SetParent(doorGo.transform, false);
            doorLightGo.transform.localPosition = new Vector3(0f, 0.5f, 0f);
            Light2D doorLight = doorLightGo.AddComponent<Light2D>();
            doorLight.lightType = Light2D.LightType.Point;
            doorLight.color = new Color32(0x55, 0xF2, 0xA6, 0xFF);
            doorLight.pointLightInnerRadius = 0.6f;
            doorLight.pointLightOuterRadius = 3.5f;
            doorLight.intensity = 1.1f;

            PrefabUtility.SaveAsPrefabAsset(doorGo, "Assets/Prefabs/Environment/ExitDoor.prefab");
            Object.DestroyImmediate(doorGo);

            // 2. Laser Barrier Prefab
            GameObject laserGo = new GameObject("LaserBarrier_Placeholder");
            laserGo.layer = hazardLayer;
            SpriteRenderer laserSr = laserGo.AddComponent<SpriteRenderer>();
            laserSr.sprite = laserSprite;
            laserSr.drawMode = SpriteDrawMode.Tiled;
            laserSr.size = new Vector2(0.5f, 3.0f);
            laserSr.sortingOrder = 4;
            BoxCollider2D laserCol = laserGo.AddComponent<BoxCollider2D>();
            laserCol.size = new Vector2(0.35f, 3.0f);
            laserCol.isTrigger = true;
            HazardController laserHazard = laserGo.AddComponent<HazardController>();
            SerializedObject laserSerial = new SerializedObject(laserHazard);
            laserSerial.FindProperty("hazardType").enumValueIndex = (int)HazardType.LaserBarrier;
            laserSerial.ApplyModifiedPropertiesWithoutUndo();

            GameObject laserLightGo = new GameObject("Laser_Light");
            laserLightGo.transform.SetParent(laserGo.transform, false);
            Light2D laserLight = laserLightGo.AddComponent<Light2D>();
            laserLight.lightType = Light2D.LightType.Point;
            laserLight.color = new Color32(0xFF, 0x34, 0x34, 0xFF);
            laserLight.pointLightInnerRadius = 0.5f;
            laserLight.pointLightOuterRadius = 3.5f;
            laserLight.intensity = 1.3f;
            laserLightGo.AddComponent<LightPulse2D>();

            PrefabUtility.SaveAsPrefabAsset(laserGo, "Assets/Prefabs/Hazards/LaserBarrier_Placeholder.prefab");
            Object.DestroyImmediate(laserGo);

            // 3. Electric Floor Prefab
            GameObject efGo = new GameObject("ElectricFloor_Placeholder");
            efGo.layer = hazardLayer;
            SpriteRenderer efSr = efGo.AddComponent<SpriteRenderer>();
            efSr.sprite = electricSprite;
            efSr.drawMode = SpriteDrawMode.Tiled;
            efSr.size = new Vector2(4.0f, 0.8f);
            efSr.sortingOrder = 4;
            BoxCollider2D efCol = efGo.AddComponent<BoxCollider2D>();
            efCol.size = new Vector2(4.0f, 0.6f);
            efCol.offset = new Vector2(0f, -0.1f);
            efCol.isTrigger = true;
            HazardController efHazard = efGo.AddComponent<HazardController>();
            SerializedObject efSerial = new SerializedObject(efHazard);
            efSerial.FindProperty("hazardType").enumValueIndex = (int)HazardType.ElectricFloor;
            efSerial.ApplyModifiedPropertiesWithoutUndo();

            GameObject efLightGo = new GameObject("Electric_Light");
            efLightGo.transform.SetParent(efGo.transform, false);
            Light2D efLight = efLightGo.AddComponent<Light2D>();
            efLight.lightType = Light2D.LightType.Point;
            efLight.color = new Color32(0x37, 0xD9, 0xFF, 0xFF);
            efLight.pointLightInnerRadius = 0.5f;
            efLight.pointLightOuterRadius = 3.0f;
            efLight.intensity = 1.0f;
            efLightGo.AddComponent<LightPulse2D>();

            PrefabUtility.SaveAsPrefabAsset(efGo, "Assets/Prefabs/Hazards/ElectricFloor_Placeholder.prefab");
            Object.DestroyImmediate(efGo);

            // 4. Checkpoint Prefab
            GameObject cpGo = new GameObject("Checkpoint_Placeholder");
            cpGo.layer = groundLayer;
            SpriteRenderer cpSr = cpGo.AddComponent<SpriteRenderer>();
            cpSr.sprite = checkpointSprite;
            cpSr.sortingOrder = 3;
            BoxCollider2D cpCol = cpGo.AddComponent<BoxCollider2D>();
            cpCol.size = new Vector2(1.0f, 1.4f);
            cpCol.isTrigger = true;
            cpGo.AddComponent<Checkpoint>();

            GameObject cpLightGo = new GameObject("Beacon_Light");
            cpLightGo.transform.SetParent(cpGo.transform, false);
            cpLightGo.transform.localPosition = new Vector3(0f, 0.4f, 0f);
            Light2D cpLight = cpLightGo.AddComponent<Light2D>();
            cpLight.lightType = Light2D.LightType.Point;
            cpLight.color = new Color32(0x37, 0xD9, 0xFF, 0xFF);
            cpLight.pointLightInnerRadius = 0.6f;
            cpLight.pointLightOuterRadius = 3.2f;
            cpLight.intensity = 0.8f;

            PrefabUtility.SaveAsPrefabAsset(cpGo, "Assets/Prefabs/Environment/Checkpoint_Placeholder.prefab");
            Object.DestroyImmediate(cpGo);

            // 5. Spike Trap Prefab
            GameObject spikeGo = new GameObject("SpikeTrap_Placeholder");
            spikeGo.layer = hazardLayer;
            SpriteRenderer spikeSr = spikeGo.AddComponent<SpriteRenderer>();
            spikeSr.sprite = spikeTrapSprite;
            spikeSr.drawMode = SpriteDrawMode.Tiled;
            spikeSr.size = new Vector2(2.0f, 0.5f);
            spikeSr.sortingOrder = 4;
            BoxCollider2D spikeCol = spikeGo.AddComponent<BoxCollider2D>();
            spikeCol.size = new Vector2(2.0f, 0.5f);
            spikeCol.isTrigger = true;
            spikeGo.AddComponent<SpikeTrap>();

            GameObject spikeLightGo = new GameObject("Spike_Light");
            spikeLightGo.transform.SetParent(spikeGo.transform, false);
            Light2D spikeLight = spikeLightGo.AddComponent<Light2D>();
            spikeLight.lightType = Light2D.LightType.Point;
            spikeLight.color = new Color32(0xFF, 0x34, 0x34, 0xFF);
            spikeLight.pointLightInnerRadius = 0.3f;
            spikeLight.pointLightOuterRadius = 2.0f;
            spikeLight.intensity = 0.9f;
            spikeLightGo.AddComponent<LightPulse2D>();

            PrefabUtility.SaveAsPrefabAsset(spikeGo, "Assets/Prefabs/Hazards/SpikeTrap_Placeholder.prefab");
            Object.DestroyImmediate(spikeGo);

            // 6. Redesigned Security Drone Prefab (High-contrast metallic armor, glowing red eye, orange thrusters)
            GameObject droneGo = new GameObject("SecurityDrone");
            SpriteRenderer droneSr = droneGo.AddComponent<SpriteRenderer>();
            droneSr.sprite = droneIdleSprite != null ? droneIdleSprite : ventilationFanSprite;
            droneSr.color = Color.white;
            droneSr.sortingOrder = 6;
            droneGo.transform.localScale = Vector3.one;

            BoxCollider2D droneCol = droneGo.AddComponent<BoxCollider2D>();
            droneCol.size = new Vector2(0.95f, 0.85f);
            droneCol.isTrigger = true;

            HealthController droneHc = droneGo.AddComponent<HealthController>();
            droneHc.SetMaxHealth(25f);
            DroneAI droneAi = droneGo.AddComponent<DroneAI>();
            SerializedObject sDrone = new SerializedObject(droneAi);
            sDrone.FindProperty("idleSprite").objectReferenceValue = droneIdleSprite;
            sDrone.FindProperty("alertSprite").objectReferenceValue = droneAlertSprite;
            sDrone.FindProperty("attackSprite").objectReferenceValue = droneAttackSprite;
            sDrone.FindProperty("muzzleFlashSprite").objectReferenceValue = muzzleFlashSprite;
            sDrone.ApplyModifiedPropertiesWithoutUndo();
            droneAi.InitializeVisualsIfNeeded();

            PrefabUtility.SaveAsPrefabAsset(droneGo, "Assets/Prefabs/Enemies/SecurityDrone.prefab");
            Object.DestroyImmediate(droneGo);

            // 7. Redesigned Enemy Plasma Projectile Prefab (#FFF4D6 core, #FFB000 inner, #FF4500 outer, #FF3030 trail)
            GameObject enemyProjGo = new GameObject("EnemyPlasmaProjectile");
            enemyProjGo.transform.localScale = new Vector3(0.85f, 0.65f, 1f);
            SpriteRenderer epSr = enemyProjGo.AddComponent<SpriteRenderer>();
            epSr.sprite = enemyPlasmaSprite;
            epSr.color = Color.white;
            epSr.sortingOrder = 9;
            CircleCollider2D epCol = enemyProjGo.AddComponent<CircleCollider2D>();
            epCol.radius = 0.20f;
            epCol.isTrigger = true;
            EnergyProjectile epComp = enemyProjGo.AddComponent<EnergyProjectile>();
            SerializedObject sEp = new SerializedObject(epComp);
            sEp.FindProperty("isPlayerProjectile").boolValue = false;
            sEp.FindProperty("enemyPlasmaSprite").objectReferenceValue = enemyPlasmaSprite;
            sEp.FindProperty("playerPlasmaSprite").objectReferenceValue = playerPlasmaSprite;
            sEp.ApplyModifiedPropertiesWithoutUndo();

            PrefabUtility.SaveAsPrefabAsset(enemyProjGo, "Assets/Prefabs/Enemies/EnemyPlasmaProjectile.prefab");
            Object.DestroyImmediate(enemyProjGo);

            // 8. Redesigned Player Plasma Projectile Prefab (Electric Cyan #00D9FF)
            GameObject playerProjGo = new GameObject("PlayerPlasmaProjectile");
            playerProjGo.transform.localScale = new Vector3(0.80f, 0.60f, 1f);
            SpriteRenderer ppSr = playerProjGo.AddComponent<SpriteRenderer>();
            ppSr.sprite = playerPlasmaSprite;
            ppSr.color = Color.white;
            ppSr.sortingOrder = 9;
            CircleCollider2D ppCol = playerProjGo.AddComponent<CircleCollider2D>();
            ppCol.radius = 0.22f;
            ppCol.isTrigger = true;
            EnergyProjectile ppComp = playerProjGo.AddComponent<EnergyProjectile>();
            SerializedObject sPp = new SerializedObject(ppComp);
            sPp.FindProperty("isPlayerProjectile").boolValue = true;
            sPp.FindProperty("enemyPlasmaSprite").objectReferenceValue = enemyPlasmaSprite;
            sPp.FindProperty("playerPlasmaSprite").objectReferenceValue = playerPlasmaSprite;
            sPp.ApplyModifiedPropertiesWithoutUndo();

            PrefabUtility.SaveAsPrefabAsset(playerProjGo, "Assets/Prefabs/Enemies/PlayerPlasmaProjectile.prefab");
            Object.DestroyImmediate(playerProjGo);
        }

        private static AudioManager SetupAudioManagerInstance()
        {
            GameObject amGo = new GameObject("AudioManager");
            AudioManager am = amGo.AddComponent<AudioManager>();
            SerializedObject sAm = new SerializedObject(am);

            sAm.FindProperty("musicMainMenu").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Music/music_main_menu.wav");
            sAm.FindProperty("musicTraining").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Music/music_sector01_training.wav");
            sAm.FindProperty("musicReactor").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Music/music_sector02_reactor.wav");
            sAm.FindProperty("musicPowerGrid").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Music/music_sector03_powergrid.wav");
            sAm.FindProperty("musicQuantumCore").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Music/music_sector04_quantum.wav");
            sAm.FindProperty("musicEscapeBay").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Music/music_sector05_escapebay.wav");
            sAm.FindProperty("cueMissionComplete").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Music/music_mission_complete.wav");
            sAm.FindProperty("cueGameOver").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Music/music_game_over.wav");
            sAm.FindProperty("ambientSpaceHum").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Music/ambient_space_hum.wav");

            sAm.FindProperty("ambienceMachinery").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Ambience/sfx_ambience_machinery.wav");
            sAm.FindProperty("ambienceReactor").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Ambience/sfx_ambience_reactor.wav");
            sAm.FindProperty("ambienceGenerator").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Ambience/sfx_ambience_generator.wav");
            sAm.FindProperty("ambienceAlarm").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Ambience/sfx_ambience_alarm.wav");

            sAm.FindProperty("uiHoverSfx").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_ui_hover.wav");
            sAm.FindProperty("uiClickSfx").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_ui_click.wav");
            sAm.FindProperty("uiDeniedSfx").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_ui_denied.wav");
            sAm.FindProperty("menuTransitionSfx").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_menu_transition.wav");
            sAm.FindProperty("footstepSfx").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_footstep.wav");
            sAm.FindProperty("jumpSfx").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_jump.wav");
            sAm.FindProperty("landSfx").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_land.wav");
            sAm.FindProperty("gravitySwitchSfx").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_gravity_switch.wav");
            sAm.FindProperty("gravityReadySfx").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_gravity_ready.wav");
            sAm.FindProperty("hazardZapSfx").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_hazard_zap.wav");
            sAm.FindProperty("doorAirlockSfx").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_door_airlock.wav");
            sAm.FindProperty("checkpointSfx").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_checkpoint.wav");
            sAm.FindProperty("playerDeathSfx").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_player_death.wav");
            sAm.FindProperty("missionCompleteSfx").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/sfx_mission_complete.wav");

            sAm.ApplyModifiedPropertiesWithoutUndo();
            return am;
        }

        private static void SetupSceneBase(string sceneName, Vector2 camStartPos, Vector2 minBounds, Vector2 maxBounds, out GameObject envRoot, out GameObject hazardsRoot)
        {
            GameObject lmGo = new GameObject("LevelManager");
            lmGo.AddComponent<LevelManager>();

            SetupAudioManagerInstance();

            GameObject lpmGo = new GameObject("LevelProgressManager");
            lpmGo.AddComponent<LevelProgressManager>();

            int levelNum = LevelProgressManager.GetLevelIndexFromSceneName(sceneName);
            int chapterNum = levelNum > 0 ? LevelProgressManager.GetLevelMetadata(levelNum).ChapterNumber : 1;

            Color32 camBgCol       = new Color32(0x08, 0x0F, 0x1C, 0xFF);
            Color32 globalLightCol = new Color32(0xCC, 0xEC, 0xFF, 0xFF);
            float globalIntensity  = 0.94f;
            Color32 machLayerTint  = new Color32(0x90, 0xC8, 0xE8, 0xFF);
            Color32 accentLightCol = new Color32(0x00, 0xD9, 0xFF, 0xFF);
            Color dustTint         = new Color(0.0f, 0.85f, 1.0f, 0.30f);

            switch (chapterNum)
            {
                case 1: // Chapter 1: Awakening (Clean Laboratory, Cyan Illumination)
                    camBgCol       = new Color32(0x0A, 0x15, 0x26, 0xFF);
                    globalLightCol = new Color32(0xE5, 0xF6, 0xFF, 0xFF);
                    globalIntensity= 0.98f;
                    machLayerTint  = new Color32(0xB8, 0xE2, 0xFA, 0xFF);
                    accentLightCol = new Color32(0x00, 0xD9, 0xFF, 0xFF);
                    dustTint       = new Color(0.2f, 0.9f, 1.0f, 0.28f);
                    break;
                case 2: // Chapter 2: Security Breach (Power Grid, High-Voltage Blue & Cyan)
                    camBgCol       = new Color32(0x07, 0x10, 0x22, 0xFF);
                    globalLightCol = new Color32(0xC8, 0xE6, 0xFF, 0xFF);
                    globalIntensity= 0.93f;
                    machLayerTint  = new Color32(0x78, 0xB8, 0xFF, 0xFF);
                    accentLightCol = new Color32(0x00, 0xD9, 0xFF, 0xFF);
                    dustTint       = new Color(0.15f, 0.75f, 1.0f, 0.32f);
                    break;
                case 3: // Chapter 3: Reactor Crisis (Heavy Industrial Reactor, Orange & Red Heat)
                    camBgCol       = new Color32(0x14, 0x0C, 0x14, 0xFF);
                    globalLightCol = new Color32(0xFF, 0xE2, 0xCC, 0xFF);
                    globalIntensity= 0.92f;
                    machLayerTint  = new Color32(0xE8, 0xA8, 0x82, 0xFF);
                    accentLightCol = new Color32(0xFF, 0xAD, 0x42, 0xFF);
                    dustTint       = new Color(1.0f, 0.65f, 0.25f, 0.32f);
                    break;
                case 4: // Chapter 4: Lost Laboratory (Quantum Core, Energy Violet & Cyan)
                    camBgCol       = new Color32(0x0D, 0x09, 0x20, 0xFF);
                    globalLightCol = new Color32(0xE4, 0xD8, 0xFF, 0xFF);
                    globalIntensity= 0.94f;
                    machLayerTint  = new Color32(0xB8, 0x96, 0xFF, 0xFF);
                    accentLightCol = new Color32(0x94, 0x66, 0xFF, 0xFF);
                    dustTint       = new Color(0.65f, 0.45f, 1.0f, 0.34f);
                    break;
                case 5: // Chapter 5: Station Collapse (Damaged Industrial Sector, Emergency Red & Amber)
                case 6: // Chapter 6: Final Escape (Evacuation Bay & Outer Space Viewports)
                    camBgCol       = new Color32(0x16, 0x09, 0x12, 0xFF);
                    globalLightCol = new Color32(0xFF, 0xD8, 0xE0, 0xFF);
                    globalIntensity= 0.92f;
                    machLayerTint  = new Color32(0xE6, 0x8A, 0x9C, 0xFF);
                    accentLightCol = new Color32(0xFF, 0x40, 0x57, 0xFF);
                    dustTint       = new Color(1.0f, 0.35f, 0.40f, 0.32f);
                    break;
            }

            // Camera
            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            Camera cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 6.0f;
            cam.backgroundColor = camBgCol;
            cam.clearFlags = CameraClearFlags.SolidColor;
            camGo.transform.position = new Vector3(camStartPos.x, camStartPos.y, -10f);
            camGo.AddComponent<AudioListener>();

            UniversalAdditionalCameraData camData = camGo.GetComponent<UniversalAdditionalCameraData>();
            if (camData == null) camData = camGo.AddComponent<UniversalAdditionalCameraData>();

            CameraFollow camFollow = camGo.AddComponent<CameraFollow>();
            camFollow.SetBounds(minBounds, maxBounds);

            // Global 2D Light
            GameObject lightGo = new GameObject("Global Light 2D");
            Light2D light = lightGo.AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Global;
            light.color = globalLightCol;
            light.intensity = globalIntensity;

            float spanX = maxBounds.x - minBounds.x;
            float spanY = maxBounds.y - minBounds.y;
            float centerX = (minBounds.x + maxBounds.x) * 0.5f;
            float centerY = (minBounds.y + maxBounds.y) * 0.5f;

            // Layer 1 Background: Distant Space, Nebula & Station Grid with Parallax
            GameObject bgStarsGo = new GameObject("Background_Layer1_Stars");
            SpriteRenderer bgStarsSr = bgStarsGo.AddComponent<SpriteRenderer>();
            bgStarsSr.sprite = bgStarsSprite;
            bgStarsSr.drawMode = SpriteDrawMode.Tiled;
            bgStarsSr.size = new Vector2(spanX + 55f, Mathf.Max(32f, spanY + 24f));
            bgStarsSr.sortingOrder = -30;
            bgStarsGo.transform.position = new Vector3(centerX, centerY, 0f);
            ParallaxLayer p1 = bgStarsGo.AddComponent<ParallaxLayer>();
            SerializedObject p1Serial = new SerializedObject(p1);
            p1Serial.FindProperty("parallaxFactorX").floatValue = 0.06f;
            p1Serial.FindProperty("parallaxFactorY").floatValue = 0.02f;
            p1Serial.ApplyModifiedPropertiesWithoutUndo();

            // Layer 2 Midground: Station Superstructure
            GameObject bgMachGo = new GameObject("Background_Layer2_Machinery");
            SpriteRenderer bgMachSr = bgMachGo.AddComponent<SpriteRenderer>();
            bgMachSr.sprite = bgMachinerySprite;
            bgMachSr.drawMode = SpriteDrawMode.Tiled;
            bgMachSr.size = new Vector2(spanX + 44f, Mathf.Max(20f, spanY + 16f));
            bgMachSr.color = machLayerTint;
            bgMachSr.sortingOrder = -20;
            bgMachGo.transform.position = new Vector3(centerX, centerY, 0f);
            ParallaxLayer p2 = bgMachGo.AddComponent<ParallaxLayer>();
            SerializedObject p2Serial = new SerializedObject(p2);
            p2Serial.FindProperty("parallaxFactorX").floatValue = 0.22f;
            p2Serial.FindProperty("parallaxFactorY").floatValue = 0.06f;
            p2Serial.ApplyModifiedPropertiesWithoutUndo();

            // Layer 3 Near-Background Architectural Props
            PopulateSectorArchitecture(chapterNum, minBounds, maxBounds, accentLightCol);

            // Layer 4 Foreground Parallax
            if (pipesCablesSprite != null)
            {
                GameObject fgRoot = new GameObject("Foreground_Layer4_Parallax");
                fgRoot.transform.position = new Vector3(centerX, centerY, 0f);
                ParallaxLayer p4 = fgRoot.AddComponent<ParallaxLayer>();
                SerializedObject p4Serial = new SerializedObject(p4);
                p4Serial.FindProperty("parallaxFactorX").floatValue = 1.12f;
                p4Serial.FindProperty("parallaxFactorY").floatValue = 1.02f;
                p4Serial.ApplyModifiedPropertiesWithoutUndo();

                for (float fx = minBounds.x + 8f; fx < maxBounds.x - 4f; fx += 18f)
                {
                    GameObject fgPipe = new GameObject("FG_Overhead_Conduit");
                    fgPipe.transform.SetParent(fgRoot.transform, true);
                    fgPipe.transform.position = new Vector3(fx, maxBounds.y + 5.1f, 0f);
                    SpriteRenderer fgSr = fgPipe.AddComponent<SpriteRenderer>();
                    fgSr.sprite = pipesCablesSprite;
                    fgSr.drawMode = SpriteDrawMode.Tiled;
                    fgSr.size = new Vector2(6.0f, 0.8f);
                    fgSr.color = new Color32(0x0A, 0x12, 0x1E, 0xCC);
                    fgSr.sortingOrder = 14;
                }
            }

            // Ambient Dust Particles
            GameObject dustGo = new GameObject("Atmospheric_Dust_VFX");
            dustGo.transform.position = new Vector3(centerX, centerY, 0f);
            StationDustSpawner dustSpawner = dustGo.AddComponent<StationDustSpawner>();
            dustSpawner.SetDustColor(dustTint);

            envRoot = new GameObject("Environment");
            hazardsRoot = new GameObject("Hazards");
        }

        private static void PopulateSectorArchitecture(int chapterNum, Vector2 minBounds, Vector2 maxBounds, Color32 accentColor)
        {
            GameObject archRoot = new GameObject("Sector_Architectural_Props");
            Color32 bgPropTint = new Color32(0x9A, 0xB2, 0xC8, 0xCC);

            for (float x = minBounds.x + 7f; x < maxBounds.x - 4f; x += 12f)
            {
                int index = Mathf.RoundToInt((x - minBounds.x) / 12f);

                if (supportPillarSprite != null)
                {
                    GameObject pillarGo = new GameObject($"BG_SupportPillar_{index}");
                    pillarGo.transform.SetParent(archRoot.transform);
                    pillarGo.transform.position = new Vector3(x, 5.5f, 0f);
                    SpriteRenderer sr = pillarGo.AddComponent<SpriteRenderer>();
                    sr.sprite = supportPillarSprite;
                    sr.drawMode = SpriteDrawMode.Tiled;
                    sr.size = new Vector2(1.1f, 11.0f);
                    sr.color = bgPropTint;
                    sr.sortingOrder = -10;
                }

                if (pipesCablesSprite != null)
                {
                    GameObject pipeGo = new GameObject($"BG_PipesCables_{index}");
                    pipeGo.transform.SetParent(archRoot.transform);
                    pipeGo.transform.position = new Vector3(x + 6f, 9.8f, 0f);
                    SpriteRenderer sr = pipeGo.AddComponent<SpriteRenderer>();
                    sr.sprite = pipesCablesSprite;
                    sr.drawMode = SpriteDrawMode.Tiled;
                    sr.size = new Vector2(8.0f, 1.0f);
                    sr.color = bgPropTint;
                    sr.sortingOrder = -9;
                }

                float midX = x + 6f;
                Sprite heroSp = (index % 2 == 0) ? observationWindowSprite : gravityGeneratorSprite;
                if (chapterNum == 3) heroSp = (index % 2 == 0) ? ventilationFanSprite : reactorSprite;
                else if (chapterNum == 2) heroSp = (index % 2 == 0) ? gravityGeneratorSprite : ventilationFanSprite;

                if (heroSp != null)
                {
                    CreateBackgroundProp(archRoot, $"Sector_Fixture_{index}", heroSp, new Vector2(midX, 5.6f), new Color32(0xD0, 0xEC, 0xFF, 0xBB), -8);
                }
                CreateAmbientPointLight(archRoot, $"Sector_AmbientLight_{index}", new Vector2(midX, 5.8f), accentColor, 6.8f, 0.70f);
            }
        }

        private static GameObject CreateBackgroundProp(GameObject parent, string name, Sprite sprite, Vector2 pos, Color tint, int sortingOrder)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent.transform);
            go.transform.position = pos;
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = tint;
            sr.sortingOrder = sortingOrder;
            return go;
        }

        private static void CreateAmbientPointLight(GameObject parent, string name, Vector2 pos, Color32 color, float outerRadius, float intensity)
        {
            GameObject lGo = new GameObject(name);
            lGo.transform.SetParent(parent.transform);
            lGo.transform.position = pos;
            Light2D l2d = lGo.AddComponent<Light2D>();
            l2d.lightType = Light2D.LightType.Point;
            l2d.color = color;
            l2d.pointLightInnerRadius = 1.0f;
            l2d.pointLightOuterRadius = outerRadius;
            l2d.intensity = intensity;
            lGo.AddComponent<LightPulse2D>();
        }

        private static GameObject CreateBlock(GameObject parent, string name, Vector2 pos, Vector2 size, Color color, Sprite sprite = null)
        {
            GameObject block = new GameObject(name);
            block.transform.SetParent(parent.transform);
            block.transform.position = pos;
            block.layer = groundLayer;

            SpriteRenderer sr = block.AddComponent<SpriteRenderer>();
            sr.sprite = sprite != null ? sprite : floorSprite;
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = size;
            sr.color = color;
            sr.sortingOrder = 1;

            BoxCollider2D box = block.AddComponent<BoxCollider2D>();
            box.size = size;
            return block;
        }

        private static GameObject CreateLaser(GameObject parent, Vector2 pos, float height, float rotationDeg = 0f)
        {
            GameObject laserPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Hazards/LaserBarrier_Placeholder.prefab");
            GameObject laser = (GameObject)PrefabUtility.InstantiatePrefab(laserPrefab, parent.transform);
            laser.transform.position = pos;
            laser.transform.rotation = Quaternion.Euler(0f, 0f, rotationDeg);
            SpriteRenderer sr = laser.GetComponent<SpriteRenderer>();
            if (sr != null) sr.size = new Vector2(0.5f, height);
            BoxCollider2D col = laser.GetComponent<BoxCollider2D>();
            if (col != null) col.size = new Vector2(0.35f, height);
            return laser;
        }

        private static GameObject CreateMovingLaser(GameObject parent, Vector2 pos, Vector2 moveOffset, float height, float speed = 2.5f, float pause = 0.2f, float phase = 0f)
        {
            GameObject laser = CreateLaser(parent, pos, height);
            MovingHazard mh = laser.AddComponent<MovingHazard>();
            mh.MoveOffset = moveOffset;
            mh.Speed = speed;
            mh.PauseAtEnds = pause;
            mh.PhaseOffset = phase;
            return laser;
        }

        private static GameObject CreateTimedLaser(GameObject parent, Vector2 pos, float height, float onTime = 1.8f, float offTime = 1.6f, float phase = 0f, float rotationDeg = 0f)
        {
            GameObject laser = CreateLaser(parent, pos, height, rotationDeg);
            laser.name = "TimedLaser_Hazard";
            TimedLaserHazard tl = laser.AddComponent<TimedLaserHazard>();
            tl.ConfigureTiming(onTime, offTime, phase);
            return laser;
        }

        private static void CreateElectricFloor(GameObject parent, Vector2 pos, float width, float rotationDeg = 0f)
        {
            GameObject efPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Hazards/ElectricFloor_Placeholder.prefab");
            GameObject ef = (GameObject)PrefabUtility.InstantiatePrefab(efPrefab, parent.transform);
            ef.transform.position = pos;
            ef.transform.rotation = Quaternion.Euler(0f, 0f, rotationDeg);
            SpriteRenderer sr = ef.GetComponent<SpriteRenderer>();
            if (sr != null) sr.size = new Vector2(width, 0.8f);
            BoxCollider2D col = ef.GetComponent<BoxCollider2D>();
            if (col != null) col.size = new Vector2(width, 0.6f);
        }

        private static GameObject CreateSpikeTrap(GameObject parent, Vector2 pos, float width, float rotationDeg = 0f)
        {
            GameObject spikePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Hazards/SpikeTrap_Placeholder.prefab");
            GameObject spike = (GameObject)PrefabUtility.InstantiatePrefab(spikePrefab, parent.transform);
            spike.transform.position = pos;
            spike.transform.rotation = Quaternion.Euler(0f, 0f, rotationDeg);
            SpriteRenderer sr = spike.GetComponent<SpriteRenderer>();
            if (sr != null) sr.size = new Vector2(width, 0.5f);
            BoxCollider2D col = spike.GetComponent<BoxCollider2D>();
            if (col != null) col.size = new Vector2(width, 0.5f);
            return spike;
        }

        private static GameObject CreateFallingPlatform(GameObject parent, Vector2 pos, float width = 3.2f)
        {
            GameObject block = CreateBlock(parent, "FallingPlatform", pos, new Vector2(width, 0.7f), new Color32(0xFF, 0xAD, 0x42, 0xFF), platformSprite);
            block.AddComponent<FallingPlatform>();
            return block;
        }

        private static GameObject CreateMovingPlatform(GameObject parent, Vector2 pos, Vector2 moveOffset, float width = 3.5f, float speed = 2.2f)
        {
            GameObject block = CreateBlock(parent, "MovingPlatform", pos, new Vector2(width, 0.8f), new Color32(0x88, 0xE8, 0xFF, 0xFF), platformSprite);
            MovingPlatform mp = block.AddComponent<MovingPlatform>();
            mp.MoveOffset = moveOffset;
            mp.Speed = speed;
            return block;
        }

        private static GameObject CreateFallingDebris(GameObject parent, Vector2 pos, float fallSpanY = -4.5f, float speed = 3.2f, float phase = 0f)
        {
            GameObject debris = CreateSpikeTrap(parent, pos, 1.4f, 180f);
            debris.name = "FallingDebris_Hazard";
            MovingHazard mh = debris.AddComponent<MovingHazard>();
            mh.MoveOffset = new Vector2(0f, fallSpanY);
            mh.Speed = speed;
            mh.PauseAtEnds = 0.25f;
            mh.PhaseOffset = phase;
            return debris;
        }

        private static GravityZone CreateGravityZone(GameObject parent, Vector2 pos, Vector2 size, GravityZoneMode mode, CardinalGravity forcedDir = CardinalGravity.Up, bool attract = true)
        {
            GameObject zoneGo = new GameObject($"GravityZone_{mode}");
            zoneGo.transform.SetParent(parent.transform);
            zoneGo.transform.position = pos;

            SpriteRenderer sr = zoneGo.AddComponent<SpriteRenderer>();
            sr.sprite = ringSprite != null ? ringSprite : platformSprite;
            sr.drawMode = SpriteDrawMode.Simple;
            zoneGo.transform.localScale = new Vector3(
                mode == GravityZoneMode.GravityMineField ? 0.65f : size.x * 0.25f,
                mode == GravityZoneMode.GravityMineField ? 0.65f : size.y * 0.25f,
                1f);
            sr.sortingOrder = 0;

            if (mode == GravityZoneMode.MagneticField)
                sr.color = new Color32(0x94, 0x66, 0xFF, 0x55);
            else if (mode == GravityZoneMode.ZeroGravityZone)
                sr.color = new Color32(0x00, 0xD9, 0xFF, 0x44);
            else if (mode == GravityZoneMode.GravityDistortion)
                sr.color = new Color32(0xFF, 0xAD, 0x42, 0x55);
            else
                sr.color = new Color32(0xFF, 0x40, 0x57, 0xCC);

            BoxCollider2D col = zoneGo.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = mode == GravityZoneMode.GravityMineField ? new Vector2(4.5f, 4.5f) : new Vector2(4f, 4f);

            GravityZone gz = zoneGo.AddComponent<GravityZone>();
            gz.ConfigureZone(mode, forcedDir, attract, 16f);
            return gz;
        }

        private static DoorController CreatePuzzleDoorAndSwitch(GameObject envParent, Vector2 switchPos, Vector2 blockerPos, Vector2 blockerSize, bool isKeycard = false, Checkpoint linkedCp = null)
        {
            GameObject blocker = CreateBlock(envParent, "Locked_Energy_Door", blockerPos, blockerSize, new Color32(0xFF, 0x40, 0x57, 0xEE), doorSprite);

            GameObject swGo = new GameObject(isKeycard ? "Security_Keycard" : "Puzzle_Switch");
            swGo.transform.SetParent(envParent.transform);
            swGo.transform.position = switchPos;
            SpriteRenderer sr = swGo.AddComponent<SpriteRenderer>();
            sr.sprite = isKeycard ? unlockIconSprite : terminalSprite;
            sr.color = isKeycard ? new Color32(0xFF, 0xAD, 0x42, 0xFF) : new Color32(0x00, 0xD9, 0xFF, 0xFF);
            sr.sortingOrder = 4;

            BoxCollider2D col = swGo.AddComponent<BoxCollider2D>();
            col.size = new Vector2(1.2f, 1.2f);
            col.isTrigger = true;

            DoorController dc = swGo.AddComponent<DoorController>();
            dc.ConfigureSwitch(blocker, linkedCp, isKeycard);
            return dc;
        }

        private static WeaponPickup CreateWeaponPickupPedestal(GameObject parent, Vector2 pos)
        {
            GameObject pedGo = new GameObject("EnergyBlaster_PickupPedestal");
            pedGo.transform.SetParent(parent.transform);
            pedGo.transform.position = pos;

            SpriteRenderer sr = pedGo.AddComponent<SpriteRenderer>();
            sr.sprite = gravityGeneratorSprite != null ? gravityGeneratorSprite : terminalSprite;
            sr.color = new Color32(0x00, 0xD9, 0xFF, 0xFF);
            sr.sortingOrder = 4;
            pedGo.transform.localScale = new Vector3(0.65f, 0.65f, 1f);

            BoxCollider2D col = pedGo.AddComponent<BoxCollider2D>();
            col.size = new Vector2(1.8f, 1.8f);
            col.isTrigger = true;

            Light2D l2d = pedGo.AddComponent<Light2D>();
            l2d.lightType = Light2D.LightType.Point;
            l2d.color = new Color32(0x00, 0xD9, 0xFF, 0xFF);
            l2d.pointLightInnerRadius = 0.6f;
            l2d.pointLightOuterRadius = 4.2f;
            l2d.intensity = 1.4f;

            return pedGo.AddComponent<WeaponPickup>();
        }

        private static EnemyBase CreateEnemy(GameObject parent, EnemyArchetype type, Vector2 pos, Vector2 offsetA, Vector2 offsetB)
        {
            GameObject enemyGo = new GameObject($"Enemy_{type}");
            enemyGo.transform.SetParent(parent.transform);
            enemyGo.transform.position = pos;

            SpriteRenderer sr = enemyGo.AddComponent<SpriteRenderer>();
            sr.sortingOrder = 4;

            BoxCollider2D col = enemyGo.AddComponent<BoxCollider2D>();
            col.size = new Vector2(0.95f, 1.15f);
            col.isTrigger = true;

            HealthController hc = enemyGo.AddComponent<HealthController>();
            EnemyBase ai = null;

            switch (type)
            {
                case EnemyArchetype.PatrolRobot:
                    sr.sprite = gravityGeneratorSprite != null ? gravityGeneratorSprite : astronautIdleSprite;
                    sr.color = new Color32(0xFF, 0x60, 0x42, 0xFF);
                    enemyGo.transform.localScale = new Vector3(0.55f, 0.55f, 1f);
                    ai = enemyGo.AddComponent<PatrolRobotAI>();
                    break;

                case EnemyArchetype.SecurityDrone:
                    sr.sprite = droneIdleSprite != null ? droneIdleSprite : ventilationFanSprite;
                    sr.color = Color.white;
                    sr.sortingOrder = 6;
                    enemyGo.transform.localScale = Vector3.one;
                    col.size = new Vector2(0.95f, 0.85f);
                    hc.SetMaxHealth(25f);
                    DroneAI droneAi = enemyGo.AddComponent<DroneAI>();
                    SerializedObject sDrone = new SerializedObject(droneAi);
                    sDrone.FindProperty("idleSprite").objectReferenceValue = droneIdleSprite;
                    sDrone.FindProperty("alertSprite").objectReferenceValue = droneAlertSprite;
                    sDrone.FindProperty("attackSprite").objectReferenceValue = droneAttackSprite;
                    sDrone.FindProperty("muzzleFlashSprite").objectReferenceValue = muzzleFlashSprite;
                    sDrone.ApplyModifiedPropertiesWithoutUndo();
                    droneAi.InitializeVisualsIfNeeded();
                    ai = droneAi;
                    break;

                case EnemyArchetype.AutoTurret:
                    sr.sprite = terminalSprite != null ? terminalSprite : gravityGeneratorSprite;
                    sr.color = new Color32(0xFF, 0x40, 0x57, 0xFF);
                    enemyGo.transform.localScale = new Vector3(0.60f, 0.60f, 1f);
                    ai = enemyGo.AddComponent<TurretAI>();
                    break;

                case EnemyArchetype.ShieldRobot:
                    sr.sprite = reactorSprite != null ? reactorSprite : gravityGeneratorSprite;
                    sr.color = new Color32(0xFF, 0xAD, 0x42, 0xFF);
                    enemyGo.transform.localScale = new Vector3(0.55f, 0.55f, 1f);
                    ai = enemyGo.AddComponent<ShieldRobotAI>();
                    break;

                case EnemyArchetype.ExperimentalCreature:
                    sr.sprite = astronautIdleSprite;
                    sr.color = new Color32(0x94, 0x66, 0xFF, 0xFF);
                    enemyGo.transform.localScale = new Vector3(0.85f, 0.75f, 1f);
                    CreatureAI cFast = enemyGo.AddComponent<CreatureAI>();
                    cFast.IsCamouflagedVariant = false;
                    ai = cFast;
                    break;

                case EnemyArchetype.CamouflageEnemy:
                    sr.sprite = astronautIdleSprite;
                    sr.color = new Color(0.4f, 1.0f, 0.85f, 0.14f);
                    enemyGo.transform.localScale = new Vector3(0.85f, 0.75f, 1f);
                    CreatureAI cCamo = enemyGo.AddComponent<CreatureAI>();
                    cCamo.IsCamouflagedVariant = true;
                    ai = cCamo;
                    break;
            }

            if (ai != null)
            {
                ai.ConfigurePatrolBounds(offsetA, offsetB, type == EnemyArchetype.ExperimentalCreature ? 4.2f : 2.4f);
                GameObject enemyProjPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/EnemyPlasmaProjectile.prefab");
                if (enemyProjPrefab != null)
                {
                    SerializedObject sAi = new SerializedObject(ai);
                    SerializedProperty epProp = sAi.FindProperty("enemyProjectilePrefab");
                    if (epProp != null)
                    {
                        epProp.objectReferenceValue = enemyProjPrefab;
                        sAi.ApplyModifiedPropertiesWithoutUndo();
                    }
                }
            }

            return ai;
        }

        private static BossController CreateBoss(GameObject parent, BossType type, Vector2 pos, Checkpoint cpToUnlock, ExitDoor doorToUnlock)
        {
            GameObject bossGo = new GameObject($"Boss_{type}");
            bossGo.transform.SetParent(parent.transform);
            bossGo.transform.position = pos;

            SpriteRenderer sr = bossGo.AddComponent<SpriteRenderer>();
            sr.sprite = reactorSprite != null ? reactorSprite : gravityGeneratorSprite;
            sr.sortingOrder = 5;

            switch (type)
            {
                case BossType.SecurityGuardian_L10:
                    sr.color = new Color32(0x00, 0xD9, 0xFF, 0xFF);
                    bossGo.transform.localScale = new Vector3(0.95f, 0.95f, 1f);
                    break;
                case BossType.ReactorSentinel_L15:
                    sr.color = new Color32(0xFF, 0xAD, 0x42, 0xFF);
                    bossGo.transform.localScale = new Vector3(1.05f, 1.05f, 1f);
                    break;
                case BossType.ExperimentX_L20:
                    sr.sprite = astronautIdleSprite != null ? astronautIdleSprite : reactorSprite;
                    sr.color = new Color32(0x94, 0x66, 0xFF, 0xFF);
                    bossGo.transform.localScale = new Vector3(1.55f, 1.55f, 1f);
                    break;
                case BossType.DefenseCore_L25:
                    sr.sprite = ringSprite != null ? ringSprite : reactorSprite;
                    sr.color = new Color32(0xFF, 0x40, 0x57, 0xFF);
                    bossGo.transform.localScale = new Vector3(1.15f, 1.15f, 1f);
                    break;
                case BossType.Nova07Overlord_L30:
                    sr.color = new Color32(0xFF, 0x28, 0x66, 0xFF);
                    bossGo.transform.localScale = new Vector3(1.25f, 1.25f, 1f);
                    break;
            }

            BoxCollider2D col = bossGo.AddComponent<BoxCollider2D>();
            col.size = new Vector2(1.8f, 1.8f);
            col.isTrigger = true;

            bossGo.AddComponent<HealthController>();
            BossController bc = bossGo.AddComponent<BossController>();
            bc.ConfigureBossArchetype(type);
            bc.LinkExitAndCheckpoint(cpToUnlock, doorToUnlock);
            GameObject enemyProjPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/EnemyPlasmaProjectile.prefab");
            if (enemyProjPrefab != null)
            {
                SerializedObject sBc = new SerializedObject(bc);
                SerializedProperty bpProp = sBc.FindProperty("bossProjectilePrefab");
                if (bpProp != null)
                {
                    bpProp.objectReferenceValue = enemyProjPrefab;
                    sBc.ApplyModifiedPropertiesWithoutUndo();
                }
            }

            Light2D bossLight = bossGo.AddComponent<Light2D>();
            bossLight.lightType = Light2D.LightType.Point;
            bossLight.color = sr.color;
            bossLight.pointLightInnerRadius = 1.0f;
            bossLight.pointLightOuterRadius = 5.5f;
            bossLight.intensity = 1.45f;

            return bc;
        }

        private static GameObject CreateDoor(GameObject parent, Vector2 pos, string nextScene, Checkpoint requiredCheckpoint = null)
        {
            GameObject doorPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Environment/ExitDoor.prefab");
            GameObject door = (GameObject)PrefabUtility.InstantiatePrefab(doorPrefab, parent.transform);
            door.transform.position = pos;
            ExitDoor exit = door.GetComponent<ExitDoor>();
            if (exit != null)
            {
                exit.SetNextScene(nextScene);
                if (requiredCheckpoint != null)
                {
                    exit.SetRequiredCheckpoint(requiredCheckpoint);
                }
            }
            return door;
        }

        private static Checkpoint CreateCheckpoint(GameObject parent, Vector2 pos)
        {
            GameObject cpPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Environment/Checkpoint_Placeholder.prefab");
            GameObject cp = (GameObject)PrefabUtility.InstantiatePrefab(cpPrefab, parent.transform);
            cp.transform.position = pos;
            return cp.GetComponent<Checkpoint>();
        }

        private static void CreateEmergencyStrobe(GameObject parent, Vector2 pos)
        {
            GameObject strobeGo = new GameObject("Emergency_Strobe");
            strobeGo.transform.SetParent(parent.transform);
            strobeGo.transform.position = pos;

            Light2D l2d = strobeGo.AddComponent<Light2D>();
            l2d.lightType = Light2D.LightType.Point;
            l2d.color = new Color32(0xFF, 0x34, 0x34, 0xFF);
            l2d.pointLightInnerRadius = 0.5f;
            l2d.pointLightOuterRadius = 4.5f;
            l2d.intensity = 1.5f;

            strobeGo.AddComponent<EmergencyLightFlicker>();
        }

        private static void CreateTutorialSign(GameObject parent, Vector2 pos, string title, string message, bool inverted = false)
        {
            GameObject signGo = new GameObject("TutorialSign_" + title.Replace(" ", "").Replace("<", "").Replace(">", "").Replace("/", "").Replace("=", ""));
            signGo.transform.SetParent(parent.transform);
            signGo.transform.position = pos;
            if (inverted) signGo.transform.rotation = Quaternion.Euler(0f, 0f, 180f);

            SpriteRenderer sr = signGo.AddComponent<SpriteRenderer>();
            sr.sprite = signSprite;
            sr.sortingOrder = 3;

            Light2D light = signGo.AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Point;
            light.color = new Color32(0x00, 0xD9, 0xFF, 0xFF);
            light.pointLightInnerRadius = 0.5f;
            light.pointLightOuterRadius = 3.6f;
            light.intensity = 1.3f;

            GameObject canvasGo = new GameObject("Sign_Canvas");
            canvasGo.transform.SetParent(signGo.transform, false);
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = 4;
            RectTransform rt = canvasGo.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(360f, 148f);
            rt.localScale = new Vector3(0.009f, 0.009f, 1f);
            rt.anchoredPosition = new Vector2(0f, 0.25f);

            GameObject bgGo = new GameObject("Sign_Backdrop");
            bgGo.transform.SetParent(canvasGo.transform, false);
            RectTransform bgRt = bgGo.AddComponent<RectTransform>();
            bgRt.anchorMin = Vector2.zero;
            bgRt.anchorMax = Vector2.one;
            bgRt.offsetMin = Vector2.zero;
            bgRt.offsetMax = Vector2.zero;
            Image bgImg = bgGo.AddComponent<Image>();
            bgImg.color = Color.white;
            if (panelFrameSprite != null)
            {
                bgImg.sprite = panelFrameSprite;
                bgImg.type = Image.Type.Sliced;
            }

            UIBuilderHelper.CreatePanel(canvasGo, "TopAccent", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(-130f, -8f), new Vector2(130f, -5f), new Color32(0x00, 0xD9, 0xFF, 0xFF));
            UIBuilderHelper.CreatePanel(canvasGo, "HeaderDivider", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-150f, 14f), new Vector2(150f, 15.5f), new Color32(0x26, 0x39, 0x4A, 0xCC));

            GameObject titleGo = new GameObject("Title");
            titleGo.transform.SetParent(canvasGo.transform, false);
            Text tTxt = titleGo.AddComponent<Text>();
            tTxt.text = $"◆  {title.ToUpper()}  ◆";
            tTxt.font = UIBuilderHelper.GetDefaultFont();
            tTxt.fontSize = 20;
            tTxt.fontStyle = FontStyle.Bold;
            tTxt.alignment = TextAnchor.MiddleCenter;
            tTxt.color = new Color32(0x00, 0xD9, 0xFF, 0xFF);
            RectTransform tRt = titleGo.GetComponent<RectTransform>();
            tRt.sizeDelta = new Vector2(330f, 34f);
            tRt.anchoredPosition = new Vector2(0f, 36f);

            GameObject msgGo = new GameObject("Message");
            msgGo.transform.SetParent(canvasGo.transform, false);
            Text mTxt = msgGo.AddComponent<Text>();
            mTxt.text = message;
            mTxt.font = UIBuilderHelper.GetDefaultFont();
            mTxt.fontSize = 16;
            mTxt.fontStyle = FontStyle.Bold;
            mTxt.alignment = TextAnchor.MiddleCenter;
            mTxt.color = new Color32(0xE5, 0xF4, 0xFF, 0xFF);
            RectTransform mRt = msgGo.GetComponent<RectTransform>();
            mRt.sizeDelta = new Vector2(330f, 70f);
            mRt.anchoredPosition = new Vector2(0f, -22f);

            TutorialSign signComp = signGo.AddComponent<TutorialSign>();
            SerializedObject so = new SerializedObject(signComp);
            so.FindProperty("title").stringValue = title;
            so.FindProperty("message").stringValue = message;
            so.FindProperty("titleText").objectReferenceValue = tTxt;
            so.FindProperty("messageText").objectReferenceValue = mTxt;
            so.FindProperty("displayRenderer").objectReferenceValue = sr;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void CreateEscapePod(GameObject parent, Vector2 pos)
        {
            GameObject podGo = new GameObject("Escape_Pod");
            podGo.transform.SetParent(parent.transform);
            podGo.transform.position = pos;

            SpriteRenderer sr = podGo.AddComponent<SpriteRenderer>();
            sr.sprite = escapePodSprite;
            sr.sortingOrder = 2;

            Light2D light = podGo.AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Point;
            light.color = new Color32(0x37, 0xD9, 0xFF, 0xFF);
            light.pointLightInnerRadius = 0.8f;
            light.pointLightOuterRadius = 4.5f;
            light.intensity = 1.3f;
            podGo.AddComponent<LightPulse2D>();
        }

        // =========================================================================
        // 30-LEVEL CAMPAIGN BUILDER (6 THEMED CHAPTERS, NO ROTATING ROOMS)
        // =========================================================================

        private static void BuildAll30Levels()
        {
            EnsureDirectory("Assets/Scenes");

            for (int levelNum = 1; levelNum <= LevelProgressManager.MaxLevels; levelNum++)
            {
                BuildSingleLevel(levelNum);
            }
        }

        private static void BuildSingleLevel(int levelNum)
        {
            var meta = LevelProgressManager.GetLevelMetadata(levelNum);
            string sceneName = $"Level{levelNum:D2}";
            string nextScene = levelNum < LevelProgressManager.MaxLevels ? $"Level{(levelNum + 1):D2}" : "Victory";

            UnityEngine.SceneManagement.Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            float levelLength = 54f + (levelNum * 1.1f);
            if (LevelProgressManager.IsBossLevel(levelNum)) levelLength = 42f; // Dedicated high-clarity boss arena length

            SetupSceneBase(sceneName, new Vector2(3f, 5f), new Vector2(0f, 3.0f), new Vector2(levelLength - 4f, 8.5f), out GameObject envRoot, out GameObject hazardsRoot);
            SetupGameplayUI($"LEVEL {levelNum:D2}: {meta.LevelTitle.ToUpper()}");

            Color whiteTint = Color.white;

            // Outer Perimeter Structural Walls & Ceiling (Stationary architecture — never rotates!)
            CreateBlock(envRoot, "Wall_Left", new Vector2(-0.5f, 6.0f), new Vector2(1f, 15f), whiteTint, wallSprite);
            CreateBlock(envRoot, "Wall_Right", new Vector2(levelLength + 0.5f, 6.0f), new Vector2(1f, 15f), whiteTint, wallSprite);
            CreateBlock(envRoot, "Ceiling_Main", new Vector2(levelLength * 0.5f, 12.5f), new Vector2(levelLength + 2f, 1f), whiteTint, ceilingSprite);

            // Starting Safe Zone
            CreateBlock(envRoot, "Floor_Start", new Vector2(5.5f, -0.5f), new Vector2(12f, 1f), whiteTint, floorSprite);
            // Ending Exit Safe Zone
            CreateBlock(envRoot, "Floor_Exit", new Vector2(levelLength - 5.5f, -0.5f), new Vector2(12f, 1f), whiteTint, floorSprite);

            // Spawn Player
            GameObject player = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
            player.name = "Player";
            player.transform.position = new Vector2(2.2f, 1.0f);

            // Ensure binary vs 4-direction gravity is pre-configured on the scene instance as well
            GravityController360 gc360 = player.GetComponent<GravityController360>();
            if (gc360 != null)
            {
                gc360.Enable360Controls = (levelNum >= 3);
            }

            Checkpoint requiredCp = null;

            // Build Unique Level Layout, Puzzles, Hazards, Enemies, or Boss Arena
            switch (levelNum)
            {
                case 1: // LEVEL 01 — First Steps (Movement, jumping, basic gravity flip UP/DOWN)
                    CreateTutorialSign(envRoot, new Vector2(4.0f, 1.3f), "01 FIRST STEPS", "[A/D] Move   [W] Jump\n[SPACE] Flip Gravity UP/DOWN");
                    CreateBlock(envRoot, "Floor_Mid1", new Vector2(18f, -0.5f), new Vector2(13f, 1f), whiteTint, floorSprite);
                    CreateBlock(envRoot, "Step_1", new Vector2(15f, 1.8f), new Vector2(3.5f, 0.8f), whiteTint, platformSprite);
                    CreateBlock(envRoot, "Step_2", new Vector2(21f, 3.4f), new Vector2(3.5f, 0.8f), whiteTint, platformSprite);
                    CreateBlock(envRoot, "Bulkhead_Gate", new Vector2(28f, 3.5f), new Vector2(1.8f, 7.2f), whiteTint, wallSprite);
                    CreateTutorialSign(envRoot, new Vector2(25.5f, 1.3f), "GRAVITY INVERSION", "Press [SPACE] to walk on the ceiling\nand bypass the bulkhead!");
                    CreateBlock(envRoot, "Floor_Mid2", new Vector2(38f, -0.5f), new Vector2(14f, 1f), whiteTint, floorSprite);
                    CreateBlock(envRoot, "Platform_CP", new Vector2(38f, 4.5f), new Vector2(4.5f, 0.8f), whiteTint, platformSprite);
                    requiredCp = CreateCheckpoint(envRoot, new Vector2(38f, 5.7f));
                    break;

                case 2: // LEVEL 02 — Upside Down (Ceiling movement and simple gap crossing)
                    CreateTutorialSign(envRoot, new Vector2(4.5f, 1.3f), "02 UPSIDE DOWN", "Flip to the ceiling [SPACE] to cross\nhigh-voltage floor chasms.");
                    CreateElectricFloor(hazardsRoot, new Vector2(16f, 0.1f), 9f);
                    CreateBlock(envRoot, "Ceiling_Divider_1", new Vector2(22f, 9.8f), new Vector2(1.5f, 4.2f), whiteTint, wallSprite);
                    CreateBlock(envRoot, "Mid_Island", new Vector2(22f, 3.0f), new Vector2(5.5f, 0.8f), whiteTint, platformSprite);
                    CreateElectricFloor(hazardsRoot, new Vector2(30f, 0.1f), 11f);
                    CreateBlock(envRoot, "Platform_CP", new Vector2(36f, 4.5f), new Vector2(5.0f, 0.8f), whiteTint, platformSprite);
                    requiredCp = CreateCheckpoint(envRoot, new Vector2(36f, 5.7f));
                    CreateElectricFloor(hazardsRoot, new Vector2(43f, 0.1f), 7f);
                    break;

                case 3: // LEVEL 03 — Four Directions (Unlock LEFT and RIGHT gravity; walk on walls)
                    CreateTutorialSign(envRoot, new Vector2(4.5f, 1.3f), "03 FOUR DIRECTIONS", "4-WAY GRAVITY UNLOCKED!\n[Q / E] Rotate Gravity 90° (WALLS)\n[SPACE] Flip 180°   [R] Reset Down");
                    CreateElectricFloor(hazardsRoot, new Vector2(18f, 0.1f), 12f);
                    // Vertical Wall-Walking Shaft
                    CreateBlock(envRoot, "Vertical_Wall_Left", new Vector2(15f, 5.5f), new Vector2(1.2f, 8.5f), whiteTint, wallSprite);
                    CreateBlock(envRoot, "Vertical_Wall_Right", new Vector2(25f, 6.2f), new Vector2(1.2f, 8.5f), whiteTint, wallSprite);
                    CreateLaser(hazardsRoot, new Vector2(20f, 9.5f), 4.0f);
                    CreateBlock(envRoot, "Platform_CP", new Vector2(35f, 5.2f), new Vector2(5.5f, 0.8f), whiteTint, platformSprite);
                    requiredCp = CreateCheckpoint(envRoot, new Vector2(35f, 6.4f));
                    CreateElectricFloor(hazardsRoot, new Vector2(44f, 0.1f), 9f);
                    CreateBlock(envRoot, "Wall_Bridge", new Vector2(44f, 6.0f), new Vector2(1.2f, 7.0f), whiteTint, wallSprite);
                    break;

                case 4: // LEVEL 04 — Laser Corridor (Navigate laser hazards using directional gravity)
                    CreateTutorialSign(envRoot, new Vector2(4.5f, 1.3f), "04 LASER CORRIDOR", "Use 4-direction gravity [Q/E/SPACE]\nto weave around oscillating lasers.");
                    CreateElectricFloor(hazardsRoot, new Vector2(18f, 0.1f), 12f);
                    CreateMovingLaser(hazardsRoot, new Vector2(18f, 8.5f), new Vector2(0f, -3.5f), 3.0f, 2.3f);
                    CreateBlock(envRoot, "Floor_Mid", new Vector2(30f, -0.5f), new Vector2(10f, 1f), whiteTint, floorSprite);
                    CreateMovingLaser(hazardsRoot, new Vector2(30f, 5.5f), new Vector2(0f, 3.5f), 3.2f, 2.5f);
                    CreateBlock(envRoot, "Platform_CP", new Vector2(40f, 4.5f), new Vector2(5.5f, 0.8f), whiteTint, platformSprite);
                    requiredCp = CreateCheckpoint(envRoot, new Vector2(40f, 5.7f));
                    CreateElectricFloor(hazardsRoot, new Vector2(48f, 0.1f), 8f);
                    break;

                case 5: // LEVEL 05 — First Contact (Unlock Energy Blaster and defeat first Patrol Robot)
                    CreateTutorialSign(envRoot, new Vector2(4.5f, 1.3f), "05 FIRST CONTACT", "Collect the ENERGY BLASTER ahead!\nAim with Mouse & Fire with [LEFT CLICK] or [F].");
                    CreateWeaponPickupPedestal(envRoot, new Vector2(9.0f, 1.2f));
                    CreateBlock(envRoot, "Combat_Deck_1", new Vector2(21f, -0.5f), new Vector2(16f, 1f), whiteTint, floorSprite);
                    CreateEnemy(hazardsRoot, EnemyArchetype.PatrolRobot, new Vector2(21f, 0.8f), new Vector2(-4f, 0f), new Vector2(4f, 0f));
                    CreateBlock(envRoot, "Platform_CP", new Vector2(35f, 4.0f), new Vector2(5.5f, 0.8f), whiteTint, platformSprite);
                    requiredCp = CreateCheckpoint(envRoot, new Vector2(35f, 5.2f));
                    CreateBlock(envRoot, "Combat_Deck_2", new Vector2(45f, -0.5f), new Vector2(12f, 1f), whiteTint, floorSprite);
                    CreateEnemy(hazardsRoot, EnemyArchetype.PatrolRobot, new Vector2(45f, 0.8f), new Vector2(-3.5f, 0f), new Vector2(3.5f, 0f));
                    break;

                case 6: // LEVEL 06 — Drone Patrol (Introduce flying Security Drones and multi-surface movement)
                    CreateTutorialSign(envRoot, new Vector2(4.5f, 1.3f), "06 DRONE PATROL", "Flying Security Drones track & fire!\nUse ceiling & wall gravity to outmaneuver.");
                    CreateElectricFloor(hazardsRoot, new Vector2(18f, 0.1f), 11f);
                    CreateBlock(envRoot, "Catwalk_1", new Vector2(18f, 4.5f), new Vector2(6f, 0.8f), whiteTint, platformSprite);
                    CreateEnemy(hazardsRoot, EnemyArchetype.SecurityDrone, new Vector2(21f, 7.5f), new Vector2(-4f, -1f), new Vector2(4f, 1f));
                    CreateBlock(envRoot, "Platform_CP", new Vector2(34f, 4.2f), new Vector2(5.5f, 0.8f), whiteTint, platformSprite);
                    requiredCp = CreateCheckpoint(envRoot, new Vector2(34f, 5.4f));
                    CreateEnemy(hazardsRoot, EnemyArchetype.SecurityDrone, new Vector2(44f, 6.5f), new Vector2(-4f, 0f), new Vector2(4f, 0f));
                    CreateBlock(envRoot, "Floor_Approach", new Vector2(45f, -0.5f), new Vector2(11f, 1f), whiteTint, floorSprite);
                    break;

                case 7: // LEVEL 07 — Electric Factory (Electric floors, moving platforms, and gravity timing)
                    CreateTutorialSign(envRoot, new Vector2(4.5f, 1.3f), "07 ELECTRIC FACTORY", "Ride Moving Platforms above the\nelectric grid and eliminate Patrol units.");
                    CreateElectricFloor(hazardsRoot, new Vector2(25f, 0.1f), 26f);
                    CreateMovingPlatform(envRoot, new Vector2(15f, 3.2f), new Vector2(7f, 0f), 4.0f, 2.4f);
                    CreateBlock(envRoot, "Platform_CP", new Vector2(29f, 5.0f), new Vector2(5.5f, 0.8f), whiteTint, platformSprite);
                    requiredCp = CreateCheckpoint(envRoot, new Vector2(29f, 6.2f));
                    CreateEnemy(hazardsRoot, EnemyArchetype.SecurityDrone, new Vector2(36f, 8.2f), new Vector2(-3f, 0f), new Vector2(3f, 0f));
                    CreateMovingPlatform(envRoot, new Vector2(38f, 3.5f), new Vector2(8f, 0f), 4.0f, 2.5f);
                    break;

                case 8: // LEVEL 08 — Turret Defense (Auto Turrets requiring wall and ceiling angles)
                    CreateTutorialSign(envRoot, new Vector2(4.5f, 1.3f), "08 TURRET DEFENSE", "Auto Turrets lock onto your position!\nAttack from walls or ceiling cover.");
                    CreateBlock(envRoot, "Turret_Deck_1", new Vector2(20f, -0.5f), new Vector2(14f, 1f), whiteTint, floorSprite);
                    CreateEnemy(hazardsRoot, EnemyArchetype.AutoTurret, new Vector2(23f, 0.8f), Vector2.zero, Vector2.zero);
                    CreateBlock(envRoot, "Cover_Wall", new Vector2(17f, 4.5f), new Vector2(1.2f, 4.5f), whiteTint, wallSprite);
                    CreateBlock(envRoot, "Platform_CP", new Vector2(34f, 4.8f), new Vector2(5.5f, 0.8f), whiteTint, platformSprite);
                    requiredCp = CreateCheckpoint(envRoot, new Vector2(34f, 6.0f));
                    CreateBlock(envRoot, "Turret_Mount_High", new Vector2(45f, 8.5f), new Vector2(4.5f, 0.8f), whiteTint, platformSprite);
                    CreateEnemy(hazardsRoot, EnemyArchetype.AutoTurret, new Vector2(45f, 9.6f), Vector2.zero, Vector2.zero);
                    CreateBlock(envRoot, "Floor_Run", new Vector2(45f, -0.5f), new Vector2(12f, 1f), whiteTint, floorSprite);
                    break;

                case 9: // LEVEL 09 — Locked Sector (Switch puzzles, locked doors, and enemy guards)
                    CreateTutorialSign(envRoot, new Vector2(4.5f, 1.3f), "09 LOCKED SECTOR", "Touch or shoot the Cyan Puzzle Switch\nto unseal the high-security energy door!");
                    CreateBlock(envRoot, "Floor_Mid", new Vector2(24f, -0.5f), new Vector2(22f, 1f), whiteTint, floorSprite);
                    CreateEnemy(hazardsRoot, EnemyArchetype.PatrolRobot, new Vector2(20f, 0.8f), new Vector2(-3f, 0f), new Vector2(3f, 0f));
                    CreateBlock(envRoot, "Switch_Alcove", new Vector2(24f, 8.8f), new Vector2(4.5f, 0.8f), whiteTint, platformSprite);
                    requiredCp = CreateCheckpoint(envRoot, new Vector2(35f, 0.8f));
                    CreatePuzzleDoorAndSwitch(envRoot, new Vector2(24f, 10.0f), new Vector2(31f, 2.5f), new Vector2(1.2f, 5.5f), false, requiredCp);
                    CreateEnemy(hazardsRoot, EnemyArchetype.AutoTurret, new Vector2(42f, 0.8f), Vector2.zero, Vector2.zero);
                    CreateBlock(envRoot, "Floor_After", new Vector2(44f, -0.5f), new Vector2(14f, 1f), whiteTint, floorSprite);
                    break;

                case 10: // LEVEL 10 — BOSS 1: Security Guardian
                    BuildBossArena(envRoot, hazardsRoot, levelLength, BossType.SecurityGuardian_L10,
                        "10 BOSS: SECURITY GUARDIAN",
                        "Frontal armor blocks shots! Flip to the ceiling\nor flank behind its exposed Weak Point.\nDefeat the Guardian to unseal the airlock!",
                        nextScene);
                    SaveLevelScene(scene, levelNum);
                    return;

                case 11: // LEVEL 11 — Gravity Mines (Introduce Gravity Mines that pull or push the player)
                    CreateTutorialSign(envRoot, new Vector2(4.5f, 1.3f), "11 GRAVITY MINES", "Red Gravity Mines pull your suit toward\ntheir lethal core! Keep safe distance.");
                    CreateBlock(envRoot, "Floor_Mid1", new Vector2(20f, -0.5f), new Vector2(14f, 1f), whiteTint, floorSprite);
                    CreateGravityZone(hazardsRoot, new Vector2(20f, 5.5f), new Vector2(4f, 4f), GravityZoneMode.GravityMineField, CardinalGravity.Down, true);
                    CreateBlock(envRoot, "Platform_CP", new Vector2(34f, 4.5f), new Vector2(5.5f, 0.8f), whiteTint, platformSprite);
                    requiredCp = CreateCheckpoint(envRoot, new Vector2(34f, 5.7f));
                    CreateGravityZone(hazardsRoot, new Vector2(44f, 3.2f), new Vector2(4f, 4f), GravityZoneMode.GravityMineField, CardinalGravity.Up, false);
                    CreateBlock(envRoot, "Floor_Mid2", new Vector2(46f, -0.5f), new Vector2(12f, 1f), whiteTint, floorSprite);
                    break;

                case 12: // LEVEL 12 — Meltdown (Timed lasers, collapsing platforms, and heat hazards)
                    CreateTutorialSign(envRoot, new Vector2(4.5f, 1.3f), "12 MELTDOWN", "Orange Falling Platforms collapse after contact!\nTime your advances past periodic lasers.");
                    CreateElectricFloor(hazardsRoot, new Vector2(26f, 0.1f), 26f);
                    CreateFallingPlatform(envRoot, new Vector2(15f, 3.2f), 3.8f);
                    CreateTimedLaser(hazardsRoot, new Vector2(19f, 5.5f), 4.5f, 1.6f, 1.6f, 0f);
                    CreateFallingPlatform(envRoot, new Vector2(23f, 4.2f), 3.8f);
                    CreateBlock(envRoot, "Platform_CP", new Vector2(32f, 4.8f), new Vector2(5.5f, 0.8f), whiteTint, platformSprite);
                    requiredCp = CreateCheckpoint(envRoot, new Vector2(32f, 6.0f));
                    CreateTimedLaser(hazardsRoot, new Vector2(40f, 8.5f), 4.2f, 1.5f, 1.6f, 0.8f);
                    CreateFallingPlatform(envRoot, new Vector2(44f, 3.5f), 4.0f);
                    break;

                case 13: // LEVEL 13 — Shield Units (Introduce Shield Robots that must be flanked using gravity)
                    CreateTutorialSign(envRoot, new Vector2(4.5f, 1.3f), "13 SHIELD UNITS", "Shield Robots block frontal fire!\nFlip gravity to flank their rear Weak Point.");
                    CreateBlock(envRoot, "Deck_1", new Vector2(22f, -0.5f), new Vector2(18f, 1f), whiteTint, floorSprite);
                    CreateEnemy(hazardsRoot, EnemyArchetype.ShieldRobot, new Vector2(22f, 0.8f), new Vector2(-4f, 0f), new Vector2(4f, 0f));
                    CreateBlock(envRoot, "Flank_Catwalk", new Vector2(22f, 6.5f), new Vector2(6f, 0.8f), whiteTint, platformSprite);
                    CreateBlock(envRoot, "Platform_CP", new Vector2(37f, 4.2f), new Vector2(5.5f, 0.8f), whiteTint, platformSprite);
                    requiredCp = CreateCheckpoint(envRoot, new Vector2(37f, 5.4f));
                    CreateBlock(envRoot, "Deck_2", new Vector2(49f, -0.5f), new Vector2(14f, 1f), whiteTint, floorSprite);
                    CreateEnemy(hazardsRoot, EnemyArchetype.ShieldRobot, new Vector2(49f, 0.8f), new Vector2(-3.5f, 0f), new Vector2(3.5f, 0f));
                    break;

                case 14: // LEVEL 14 — Energy Maze (Multi-path puzzle level with switches and laser gates)
                    CreateTutorialSign(envRoot, new Vector2(4.5f, 1.3f), "14 ENERGY MAZE", "Collect the Security Keycard in the upper\nconduit to unlock the main energy gate.");
                    CreateBlock(envRoot, "Upper_Maze_Floor", new Vector2(25f, 6.2f), new Vector2(18f, 0.8f), whiteTint, platformSprite);
                    CreateBlock(envRoot, "Lower_Maze_Floor", new Vector2(25f, -0.5f), new Vector2(20f, 1f), whiteTint, floorSprite);
                    CreateTimedLaser(hazardsRoot, new Vector2(20f, 9.2f), 4.0f, 1.8f, 1.6f);
                    requiredCp = CreateCheckpoint(envRoot, new Vector2(38f, 0.8f));
                    CreatePuzzleDoorAndSwitch(envRoot, new Vector2(26f, 7.6f), new Vector2(34f, 2.6f), new Vector2(1.2f, 5.2f), true, requiredCp);
                    CreateEnemy(hazardsRoot, EnemyArchetype.SecurityDrone, new Vector2(46f, 6.5f), new Vector2(-4f, 0f), new Vector2(4f, 0f));
                    CreateBlock(envRoot, "Floor_End", new Vector2(48f, -0.5f), new Vector2(14f, 1f), whiteTint, floorSprite);
                    break;

                case 15: // LEVEL 15 — BOSS 2: Reactor Sentinel
                    BuildBossArena(envRoot, hazardsRoot, levelLength, BossType.ReactorSentinel_L15,
                        "15 BOSS: REACTOR SENTINEL",
                        "High-temperature defense unit firing twin spread bolts!\nUse 4-direction gravity to dodge and strike its core.",
                        nextScene);
                    SaveLevelScene(scene, levelNum);
                    return;

                case 16: // LEVEL 16 — Specimen Escape (Introduce fast Experimental Creatures)
                    CreateTutorialSign(envRoot, new Vector2(4.5f, 1.3f), "16 SPECIMEN ESCAPE", "Bio-engineered Creatures move at high speed!\nFlip to elevated platforms and fire down.");
                    CreateBlock(envRoot, "Lab_Floor_1", new Vector2(22f, -0.5f), new Vector2(18f, 1f), whiteTint, floorSprite);
                    CreateEnemy(hazardsRoot, EnemyArchetype.ExperimentalCreature, new Vector2(23f, 0.8f), new Vector2(-5f, 0f), new Vector2(5f, 0f));
                    CreateBlock(envRoot, "Safety_Perch", new Vector2(22f, 5.2f), new Vector2(5f, 0.8f), whiteTint, platformSprite);
                    CreateBlock(envRoot, "Platform_CP", new Vector2(37f, 4.5f), new Vector2(5.5f, 0.8f), whiteTint, platformSprite);
                    requiredCp = CreateCheckpoint(envRoot, new Vector2(37f, 5.7f));
                    CreateBlock(envRoot, "Lab_Floor_2", new Vector2(50f, -0.5f), new Vector2(16f, 1f), whiteTint, floorSprite);
                    CreateEnemy(hazardsRoot, EnemyArchetype.ExperimentalCreature, new Vector2(50f, 0.8f), new Vector2(-4.5f, 0f), new Vector2(4.5f, 0f));
                    break;

                case 17: // LEVEL 17 — Magnetic Fields (Zones that force or alter gravity direction)
                    CreateTutorialSign(envRoot, new Vector2(4.5f, 1.3f), "17 MAGNETIC FIELDS", "Violet Magnetic Fields automatically force\nyour suit gravity toward a set vector!");
                    CreateElectricFloor(hazardsRoot, new Vector2(22f, 0.1f), 16f);
                    CreateGravityZone(hazardsRoot, new Vector2(17f, 4.5f), new Vector2(5f, 5f), GravityZoneMode.MagneticField, CardinalGravity.Up);
                    CreateBlock(envRoot, "Platform_CP", new Vector2(36f, 4.8f), new Vector2(5.5f, 0.8f), whiteTint, platformSprite);
                    requiredCp = CreateCheckpoint(envRoot, new Vector2(36f, 6.0f));
                    CreateGravityZone(hazardsRoot, new Vector2(46f, 7.5f), new Vector2(5f, 5f), GravityZoneMode.MagneticField, CardinalGravity.Down);
                    CreateBlock(envRoot, "Floor_After", new Vector2(48f, -0.5f), new Vector2(14f, 1f), whiteTint, floorSprite);
                    break;

                case 18: // LEVEL 18 — Invisible Threat (Introduce Camouflage Enemies)
                    CreateTutorialSign(envRoot, new Vector2(4.5f, 1.3f), "18 INVISIBLE THREAT", "Camouflage Stalkers remain cloaked until\nthey approach! Watch for shimmer silhouettes.");
                    CreateBlock(envRoot, "Stealth_Deck_1", new Vector2(22f, -0.5f), new Vector2(18f, 1f), whiteTint, floorSprite);
                    CreateEnemy(hazardsRoot, EnemyArchetype.CamouflageEnemy, new Vector2(23f, 0.8f), new Vector2(-4.5f, 0f), new Vector2(4.5f, 0f));
                    CreateBlock(envRoot, "Platform_CP", new Vector2(38f, 4.5f), new Vector2(5.5f, 0.8f), whiteTint, platformSprite);
                    requiredCp = CreateCheckpoint(envRoot, new Vector2(38f, 5.7f));
                    CreateBlock(envRoot, "Stealth_Deck_2", new Vector2(51f, -0.5f), new Vector2(16f, 1f), whiteTint, floorSprite);
                    CreateEnemy(hazardsRoot, EnemyArchetype.CamouflageEnemy, new Vector2(51f, 0.8f), new Vector2(-4.5f, 0f), new Vector2(4.5f, 0f));
                    break;

                case 19: // LEVEL 19 — Containment Breach (Combat and gravity puzzle combination)
                    CreateTutorialSign(envRoot, new Vector2(4.5f, 1.3f), "19 CONTAINMENT BREACH", "Hit the upper security switch while evading\nescaped specimens and drone patrols.");
                    CreateBlock(envRoot, "Breach_Floor", new Vector2(25f, -0.5f), new Vector2(22f, 1f), whiteTint, floorSprite);
                    CreateEnemy(hazardsRoot, EnemyArchetype.ExperimentalCreature, new Vector2(22f, 0.8f), new Vector2(-4f, 0f), new Vector2(4f, 0f));
                    CreateEnemy(hazardsRoot, EnemyArchetype.SecurityDrone, new Vector2(30f, 7.5f), new Vector2(-4f, 0f), new Vector2(4f, 0f));
                    requiredCp = CreateCheckpoint(envRoot, new Vector2(40f, 0.8f));
                    CreatePuzzleDoorAndSwitch(envRoot, new Vector2(28f, 10.2f), new Vector2(36f, 2.5f), new Vector2(1.2f, 5.5f), false, requiredCp);
                    CreateBlock(envRoot, "Exit_Approach", new Vector2(52f, -0.5f), new Vector2(14f, 1f), whiteTint, floorSprite);
                    break;

                case 20: // LEVEL 20 — BOSS 3: Experiment X
                    BuildBossArena(envRoot, hazardsRoot, levelLength, BossType.ExperimentX_L20,
                        "20 BOSS: EXPERIMENT X",
                        "Apex bio-specimen that leaps between floor & ceiling!\nRotate gravity to walls/ceiling to evade its 3-way fan.",
                        nextScene);
                    SaveLevelScene(scene, levelNum);
                    return;

                case 21: // LEVEL 21 — Falling Debris (Collapsing ceilings, falling debris, and emergency navigation)
                    CreateTutorialSign(envRoot, new Vector2(4.5f, 1.3f), "21 FALLING DEBRIS", "Structural collapse detected! Dodge falling\ndebris columns and unstable platforms.");
                    CreateBlock(envRoot, "Collapse_Floor_1", new Vector2(22f, -0.5f), new Vector2(18f, 1f), whiteTint, floorSprite);
                    CreateFallingDebris(hazardsRoot, new Vector2(18f, 9.8f), -6.5f, 3.5f, 0f);
                    CreateFallingDebris(hazardsRoot, new Vector2(25f, 9.8f), -6.5f, 3.5f, 0.5f);
                    CreateBlock(envRoot, "Platform_CP", new Vector2(38f, 4.8f), new Vector2(5.5f, 0.8f), whiteTint, platformSprite);
                    requiredCp = CreateCheckpoint(envRoot, new Vector2(38f, 6.0f));
                    CreateFallingPlatform(envRoot, new Vector2(47f, 3.8f), 4.0f);
                    CreateFallingDebris(hazardsRoot, new Vector2(52f, 9.8f), -6.5f, 3.6f, 0.25f);
                    CreateBlock(envRoot, "Collapse_Floor_2", new Vector2(54f, -0.5f), new Vector2(12f, 1f), whiteTint, floorSprite);
                    break;

                case 22: // LEVEL 22 — Deadly Passage (Precision four-direction gravity through tight hazard corridors)
                    CreateTutorialSign(envRoot, new Vector2(4.5f, 1.3f), "22 DEADLY PASSAGE", "Precision 4-way gravity gauntlet!\nAlternate floor, wall, and ceiling vectors.");
                    CreateSpikeTrap(hazardsRoot, new Vector2(20f, -0.2f), 12f, 0f);
                    CreateBlock(envRoot, "Wall_Anchor_1", new Vector2(20f, 5.5f), new Vector2(1.2f, 6.0f), whiteTint, wallSprite);
                    CreateTimedLaser(hazardsRoot, new Vector2(28f, 8.5f), 4.2f, 1.6f, 1.6f);
                    CreateBlock(envRoot, "Platform_CP", new Vector2(38f, 4.8f), new Vector2(5.5f, 0.8f), whiteTint, platformSprite);
                    requiredCp = CreateCheckpoint(envRoot, new Vector2(38f, 6.0f));
                    CreateElectricFloor(hazardsRoot, new Vector2(50f, 0.1f), 14f);
                    CreateMovingPlatform(envRoot, new Vector2(46f, 4.0f), new Vector2(8f, 0f), 4.0f, 2.6f);
                    break;

                case 23: // LEVEL 23 — Gravity Distortion (Zones that periodically change gravity direction)
                    CreateTutorialSign(envRoot, new Vector2(4.5f, 1.3f), "23 GRAVITY DISTORTION", "Amber Distortion Zones periodically invert\ntheir gravitational pull every 2.8 seconds!");
                    CreateBlock(envRoot, "Distort_Floor_1", new Vector2(22f, -0.5f), new Vector2(18f, 1f), whiteTint, floorSprite);
                    CreateGravityZone(hazardsRoot, new Vector2(22f, 5.5f), new Vector2(7f, 6f), GravityZoneMode.GravityDistortion, CardinalGravity.Up);
                    CreateBlock(envRoot, "Platform_CP", new Vector2(39f, 4.8f), new Vector2(5.5f, 0.8f), whiteTint, platformSprite);
                    requiredCp = CreateCheckpoint(envRoot, new Vector2(39f, 6.0f));
                    CreateGravityZone(hazardsRoot, new Vector2(50f, 5.5f), new Vector2(7f, 6f), GravityZoneMode.GravityDistortion, CardinalGravity.Down);
                    CreateBlock(envRoot, "Distort_Floor_2", new Vector2(52f, -0.5f), new Vector2(14f, 1f), whiteTint, floorSprite);
                    break;

                case 24: // LEVEL 24 — Escape Countdown (Fast-paced evacuation sequence through collapsing station sections)
                    CreateTutorialSign(envRoot, new Vector2(4.5f, 1.3f), "24 ESCAPE COUNTDOWN", "Sprint across collapsing catwalks and breach\nthe security defense line!");
                    CreateElectricFloor(hazardsRoot, new Vector2(24f, 0.1f), 20f);
                    CreateFallingPlatform(envRoot, new Vector2(16f, 3.5f), 3.8f);
                    CreateFallingPlatform(envRoot, new Vector2(23f, 4.5f), 3.8f);
                    CreateFallingPlatform(envRoot, new Vector2(30f, 3.5f), 3.8f);
                    CreateBlock(envRoot, "Platform_CP", new Vector2(39f, 4.5f), new Vector2(5.5f, 0.8f), whiteTint, platformSprite);
                    requiredCp = CreateCheckpoint(envRoot, new Vector2(39f, 5.7f));
                    CreateBlock(envRoot, "Defense_Deck", new Vector2(52f, -0.5f), new Vector2(16f, 1f), whiteTint, floorSprite);
                    CreateEnemy(hazardsRoot, EnemyArchetype.ShieldRobot, new Vector2(50f, 0.8f), new Vector2(-3.5f, 0f), new Vector2(3.5f, 0f));
                    CreateEnemy(hazardsRoot, EnemyArchetype.SecurityDrone, new Vector2(55f, 7.5f), new Vector2(-4f, 0f), new Vector2(4f, 0f));
                    break;

                case 25: // LEVEL 25 — BOSS 4: Defense Core
                    BuildBossArena(envRoot, hazardsRoot, levelLength, BossType.DefenseCore_L25,
                        "25 BOSS: DEFENSE CORE",
                        "3-Phase stationary AI Defense Core firing radial spokes!\nRotate gravity around the arena walls to fire into its core.",
                        nextScene);
                    SaveLevelScene(scene, levelNum);
                    return;

                case 26: // LEVEL 26 — Last Transmission (Narrative checkpoint, security barriers, and heavy defense)
                    CreateTutorialSign(envRoot, new Vector2(4.5f, 1.3f), "26 LAST TRANSMISSION", "Final Chapter: Receive NOVA-07 telemetry log\nand break through the outer bulkhead guards.");
                    CreateBlock(envRoot, "Deck_A", new Vector2(22f, -0.5f), new Vector2(18f, 1f), whiteTint, floorSprite);
                    CreateEnemy(hazardsRoot, EnemyArchetype.ShieldRobot, new Vector2(20f, 0.8f), new Vector2(-3.5f, 0f), new Vector2(3.5f, 0f));
                    CreateEnemy(hazardsRoot, EnemyArchetype.AutoTurret, new Vector2(28f, 0.8f), Vector2.zero, Vector2.zero);
                    CreateBlock(envRoot, "Platform_CP", new Vector2(40f, 4.8f), new Vector2(5.5f, 0.8f), whiteTint, platformSprite);
                    requiredCp = CreateCheckpoint(envRoot, new Vector2(40f, 6.0f));
                    CreateBlock(envRoot, "Deck_B", new Vector2(54f, -0.5f), new Vector2(16f, 1f), whiteTint, floorSprite);
                    CreateEnemy(hazardsRoot, EnemyArchetype.CamouflageEnemy, new Vector2(54f, 0.8f), new Vector2(-4f, 0f), new Vector2(4f, 0f));
                    break;

                case 27: // LEVEL 27 — Zero Gravity (Low-gravity / zero-gravity movement and hazard control)
                    CreateTutorialSign(envRoot, new Vector2(4.5f, 1.3f), "27 ZERO GRAVITY", "Cyan Zero-G Chambers reduce gravitational pull\nby 75% for long-range microgravity leaps!");
                    CreateElectricFloor(hazardsRoot, new Vector2(26f, 0.1f), 24f);
                    CreateGravityZone(hazardsRoot, new Vector2(26f, 5.5f), new Vector2(18f, 8f), GravityZoneMode.ZeroGravityZone);
                    CreateMovingLaser(hazardsRoot, new Vector2(24f, 5.5f), new Vector2(0f, 3.5f), 3.0f, 2.0f);
                    CreateBlock(envRoot, "Platform_CP", new Vector2(42f, 5.0f), new Vector2(5.5f, 0.8f), whiteTint, platformSprite);
                    requiredCp = CreateCheckpoint(envRoot, new Vector2(42f, 6.2f));
                    CreateGravityZone(hazardsRoot, new Vector2(54f, 5.5f), new Vector2(12f, 8f), GravityZoneMode.ZeroGravityZone);
                    CreateBlock(envRoot, "Deck_End", new Vector2(58f, -0.5f), new Vector2(14f, 1f), whiteTint, floorSprite);
                    break;

                case 28: // LEVEL 28 — Final Gauntlet (High-intensity combination of enemies, lasers, gravity shifts, and traps)
                    CreateTutorialSign(envRoot, new Vector2(4.5f, 1.3f), "28 FINAL GAUNTLET", "Combine 4-direction gravity, blaster combat,\nand hazard timing to cross the gauntlet!");
                    CreateElectricFloor(hazardsRoot, new Vector2(22f, 0.1f), 16f);
                    CreateMovingPlatform(envRoot, new Vector2(16f, 3.5f), new Vector2(9f, 0f), 4.0f, 2.5f);
                    CreateEnemy(hazardsRoot, EnemyArchetype.SecurityDrone, new Vector2(24f, 8.0f), new Vector2(-4f, 0f), new Vector2(4f, 0f));
                    CreateBlock(envRoot, "Platform_CP", new Vector2(39f, 4.8f), new Vector2(5.5f, 0.8f), whiteTint, platformSprite);
                    requiredCp = CreateCheckpoint(envRoot, new Vector2(39f, 6.0f));
                    CreateBlock(envRoot, "Gauntlet_Deck", new Vector2(54f, -0.5f), new Vector2(18f, 1f), whiteTint, floorSprite);
                    CreateTimedLaser(hazardsRoot, new Vector2(49f, 2.5f), 4.0f, 1.6f, 1.6f);
                    CreateEnemy(hazardsRoot, EnemyArchetype.ShieldRobot, new Vector2(56f, 0.8f), new Vector2(-4f, 0f), new Vector2(4f, 0f));
                    break;

                case 29: // LEVEL 29 — Escape Pod Access (Unlocking the final escape bay)
                    CreateTutorialSign(envRoot, new Vector2(4.5f, 1.3f), "29 ESCAPE POD ACCESS", "Activate the Override Switch to unseal the\nfinal blast door to the Escape Pod Bay!");
                    CreateBlock(envRoot, "Access_Deck_1", new Vector2(24f, -0.5f), new Vector2(20f, 1f), whiteTint, floorSprite);
                    CreateEnemy(hazardsRoot, EnemyArchetype.PatrolRobot, new Vector2(20f, 0.8f), new Vector2(-3.5f, 0f), new Vector2(3.5f, 0f));
                    CreateEnemy(hazardsRoot, EnemyArchetype.AutoTurret, new Vector2(30f, 0.8f), Vector2.zero, Vector2.zero);
                    requiredCp = CreateCheckpoint(envRoot, new Vector2(42f, 0.8f));
                    CreatePuzzleDoorAndSwitch(envRoot, new Vector2(26f, 9.8f), new Vector2(36f, 2.5f), new Vector2(1.2f, 5.5f), false, requiredCp);
                    CreateBlock(envRoot, "Access_Deck_2", new Vector2(54f, -0.5f), new Vector2(18f, 1f), whiteTint, floorSprite);
                    CreateEnemy(hazardsRoot, EnemyArchetype.ExperimentalCreature, new Vector2(54f, 0.8f), new Vector2(-4.5f, 0f), new Vector2(4.5f, 0f));
                    break;

                case 30: // LEVEL 30 — FINAL BOSS: NOVA-07 Overlord & Escape Pod Ending
                    CreateEscapePod(envRoot, new Vector2(levelLength - 6.0f, 1.8f));
                    BuildBossArena(envRoot, hazardsRoot, levelLength, BossType.Nova07Overlord_L30,
                        "30 FINAL BOSS: NOVA-07 OVERLORD",
                        "3-Phase Station Overlord guarding the Escape Pod!\nDestroy the Overlord to unseal the pod and escape NOVA-07!",
                        "Victory");
                    SaveLevelScene(scene, levelNum);
                    return;
            }

            // Place Exit Airlock Door at end of level wired to the level's required checkpoint
            CreateDoor(envRoot, new Vector2(levelLength - 3.5f, 0.85f), nextScene, requiredCp);

            SaveLevelScene(scene, levelNum);
        }

        private static void BuildBossArena(GameObject envRoot, GameObject hazardsRoot, float levelLength, BossType bossType, string signTitle, string signMsg, string nextScene)
        {
            Color whiteTint = Color.white;

            // Continuous reinforced arena floor, side walls, and tactical elevated platforms
            CreateBlock(envRoot, "Arena_Main_Floor", new Vector2(levelLength * 0.5f, -0.5f), new Vector2(levelLength, 1f), whiteTint, floorSprite);
            CreateBlock(envRoot, "Arena_Platform_Left", new Vector2(14.5f, 4.8f), new Vector2(5.5f, 0.8f), whiteTint, platformSprite);
            CreateBlock(envRoot, "Arena_Platform_Right", new Vector2(28.5f, 4.8f), new Vector2(5.5f, 0.8f), whiteTint, platformSprite);

            CreateTutorialSign(envRoot, new Vector2(4.5f, 1.3f), signTitle, signMsg);
            CreateEmergencyStrobe(hazardsRoot, new Vector2(14.5f, 9.5f));
            CreateEmergencyStrobe(hazardsRoot, new Vector2(28.5f, 9.5f));

            // Checkpoint placed before arena center; also auto-activated upon Boss defeat
            Checkpoint arenaCp = CreateCheckpoint(envRoot, new Vector2(levelLength - 7.5f, 0.8f));
            GameObject doorGo = CreateDoor(envRoot, new Vector2(levelLength - 3.5f, 0.85f), nextScene, arenaCp);
            ExitDoor exitDoor = doorGo.GetComponent<ExitDoor>();

            Vector2 bossPos = (bossType == BossType.DefenseCore_L25)
                ? new Vector2(21.5f, 5.8f)
                : new Vector2(23.5f, 1.6f);

            CreateBoss(hazardsRoot, bossType, bossPos, arenaCp, exitDoor);
        }

        private static void SaveLevelScene(UnityEngine.SceneManagement.Scene scene, int levelNum)
        {
            string primaryPath = $"Assets/Scenes/Level{levelNum:D2}.unity";
            EditorSceneManager.SaveScene(scene, primaryPath);

            // Also save legacy aliases for Levels 1..5 so any external reference or test loads the updated scene seamlessly
            if (levelNum == 1) EditorSceneManager.SaveScene(scene, "Assets/Scenes/Level01_Training.unity");
            else if (levelNum == 2) EditorSceneManager.SaveScene(scene, "Assets/Scenes/Level02_Reactor.unity");
            else if (levelNum == 3) EditorSceneManager.SaveScene(scene, "Assets/Scenes/Level03_Escape.unity");
            else if (levelNum == 4) EditorSceneManager.SaveScene(scene, "Assets/Scenes/Level04_QuantumCore.unity");
            else if (levelNum == 5) EditorSceneManager.SaveScene(scene, "Assets/Scenes/Level05_EscapeBay.unity");
        }

        // ================= MAIN MENU =================
        private static void BuildMainMenuScene()
        {
            UnityEngine.SceneManagement.Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            SetupMainMenuUI();

            GameObject lmGo = new GameObject("LevelManager");
            lmGo.AddComponent<LevelManager>();

            SetupAudioManagerInstance();

            GameObject lpmGo = new GameObject("LevelProgressManager");
            lpmGo.AddComponent<LevelProgressManager>();

            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            Camera cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 6.0f;
            cam.backgroundColor = new Color32(0x08, 0x0F, 0x1C, 0xFF);
            cam.clearFlags = CameraClearFlags.SolidColor;
            camGo.transform.position = new Vector3(0f, 0f, -10f);
            camGo.AddComponent<AudioListener>();

            UniversalAdditionalCameraData camData = camGo.GetComponent<UniversalAdditionalCameraData>();
            if (camData == null) camData = camGo.AddComponent<UniversalAdditionalCameraData>();

            GameObject lightGo = new GameObject("Global Light 2D");
            Light2D light = lightGo.AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Global;
            light.color = new Color32(0x00, 0xD9, 0xFF, 0xFF);
            light.intensity = 0.88f;

            GameObject bgGo = new GameObject("Menu_Background");
            SpriteRenderer bgSr = bgGo.AddComponent<SpriteRenderer>();
            bgSr.sprite = bgStarsSprite;
            bgSr.drawMode = SpriteDrawMode.Tiled;
            bgSr.size = new Vector2(36f, 22f);
            bgSr.sortingOrder = -30;

            if (planetSprite != null)
            {
                GameObject planetGo = new GameObject("Menu_Planet");
                planetGo.transform.position = new Vector3(3.6f, 0.25f, 0f);
                planetGo.transform.localScale = new Vector3(1.38f, 1.38f, 1f);
                SpriteRenderer planetSr = planetGo.AddComponent<SpriteRenderer>();
                planetSr.sprite = planetSprite;
                planetSr.sortingOrder = -20;
                planetGo.AddComponent<PlanetOrbitFloat>();

                GameObject pLightGo = new GameObject("Planet_Atmosphere_Light");
                pLightGo.transform.position = new Vector3(2.8f, 1.2f, 0f);
                Light2D plLight = pLightGo.AddComponent<Light2D>();
                plLight.lightType = Light2D.LightType.Point;
                plLight.color = new Color32(0x00, 0xD9, 0xFF, 0xFF);
                plLight.intensity = 1.25f;
                plLight.pointLightOuterRadius = 8.5f;
            }

            if (windowFrameSprite != null)
            {
                GameObject winGo = new GameObject("Menu_Window_Frame");
                winGo.transform.position = new Vector3(0f, 0f, 0f);
                SpriteRenderer winSr = winGo.AddComponent<SpriteRenderer>();
                winSr.sprite = windowFrameSprite;
                winSr.drawMode = SpriteDrawMode.Sliced;
                winSr.size = new Vector2(24f, 13.5f);
                winSr.sortingOrder = -5;
            }

            GameObject decorAstronaut = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
            decorAstronaut.name = "Menu_Astronaut_ZeroG";
            decorAstronaut.transform.position = new Vector3(0.8f, -0.4f, 0f);
            decorAstronaut.transform.rotation = Quaternion.Euler(0f, 0f, -16f);
            Rigidbody2D rb = decorAstronaut.GetComponent<Rigidbody2D>();
            if (rb != null) rb.bodyType = RigidbodyType2D.Kinematic;

            PlayerHealth ph = decorAstronaut.GetComponent<PlayerHealth>();
            if (ph != null) Object.DestroyImmediate(ph);
            PlayerAnimation pa = decorAstronaut.GetComponent<PlayerAnimation>();
            if (pa != null) Object.DestroyImmediate(pa);
            PlayerController pc = decorAstronaut.GetComponent<PlayerController>();
            if (pc != null) Object.DestroyImmediate(pc);
            WeaponController wc = decorAstronaut.GetComponent<WeaponController>();
            if (wc != null) Object.DestroyImmediate(wc);
            GravityController gc = decorAstronaut.GetComponent<GravityController>();
            if (gc != null) Object.DestroyImmediate(gc);
            GroundDetector gd = decorAstronaut.GetComponent<GroundDetector>();
            if (gd != null) Object.DestroyImmediate(gd);

            GameObject dustGo = new GameObject("Menu_Dust_Particles");
            dustGo.AddComponent<StationDustSpawner>();

            EditorSceneManager.SaveScene(scene, "Assets/Scenes/MainMenu.unity");
            Debug.Log("[GravitySwitch] MainMenu created with 30-level 6-chapter selector, futuristic spacecraft UI, and right-viewport planet.");
        }

        private static void SetupMainMenuUI()
        {
            UIBuilderHelper.EnsureEventSystem();

            GameObject canvasGo = UIBuilderHelper.CreateCanvasRoot("Menu_Canvas");
            canvasGo.AddComponent<SceneTransitionController>();
            MainMenuController mmc = canvasGo.AddComponent<MainMenuController>();
            MenuParallaxController parallaxCtrl = canvasGo.AddComponent<MenuParallaxController>();

            Color32 deepNavy      = UIBuilderHelper.DeepNavy;
            Color32 metallicSlate = UIBuilderHelper.MetallicSlate;
            Color32 electricCyan  = UIBuilderHelper.ElectricCyan;
            Color32 coolWhite     = UIBuilderHelper.CoolWhite;
            Color32 warningOrange = UIBuilderHelper.WarningOrange;
            Color32 emergencyRed  = UIBuilderHelper.EmergencyRed;
            Color32 energyViolet  = UIBuilderHelper.EnergyViolet;

            // ================= 1. MAIN PANEL (CLEAN REFERENCE 1 & 2 LAYOUT) =================
            GameObject mainPanel = UIBuilderHelper.CreatePanel(canvasGo, "Main_Panel", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0, 0, 0, 0));
            CanvasGroup mainGroup = mainPanel.AddComponent<CanvasGroup>();

            // Left Command Column (Frameless clean layout with Chamfered Hexagonal Capsule Buttons)
            GameObject leftDock = UIBuilderHelper.CreatePanel(mainPanel, "LeftCommandDock", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-880f, -485f), new Vector2(-140f, 485f), new Color(0, 0, 0, 0));

            if (logoEmblemSprite != null)
            {
                UIBuilderHelper.CreateImage(leftDock, "LogoEmblem", logoEmblemSprite, Color.white, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -110f), new Vector2(600f, 150f));
            }

            Text titleTxt = UIBuilderHelper.CreateText(leftDock, "Title", "GRAVITY SWITCH\n<size=30><color=#00E5FF>SPACE STATION</color></size>", 46, TextAnchor.MiddleLeft, coolWhite, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(72f, -110f), new Vector2(470f, 120f));
            titleTxt.fontStyle = FontStyle.Bold;

            // Dual Cyan + Crimson Red horizontal accent line under title (Reference Image 1 & 2 motif)
            UIBuilderHelper.CreatePanel(leftDock, "TitleCyanLine", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(-310f, -198f), new Vector2(180f, -195f), electricCyan);
            UIBuilderHelper.CreatePanel(leftDock, "TitleRedLine", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(192f, -198f), new Vector2(310f, -195f), emergencyRed);

            // Hidden empty legacy text holders (Zero small subtitles or telemetry jargon!)
            Text subTxt = UIBuilderHelper.CreateText(leftDock, "Subtitle", "", 1, TextAnchor.MiddleLeft, new Color(0, 0, 0, 0), Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero);
            Text statusTxt = UIBuilderHelper.CreateText(leftDock, "StationStatus", "", 1, TextAnchor.MiddleLeft, new Color(0, 0, 0, 0), Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero);

            // 5 Large Chamfered Hexagonal Capsule Buttons (Reference Image 2: Icon + 3 Square Pips + Single Bold Label)
            Vector2 navSlide = new Vector2(10f, 0f);
            Button playBtn = UIBuilderHelper.CreateStyledButton(leftDock, "PlayButton", "START", new Vector2(0f, 165f), new Vector2(620f, 78f), electricCyan, electricCyan, btnNormalSprite, iconPlaySprite, navSlide, 26);
            Text playBtnTxt = playBtn.GetComponentInChildren<Text>();

            Button lvlSelectBtn = UIBuilderHelper.CreateStyledButton(leftDock, "LevelSelectButton", "LEVEL SELECT", new Vector2(0f, 70f), new Vector2(620f, 72f), metallicSlate, coolWhite, btnNormalSprite, iconSectorsSprite, navSlide, 22);
            Button settingsBtn = UIBuilderHelper.CreateStyledButton(leftDock, "SettingsButton", "SETTINGS", new Vector2(0f, -22f), new Vector2(620f, 72f), metallicSlate, coolWhite, btnNormalSprite, iconSettingsSprite, navSlide, 22);
            Button creditsBtn = UIBuilderHelper.CreateStyledButton(leftDock, "CreditsButton", "CREDITS", new Vector2(0f, -114f), new Vector2(620f, 72f), metallicSlate, coolWhite, btnNormalSprite, iconCreditsSprite, navSlide, 22);
            Button quitBtn = UIBuilderHelper.CreateStyledButton(leftDock, "QuitButton", "QUIT", new Vector2(0f, -206f), new Vector2(620f, 72f), metallicSlate, emergencyRed, btnNormalSprite, iconQuitSprite, navSlide, 22);

            // Right Viewport: Geometric Rotated 45-Degree Diamond Collage Cluster (Reference Image 1)
            GameObject rightViewportHud = new GameObject("RightViewportTelemetry");
            rightViewportHud.transform.SetParent(mainPanel.transform, false);
            RectTransform rvRt = rightViewportHud.AddComponent<RectTransform>();
            rvRt.anchorMin = new Vector2(0.5f, 0.5f);
            rvRt.anchorMax = new Vector2(0.5f, 0.5f);
            rvRt.anchoredPosition = new Vector2(420f, 0f);
            rvRt.sizeDelta = new Vector2(880f, 860f);

            GameObject diamondCluster = UIBuilderHelper.CreateDiamondCluster(rightViewportHud, "HeroDiamondCluster", new Vector2(60f, 20f), previewLevel01Sprite);
            SerializedObject spCtrl = new SerializedObject(parallaxCtrl);
            spCtrl.FindProperty("viewportReticleRect").objectReferenceValue = diamondCluster.GetComponent<RectTransform>();
            spCtrl.ApplyModifiedPropertiesWithoutUndo();

            // ================= 2. 30-LEVEL SELECT PANEL (6 CHAPTERS PAGINATED) =================
            GameObject levelSelectPanel = UIBuilderHelper.CreatePanel(canvasGo, "LevelSelect_Panel", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color32(0x04, 0x08, 0x12, 0xE6));
            CanvasGroup lvlGroup = levelSelectPanel.AddComponent<CanvasGroup>();
            LevelSelectController lsc = levelSelectPanel.AddComponent<LevelSelectController>();

            GameObject lvlFrame = UIBuilderHelper.CreatePanel(levelSelectPanel, "BoxFrame", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-790f, -455f), new Vector2(790f, 455f), Color.white, panelFrameSprite);
            UIBuilderHelper.CreatePanel(lvlFrame, "TopAccentCyan", new Vector2(0f, 1f), new Vector2(0.7f, 1f), new Vector2(40f, -10f), new Vector2(-10f, -6f), electricCyan);
            UIBuilderHelper.CreatePanel(lvlFrame, "TopAccentRed", new Vector2(0.7f, 1f), new Vector2(1f, 1f), new Vector2(0f, -10f), new Vector2(-40f, -6f), emergencyRed);

            Text lvlHeaderTxt = UIBuilderHelper.CreateText(levelSelectPanel, "HeaderTitle", "CHAPTER 1: AWAKENING", 34, TextAnchor.MiddleCenter, coolWhite, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 382f), new Vector2(1150f, 46f));
            lvlHeaderTxt.fontStyle = FontStyle.Bold;

            // Connected Square Pagination Indicator (□ □ ■ ■ ■ like Reference Image 2)
            Text chapIndTxt = UIBuilderHelper.CreateText(levelSelectPanel, "ChapterIndicatorText", "<color=#00E5FF>■</color>   <color=#2E4C6D>□</color>   <color=#2E4C6D>□</color>   <color=#2E4C6D>□</color>   <color=#2E4C6D>□</color>   <color=#2E4C6D>□</color>", 22, TextAnchor.MiddleCenter, electricCyan, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 330f), new Vector2(700f, 32f));
            chapIndTxt.fontStyle = FontStyle.Bold;

            Text lvlStatusTxt = UIBuilderHelper.CreateText(levelSelectPanel, "HeaderStatus", "", 1, TextAnchor.MiddleCenter, new Color(0, 0, 0, 0), Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero);

            // 5 Mission Cards per Chapter Page (Clean: Number, Title, Preview, Stars, Pips, START button)
            LevelSelectCard card1 = UIBuilderHelper.CreateLevelSelectCard(levelSelectPanel, "Card_Slot01", 1, "Training Module", "Level01", "", new Vector2(-560f, 15f), previewLevel01Sprite, starFilledSprite, starEmptySprite, lockIconSprite, unlockIconSprite, panelFrameSprite, btnNormalSprite);
            LevelSelectCard card2 = UIBuilderHelper.CreateLevelSelectCard(levelSelectPanel, "Card_Slot02", 2, "Reactor Room", "Level02", "", new Vector2(-280f, 15f), previewLevel02Sprite, starFilledSprite, starEmptySprite, lockIconSprite, unlockIconSprite, panelFrameSprite, btnNormalSprite);
            LevelSelectCard card3 = UIBuilderHelper.CreateLevelSelectCard(levelSelectPanel, "Card_Slot03", 3, "Escape Sector", "Level03", "", new Vector2(0f, 15f), previewLevel03Sprite, starFilledSprite, starEmptySprite, lockIconSprite, unlockIconSprite, panelFrameSprite, btnNormalSprite);
            LevelSelectCard card4 = UIBuilderHelper.CreateLevelSelectCard(levelSelectPanel, "Card_Slot04", 4, "Cryo Storage", "Level04", "", new Vector2(280f, 15f), previewLevel04Sprite, starFilledSprite, starEmptySprite, lockIconSprite, unlockIconSprite, panelFrameSprite, btnNormalSprite);
            LevelSelectCard card5 = UIBuilderHelper.CreateLevelSelectCard(levelSelectPanel, "Card_Slot05", 5, "Core Overload", "Level05", "", new Vector2(560f, 15f), previewLevel05Sprite, starFilledSprite, starEmptySprite, lockIconSprite, unlockIconSprite, panelFrameSprite, btnNormalSprite);

            // Chapter Pagination Controls: PREV / BACK / NEXT
            Button prevChapBtn = UIBuilderHelper.CreateStyledButton(levelSelectPanel, "PrevChapterButton", "PREV", new Vector2(-530f, -355f), new Vector2(260f, 60f), metallicSlate, coolWhite, btnNormalSprite, null, default, 20);
            Button lvlBackBtn = UIBuilderHelper.CreateStyledButton(levelSelectPanel, "BackButton", "BACK", new Vector2(0f, -355f), new Vector2(320f, 60f), metallicSlate, emergencyRed, btnNormalSprite, null, default, 20);
            Button nextChapBtn = UIBuilderHelper.CreateStyledButton(levelSelectPanel, "NextChapterButton", "NEXT", new Vector2(530f, -355f), new Vector2(260f, 60f), metallicSlate, electricCyan, btnNormalSprite, null, default, 20);

            // Wire LevelSelectController
            SerializedObject sLsc = new SerializedObject(lsc);
            SerializedProperty cardProp = sLsc.FindProperty("levelCards");
            cardProp.arraySize = 5;
            cardProp.GetArrayElementAtIndex(0).objectReferenceValue = card1;
            cardProp.GetArrayElementAtIndex(1).objectReferenceValue = card2;
            cardProp.GetArrayElementAtIndex(2).objectReferenceValue = card3;
            cardProp.GetArrayElementAtIndex(3).objectReferenceValue = card4;
            cardProp.GetArrayElementAtIndex(4).objectReferenceValue = card5;

            SerializedProperty prevSpritesProp = sLsc.FindProperty("previewSprites");
            prevSpritesProp.arraySize = 5;
            prevSpritesProp.GetArrayElementAtIndex(0).objectReferenceValue = previewLevel01Sprite;
            prevSpritesProp.GetArrayElementAtIndex(1).objectReferenceValue = previewLevel02Sprite;
            prevSpritesProp.GetArrayElementAtIndex(2).objectReferenceValue = previewLevel03Sprite;
            prevSpritesProp.GetArrayElementAtIndex(3).objectReferenceValue = previewLevel04Sprite;
            prevSpritesProp.GetArrayElementAtIndex(4).objectReferenceValue = previewLevel05Sprite;

            sLsc.FindProperty("backButton").objectReferenceValue = lvlBackBtn;
            sLsc.FindProperty("prevChapterButton").objectReferenceValue = prevChapBtn;
            sLsc.FindProperty("nextChapterButton").objectReferenceValue = nextChapBtn;
            sLsc.FindProperty("headerTitleText").objectReferenceValue = lvlHeaderTxt;
            sLsc.FindProperty("headerStatusText").objectReferenceValue = lvlStatusTxt;
            sLsc.FindProperty("chapterIndicatorText").objectReferenceValue = chapIndTxt;
            sLsc.ApplyModifiedPropertiesWithoutUndo();

            levelSelectPanel.SetActive(false);

            // ================= 3. SETTINGS PANEL =================
            GameObject settingsPanel = UIBuilderHelper.CreatePanel(canvasGo, "Settings_Panel", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color32(0x04, 0x08, 0x12, 0xE6));
            CanvasGroup setGroup = settingsPanel.AddComponent<CanvasGroup>();
            SettingsController setCtrl = settingsPanel.AddComponent<SettingsController>();

            GameObject setBox = UIBuilderHelper.CreatePanel(settingsPanel, "SettingsBox", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-450f, -360f), new Vector2(450f, 360f), Color.white, panelFrameSprite);
            UIBuilderHelper.CreatePanel(setBox, "TopAccentCyan", new Vector2(0f, 1f), new Vector2(0.7f, 1f), new Vector2(36f, -10f), new Vector2(-8f, -6f), electricCyan);
            UIBuilderHelper.CreatePanel(setBox, "TopAccentRed", new Vector2(0.7f, 1f), new Vector2(1f, 1f), new Vector2(0f, -10f), new Vector2(-36f, -6f), emergencyRed);

            Text setHeaderTxt = UIBuilderHelper.CreateText(settingsPanel, "HeaderTitle", "SETTINGS", 32, TextAnchor.MiddleCenter, electricCyan, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 290f), new Vector2(800f, 44f));
            setHeaderTxt.fontStyle = FontStyle.Bold;

            Text mVolTxt;
            Slider mVolSlider = UIBuilderHelper.CreateStyledSlider(settingsPanel, "MasterVolumeSlider", "MASTER", 1.0f, new Vector2(0f, 205f), new Vector2(720f, 44f), out mVolTxt);
            Text musicVolTxt;
            Slider musicVolSlider = UIBuilderHelper.CreateStyledSlider(settingsPanel, "MusicVolumeSlider", "MUSIC", 0.70f, new Vector2(0f, 150f), new Vector2(720f, 44f), out musicVolTxt);
            Text sfxVolTxt;
            Slider sfxVolSlider = UIBuilderHelper.CreateStyledSlider(settingsPanel, "SfxVolumeSlider", "SFX", 0.85f, new Vector2(0f, 95f), new Vector2(720f, 44f), out sfxVolTxt);
            Text ambVolTxt;
            Slider ambVolSlider = UIBuilderHelper.CreateStyledSlider(settingsPanel, "AmbienceVolumeSlider", "AMBIENCE", 0.60f, new Vector2(0f, 40f), new Vector2(720f, 44f), out ambVolTxt);

            Toggle fsToggle = UIBuilderHelper.CreateStyledToggle(settingsPanel, "FullscreenToggle", "FULLSCREEN", Screen.fullScreen, new Vector2(0f, -15f), new Vector2(720f, 44f));
            Dropdown resDropdown = UIBuilderHelper.CreateStyledDropdown(settingsPanel, "ResolutionDropdown", "RESOLUTION", new Vector2(0f, -70f), new Vector2(720f, 44f));

            Button resetBtn = UIBuilderHelper.CreateStyledButton(settingsPanel, "ResetProgressButton", "RESET", new Vector2(0f, -168f), new Vector2(380f, 54f), metallicSlate, emergencyRed, btnNormalSprite, iconQuitSprite, default, 20);
            Button setBackBtn = UIBuilderHelper.CreateStyledButton(settingsPanel, "BackButton", "BACK", new Vector2(0f, -252f), new Vector2(380f, 56f), metallicSlate, electricCyan, btnNormalSprite, null, default, 20);

            SerializedObject sSet = new SerializedObject(setCtrl);
            sSet.FindProperty("masterVolumeSlider").objectReferenceValue = mVolSlider;
            sSet.FindProperty("masterVolumeText").objectReferenceValue = mVolTxt;
            sSet.FindProperty("musicVolumeSlider").objectReferenceValue = musicVolSlider;
            sSet.FindProperty("musicVolumeText").objectReferenceValue = musicVolTxt;
            sSet.FindProperty("sfxVolumeSlider").objectReferenceValue = sfxVolSlider;
            sSet.FindProperty("sfxVolumeText").objectReferenceValue = sfxVolTxt;
            sSet.FindProperty("ambienceVolumeSlider").objectReferenceValue = ambVolSlider;
            sSet.FindProperty("ambienceVolumeText").objectReferenceValue = ambVolTxt;
            sSet.FindProperty("fullscreenToggle").objectReferenceValue = fsToggle;
            sSet.FindProperty("resolutionDropdown").objectReferenceValue = resDropdown;
            sSet.FindProperty("backButton").objectReferenceValue = setBackBtn;
            sSet.FindProperty("resetProgressButton").objectReferenceValue = resetBtn;
            sSet.ApplyModifiedPropertiesWithoutUndo();

            settingsPanel.SetActive(false);

            // ================= 4. CREDITS PANEL =================
            GameObject creditsPanel = UIBuilderHelper.CreatePanel(canvasGo, "Credits_Panel", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color32(0x04, 0x08, 0x12, 0xEE));
            CanvasGroup credGroup = creditsPanel.AddComponent<CanvasGroup>();

            GameObject credBox = UIBuilderHelper.CreatePanel(creditsPanel, "CreditsBox", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-440f, -310f), new Vector2(440f, 310f), Color.white, panelFrameSprite);
            UIBuilderHelper.CreatePanel(credBox, "TopAccentCyan", new Vector2(0f, 1f), new Vector2(0.7f, 1f), new Vector2(36f, -10f), new Vector2(-8f, -6f), electricCyan);
            UIBuilderHelper.CreatePanel(credBox, "TopAccentRed", new Vector2(0.7f, 1f), new Vector2(1f, 1f), new Vector2(0f, -10f), new Vector2(-36f, -6f), emergencyRed);

            Text credTitle = UIBuilderHelper.CreateText(creditsPanel, "HeaderTitle", "CREDITS", 32, TextAnchor.MiddleCenter, electricCyan, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 235f), new Vector2(780f, 44f));
            credTitle.fontStyle = FontStyle.Bold;

            string creditsContent =
                "<color=#00E5FF>GRAVITY SWITCH: SPACE STATION</color>\n\n" +
                "<color=#F0F8FF>GAME DESIGN</color>\n" +
                "<color=#FF2A4B>GRAVITY SWITCH TEAM</color>\n\n" +
                "<color=#F0F8FF>UI / UX</color>\n" +
                "<color=#00E5FF>SCI-FI INTERFACE SYSTEM</color>\n\n" +
                "<color=#F0F8FF>ENGINE</color>\n" +
                "<color=#7A94B0>UNITY 6</color>";

            Text credBody = UIBuilderHelper.CreateText(creditsPanel, "CreditsBody", creditsContent, 18, TextAnchor.MiddleCenter, coolWhite, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 25f), new Vector2(740f, 300f));
            credBody.fontStyle = FontStyle.Bold;

            Button credBackBtn = UIBuilderHelper.CreateStyledButton(creditsPanel, "CreditsBackButton", "BACK", new Vector2(0f, -215f), new Vector2(360f, 56f), metallicSlate, electricCyan, btnNormalSprite, null, default, 20);
            creditsPanel.SetActive(false);

            // ================= 5. LOADING SCREEN & TRANSITION OVERLAY (REFERENCE IMAGE 1) =================
            GameObject overlayGo = UIBuilderHelper.CreatePanel(canvasGo, "Transition_Overlay", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, deepNavy);
            CanvasGroup overlayGroup = overlayGo.AddComponent<CanvasGroup>();
            overlayGroup.alpha = 0f;
            overlayGroup.blocksRaycasts = false;

            // Left Map/Level Title + Horizontal Line extending across to Right Diamond Collage (Reference Image 1)
            Text loadTitleTxt = UIBuilderHelper.CreateText(overlayGo, "LoadingTitle", "LEVEL 01 — TRAINING MODULE", 36, TextAnchor.MiddleLeft, coolWhite, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-360f, 28f), new Vector2(960f, 48f));
            loadTitleTxt.fontStyle = FontStyle.Bold;

            // Long horizontal divider line extending from left margin toward the diamond cluster
            UIBuilderHelper.CreatePanel(overlayGo, "LeftHorizontalLine", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-840f, -6f), new Vector2(105f, -4f), electricCyan);
            // Right continuation line past the diamond cluster
            UIBuilderHelper.CreatePanel(overlayGo, "RightHorizontalLine", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(610f, -6f), new Vector2(840f, -4f), emergencyRed);

            // Geometric 45-degree Rotated Diamond Cluster on Right-Center (Reference Image 1)
            GameObject loadDiamonds = UIBuilderHelper.CreateDiamondCluster(overlayGo, "LoadingDiamondCluster", new Vector2(355f, 12f), previewLevel02Sprite);
            RectTransform spinnerRt = null;

            // Bottom-Right Equalizer Bars + Horizontal Progress Line + "LOADING" Label (Reference Image 1)
            GameObject bottomRightLoadPod = new GameObject("BottomRightLoadingIndicator");
            bottomRightLoadPod.transform.SetParent(overlayGo.transform, false);
            RectTransform brRt = bottomRightLoadPod.AddComponent<RectTransform>();
            brRt.anchorMin = new Vector2(1f, 0f);
            brRt.anchorMax = new Vector2(1f, 0f);
            brRt.anchoredPosition = new Vector2(-210f, 75f);
            brRt.sizeDelta = new Vector2(280f, 64f);

            // Equalizer vertical bars above the line (Reference Image 1 motif)
            float[] barHeights = { 12f, 18f, 8f, 10f, 18f, 14f, 10f, 12f, 18f, 14f, 10f, 18f, 10f, 16f };
            for (int b = 0; b < barHeights.Length; b++)
            {
                Color32 bCol = (b % 4 == 3) ? emergencyRed : coolWhite;
                GameObject eqBar = UIBuilderHelper.CreatePanel(bottomRightLoadPod, $"EqBar_{b}", new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, Vector2.zero, bCol);
                RectTransform eqRt = eqBar.GetComponent<RectTransform>();
                eqRt.pivot = new Vector2(0.5f, 0f);
                eqRt.anchoredPosition = new Vector2(36f + b * 16f, 4f);
                eqRt.sizeDelta = new Vector2(7f, barHeights[b]);
            }

            // Sleek horizontal loading track & fill bar directly below equalizer bars
            GameObject loadBarBg = UIBuilderHelper.CreatePanel(bottomRightLoadPod, "LoadingBarTrack", new Vector2(0f, 0.5f), new Vector2(1f, 0.5f), new Vector2(28f, -4f), new Vector2(-12f, 0f), new Color32(0x16, 0x29, 0x47, 0xFF));
            GameObject loadBarFillGo = UIBuilderHelper.CreatePanel(loadBarBg, "LoadingBarFill", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, electricCyan);
            Image loadBarFillImg = loadBarFillGo.GetComponent<Image>();
            loadBarFillImg.type = Image.Type.Filled;
            loadBarFillImg.fillMethod = Image.FillMethod.Horizontal;
            loadBarFillImg.fillOrigin = 0;
            loadBarFillImg.fillAmount = 1f;

            Text loadStatusTxt = UIBuilderHelper.CreateText(bottomRightLoadPod, "LoadingStatus", "LOADING", 15, TextAnchor.MiddleRight, new Color32(0x9A, 0xB4, 0xCC, 0xFF), new Vector2(0f, 0f), new Vector2(1f, 0.45f), Vector2.zero, Vector2.zero);
            loadStatusTxt.rectTransform.offsetMax = new Vector2(-12f, 0f);
            loadStatusTxt.fontStyle = FontStyle.Bold;

            overlayGo.transform.SetAsLastSibling();

            SceneTransitionController stc = canvasGo.GetComponent<SceneTransitionController>();
            if (stc != null)
            {
                SerializedObject stcSerial = new SerializedObject(stc);
                stcSerial.FindProperty("overlayCanvasGroup").objectReferenceValue = overlayGroup;
                stcSerial.FindProperty("overlayImage").objectReferenceValue = overlayGo.GetComponent<Image>();
                stcSerial.FindProperty("loadingTitleText").objectReferenceValue = loadTitleTxt;
                stcSerial.FindProperty("loadingStatusText").objectReferenceValue = loadStatusTxt;
                stcSerial.FindProperty("loadingBarFill").objectReferenceValue = loadBarFillImg;
                if (spinnerRt != null)
                    stcSerial.FindProperty("loadingSpinner").objectReferenceValue = spinnerRt;
                stcSerial.ApplyModifiedPropertiesWithoutUndo();
            }

            // ================= WIRE MAIN MENU CONTROLLER =================
            SerializedObject mmSerial = new SerializedObject(mmc);
            mmSerial.FindProperty("mainPanel").objectReferenceValue = mainPanel;
            mmSerial.FindProperty("mainPanelGroup").objectReferenceValue = mainGroup;
            mmSerial.FindProperty("levelSelectPanel").objectReferenceValue = levelSelectPanel;
            mmSerial.FindProperty("levelSelectPanelGroup").objectReferenceValue = lvlGroup;
            mmSerial.FindProperty("settingsPanel").objectReferenceValue = settingsPanel;
            mmSerial.FindProperty("settingsPanelGroup").objectReferenceValue = setGroup;
            mmSerial.FindProperty("creditsPanel").objectReferenceValue = creditsPanel;
            mmSerial.FindProperty("creditsPanelGroup").objectReferenceValue = credGroup;

            mmSerial.FindProperty("playButton").objectReferenceValue = playBtn;
            mmSerial.FindProperty("levelSelectButton").objectReferenceValue = lvlSelectBtn;
            mmSerial.FindProperty("settingsButton").objectReferenceValue = settingsBtn;
            mmSerial.FindProperty("creditsButton").objectReferenceValue = creditsBtn;
            mmSerial.FindProperty("creditsBackButton").objectReferenceValue = credBackBtn;
            mmSerial.FindProperty("quitButton").objectReferenceValue = quitBtn;

            mmSerial.FindProperty("levelSelectController").objectReferenceValue = lsc;
            mmSerial.FindProperty("settingsController").objectReferenceValue = setCtrl;

            mmSerial.FindProperty("titleText").objectReferenceValue = titleTxt;
            mmSerial.FindProperty("subtitleText").objectReferenceValue = subTxt;
            mmSerial.FindProperty("playButtonText").objectReferenceValue = playBtnTxt;
            mmSerial.FindProperty("stationStatusText").objectReferenceValue = statusTxt;
            mmSerial.ApplyModifiedPropertiesWithoutUndo();

            EnsureDirectory("Assets/Prefabs/UI");
            PrefabUtility.SaveAsPrefabAsset(canvasGo, "Assets/Prefabs/UI/MainMenuCanvas.prefab");
            PrefabUtility.SaveAsPrefabAsset(card1.gameObject, "Assets/Prefabs/UI/LevelSelectCard.prefab");
            PrefabUtility.SaveAsPrefabAsset(settingsPanel, "Assets/Prefabs/UI/SettingsPanel.prefab");
        }

        private static void SetupGameplayUI(string sectorName)
        {
            UIBuilderHelper.EnsureEventSystem();

            GameObject canvasGo = UIBuilderHelper.CreateCanvasRoot("Gameplay_Canvas");
            UIManager uiManager = canvasGo.AddComponent<UIManager>();

            Color32 deepNavy      = UIBuilderHelper.DeepNavy;
            Color32 metallicSlate = UIBuilderHelper.MetallicSlate;
            Color32 electricCyan  = UIBuilderHelper.ElectricCyan;
            Color32 coolWhite     = UIBuilderHelper.CoolWhite;
            Color32 warningOrange = UIBuilderHelper.WarningOrange;
            Color32 emergencyRed  = UIBuilderHelper.EmergencyRed;
            Color32 energyViolet  = UIBuilderHelper.EnergyViolet;

            GameObject hudRoot = new GameObject("HUD");
            hudRoot.transform.SetParent(canvasGo.transform, false);
            RectTransform hudRt = hudRoot.AddComponent<RectTransform>();
            hudRt.anchorMin = Vector2.zero;
            hudRt.anchorMax = Vector2.one;
            hudRt.offsetMin = Vector2.zero;
            hudRt.offsetMax = Vector2.zero;

            // Top-Left Level Title Pod (Clean single line, no objective paragraph below!)
            GameObject leftPod = UIBuilderHelper.CreatePanel(hudRoot, "TopLeft_SectorPod", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(22f, -76f), new Vector2(460f, -16f), Color.white, panelFrameSprite);
            UIBuilderHelper.CreatePanel(leftPod, "LeftAccentCyan", new Vector2(0f, 0.5f), new Vector2(0f, 0.85f), new Vector2(6f, 0f), new Vector2(10f, 0f), electricCyan);
            UIBuilderHelper.CreatePanel(leftPod, "LeftAccentRed", new Vector2(0f, 0.15f), new Vector2(0f, 0.5f), new Vector2(6f, 0f), new Vector2(10f, 0f), emergencyRed);

            Text sectorText = UIBuilderHelper.CreateText(leftPod, "SectorTitle", sectorName.Replace(":", " —").ToUpperInvariant(), 20, TextAnchor.MiddleLeft, coolWhite, new Vector2(0f, 0f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero);
            sectorText.rectTransform.offsetMin = new Vector2(24f, 0f);
            sectorText.rectTransform.offsetMax = new Vector2(-16f, 0f);
            sectorText.fontStyle = FontStyle.Bold;

            Text objectiveText = UIBuilderHelper.CreateText(leftPod, "ObjectiveStatus", "", 1, TextAnchor.MiddleLeft, new Color(0, 0, 0, 0), Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero);

            // Top-Right Gravity Direction & Cooldown Pod (Clean direction + bar)
            GameObject rightPod = UIBuilderHelper.CreatePanel(hudRoot, "TopRight_GravityPod", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-360f, -86f), new Vector2(-22f, -16f), Color.white, panelFrameSprite);

            Image compassImg = UIBuilderHelper.CreateImage(rightPod, "GravityCompass", iconGravityArrowSprite, electricCyan, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(40f, 0f), new Vector2(46f, 46f));
            RectTransform compassRt = compassImg.rectTransform;

            Text gravityStatus = UIBuilderHelper.CreateText(rightPod, "GravityStatus", "<color=#00E5FF>DOWN ↓</color>", 20, TextAnchor.MiddleRight, coolWhite, new Vector2(0.22f, 0.42f), new Vector2(0.94f, 0.92f), Vector2.zero, Vector2.zero);
            gravityStatus.fontStyle = FontStyle.Bold;

            Text cooldownText = UIBuilderHelper.CreateText(rightPod, "CooldownText", "READY", 12, TextAnchor.MiddleLeft, electricCyan, new Vector2(0.22f, 0.42f), new Vector2(0.60f, 0.92f), Vector2.zero, Vector2.zero);
            cooldownText.fontStyle = FontStyle.Bold;

            GameObject cdTrack = UIBuilderHelper.CreatePanel(rightPod, "CooldownTrack", new Vector2(0.22f, 0.16f), new Vector2(0.94f, 0.28f), Vector2.zero, Vector2.zero, new Color32(0x10, 0x1B, 0x29, 0xFF));
            GameObject cdFillGo = UIBuilderHelper.CreatePanel(cdTrack, "CooldownFill", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, electricCyan);
            Image cdFillImg = cdFillGo.GetComponent<Image>();
            cdFillImg.type = Image.Type.Filled;
            cdFillImg.fillMethod = Image.FillMethod.Horizontal;
            cdFillImg.fillOrigin = 0;
            cdFillImg.fillAmount = 1f;

            Text hintsText = UIBuilderHelper.CreateText(hudRoot, "ControlHints", "", 1, TextAnchor.MiddleCenter, new Color(0, 0, 0, 0), Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero);

            // Pause Menu (Clean: "PAUSED" + RESUME, RESTART, SETTINGS, MAIN MENU)
            GameObject pausePanel = UIBuilderHelper.CreatePanel(canvasGo, "PauseMenu", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color32(0x04, 0x08, 0x12, 0xE6));
            GameObject pauseBox = UIBuilderHelper.CreatePanel(pausePanel, "PauseTerminalBox", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-310f, -260f), new Vector2(310f, 260f), Color.white, panelFrameSprite);
            UIBuilderHelper.CreatePanel(pauseBox, "TopAccentCyan", new Vector2(0f, 1f), new Vector2(0.7f, 1f), new Vector2(32f, -10f), new Vector2(-8f, -6f), electricCyan);
            UIBuilderHelper.CreatePanel(pauseBox, "TopAccentRed", new Vector2(0.7f, 1f), new Vector2(1f, 1f), new Vector2(0f, -10f), new Vector2(-32f, -6f), emergencyRed);

            Text pauseTitle = UIBuilderHelper.CreateText(pauseBox, "Title", "PAUSED", 34, TextAnchor.MiddleCenter, coolWhite, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -56f), new Vector2(480f, 52f));
            pauseTitle.fontStyle = FontStyle.Bold;

            Button resumeBtn = UIBuilderHelper.CreateStyledButton(pauseBox, "ResumeButton", "RESUME", new Vector2(0f, 92f), new Vector2(440f, 60f), metallicSlate, electricCyan, btnNormalSprite, iconPlaySprite, default, 21);
            Button restartBtn = UIBuilderHelper.CreateStyledButton(pauseBox, "RestartButton", "RESTART", new Vector2(0f, 20f), new Vector2(440f, 60f), metallicSlate, coolWhite, btnNormalSprite, iconSectorsSprite, default, 21);
            Button pauseSetBtn = UIBuilderHelper.CreateStyledButton(pauseBox, "PauseSettingsButton", "SETTINGS", new Vector2(0f, -52f), new Vector2(440f, 60f), metallicSlate, coolWhite, btnNormalSprite, iconSettingsSprite, default, 21);
            Button mainMenuBtn = UIBuilderHelper.CreateStyledButton(pauseBox, "MainMenuButton", "MAIN MENU", new Vector2(0f, -124f), new Vector2(440f, 60f), metallicSlate, emergencyRed, btnNormalSprite, iconQuitSprite, default, 21);

            GameObject pauseSettingsPanel = null;
            SettingsController pauseSettingsCtrl = null;
            GameObject settingsPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/UI/SettingsPanel.prefab");
            if (settingsPrefab != null)
            {
                pauseSettingsPanel = (GameObject)PrefabUtility.InstantiatePrefab(settingsPrefab, canvasGo.transform);
                pauseSettingsPanel.name = "Pause_Settings_Panel";
                pauseSettingsCtrl = pauseSettingsPanel.GetComponent<SettingsController>();
                pauseSettingsPanel.SetActive(false);
            }

            pausePanel.SetActive(false);

            // Level Complete (Clean: "LEVEL COMPLETE" + progress bar)
            GameObject completePanel = UIBuilderHelper.CreatePanel(canvasGo, "LevelCompletePanel", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-320f, -110f), new Vector2(320f, 110f), Color.white, panelFrameSprite);
            UIBuilderHelper.CreatePanel(completePanel, "TopAccent", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(30f, -10f), new Vector2(-30f, -6f), electricCyan);

            Text completeTxt = UIBuilderHelper.CreateText(completePanel, "Message", "LEVEL COMPLETE", 32, TextAnchor.MiddleCenter, coolWhite, Vector2.zero, Vector2.one, new Vector2(0f, 16f), Vector2.zero);
            completeTxt.fontStyle = FontStyle.Bold;

            GameObject compBarBg = UIBuilderHelper.CreatePanel(completePanel, "ProgressTrack", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-240f, 32f), new Vector2(240f, 42f), deepNavy);
            GameObject compBarFillGo = UIBuilderHelper.CreatePanel(compBarBg, "ProgressFill", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, electricCyan);
            Image compBarFillImg = compBarFillGo.GetComponent<Image>();
            compBarFillImg.type = Image.Type.Filled;
            compBarFillImg.fillMethod = Image.FillMethod.Horizontal;
            compBarFillImg.fillOrigin = 0;
            compBarFillImg.fillAmount = 1f;
            completePanel.SetActive(false);

            // Victory Screen (Clean: "VICTORY" + 3 Stars + RESTART, MAIN MENU, QUIT)
            GameObject victoryPanel = UIBuilderHelper.CreatePanel(canvasGo, "VictoryPanel", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color32(0x04, 0x08, 0x12, 0xEB));
            GameObject vicBox = UIBuilderHelper.CreatePanel(victoryPanel, "VictoryTerminalBox", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-380f, -260f), new Vector2(380f, 260f), Color.white, panelFrameSprite);
            UIBuilderHelper.CreatePanel(vicBox, "TopAccentCyan", new Vector2(0f, 1f), new Vector2(0.7f, 1f), new Vector2(36f, -10f), new Vector2(-8f, -6f), electricCyan);
            UIBuilderHelper.CreatePanel(vicBox, "TopAccentRed", new Vector2(0.7f, 1f), new Vector2(1f, 1f), new Vector2(0f, -10f), new Vector2(-36f, -6f), emergencyRed);

            for (int s = 0; s < 3; s++)
            {
                UIBuilderHelper.CreateImage(vicBox, $"VictoryStar_{s + 1}", starFilledSprite, electricCyan, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2((s - 1) * 54f, -48f), new Vector2(38f, 38f));
            }

            Text vicTitle = UIBuilderHelper.CreateText(vicBox, "Title", "VICTORY", 42, TextAnchor.MiddleCenter, electricCyan, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -110f), new Vector2(680f, 54f));
            vicTitle.fontStyle = FontStyle.Bold;

            Text vicSub = UIBuilderHelper.CreateText(vicBox, "Subtitle", "", 1, TextAnchor.MiddleCenter, new Color(0, 0, 0, 0), Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero);

            Button vicRestartBtn = UIBuilderHelper.CreateStyledButton(vicBox, "RestartButton", "RESTART", new Vector2(0f, 36f), new Vector2(440f, 60f), metallicSlate, electricCyan, btnNormalSprite, iconPlaySprite, default, 21);
            Button vicMenuBtn = UIBuilderHelper.CreateStyledButton(vicBox, "MainMenuButton", "MAIN MENU", new Vector2(0f, -38f), new Vector2(440f, 60f), metallicSlate, coolWhite, btnNormalSprite, iconSectorsSprite, default, 21);
            Button vicQuitBtn = UIBuilderHelper.CreateStyledButton(vicBox, "QuitButton", "QUIT", new Vector2(0f, -112f), new Vector2(440f, 60f), metallicSlate, emergencyRed, btnNormalSprite, iconQuitSprite, default, 21);
            victoryPanel.SetActive(false);

            // Death / Game Over Overlay (Clean: "GAME OVER")
            GameObject deathPanel = UIBuilderHelper.CreatePanel(canvasGo, "DeathOverlay", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color32(0x1E, 0x04, 0x0A, 0x88));
            GameObject deathBox = UIBuilderHelper.CreatePanel(deathPanel, "DeathAlertBox", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-300f, -90f), new Vector2(300f, 90f), Color.white, panelFrameSprite);
            UIBuilderHelper.CreatePanel(deathBox, "TopAlertBar", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(28f, -10f), new Vector2(-28f, -6f), emergencyRed);
            UIBuilderHelper.CreatePanel(deathBox, "BotAlertBar", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(28f, 6f), new Vector2(-28f, 10f), electricCyan);

            Text deathTxt = UIBuilderHelper.CreateText(deathBox, "DeathText", "<color=#FF2A4B>GAME OVER</color>", 36, TextAnchor.MiddleCenter, coolWhite, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            deathTxt.fontStyle = FontStyle.Bold;
            deathPanel.SetActive(false);

            SerializedObject uimSerial = new SerializedObject(uiManager);
            uimSerial.FindProperty("hudRoot").objectReferenceValue = hudRoot;
            uimSerial.FindProperty("sectorTitleText").objectReferenceValue = sectorText;
            uimSerial.FindProperty("objectiveStatusText").objectReferenceValue = objectiveText;
            uimSerial.FindProperty("gravityStatusText").objectReferenceValue = gravityStatus;
            uimSerial.FindProperty("cooldownIndicatorText").objectReferenceValue = cooldownText;
            uimSerial.FindProperty("controlHintsText").objectReferenceValue = hintsText;

            uimSerial.FindProperty("gravityCompassRect").objectReferenceValue = compassRt;
            uimSerial.FindProperty("gravityCompassImage").objectReferenceValue = compassImg;
            uimSerial.FindProperty("cooldownFillImage").objectReferenceValue = cdFillImg;

            uimSerial.FindProperty("pauseMenuRoot").objectReferenceValue = pausePanel;
            uimSerial.FindProperty("resumeButton").objectReferenceValue = resumeBtn;
            uimSerial.FindProperty("restartButton").objectReferenceValue = restartBtn;
            uimSerial.FindProperty("pauseSettingsButton").objectReferenceValue = pauseSetBtn;
            uimSerial.FindProperty("mainMenuButton").objectReferenceValue = mainMenuBtn;
            if (pauseSettingsPanel != null)
            {
                uimSerial.FindProperty("pauseSettingsPanel").objectReferenceValue = pauseSettingsPanel;
                uimSerial.FindProperty("pauseSettingsController").objectReferenceValue = pauseSettingsCtrl;
            }

            uimSerial.FindProperty("levelCompleteRoot").objectReferenceValue = completePanel;
            uimSerial.FindProperty("levelCompleteText").objectReferenceValue = completeTxt;
            uimSerial.FindProperty("levelCompleteProgressFill").objectReferenceValue = compBarFillImg;

            uimSerial.FindProperty("victoryRoot").objectReferenceValue = victoryPanel;
            uimSerial.FindProperty("victoryTitleText").objectReferenceValue = vicTitle;
            uimSerial.FindProperty("victorySubtitleText").objectReferenceValue = vicSub;
            uimSerial.FindProperty("victoryRestartButton").objectReferenceValue = vicRestartBtn;
            uimSerial.FindProperty("victoryMainMenuButton").objectReferenceValue = vicMenuBtn;
            uimSerial.FindProperty("victoryQuitButton").objectReferenceValue = vicQuitBtn;

            uimSerial.FindProperty("deathOverlayRoot").objectReferenceValue = deathPanel;
            uimSerial.FindProperty("deathText").objectReferenceValue = deathTxt;
            uimSerial.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void ConfigureBuildSettings()
        {
            List<string> scenePaths = new List<string>
            {
                "Assets/Scenes/MainMenu.unity"
            };

            for (int i = 1; i <= LevelProgressManager.MaxLevels; i++)
            {
                scenePaths.Add($"Assets/Scenes/Level{i:D2}.unity");
            }

            // Legacy aliases at the end for full compatibility
            scenePaths.Add("Assets/Scenes/Level01_Training.unity");
            scenePaths.Add("Assets/Scenes/Level02_Reactor.unity");
            scenePaths.Add("Assets/Scenes/Level03_Escape.unity");
            scenePaths.Add("Assets/Scenes/Level04_QuantumCore.unity");
            scenePaths.Add("Assets/Scenes/Level05_EscapeBay.unity");

            List<EditorBuildSettingsScene> buildScenes = new List<EditorBuildSettingsScene>();
            foreach (string path in scenePaths)
            {
                if (File.Exists(path))
                {
                    buildScenes.Add(new EditorBuildSettingsScene(path, true));
                }
            }

            EditorBuildSettings.scenes = buildScenes.ToArray();
            PlayerSettings.companyName = "NOVA-07 Orbital Engineering";
            PlayerSettings.productName = "Gravity Switch: Space Station";
            PlayerSettings.bundleVersion = "1.0.0";
            Debug.Log($"[GravitySwitch] Configured {buildScenes.Count} scenes (Index 0 = MainMenu + 30 Levels + aliases) in EditorBuildSettings.");
        }

        private static void EnsureDirectory(string path)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
        }
    }
}
#endif
