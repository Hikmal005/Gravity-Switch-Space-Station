#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using GravitySwitch.Player;

namespace GravitySwitch.EditorTools
{
    public static class PrototypeSceneSetup
    {
        [MenuItem("GravitySwitch/Setup Prototype Scene and Prefabs")]
        public static void Setup()
        {
            // 1. Ensure Sprite Assets are imported
            string astronautSpritePath = "Assets/Art/Characters/Astronaut/astronaut_placeholder.png";
            string tileSpritePath = "Assets/Art/Environment/Tiles/tile_steel.png";

            Sprite astronautSprite = AssetDatabase.LoadAssetAtPath<Sprite>(astronautSpritePath);
            Sprite tileSprite = AssetDatabase.LoadAssetAtPath<Sprite>(tileSpritePath);

            // 2. Resolve Layers
            int playerLayer = LayerMask.NameToLayer("Player");
            if (playerLayer == -1) playerLayer = 0;

            int groundLayer = LayerMask.NameToLayer("Ground");
            if (groundLayer == -1) groundLayer = 0;

            // 3. Create Player GameObject and Prefab
            GameObject playerGo = new GameObject("Player");
            playerGo.layer = playerLayer;

            // Sprite Renderer
            SpriteRenderer sr = playerGo.AddComponent<SpriteRenderer>();
            sr.sprite = astronautSprite;
            sr.sortingOrder = 5;

            // CapsuleCollider2D
            CapsuleCollider2D col = playerGo.AddComponent<CapsuleCollider2D>();
            col.size = new Vector2(0.8f, 1.45f);
            col.offset = new Vector2(0f, 0f);
            col.direction = CapsuleDirection2D.Vertical;

            PhysicsMaterial2D playerMat = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>("Assets/Materials/PlayerMaterial.physicsMaterial2D");
            if (playerMat != null)
            {
                col.sharedMaterial = playerMat;
            }

            // Rigidbody2D
            Rigidbody2D rb = playerGo.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            rb.gravityScale = 2.5f;

            // GravityController
            GravityController gc = playerGo.AddComponent<GravityController>();
            SerializedObject gcSerial = new SerializedObject(gc);
            gcSerial.FindProperty("gravityMagnitude").floatValue = 2.5f;
            gcSerial.FindProperty("switchCooldown").floatValue = 0.4f;
            gcSerial.ApplyModifiedPropertiesWithoutUndo();

            // GroundDetector
            GroundDetector groundDetector = playerGo.AddComponent<GroundDetector>();
            SerializedObject gdSerial = new SerializedObject(groundDetector);
            int groundMask = (1 << groundLayer) | (1 << LayerMask.NameToLayer("Default"));
            gdSerial.FindProperty("groundLayer").intValue = groundMask;
            gdSerial.FindProperty("checkDistance").floatValue = 0.15f;
            gdSerial.FindProperty("widthFactor").floatValue = 0.8f;
            gdSerial.ApplyModifiedPropertiesWithoutUndo();

            // PlayerController
            PlayerController pc = playerGo.AddComponent<PlayerController>();
            SerializedObject pcSerial = new SerializedObject(pc);
            pcSerial.FindProperty("moveSpeed").floatValue = 5.0f;
            pcSerial.FindProperty("jumpImpulse").floatValue = 8.0f;
            pcSerial.FindProperty("spriteRenderer").objectReferenceValue = sr;
            pcSerial.ApplyModifiedPropertiesWithoutUndo();

            // PlayerAnimation
            PlayerAnimation pa = playerGo.AddComponent<PlayerAnimation>();
            SerializedObject paSerial = new SerializedObject(pa);
            paSerial.FindProperty("spriteRenderer").objectReferenceValue = sr;
            paSerial.ApplyModifiedPropertiesWithoutUndo();

            // Save Prefab
            string prefabDir = "Assets/Prefabs/Player";
            if (!Directory.Exists(prefabDir)) Directory.CreateDirectory(prefabDir);
            string prefabPath = $"{prefabDir}/Player.prefab";
            GameObject playerPrefab = PrefabUtility.SaveAsPrefabAsset(playerGo, prefabPath);
            Object.DestroyImmediate(playerGo);
            Debug.Log($"[GravitySwitch] Saved Player prefab at {prefabPath}");

            // 4. Create Prototype Scene
            UnityEngine.SceneManagement.Scene newScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Camera
            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            Camera cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 6.5f;
            cam.backgroundColor = new Color32(0x08, 0x0D, 0x18, 0xFF); // GDD Deep Navy #080D18
            cam.clearFlags = CameraClearFlags.SolidColor;
            camGo.transform.position = new Vector3(0, 5.0f, -10f);
            camGo.AddComponent<AudioListener>();

            UniversalAdditionalCameraData camData = camGo.GetComponent<UniversalAdditionalCameraData>();
            if (camData == null)
            {
                camData = camGo.AddComponent<UniversalAdditionalCameraData>();
            }

            // Global 2D Light (URP)
            GameObject lightGo = new GameObject("Global Light 2D");
            Light2D light2d = lightGo.AddComponent<Light2D>();
            light2d.lightType = Light2D.LightType.Global;
            light2d.color = Color.white;
            light2d.intensity = 1.0f;

            // Environment Root
            GameObject envRoot = new GameObject("Environment");

            void CreateBlock(string name, Vector2 pos, Vector2 size)
            {
                GameObject block = new GameObject(name);
                block.transform.SetParent(envRoot.transform);
                block.transform.position = pos;
                block.layer = groundLayer;

                SpriteRenderer blockSr = block.AddComponent<SpriteRenderer>();
                blockSr.sprite = tileSprite;
                blockSr.drawMode = SpriteDrawMode.Tiled;
                blockSr.size = size;
                blockSr.color = new Color32(0x20, 0x2B, 0x3A, 0xFF); // Dark Steel

                BoxCollider2D box = block.AddComponent<BoxCollider2D>();
                box.size = size;
            }

            // Floor (y: -0.5, thickness 1, width 24)
            CreateBlock("Floor", new Vector2(0f, -0.5f), new Vector2(24f, 1f));

            // Ceiling (y: 10.5, thickness 1, width 24) - enables inverted gravity walking!
            CreateBlock("Ceiling", new Vector2(0f, 10.5f), new Vector2(24f, 1f));

            // Left Wall (x: -11.5, y: 5, height 12)
            CreateBlock("Wall_Left", new Vector2(-11.5f, 5f), new Vector2(1f, 12f));

            // Right Wall (x: 11.5, y: 5, height 12)
            CreateBlock("Wall_Right", new Vector2(11.5f, 5f), new Vector2(1f, 12f));

            // Platform 1 (Lower-middle: y: 2.5)
            CreateBlock("Platform_1", new Vector2(-4f, 2.5f), new Vector2(4f, 0.8f));

            // Platform 2 (Higher-right: y: 6.5)
            CreateBlock("Platform_2", new Vector2(4f, 6.5f), new Vector2(4f, 0.8f));

            // Spawn Player Instance from Prefab
            GameObject instantiatedPlayer = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
            instantiatedPlayer.name = "Player";
            instantiatedPlayer.transform.position = new Vector2(0f, 1.0f);

            // Save Scene
            string sceneDir = "Assets/Scenes";
            if (!Directory.Exists(sceneDir)) Directory.CreateDirectory(sceneDir);
            string scenePath = $"{sceneDir}/PrototypeTest.unity";
            EditorSceneManager.SaveScene(newScene, scenePath);
            Debug.Log($"[GravitySwitch] Saved PrototypeTest scene with Ceiling at {scenePath}");

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
    }
}
#endif
