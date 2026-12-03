#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

namespace GravitySwitch.EditorTools
{
    /// <summary>
    /// Procedurally synthesizes high-resolution, anti-aliased (Bilinear) Stylized 2D Industrial Sci-Fi
    /// graphical assets for the astronaut character (7 animation states), seamless modular tiles,
    /// architectural props, hazards, VFX, and multi-layered parallax backgrounds.
    /// </summary>
    public static class DarkSciFiAssetGenerator
    {
        // Stylized 2D Industrial Sci-Fi Palette (Consistent with Futuristic Spacecraft UI)
        private static readonly Color32 DeepNavy       = new Color32(0x08, 0x0F, 0x1C, 0xFF); // #080F1C
        private static readonly Color32 MetallicSlate  = new Color32(0x26, 0x39, 0x4A, 0xFF); // #26394A
        private static readonly Color32 SlateShadow    = new Color32(0x13, 0x1E, 0x2B, 0xFF);
        private static readonly Color32 SlateHighlight = new Color32(0x42, 0x5E, 0x76, 0xFF);
        private static readonly Color32 ArmorWhite     = new Color32(0xE5, 0xF4, 0xFF, 0xFF); // #E5F4FF
        private static readonly Color32 ArmorMid       = new Color32(0xB8, 0xCD, 0xDF, 0xFF);
        private static readonly Color32 ArmorShade     = new Color32(0x7C, 0x95, 0xAC, 0xFF);
        private static readonly Color32 ElectricCyan   = new Color32(0x00, 0xD9, 0xFF, 0xFF); // #00D9FF
        private static readonly Color32 WarningOrange  = new Color32(0xFF, 0xAD, 0x42, 0xFF); // #FFAD42
        private static readonly Color32 EmergencyRed   = new Color32(0xFF, 0x40, 0x57, 0xFF); // #FF4057
        private static readonly Color32 EnergyViolet   = new Color32(0x94, 0x66, 0xFF, 0xFF); // #9466FF
        private static readonly Color32 BeaconGreen    = new Color32(0x38, 0xF8, 0xA8, 0xFF);
        private static readonly Color32 Transparent    = new Color32(0, 0, 0, 0);

        [MenuItem("GravitySwitch/Art/Generate All Sci-Fi Sprites", priority = 10)]
        public static void GenerateAllSprites()
        {
            EnsureDirectories();

            GenerateAstronautSprites();
            GenerateEnemyAndProjectileSprites();
            GenerateEnvironmentTiles();
            GenerateProps();
            GenerateArchitecturalDecorations();
            GenerateHazards();
            GenerateVFXSprites();
            GenerateBackgroundLayers();
            FuturisticSciFiUIGenerator.GenerateAllHighResUIAssets();

            AssetDatabase.Refresh();
            Debug.Log("[DarkSciFiAssetGenerator] Complete high-res stylized 2D sci-fi visual asset overhaul generated and imported.");
        }

        private static void EnsureDirectories()
        {
            EnsureDir("Assets/Art/Characters/Astronaut");
            EnsureDir("Assets/Art/Characters/Enemies");
            EnsureDir("Assets/Art/Environment/Tiles");
            EnsureDir("Assets/Art/Environment/Props");
            EnsureDir("Assets/Art/Environment/Background");
            EnsureDir("Assets/Art/Hazards");
            EnsureDir("Assets/Art/VFX");
            EnsureDir("Assets/Art/UI");
        }

        private static void EnsureDir(string path)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
        }

        // ================= 1. FUTURISTIC ASTRONAUT CHARACTER (128x192 @ 128 PPU = 1.0m x 1.5m) =================
        // 7 States: Idle (2 frames), Run (4 frames), Jump, Fall, Landing, Gravity Reversal (Flip), Death
        private static void GenerateAstronautSprites()
        {
            // 1. Idle Frame 1 & Frame 2 (Breathing & Backpack Core Pulse)
            Texture2D idle1 = CreateSmoothTex(128, 192);
            DrawStylizedAstronaut(idle1, legSpread: 0f, armSwing: 0f, bodyBobY: 0f, poseMode: 0, corePulse: 0.85f);
            SaveSprite(idle1, "Assets/Art/Characters/Astronaut/astronaut_idle.png", 128);

            Texture2D idle2 = CreateSmoothTex(128, 192);
            DrawStylizedAstronaut(idle2, legSpread: 0f, armSwing: 2f, bodyBobY: 3f, poseMode: 0, corePulse: 1.15f);
            SaveSprite(idle2, "Assets/Art/Characters/Astronaut/astronaut_idle2.png", 128);

            // 2. Run Cycle (4 frames)
            float[] runLegs = { -16f, -5f, 16f, 5f };
            float[] runArms = { 14f, 4f, -14f, -4f };
            float[] runBobs = { 2f, 6f, 2f, 6f };
            for (int f = 0; f < 4; f++)
            {
                Texture2D runTex = CreateSmoothTex(128, 192);
                DrawStylizedAstronaut(runTex, runLegs[f], runArms[f], runBobs[f], poseMode: 1, corePulse: 1.0f);
                SaveSprite(runTex, $"Assets/Art/Characters/Astronaut/astronaut_run{f + 1}.png", 128);
            }

            // 3. Jump (Upward thruster boost with cyan plasma jets)
            Texture2D jump = CreateSmoothTex(128, 192);
            DrawStylizedAstronaut(jump, legSpread: 10f, armSwing: 12f, bodyBobY: 8f, poseMode: 2, corePulse: 1.25f);
            SaveSprite(jump, "Assets/Art/Characters/Astronaut/astronaut_jump.png", 128);

            // 4. Fall (Zero-G descent with stabilized limbs)
            Texture2D fall = CreateSmoothTex(128, 192);
            DrawStylizedAstronaut(fall, legSpread: -8f, armSwing: -14f, bodyBobY: 2f, poseMode: 3, corePulse: 0.9f);
            SaveSprite(fall, "Assets/Art/Characters/Astronaut/astronaut_fall.png", 128);

            // 5. Landing (Shock-absorption crouch with magnetic boot sole flare)
            Texture2D land = CreateSmoothTex(128, 192);
            DrawStylizedAstronaut(land, legSpread: 12f, armSwing: 10f, bodyBobY: -10f, poseMode: 4, corePulse: 1.1f);
            SaveSprite(land, "Assets/Art/Characters/Astronaut/astronaut_land.png", 128);

            // 6. Gravity Reversal / Flip (Gyroscopic backpack violet/cyan polarity surge)
            Texture2D flip = CreateSmoothTex(128, 192);
            DrawStylizedAstronaut(flip, legSpread: 4f, armSwing: 0f, bodyBobY: 6f, poseMode: 5, corePulse: 1.4f);
            SaveSprite(flip, "Assets/Art/Characters/Astronaut/astronaut_flip.png", 128);

            // 7. Death / Suit Breach Overload (Emergency Red visor & electric arc discharge)
            Texture2D death = CreateSmoothTex(128, 192);
            DrawStylizedAstronaut(death, legSpread: -10f, armSwing: -16f, bodyBobY: -4f, poseMode: 6, corePulse: 1.3f);
            SaveSprite(death, "Assets/Art/Characters/Astronaut/astronaut_death.png", 128);
        }

        /// <summary>
        /// Draws the stylized 2D futuristic astronaut at 128x192 resolution with metallic shading,
        /// white ceramic armor, dark slate undersuit, glowing cyan visor, and gravity manipulation backpack.
        /// poseMode: 0=Idle, 1=Run, 2=Jump, 3=Fall, 4=Landing, 5=GravityFlip, 6=Death
        /// </summary>
        private static void DrawStylizedAstronaut(Texture2D tex, float legSpread, float armSwing, float bodyBobY, int poseMode, float corePulse)
        {
            ClearTexture(tex, Transparent);

            float cx = 66f;
            float baseY = 20f + bodyBobY;
            Color32 activeEnergy = (poseMode == 5) ? EnergyViolet : (poseMode == 6) ? EmergencyRed : ElectricCyan;

            // --- A. GRAVITY MANIPULATION BACKPACK (Behind Torso) ---
            float bpX = cx - 34f;
            float bpY = baseY + 56f;
            // Outer armored housing
            DrawShadedCapsuleBox(tex, bpX, bpY, 24f, 64f, 6f, MetallicSlate, SlateShadow, SlateHighlight);
            // Upper & lower gyroscopic thruster pods
            DrawShadedCapsuleBox(tex, bpX - 4f, bpY + 42f, 10f, 16f, 3f, SlateHighlight, MetallicSlate, ArmorMid);
            DrawShadedCapsuleBox(tex, bpX - 4f, bpY + 6f, 10f, 16f, 3f, SlateHighlight, MetallicSlate, ArmorMid);
            // Glowing gravity core coil inside backpack
            FillSoftGlow(tex, bpX + 8f, bpY + 32f, 18f * corePulse, new Color(activeEnergy.r / 255f, activeEnergy.g / 255f, activeEnergy.b / 255f, 0.45f));
            DrawShadedCapsuleBox(tex, bpX + 4f, bpY + 18f, 8f, 28f, 3f, activeEnergy, activeEnergy, ArmorWhite);

            // Backpack thruster exhaust plume during Jump (2) or Gravity Flip (5)
            if (poseMode == 2 || poseMode == 5)
            {
                FillSoftGlow(tex, bpX + 4f, bpY - 12f, 22f, new Color(activeEnergy.r / 255f, activeEnergy.g / 255f, activeEnergy.b / 255f, 0.65f));
                DrawAALine(tex, bpX + 6f, bpY + 4f, bpX + 2f, bpY - 22f, 7f, activeEnergy);
                DrawAALine(tex, bpX + 6f, bpY + 4f, bpX + 3f, bpY - 14f, 3.5f, ArmorWhite);
            }

            // --- B. BACK LEG (Left Leg) ---
            float backHipX = cx - 6f;
            float backFootX = cx - 10f - legSpread;
            float backKneeX = (backHipX + backFootX) * 0.5f + 4f;
            float backFootY = (poseMode == 2) ? baseY + 8f : baseY;
            float backKneeY = (baseY + 54f + backFootY) * 0.5f;

            // Back thigh & shin (shaded metallic armor)
            DrawAALine(tex, backHipX, baseY + 54f, backKneeX, backKneeY, 15f, ArmorShade);
            DrawAALine(tex, backKneeX, backKneeY, backFootX, backFootY + 10f, 13f, ArmorShade);
            // Knee joint pad
            FillAACircle(tex, backKneeX, backKneeY, 7f, MetallicSlate);
            // Futuristic magnetic boot (back)
            DrawShadedCapsuleBox(tex, backFootX - 8f, backFootY, 22f, 12f, 4f, MetallicSlate, SlateShadow, ArmorShade);
            FillAARect(tex, backFootX - 6f, backFootY, 18f, 3f, activeEnergy);

            // --- C. BACK ARM (Left Arm) ---
            float shY = baseY + 104f;
            float backHandX = cx + 6f - armSwing;
            float backHandY = shY - 34f + (poseMode == 3 || poseMode == 6 ? 24f : 0f);
            DrawAALine(tex, cx - 4f, shY, backHandX, backHandY, 12f, ArmorShade);
            FillAACircle(tex, backHandX, backHandY, 6.5f, MetallicSlate);

            // --- D. ARMORED TORSO & CHEST HARNESS ---
            // Dark metallic undersuit waist/abdomen
            DrawShadedCapsuleBox(tex, cx - 17f, baseY + 48f, 34f, 32f, 8f, MetallicSlate, SlateShadow, SlateHighlight);
            // White ceramic chest plate with semi-stylized shading
            DrawShadedCapsuleBox(tex, cx - 21f, baseY + 66f, 42f, 46f, 11f, ArmorWhite, ArmorShade, ArmorWhite);
            // Chest armor seam lines & collar ring
            DrawAALine(tex, cx - 16f, baseY + 106f, cx + 16f, baseY + 106f, 4f, MetallicSlate);
            DrawAALine(tex, cx - 12f, baseY + 72f, cx + 14f, baseY + 72f, 2.5f, MetallicSlate);
            // Glowing chest telemetry core
            FillSoftGlow(tex, cx + 5f, baseY + 88f, 16f, new Color(activeEnergy.r / 255f, activeEnergy.g / 255f, activeEnergy.b / 255f, 0.5f));
            DrawShadedCapsuleBox(tex, cx - 2f, baseY + 82f, 14f, 12f, 3f, activeEnergy, activeEnergy, ArmorWhite);
            // Utility belt with energy cells
            DrawShadedCapsuleBox(tex, cx - 19f, baseY + 52f, 38f, 10f, 3f, MetallicSlate, SlateShadow, SlateHighlight);
            FillAARect(tex, cx - 8f, baseY + 55f, 6f, 4f, activeEnergy);
            FillAARect(tex, cx + 4f, baseY + 55f, 6f, 4f, WarningOrange);

            // --- E. FRONT LEG (Right Leg) ---
            float frontHipX = cx + 4f;
            float frontFootX = cx + 6f + legSpread;
            float frontFootY = (poseMode == 2) ? baseY + 4f : baseY;
            float frontKneeX = (frontHipX + frontFootX) * 0.5f + 5f;
            float frontKneeY = (baseY + 54f + frontFootY) * 0.5f;

            // Front thigh & armored greave
            DrawAALine(tex, frontHipX, baseY + 52f, frontKneeX, frontKneeY, 16f, ArmorMid);
            DrawAALine(tex, frontHipX - 1f, baseY + 52f, frontKneeX - 1f, frontKneeY, 10f, ArmorWhite);
            DrawAALine(tex, frontKneeX, frontKneeY, frontFootX, frontFootY + 10f, 14f, ArmorWhite);
            // Knee guard
            FillAACircle(tex, frontKneeX + 1f, frontKneeY, 7.5f, MetallicSlate);
            FillAACircle(tex, frontKneeX + 2f, frontKneeY, 3.5f, activeEnergy);
            // Futuristic armored boot (front)
            DrawShadedCapsuleBox(tex, frontFootX - 8f, frontFootY, 24f, 13f, 4f, MetallicSlate, SlateShadow, SlateHighlight);
            DrawShadedCapsuleBox(tex, frontFootX - 6f, frontFootY + 5f, 14f, 7f, 2f, ArmorWhite, ArmorMid, ArmorWhite);
            // Magnetic boot sole glow (brighter on Landing pose 4)
            Color32 bootSoleCol = (poseMode == 4) ? WarningOrange : activeEnergy;
            FillAARect(tex, frontFootX - 7f, frontFootY, 22f, 3.5f, bootSoleCol);
            if (poseMode == 4)
            {
                FillSoftGlow(tex, frontFootX + 4f, frontFootY + 2f, 24f, new Color(1f, 0.68f, 0.25f, 0.55f));
            }

            // --- F. HELMET & GLOWING CYAN VISOR ---
            float headX = cx + 1f;
            float headY = baseY + 134f;
            // Outer white ceramic helmet dome
            FillAACircle(tex, headX, headY, 24f, ArmorShade);
            FillAACircle(tex, headX - 1f, headY + 1f, 22.5f, ArmorWhite);
            // Helmet ear comms pod & antenna
            DrawShadedCapsuleBox(tex, headX - 16f, headY - 8f, 10f, 16f, 3f, MetallicSlate, SlateShadow, SlateHighlight);
            DrawAALine(tex, headX - 12f, headY + 6f, headX - 14f, headY + 28f, 3f, MetallicSlate);
            FillAACircle(tex, headX - 14f, headY + 29f, 3f, activeEnergy);

            // Dark metallic visor housing
            DrawShadedCapsuleBox(tex, headX - 2f, headY - 11f, 26f, 20f, 8f, DeepNavy, DeepNavy, MetallicSlate);
            // Glowing Panoramic Cyan Visor
            FillSoftGlow(tex, headX + 12f, headY - 1f, 22f, new Color(activeEnergy.r / 255f, activeEnergy.g / 255f, activeEnergy.b / 255f, 0.45f));
            DrawShadedCapsuleBox(tex, headX + 1f, headY - 9f, 22f, 16f, 6f, activeEnergy, activeEnergy, ArmorWhite);
            // Specular visor reflection streak
            DrawAALine(tex, headX + 6f, headY + 3f, headX + 18f, headY + 3f, 2.8f, ArmorWhite);

            // --- G. FRONT ARM & FUTURISTIC GAUNTLET (Right Arm) ---
            float frontShoulderX = cx - 4f;
            float frontShoulderY = baseY + 102f;
            float frontElbowX = frontShoulderX + 4f + armSwing * 0.4f;
            float frontElbowY = frontShoulderY - 18f + (poseMode == 3 || poseMode == 6 ? 10f : 0f);
            float frontHandX = frontShoulderX + 12f + armSwing;
            float frontHandY = frontShoulderY - 32f + (poseMode == 2 || poseMode == 5 ? 16f : (poseMode == 3 || poseMode == 6 ? 24f : 0f));

            // Shoulder pauldron
            FillAACircle(tex, frontShoulderX, frontShoulderY, 10f, ArmorWhite);
            DrawAALine(tex, frontShoulderX - 6f, frontShoulderY + 2f, frontShoulderX + 6f, frontShoulderY + 2f, 2.5f, activeEnergy);
            // Upper arm & forearm gauntlet
            DrawAALine(tex, frontShoulderX, frontShoulderY, frontElbowX, frontElbowY, 12f, ArmorWhite);
            DrawAALine(tex, frontElbowX, frontElbowY, frontHandX, frontHandY, 11f, MetallicSlate);
            // Glowing wrist gravity-control cuff
            FillAACircle(tex, frontHandX, frontHandY, 6.5f, MetallicSlate);
            FillAACircle(tex, frontHandX, frontHandY, 3.2f, activeEnergy);

            // Special aura rings for Gravity Reversal (poseMode 5) or Death sparks (poseMode 6)
            if (poseMode == 5)
            {
                DrawAACircleOutline(tex, cx, baseY + 80f, 52f, 2.5f, new Color(0.58f, 0.4f, 1f, 0.7f));
                DrawAACircleOutline(tex, cx, baseY + 80f, 42f, 1.8f, new Color(0f, 0.85f, 1f, 0.7f));
            }
            else if (poseMode == 6)
            {
                // Electric overload arcs around suit
                DrawAALine(tex, cx - 28f, baseY + 95f, cx - 10f, baseY + 110f, 2.5f, WarningOrange);
                DrawAALine(tex, cx - 10f, baseY + 110f, cx + 18f, baseY + 85f, 2.5f, EmergencyRed);
                DrawAALine(tex, cx + 18f, baseY + 85f, cx + 34f, baseY + 102f, 2.5f, ArmorWhite);
            }

            tex.Apply();
        }

        // ================= 2. SEAMLESS MODULAR ENVIRONMENT TILES (128x128 @ 128 PPU = 1.0m x 1.0m) =================
        private static void GenerateEnvironmentTiles()
        {
            int s = 128;

            // 1. Metallic Floor Tile (128x128) — Heavy beveled titanium plating with illuminated top rail & support truss
            Texture2D floor = CreateSmoothTex(s, s, true);
            FillVerticalGradient(floor, 0, 0, s, s, SlateShadow, MetallicSlate);

            // Recessed sub-floor diagnostic panels
            for (int px = 6; px < s; px += 64)
            {
                DrawShadedCapsuleBox(floor, px, 10, 52, 74, 6f, new Color32(0x16, 0x23, 0x32, 0xFF), DeepNavy, SlateHighlight);
                // Diagonal structural rib inside panel
                DrawAALine(floor, px + 8, 18, px + 44, 76, 4f, MetallicSlate);
                DrawAALine(floor, px + 44, 18, px + 8, 76, 4f, MetallicSlate);
                // Glowing sub-floor energy conduit slot
                FillAARect(floor, px + 14, 42, 24, 5, new Color32(0x00, 0xD9, 0xFF, 0x77));
            }

            // Heavy top walking deck plate (Y: 92..128)
            FillVerticalGradient(floor, 0, 92, s, 36, MetallicSlate, SlateHighlight);
            FillAARect(floor, 0, 122, s, 6, ArmorMid); // High-contrast top walking surface
            // Continuous illuminated cyan trim rail along the top walking deck
            FillAARect(floor, 0, 114, s, 4, ElectricCyan);
            FillAARect(floor, 0, 90, s, 3, DeepNavy);

            // Anti-slip tread notches & rivets
            for (int rx = 8; rx < s; rx += 16)
            {
                FillAARect(floor, rx, 124, 8, 3, MetallicSlate);
                FillAACircle(floor, rx + 4, 102, 2.5f, SlateShadow);
            }
            // Bottom edge trim
            FillAARect(floor, 0, 0, s, 4, DeepNavy);
            floor.Apply();
            SaveSprite(floor, "Assets/Art/Environment/Tiles/tile_floor_industrial.png", 128, true);

            // 2. Ceiling Tile (128x128) — Inverted magnetic ceiling track with clear lower walking rail for reversed gravity
            Texture2D ceiling = CreateSmoothTex(s, s, true);
            FillVerticalGradient(ceiling, 0, 0, s, s, MetallicSlate, SlateShadow);

            // Upper conduit pipe channels (Y: 36..120)
            FillAARect(ceiling, 0, 76, s, 14, DeepNavy);
            FillAARect(ceiling, 0, 80, s, 6, SlateHighlight);
            for (int cx = 12; cx < s; cx += 32)
            {
                DrawShadedCapsuleBox(ceiling, cx, 42, 20, 68, 4f, MetallicSlate, DeepNavy, SlateHighlight);
                FillAACircle(ceiling, cx + 10, 56, 3f, ElectricCyan);
            }

            // Inverted Lower Walking Track (Y: 0..36) — Clearly readable surface during reversed gravity!
            FillVerticalGradient(ceiling, 0, 0, s, 34, SlateHighlight, MetallicSlate);
            FillAARect(ceiling, 0, 0, s, 6, ArmorMid); // High-contrast bottom surface for inverted walking
            FillAARect(ceiling, 0, 10, s, 4, ElectricCyan); // Glowing magnetic guide rail
            FillAARect(ceiling, 0, 34, s, 3, DeepNavy);
            ceiling.Apply();
            SaveSprite(ceiling, "Assets/Art/Environment/Tiles/tile_ceiling_conduit.png", 128, true);

            // 3. Wall Bulkhead Panel (128x128) — Armored spacecraft hull wall with ribbed girders
            Texture2D wall = CreateSmoothTex(s, s, true);
            FillVerticalGradient(wall, 0, 0, s, s, new Color32(0x14, 0x20, 0x2E, 0xFF), new Color32(0x1E, 0x2F, 0x40, 0xFF));
            DrawShadedCapsuleBox(wall, 8, 8, s - 16, s - 16, 10f, MetallicSlate, DeepNavy, SlateHighlight);
            // Horizontal reinforcement ribs
            for (int wy = 24; wy < s - 16; wy += 28)
            {
                FillAARect(wall, 16, wy, s - 32, 8, SlateShadow);
                FillAARect(wall, 16, wy + 6, s - 32, 2, SlateHighlight);
            }
            // Side status LEDs
            FillAACircle(wall, 20, 64, 3.5f, ElectricCyan);
            FillAACircle(wall, s - 20, 64, 3.5f, ElectricCyan);
            wall.Apply();
            SaveSprite(wall, "Assets/Art/Environment/Tiles/tile_wall_bulkhead.png", 128, true);

            // 4. Modular Platform Tile (128x128) — Dual-sided magnetic catwalk readable in both Normal & Inverted gravity!
            Texture2D platform = CreateSmoothTex(s, s, true);
            FillVerticalGradient(platform, 0, 0, s, s, MetallicSlate, SlateHighlight);

            // Central open-truss structural core
            FillAARect(platform, 0, 26, s, 76, DeepNavy);
            for (int tx = 0; tx < s; tx += 32)
            {
                DrawAALine(platform, tx, 26, tx + 32, 102, 6f, MetallicSlate);
                DrawAALine(platform, tx + 32, 26, tx, 102, 6f, MetallicSlate);
            }
            // Glowing central energy bus bar
            FillAARect(platform, 0, 61, s, 6, new Color32(0x00, 0xD9, 0xFF, 0x99));

            // Top Magnetic Deck (Normal Gravity surface)
            FillAARect(platform, 0, 102, s, 26, SlateHighlight);
            FillAARect(platform, 0, 122, s, 6, ArmorWhite);
            FillAARect(platform, 0, 112, s, 4, ElectricCyan);

            // Bottom Magnetic Deck (Inverted Gravity surface)
            FillAARect(platform, 0, 0, s, 26, SlateHighlight);
            FillAARect(platform, 0, 0, s, 6, ArmorWhite);
            FillAARect(platform, 0, 12, s, 4, EnergyViolet);

            platform.Apply();
            SaveSprite(platform, "Assets/Art/Environment/Tiles/tile_platform.png", 128, true);
        }

        // ================= 3. INTERACTIVE OBJECTS & CORE PROPS (128 PPU) =================
        private static void GenerateProps()
        {
            // 1. Automatic Airlock Door (256x256 @ 128 PPU = 2.0m x 2.0m)
            Texture2D door = CreateSmoothTex(256, 256);
            ClearTexture(door, Transparent);

            // Heavy chamfered outer bulkhead frame
            DrawShadedCapsuleBox(door, 12, 0, 232, 248, 28f, MetallicSlate, DeepNavy, SlateHighlight);
            DrawShadedCapsuleBox(door, 28, 8, 200, 224, 20f, SlateShadow, DeepNavy, MetallicSlate);

            // Left & Right interlocking blast door leaves
            DrawShadedCapsuleBox(door, 36, 12, 88, 212, 10f, MetallicSlate, SlateShadow, SlateHighlight);
            DrawShadedCapsuleBox(door, 132, 12, 88, 212, 10f, MetallicSlate, SlateShadow, SlateHighlight);

            // Center hydraulic seam & circular airlock wheel lock
            FillAARect(door, 124, 12, 8, 212, DeepNavy);
            FillSoftGlow(door, 128f, 118f, 54f, new Color(0f, 0.85f, 1f, 0.35f));
            FillAACircle(door, 128f, 118f, 38f, DeepNavy);
            DrawAACircleOutline(door, 128f, 118f, 36f, 5f, ArmorWhite);
            DrawAACircleOutline(door, 128f, 118f, 24f, 4f, ElectricCyan);
            FillAACircle(door, 128f, 118f, 10f, ArmorWhite);

            // Top overhead status header bar
            DrawShadedCapsuleBox(door, 56, 228, 144, 14, 4f, DeepNavy, DeepNavy, SlateHighlight);
            FillAARect(door, 72, 232, 112, 6, ArmorWhite);
            door.Apply();
            SaveSprite(door, "Assets/Art/Environment/Props/door_airlock.png", 128);

            // 2. Checkpoint Beacon Spire (128x192 @ 128 PPU = 1.0m x 1.5m)
            Texture2D beacon = CreateSmoothTex(128, 192);
            ClearTexture(beacon, Transparent);

            // Heavy hexagonal pedestal base
            DrawShadedCapsuleBox(beacon, 16, 0, 96, 26, 6f, MetallicSlate, DeepNavy, SlateHighlight);
            FillAARect(beacon, 28, 10, 72, 5, BeaconGreen);

            // Twin vertical containment prongs
            DrawShadedCapsuleBox(beacon, 26, 24, 14, 110, 4f, MetallicSlate, SlateShadow, ArmorMid);
            DrawShadedCapsuleBox(beacon, 88, 24, 14, 110, 4f, MetallicSlate, SlateShadow, ArmorMid);

            // Floating holographic diamond crystal & energy rings in center
            FillSoftGlow(beacon, 64f, 112f, 52f, new Color(0.22f, 0.97f, 0.66f, 0.45f));
            DrawAACircleOutline(beacon, 64f, 112f, 34f, 3f, ElectricCyan);
            DrawAACircleOutline(beacon, 64f, 112f, 24f, 2.5f, BeaconGreen);
            // Central diamond core
            for (int dy = -22; dy <= 22; dy++)
            {
                float w = (1f - Mathf.Abs(dy) / 22f) * 14f;
                FillAARect(beacon, 64f - w, 112f + dy, w * 2f, 1.5f, ArmorWhite);
            }
            beacon.Apply();
            SaveSprite(beacon, "Assets/Art/Environment/Props/checkpoint_beacon.png", 128);

            // 3. Energy Reactor Core (384x512 @ 128 PPU = 3.0m x 4.0m)
            Texture2D reactor = CreateSmoothTex(384, 512);
            ClearTexture(reactor, Transparent);

            // Base & top magnetic manifolds
            DrawShadedCapsuleBox(reactor, 32, 0, 320, 68, 14f, MetallicSlate, DeepNavy, SlateHighlight);
            DrawShadedCapsuleBox(reactor, 32, 444, 320, 68, 14f, MetallicSlate, DeepNavy, SlateHighlight);

            // Central glowing plasma containment column
            FillSoftGlow(reactor, 192f, 256f, 180f, new Color(0f, 0.85f, 1f, 0.35f));
            DrawShadedCapsuleBox(reactor, 88, 64, 208, 384, 16f, DeepNavy, DeepNavy, MetallicSlate);
            FillVerticalGradient(reactor, 108, 70, 168, 372, ElectricCyan, WarningOrange);
            FillAARect(reactor, 152, 70, 80, 372, ArmorWhite);

            // Heavy magnetic torus rings wrapping the plasma column
            for (int ry = 104; ry <= 392; ry += 72)
            {
                DrawShadedCapsuleBox(reactor, 54, ry, 276, 32, 10f, MetallicSlate, DeepNavy, SlateHighlight);
                FillAARect(reactor, 72, ry + 12, 240, 6, WarningOrange);
            }
            reactor.Apply();
            SaveSprite(reactor, "Assets/Art/Environment/Props/prop_reactor_core.png", 128);

            // 4. Orbital Escape Pod Spacecraft (384x256 @ 128 PPU = 3.0m x 2.0m)
            Texture2D pod = CreateSmoothTex(384, 256);
            ClearTexture(pod, Transparent);

            // Landing cradle & hydraulic clamps
            DrawShadedCapsuleBox(pod, 40, 0, 304, 28, 6f, MetallicSlate, DeepNavy, SlateHighlight);
            FillAARect(pod, 60, 10, 264, 5, WarningOrange);

            // Rear thruster nozzle pods
            DrawShadedCapsuleBox(pod, 18, 54, 48, 112, 12f, SlateShadow, DeepNavy, MetallicSlate);
            FillSoftGlow(pod, 18f, 110f, 36f, new Color(0f, 0.85f, 1f, 0.6f));
            FillAACircle(pod, 22f, 110f, 16f, ArmorWhite);

            // Main aerodynamic fuselage hull (white ceramic & metallic slate)
            DrawShadedCapsuleBox(pod, 48, 28, 304, 176, 48f, ArmorWhite, ArmorShade, ArmorWhite);
            DrawShadedCapsuleBox(pod, 64, 34, 272, 44, 12f, MetallicSlate, DeepNavy, SlateHighlight);

            // Panoramic illuminated cockpit canopy glass
            DrawShadedCapsuleBox(pod, 184, 96, 136, 76, 24f, DeepNavy, DeepNavy, ElectricCyan);
            DrawShadedCapsuleBox(pod, 194, 104, 116, 60, 18f, ElectricCyan, new Color32(0x0A, 0x48, 0x6E, 0xFF), ArmorWhite);
            DrawAALine(pod, 210f, 148f, 286f, 148f, 4f, ArmorWhite);

            // Emergency evacuation markings
            FillAARect(pod, 84, 96, 76, 10, EmergencyRed);
            FillAARect(pod, 84, 112, 52, 6, WarningOrange);
            pod.Apply();
            SaveSprite(pod, "Assets/Art/Environment/Props/prop_escape_pod.png", 128);

            // 5. Holographic Tutorial Sign Emitter (192x192 @ 128 PPU)
            Texture2D sign = CreateSmoothTex(192, 192);
            ClearTexture(sign, Transparent);
            DrawShadedCapsuleBox(sign, 12, 24, 168, 144, 16f, DeepNavy, DeepNavy, ElectricCyan);
            FillAARect(sign, 24, 152, 144, 4, ElectricCyan);
            FillAARect(sign, 24, 36, 144, 3, EnergyViolet);
            sign.Apply();
            SaveSprite(sign, "Assets/Art/Environment/Props/prop_sign_tutorial.png", 128);

            // 6. Control Terminal Console (192x192 @ 128 PPU)
            Texture2D term = CreateSmoothTex(192, 192);
            ClearTexture(term, Transparent);
            // Pedestal
            DrawShadedCapsuleBox(term, 56, 0, 80, 22, 5f, MetallicSlate, DeepNavy, SlateHighlight);
            DrawShadedCapsuleBox(term, 72, 20, 48, 68, 6f, SlateShadow, DeepNavy, MetallicSlate);
            FillAARect(term, 92, 24, 8, 60, ElectricCyan);
            // Holographic screen console
            FillSoftGlow(term, 96f, 132f, 58f, new Color(0f, 0.85f, 1f, 0.35f));
            DrawShadedCapsuleBox(term, 28, 86, 136, 86, 12f, MetallicSlate, DeepNavy, ElectricCyan);
            DrawShadedCapsuleBox(term, 38, 96, 116, 66, 8f, DeepNavy, DeepNavy, ElectricCyan);
            DrawAACircleOutline(term, 96f, 129f, 20f, 2.5f, ElectricCyan);
            FillAARect(term, 50, 106, 92, 4, WarningOrange);
            term.Apply();
            SaveSprite(term, "Assets/Art/Environment/Props/prop_terminal_console.png", 128);

            // 7. Circular Ring Chamber Structure (512x512 @ 64 PPU)
            Texture2D ring = CreateSmoothTex(512, 512);
            ClearTexture(ring, Transparent);
            DrawAACircleOutline(ring, 256f, 256f, 232f, 36f, MetallicSlate);
            DrawAACircleOutline(ring, 256f, 256f, 248f, 4f, ElectricCyan);
            DrawAACircleOutline(ring, 256f, 256f, 214f, 4f, EnergyViolet);
            ring.Apply();
            SaveSprite(ring, "Assets/Art/Environment/Props/prop_circular_ring.png", 64);
        }

        // ================= 4. NEW ARCHITECTURAL SET-DRESSING PROPS (128 PPU) =================
        private static void GenerateArchitecturalDecorations()
        {
            // 1. Structural Support Pillar (128x512 @ 128 PPU = 1.0m x 4.0m)
            Texture2D pillar = CreateSmoothTex(128, 512);
            ClearTexture(pillar, Transparent);
            DrawShadedCapsuleBox(pillar, 12, 0, 104, 48, 8f, MetallicSlate, DeepNavy, SlateHighlight);
            DrawShadedCapsuleBox(pillar, 12, 464, 104, 48, 8f, MetallicSlate, DeepNavy, SlateHighlight);
            DrawShadedCapsuleBox(pillar, 26, 44, 76, 424, 6f, SlateShadow, DeepNavy, MetallicSlate);
            // Vertical illuminated power conduit down center of pillar
            FillAARect(pillar, 60, 48, 8, 416, new Color32(0x00, 0xD9, 0xFF, 0x66));
            // Horizontal structural clamps
            for (int py = 96; py <= 416; py += 80)
            {
                DrawShadedCapsuleBox(pillar, 18, py, 92, 24, 5f, MetallicSlate, DeepNavy, SlateHighlight);
                FillAARect(pillar, 32, py + 10, 64, 4, ElectricCyan);
            }
            pillar.Apply();
            SaveSprite(pillar, "Assets/Art/Environment/Props/prop_support_pillar.png", 128);

            // 2. Industrial Pipes & Braided Cables Cluster (256x128 @ 128 PPU = 2.0m x 1.0m)
            Texture2D pipes = CreateSmoothTex(256, 128);
            ClearTexture(pipes, Transparent);
            // 3 Horizontal heavy coolant pipes
            FillVerticalGradient(pipes, 0, 88, 256, 24, SlateShadow, SlateHighlight);
            FillVerticalGradient(pipes, 0, 52, 256, 20, DeepNavy, MetallicSlate);
            FillAARect(pipes, 0, 60, 256, 4, ElectricCyan);
            FillVerticalGradient(pipes, 0, 18, 256, 22, SlateShadow, MetallicSlate);
            FillAARect(pipes, 0, 26, 256, 4, WarningOrange);
            // Pipe flanges & pressure gauges
            for (int fx = 36; fx < 256; fx += 72)
            {
                DrawShadedCapsuleBox(pipes, fx, 12, 16, 106, 4f, MetallicSlate, DeepNavy, ArmorMid);
            }
            pipes.Apply();
            SaveSprite(pipes, "Assets/Art/Environment/Props/prop_pipes_cables.png", 128);

            // 3. Ventilation Turbine Unit (192x192 @ 128 PPU = 1.5m x 1.5m)
            Texture2D vent = CreateSmoothTex(192, 192);
            ClearTexture(vent, Transparent);
            DrawShadedCapsuleBox(vent, 12, 12, 168, 168, 22f, MetallicSlate, DeepNavy, SlateHighlight);
            FillAACircle(vent, 96f, 96f, 68f, DeepNavy);
            FillSoftGlow(vent, 96f, 96f, 56f, new Color(0f, 0.85f, 1f, 0.25f));
            // Turbine blades
            for (int deg = 0; deg < 360; deg += 45)
            {
                float rad = deg * Mathf.Deg2Rad;
                DrawAALine(vent, 96f, 96f, 96f + Mathf.Cos(rad) * 62f, 96f + Mathf.Sin(rad) * 62f, 9f, MetallicSlate);
            }
            FillAACircle(vent, 96f, 96f, 18f, SlateHighlight);
            FillAACircle(vent, 96f, 96f, 7f, ElectricCyan);
            vent.Apply();
            SaveSprite(vent, "Assets/Art/Environment/Props/prop_ventilation_fan.png", 128);

            // 4. Experimental Gravity Generator (256x320 @ 128 PPU = 2.0m x 2.5m)
            Texture2D gen = CreateSmoothTex(256, 320);
            ClearTexture(gen, Transparent);
            DrawShadedCapsuleBox(gen, 24, 0, 208, 44, 10f, MetallicSlate, DeepNavy, SlateHighlight);
            DrawShadedCapsuleBox(gen, 24, 276, 208, 44, 10f, MetallicSlate, DeepNavy, SlateHighlight);
            // Side support arms
            DrawShadedCapsuleBox(gen, 28, 40, 24, 240, 6f, MetallicSlate, DeepNavy, SlateHighlight);
            DrawShadedCapsuleBox(gen, 204, 40, 24, 240, 6f, MetallicSlate, DeepNavy, SlateHighlight);
            // Gyroscopic quantum rings & singularity core
            FillSoftGlow(gen, 128f, 160f, 92f, new Color(0.58f, 0.4f, 1f, 0.45f));
            DrawAACircleOutline(gen, 128f, 160f, 68f, 8f, MetallicSlate);
            DrawAACircleOutline(gen, 128f, 160f, 68f, 3f, EnergyViolet);
            DrawAACircleOutline(gen, 128f, 160f, 46f, 5f, ElectricCyan);
            FillAACircle(gen, 128f, 160f, 18f, ArmorWhite);
            gen.Apply();
            SaveSprite(gen, "Assets/Art/Environment/Props/prop_gravity_generator.png", 128);

            // 5. Spacecraft Observation Window (384x256 @ 128 PPU = 3.0m x 2.0m)
            Texture2D obsWin = CreateSmoothTex(384, 256);
            ClearTexture(obsWin, Transparent);
            DrawShadedCapsuleBox(obsWin, 8, 8, 368, 240, 28f, MetallicSlate, DeepNavy, SlateHighlight);
            DrawShadedCapsuleBox(obsWin, 28, 28, 328, 200, 18f, new Color32(0x05, 0x0B, 0x16, 0xFF), DeepNavy, ElectricCyan);
            // Distant stars & nebula inside window glass
            for (int i = 0; i < 45; i++)
            {
                float sx = 38f + ((i * 73) % 308);
                float sy = 38f + ((i * 53) % 180);
                FillAACircle(obsWin, sx, sy, (i % 5 == 0) ? 2.2f : 1.2f, (i % 4 == 0) ? ElectricCyan : ArmorWhite);
            }
            // Window structural mullion struts
            FillAARect(obsWin, 124, 28, 10, 200, MetallicSlate);
            FillAARect(obsWin, 250, 28, 10, 200, MetallicSlate);
            obsWin.Apply();
            SaveSprite(obsWin, "Assets/Art/Environment/Props/prop_observation_window.png", 128);
        }

        // ================= 5. HAZARDS (128 PPU, HIGH-CONTRAST READABILITY) =================
        private static void GenerateHazards()
        {
            // 1. Plasma Laser Barrier (64x256 @ 128 PPU)
            Texture2D laser = CreateSmoothTex(64, 256, true);
            ClearTexture(laser, Transparent);
            for (int y = 0; y < 256; y++)
            {
                float pulse = 0.88f + 0.12f * Mathf.Sin(y * 0.15f);
                for (int x = 0; x < 64; x++)
                {
                    float dist = Mathf.Abs(x - 32f);
                    if (dist <= 5f)
                    {
                        laser.SetPixel(x, y, ArmorWhite);
                    }
                    else if (dist <= 13f)
                    {
                        float t = (dist - 5f) / 8f;
                        laser.SetPixel(x, y, Color.Lerp(ArmorWhite, EmergencyRed, t));
                    }
                    else if (dist <= 28f)
                    {
                        float a = Mathf.Pow(1f - (dist - 13f) / 15f, 2f) * 0.65f * pulse;
                        laser.SetPixel(x, y, new Color(1f, 0.2f, 0.3f, a));
                    }
                }
            }
            // Top & bottom emitter housings
            DrawShadedCapsuleBox(laser, 8, 0, 48, 22, 5f, MetallicSlate, DeepNavy, SlateHighlight);
            FillAARect(laser, 16, 16, 32, 4, WarningOrange);
            DrawShadedCapsuleBox(laser, 8, 234, 48, 22, 5f, MetallicSlate, DeepNavy, SlateHighlight);
            FillAARect(laser, 16, 236, 32, 4, WarningOrange);
            laser.Apply();
            SaveSprite(laser, "Assets/Art/Hazards/laser_barrier.png", 128, true);

            // 2. High-Voltage Electric Floor (256x104 @ 128 PPU)
            Texture2D elec = CreateSmoothTex(256, 104, true);
            ClearTexture(elec, Transparent);
            // Armored superconductor bed
            DrawShadedCapsuleBox(elec, 0, 0, 256, 40, 4f, MetallicSlate, DeepNavy, SlateHighlight);
            // Hazard warning stripes along base
            for (int hx = 0; hx < 256; hx += 32)
            {
                FillAARect(elec, hx, 8, 16, 10, WarningOrange);
                FillAARect(elec, hx + 16, 8, 16, 10, DeepNavy);
                // Copper/Cyan emitter coils
                DrawShadedCapsuleBox(elec, hx + 6, 34, 20, 20, 4f, SlateHighlight, DeepNavy, ElectricCyan);
            }
            // High-voltage plasma arc lightning across top
            for (int ax = 4; ax < 248; ax += 16)
            {
                float y0 = 56f + ((ax * 13) % 24);
                float y1 = 56f + (((ax + 16) * 13) % 24);
                DrawAALine(elec, ax, y0, ax + 16, y1, 6f, new Color(0f, 0.85f, 1f, 0.45f));
                DrawAALine(elec, ax, y0, ax + 16, y1, 2.5f, ArmorWhite);
            }
            elec.Apply();
            SaveSprite(elec, "Assets/Art/Hazards/electric_floor.png", 128, true);

            // 3. Thermal Plasma Spike Trap (256x64 @ 128 PPU)
            Texture2D spikes = CreateSmoothTex(256, 64, true);
            ClearTexture(spikes, Transparent);
            FillAARect(spikes, 0, 0, 256, 16, MetallicSlate);
            FillAARect(spikes, 0, 12, 256, 4, EmergencyRed);

            // 8 sharp angular plasma-edged spikes per 256px tile
            for (int sx = 0; sx < 256; sx += 32)
            {
                float tipX = sx + 16f;
                for (int py = 16; py < 62; py++)
                {
                    float progress = (py - 16f) / 46f;
                    float halfW = (1f - progress) * 13f;
                    FillAARect(spikes, tipX - halfW, py, halfW * 2f, 1.5f, MetallicSlate);
                    FillAARect(spikes, tipX - halfW, py, 2.5f, 1.5f, EmergencyRed);
                    FillAARect(spikes, tipX + halfW - 2.5f, py, 2.5f, 1.5f, WarningOrange);
                }
            }
            spikes.Apply();
            SaveSprite(spikes, "Assets/Art/Hazards/trap_spikes.png", 128, true);
        }

        // ================= 6. VFX SPRITES =================
        private static void GenerateVFXSprites()
        {
            // 1. Gravity Shockwave Ring (128x128 @ 64 PPU)
            Texture2D ring = CreateSmoothTex(128, 128);
            ClearTexture(ring, Transparent);
            DrawAACircleOutline(ring, 64f, 64f, 52f, 6f, ElectricCyan);
            DrawAACircleOutline(ring, 64f, 64f, 44f, 3f, EnergyViolet);
            DrawAACircleOutline(ring, 64f, 64f, 52f, 2f, ArmorWhite);
            ring.Apply();
            SaveSprite(ring, "Assets/Art/VFX/vfx_gravity_ring.png", 64);

            // 2. Soft Spark / Mote Particle (32x32 @ 64 PPU)
            Texture2D spark = CreateSmoothTex(32, 32);
            ClearTexture(spark, Transparent);
            FillSoftGlow(spark, 16f, 16f, 14f, Color.white);
            spark.Apply();
            SaveSprite(spark, "Assets/Art/VFX/vfx_spark_particle.png", 64);

            // 3. Muzzle Flash Starburst Sprite (64x64 @ 128 PPU)
            Texture2D muzzle = CreateSmoothTex(64, 64);
            ClearTexture(muzzle, Transparent);
            FillSoftGlow(muzzle, 32f, 32f, 28f, new Color(1f, 0.54f, 0f, 0.75f));
            DrawAALine(muzzle, 6f, 32f, 58f, 32f, 7f, new Color32(0xFF, 0xB0, 0x00, 0xFF));
            DrawAALine(muzzle, 32f, 10f, 32f, 54f, 5f, new Color32(0xFF, 0xB0, 0x00, 0xFF));
            DrawAALine(muzzle, 14f, 14f, 50f, 50f, 3.5f, new Color32(0xFF, 0xF4, 0xD6, 0xFF));
            DrawAALine(muzzle, 14f, 50f, 50f, 14f, 3.5f, new Color32(0xFF, 0xF4, 0xD6, 0xFF));
            FillAACircle(muzzle, 32f, 32f, 10f, new Color32(0xFF, 0xF4, 0xD6, 0xFF));
            muzzle.Apply();
            SaveSprite(muzzle, "Assets/Art/VFX/vfx_muzzle_flash.png", 128);
        }

        // ================= 6B. SECURITY DRONE & PLASMA PROJECTILE SPRITES =================
        // Palette required by specification:
        // Main Armor: #65758B | Armor Highlights: #B8C7D9 | Secondary Armor: #303D50
        // Hostile Eye: #FF3030 | Warning Lights: #FFB000 | Thruster Energy: #FF8A00
        // Projectile Core: #FFF4D6 | Inner Energy: #FFB000 | Outer Energy: #FF4500 | Trail: #FF3030
        private static void GenerateEnemyAndProjectileSprites()
        {
            // 1. Security Drone — 3 High-Contrast Animation Frames (160x128 @ 128 PPU = 1.25m x 1.0m)
            // Mode 0: Idle / Patrol
            Texture2D droneIdle = CreateSmoothTex(160, 128);
            DrawSecurityDroneSprite(droneIdle, stateMode: 0);
            SaveSprite(droneIdle, "Assets/Art/Characters/Enemies/drone_idle.png", 128);

            // Mode 1: Alert (Brighter hostile eye + active orange warning beacons)
            Texture2D droneAlert = CreateSmoothTex(160, 128);
            DrawSecurityDroneSprite(droneAlert, stateMode: 1);
            SaveSprite(droneAlert, "Assets/Art/Characters/Enemies/drone_alert.png", 128);

            // Mode 2: Attack (Glowing charged weapon barrel + intense eye & thrusters)
            Texture2D droneAttack = CreateSmoothTex(160, 128);
            DrawSecurityDroneSprite(droneAttack, stateMode: 2);
            SaveSprite(droneAttack, "Assets/Art/Characters/Enemies/drone_attack.png", 128);

            // 2. Enemy Plasma Bolt Projectile (96x40 @ 128 PPU = 0.75m x 0.31m elongated directional bolt)
            Texture2D enemyProj = CreateSmoothTex(96, 40);
            DrawPlasmaProjectileSprite(enemyProj,
                new Color32(0xFF, 0xF4, 0xD6, 0xFF), // Core #FFF4D6
                new Color32(0xFF, 0xB0, 0x00, 0xFF), // Inner Energy #FFB000
                new Color32(0xFF, 0x45, 0x00, 0xFF)  // Outer Energy #FF4500
            );
            SaveSprite(enemyProj, "Assets/Art/VFX/projectile_enemy_plasma.png", 128);

            // 3. Player Cyan Plasma Bolt Projectile (96x40 @ 128 PPU)
            Texture2D playerProj = CreateSmoothTex(96, 40);
            DrawPlasmaProjectileSprite(playerProj,
                new Color32(0xE5, 0xF4, 0xFF, 0xFF), // Cool White Core #E5F4FF
                new Color32(0x00, 0xD9, 0xFF, 0xFF), // Electric Cyan Inner #00D9FF
                new Color32(0x00, 0x77, 0xFF, 0xFF)  // Deep Electric Blue Outer
            );
            SaveSprite(playerProj, "Assets/Art/VFX/projectile_player_plasma.png", 128);
        }

        private static void DrawSecurityDroneSprite(Texture2D tex, int stateMode)
        {
            ClearTexture(tex, Transparent);

            Color32 mainArmor      = new Color32(0x65, 0x75, 0x8B, 0xFF); // #65758B
            Color32 armorHighlight = new Color32(0xB8, 0xC7, 0xD9, 0xFF); // #B8C7D9
            Color32 secondaryArmor = new Color32(0x30, 0x3D, 0x50, 0xFF); // #303D50
            Color32 hostileEye     = new Color32(0xFF, 0x30, 0x30, 0xFF); // #FF3030
            Color32 warningLight   = new Color32(0xFF, 0xB0, 0x00, 0xFF); // #FFB000
            Color32 thrusterEnergy = new Color32(0xFF, 0x8A, 0x00, 0xFF); // #FF8A00
            Color32 coreHotWhite   = new Color32(0xFF, 0xF4, 0xD6, 0xFF); // #FFF4D6

            float cx = 80f;
            float cy = 68f;

            // --- 1. TWO SYMMETRICAL SIDE ENERGY THRUSTERS & ORANGE PLUMES ---
            float leftThrusterX = cx - 50f;
            float rightThrusterX = cx + 32f;
            float thrusterY = cy - 18f;

            // Thruster Energy Exhaust Plumes (beneath left & right thruster pods)
            float plumeRadius = (stateMode == 2) ? 24f : (stateMode == 1) ? 20f : 16f;
            FillSoftGlow(tex, leftThrusterX + 9f, thrusterY - 12f, plumeRadius, new Color(1f, 0.54f, 0f, 0.78f));
            FillSoftGlow(tex, rightThrusterX + 9f, thrusterY - 12f, plumeRadius, new Color(1f, 0.54f, 0f, 0.78f));

            // Bright visible orange thruster jets
            DrawAALine(tex, leftThrusterX + 9f, thrusterY + 2f, leftThrusterX + 6f, thrusterY - 22f, 10f, thrusterEnergy);
            DrawAALine(tex, leftThrusterX + 9f, thrusterY + 2f, leftThrusterX + 7f, thrusterY - 15f, 5f, warningLight);
            DrawAALine(tex, leftThrusterX + 9f, thrusterY + 2f, leftThrusterX + 8f, thrusterY - 9f, 2.5f, coreHotWhite);

            DrawAALine(tex, rightThrusterX + 9f, thrusterY + 2f, rightThrusterX + 12f, thrusterY - 22f, 10f, thrusterEnergy);
            DrawAALine(tex, rightThrusterX + 9f, thrusterY + 2f, rightThrusterX + 11f, thrusterY - 15f, 5f, warningLight);
            DrawAALine(tex, rightThrusterX + 9f, thrusterY + 2f, rightThrusterX + 10f, thrusterY - 9f, 2.5f, coreHotWhite);

            // Angular thruster structural struts connecting to main hull
            DrawAALine(tex, cx - 26f, cy + 2f, leftThrusterX + 12f, thrusterY + 18f, 10f, secondaryArmor);
            DrawAALine(tex, cx - 26f, cy + 4f, leftThrusterX + 12f, thrusterY + 20f, 4f, armorHighlight);
            DrawAALine(tex, cx + 26f, cy + 2f, rightThrusterX + 6f, thrusterY + 18f, 10f, secondaryArmor);
            DrawAALine(tex, cx + 26f, cy + 4f, rightThrusterX + 6f, thrusterY + 20f, 4f, armorHighlight);

            // Left & Right Armored Nacelle Thruster Pods
            DrawShadedCapsuleBox(tex, leftThrusterX, thrusterY, 18f, 34f, 5f, mainArmor, secondaryArmor, armorHighlight);
            DrawShadedCapsuleBox(tex, rightThrusterX, thrusterY, 18f, 34f, 5f, mainArmor, secondaryArmor, armorHighlight);
            // Bright metallic outer rim highlights on both thruster pods
            DrawAALine(tex, leftThrusterX + 2f, thrusterY + 6f, leftThrusterX + 2f, thrusterY + 28f, 2.5f, armorHighlight);
            DrawAALine(tex, rightThrusterX + 16f, thrusterY + 6f, rightThrusterX + 16f, thrusterY + 28f, 2.5f, armorHighlight);
            // Glowing orange thruster nozzle rings
            FillAARect(tex, leftThrusterX + 2f, thrusterY - 1f, 14f, 5f, thrusterEnergy);
            FillAARect(tex, rightThrusterX + 2f, thrusterY - 1f, 14f, 5f, thrusterEnergy);

            // --- 2. UNDERSLUNG FORWARD WEAPON BARREL (Faces +X Right by default; flips with spriteRenderer.flipX) ---
            float barrelX = cx + 4f;
            float barrelY = cy - 34f;
            // Turret mount housing
            DrawShadedCapsuleBox(tex, cx - 14f, cy - 35f, 28f, 14f, 4f, secondaryArmor, secondaryArmor, mainArmor);
            // Forward gun barrel
            Color32 barrelMain = (stateMode == 2) ? warningLight : mainArmor;
            Color32 barrelTip  = (stateMode == 2) ? coreHotWhite : thrusterEnergy;
            DrawShadedCapsuleBox(tex, barrelX + 8f, barrelY + 2f, 28f, 9f, 3f, barrelMain, secondaryArmor, armorHighlight);
            // Barrel cooling vents & glowing muzzle tip
            FillAARect(tex, barrelX + 14f, barrelY + 5f, 14f, 3f, (stateMode == 2) ? coreHotWhite : hostileEye);
            if (stateMode == 2)
            {
                FillSoftGlow(tex, barrelX + 36f, barrelY + 6f, 22f, new Color(1f, 0.54f, 0f, 0.90f));
                FillAACircle(tex, barrelX + 35f, barrelY + 6f, 6.5f, coreHotWhite);
            }
            else
            {
                FillAACircle(tex, barrelX + 34f, barrelY + 6f, 3.8f, barrelTip);
            }

            // --- 3. WIDE ANGULAR MAIN ARMOR CHASSIS ---
            // Secondary armor lower frame
            DrawShadedCapsuleBox(tex, cx - 38f, cy - 24f, 76f, 48f, 14f, secondaryArmor, secondaryArmor, mainArmor);
            // Main armor plate (#65758B) with bright metallic bevel highlights (#B8C7D9)
            DrawShadedCapsuleBox(tex, cx - 36f, cy - 20f, 72f, 44f, 13f, mainArmor, secondaryArmor, armorHighlight);

            // Upper angular canopy / brow shield
            DrawShadedCapsuleBox(tex, cx - 28f, cy + 12f, 56f, 18f, 7f, mainArmor, secondaryArmor, armorHighlight);

            // Strong bright metallic edge highlights (#B8C7D9) along top and wing edges for silhouette pop against dark backgrounds
            DrawAALine(tex, cx - 26f, cy + 28f, cx + 26f, cy + 28f, 3.5f, armorHighlight);
            DrawAALine(tex, cx - 35f, cy + 12f, cx - 24f, cy + 27f, 3.2f, armorHighlight);
            DrawAALine(tex, cx + 24f, cy + 27f, cx + 35f, cy + 12f, 3.2f, armorHighlight);
            DrawAALine(tex, cx - 34f, cy - 16f, cx + 34f, cy - 16f, 2.5f, armorHighlight);

            // Distinctive hostile chevron markings on armor plates
            DrawAALine(tex, cx - 28f, cy + 4f, cx - 20f, cy + 12f, 3.0f, warningLight);
            DrawAALine(tex, cx - 28f, cy - 4f, cx - 20f, cy + 4f, 3.0f, hostileEye);
            DrawAALine(tex, cx + 20f, cy + 12f, cx + 28f, cy + 4f, 3.0f, warningLight);
            DrawAALine(tex, cx + 20f, cy + 4f, cx + 28f, cy - 4f, 3.0f, hostileEye);

            // Armor seam lines
            DrawAALine(tex, cx - 18f, cy + 24f, cx - 12f, cy - 16f, 2.0f, secondaryArmor);
            DrawAALine(tex, cx + 18f, cy + 24f, cx + 12f, cy - 16f, 2.0f, secondaryArmor);

            // --- 4. ORANGE WARNING LIGHTS (#FFB000) ON UPPER SHOULDERS ---
            float warnGlow = (stateMode >= 1) ? 18f : 11f;
            float warnAlpha = (stateMode >= 1) ? 0.85f : 0.45f;
            FillSoftGlow(tex, cx - 24f, cy + 22f, warnGlow, new Color(1f, 0.69f, 0f, warnAlpha));
            FillSoftGlow(tex, cx + 24f, cy + 22f, warnGlow, new Color(1f, 0.69f, 0f, warnAlpha));
            FillAACircle(tex, cx - 24f, cy + 22f, 4.8f, warningLight);
            FillAACircle(tex, cx + 24f, cy + 22f, 4.8f, warningLight);
            if (stateMode >= 1)
            {
                FillAACircle(tex, cx - 24f, cy + 22f, 2.4f, coreHotWhite);
                FillAACircle(tex, cx + 24f, cy + 22f, 2.4f, coreHotWhite);
            }

            // --- 5. LARGE GLOWING RED CENTRAL OPTICAL SENSOR (#FF3030) ---
            float eyeX = cx + 4f; // Slightly forward-weighted toward facing side
            float eyeY = cy + 1f;
            // Dark recessed optical socket
            FillAACircle(tex, eyeX, eyeY, 17f, secondaryArmor);
            DrawAACircleOutline(tex, eyeX, eyeY, 17f, 2.5f, armorHighlight);

            // Outer red optical glow halo
            float eyeHaloRadius = (stateMode == 2) ? 30f : (stateMode == 1) ? 25f : 20f;
            FillSoftGlow(tex, eyeX, eyeY, eyeHaloRadius, new Color(1f, 0.19f, 0.19f, (stateMode >= 1) ? 0.78f : 0.55f));

            // Hostile Red iris (#FF3030)
            FillAACircle(tex, eyeX, eyeY, 13.5f, hostileEye);
            // Inner orange-amber targeting ring (#FFB000)
            DrawAACircleOutline(tex, eyeX, eyeY, 8.5f, 2.2f, warningLight);
            // Hot bright pupil core & specular reflection
            FillAACircle(tex, eyeX + 1.5f, eyeY, (stateMode >= 1) ? 5.2f : 4.0f, coreHotWhite);
            FillAACircle(tex, eyeX - 4.5f, eyeY + 4.5f, 2.2f, Color.white);

            tex.Apply();
        }

        private static void DrawPlasmaProjectileSprite(Texture2D tex, Color32 coreCol, Color32 innerCol, Color32 outerCol)
        {
            ClearTexture(tex, Transparent);

            // Elongated directional plasma bolt facing +X (Right):
            // Tapered tail on the left (x=8..50), rounded high-energy warhead on the right (x=50..86)
            float cy = 20f;

            // 1. Outer Energy Layer (#FF4500 for enemy)
            for (int x = 8; x <= 86; x++)
            {
                float t = (x - 8f) / 78f; // 0 at tail -> 1 at head
                // Teardrop / elongated plasma profile: wider toward front-middle (t ~ 0.72)
                float profile = Mathf.Sin(Mathf.Pow(t, 0.65f) * Mathf.PI);
                float radius = Mathf.Max(2.5f, profile * 14.5f);
                FillSoftGlow(tex, x, cy, radius * 1.25f, new Color(outerCol.r / 255f, outerCol.g / 255f, outerCol.b / 255f, 0.28f));
                FillAACircle(tex, x, cy, radius, outerCol);
            }

            // 2. Inner Energy Layer (#FFB000 for enemy)
            for (int x = 18; x <= 83; x++)
            {
                float t = (x - 18f) / 65f;
                float profile = Mathf.Sin(Mathf.Pow(t, 0.65f) * Mathf.PI);
                float radius = Mathf.Max(1.8f, profile * 9.8f);
                FillAACircle(tex, x, cy, radius, innerCol);
            }

            // 3. Bright Opaque White-Yellow Core (#FFF4D6 for enemy) — readable even with bloom disabled!
            for (int x = 28; x <= 80; x++)
            {
                float t = (x - 28f) / 52f;
                float profile = Mathf.Sin(Mathf.Pow(t, 0.65f) * Mathf.PI);
                float radius = Mathf.Max(1.4f, profile * 5.8f);
                FillAACircle(tex, x, cy, radius, coreCol);
            }

            tex.Apply();
        }

        // ================= 7. MULTI-LAYERED PARALLAX BACKGROUNDS (64 PPU) =================
        private static void GenerateBackgroundLayers()
        {
            // Layer 1: Deep Space Starfield, Nebula & Distant Station Horizon (512x512 @ 64 PPU)
            int w1 = 512, h1 = 512;
            Texture2D stars = CreateSmoothTex(w1, h1, true);
            for (int y = 0; y < h1; y++)
            {
                float ny = (float)y / h1;
                Color baseSky = Color.Lerp(new Color32(0x05, 0x0A, 0x14, 0xFF), new Color32(0x0B, 0x16, 0x28, 0xFF), Mathf.Sin(ny * Mathf.PI));
                for (int x = 0; x < w1; x++)
                {
                    float nx = (float)x / w1;
                    float nebula = Mathf.Sin(nx * Mathf.PI * 2f) * Mathf.Cos(ny * Mathf.PI * 2f) * 0.5f + 0.5f;
                    Color nebCol = Color.Lerp(baseSky, new Color32(0x14, 0x26, 0x42, 0xFF), nebula * 0.45f);
                    stars.SetPixel(x, y, nebCol);
                }
            }

            // Distant space station hull grid lines
            for (int gx = 0; gx < w1; gx += 64)
                DrawAALine(stars, gx, 0, gx, h1, 1.2f, new Color32(0x14, 0x26, 0x3A, 0x88));
            for (int gy = 0; gy < h1; gy += 64)
                DrawAALine(stars, 0, gy, w1, gy, 1.2f, new Color32(0x14, 0x26, 0x3A, 0x88));

            // Stars
            System.Random rng = new System.Random(1337);
            for (int i = 0; i < 160; i++)
            {
                int sx = rng.Next(4, w1 - 4);
                int sy = rng.Next(4, h1 - 4);
                Color32 sc = (i % 7 == 0) ? ElectricCyan : (i % 9 == 0) ? EnergyViolet : ArmorWhite;
                float r = (i % 12 == 0) ? 2.2f : 1.1f;
                FillAACircle(stars, sx, sy, r, sc);
            }
            stars.Apply();
            SaveSprite(stars, "Assets/Art/Environment/Background/bg_layer1_stars.png", 64, true);

            // Layer 2: Midground Station Superstructure, Arches, Pipes & Catwalks (512x256 @ 64 PPU)
            int w2 = 512, h2 = 256;
            Texture2D mach = CreateSmoothTex(w2, h2, true);
            ClearTexture(mach, Transparent);

            Color32 archSlate = new Color32(0x11, 0x1C, 0x2A, 0xE6);
            Color32 pipeSlate = new Color32(0x18, 0x28, 0x3B, 0xEE);
            Color32 rimSlate  = new Color32(0x28, 0x3F, 0x56, 0xEE);

            // Continuous horizontal catwalk girders & main coolant pipes
            FillAARect(mach, 0, 36, w2, 22, archSlate);
            FillAARect(mach, 0, 56, w2, 3, rimSlate);
            FillAARect(mach, 0, 188, w2, 26, archSlate);
            FillAARect(mach, 0, 188, w2, 3, rimSlate);

            // Background twin conduit pipes
            FillAARect(mach, 0, 118, w2, 12, pipeSlate);
            FillAARect(mach, 0, 136, w2, 8, pipeSlate);

            // Vertical structural bay columns & diagonal cross-bracing every 128px
            for (int cx = 24; cx < w2; cx += 128)
            {
                DrawShadedCapsuleBox(mach, cx, 0, 36, h2, 4f, pipeSlate, archSlate, rimSlate);
                // Diagonal cross trusses between columns
                DrawAALine(mach, cx + 36, 58, cx + 128, 188, 5f, archSlate);
                DrawAALine(mach, cx + 36, 188, cx + 128, 58, 5f, archSlate);
                // Glowing telemetry node on column
                FillSoftGlow(mach, cx + 18f, 128f, 16f, new Color(0f, 0.85f, 1f, 0.35f));
                FillAACircle(mach, cx + 18f, 128f, 4f, ElectricCyan);
            }

            mach.Apply();
            SaveSprite(mach, "Assets/Art/Environment/Background/bg_layer2_machinery.png", 64, true);
        }

        // ================= ANTI-ALIASED DRAWING PRIMITIVES =================
        private static Texture2D CreateSmoothTex(int w, int h, bool repeat = false)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = repeat ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            return tex;
        }

        private static void ClearTexture(Texture2D tex, Color32 color)
        {
            Color32[] pixels = new Color32[tex.width * tex.height];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = color;
            tex.SetPixels32(pixels);
        }

        private static void FillVerticalGradient(Texture2D tex, int x0, int y0, int w, int h, Color32 botCol, Color32 topCol)
        {
            int x1 = Mathf.Clamp(x0 + w, 0, tex.width);
            int y1 = Mathf.Clamp(y0 + h, 0, tex.height);
            for (int y = Mathf.Max(0, y0); y < y1; y++)
            {
                float t = (float)(y - y0) / Mathf.Max(1, h - 1);
                Color c = Color.Lerp(botCol, topCol, t);
                for (int x = Mathf.Max(0, x0); x < x1; x++)
                {
                    BlendPixel(tex, x, y, c);
                }
            }
        }

        private static void DrawShadedCapsuleBox(Texture2D tex, float x, float y, float w, float h, float radius, Color32 mainCol, Color32 shadowCol, Color32 highlightCol)
        {
            int x0 = Mathf.Max(0, Mathf.FloorToInt(x - 1));
            int x1 = Mathf.Min(tex.width - 1, Mathf.CeilToInt(x + w + 1));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(y - 1));
            int y1 = Mathf.Min(tex.height - 1, Mathf.CeilToInt(y + h + 1));

            float r = Mathf.Min(radius, Mathf.Min(w, h) * 0.5f);
            float cx0 = x + r;
            float cx1 = x + w - r;
            float cy0 = y + r;
            float cy1 = y + h - r;

            for (int py = y0; py <= y1; py++)
            {
                float vNorm = Mathf.Clamp01((py - y) / Mathf.Max(1f, h));
                for (int px = x0; px <= x1; px++)
                {
                    float uNorm = Mathf.Clamp01((px - x) / Mathf.Max(1f, w));
                    float qx = Mathf.Clamp(px, cx0, cx1);
                    float qy = Mathf.Clamp(py, cy0, cy1);
                    float dist = Vector2.Distance(new Vector2(px, py), new Vector2(qx, qy));
                    float aa = Mathf.Clamp01(r + 0.5f - dist);

                    if (aa > 0f)
                    {
                        // Semi-stylized directional shading (top-left highlight, bottom-right shadow)
                        float light = Mathf.Clamp01((1f - uNorm) * 0.45f + vNorm * 0.55f);
                        Color shaded = (light > 0.5f)
                            ? Color.Lerp(mainCol, highlightCol, (light - 0.5f) * 1.6f)
                            : Color.Lerp(shadowCol, mainCol, light * 2f);

                        // Subtle 1.5px metallic rim bevel
                        if (r - dist < 1.8f)
                        {
                            shaded = Color.Lerp(shaded, (vNorm > 0.5f) ? highlightCol : shadowCol, 0.65f);
                        }

                        shaded.a *= aa;
                        BlendPixel(tex, px, py, shaded);
                    }
                }
            }
        }

        private static void FillAARect(Texture2D tex, float x, float y, float w, float h, Color col)
        {
            int x0 = Mathf.Max(0, Mathf.FloorToInt(x));
            int x1 = Mathf.Min(tex.width - 1, Mathf.CeilToInt(x + w));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(y));
            int y1 = Mathf.Min(tex.height - 1, Mathf.CeilToInt(y + h));

            for (int py = y0; py < y1; py++)
            {
                for (int px = x0; px < x1; px++)
                {
                    BlendPixel(tex, px, py, col);
                }
            }
        }

        private static void FillAACircle(Texture2D tex, float cx, float cy, float radius, Color col)
        {
            int x0 = Mathf.Max(0, Mathf.FloorToInt(cx - radius - 1));
            int x1 = Mathf.Min(tex.width - 1, Mathf.CeilToInt(cx + radius + 1));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(cy - radius - 1));
            int y1 = Mathf.Min(tex.height - 1, Mathf.CeilToInt(cy + radius + 1));

            for (int py = y0; py <= y1; py++)
            {
                for (int px = x0; px <= x1; px++)
                {
                    float d = Vector2.Distance(new Vector2(px, py), new Vector2(cx, cy));
                    float aa = Mathf.Clamp01(radius + 0.5f - d);
                    if (aa > 0f)
                    {
                        Color c = col;
                        c.a *= aa;
                        BlendPixel(tex, px, py, c);
                    }
                }
            }
        }

        private static void FillSoftGlow(Texture2D tex, float cx, float cy, float radius, Color col)
        {
            int x0 = Mathf.Max(0, Mathf.FloorToInt(cx - radius));
            int x1 = Mathf.Min(tex.width - 1, Mathf.CeilToInt(cx + radius));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(cy - radius));
            int y1 = Mathf.Min(tex.height - 1, Mathf.CeilToInt(cy + radius));

            for (int py = y0; py <= y1; py++)
            {
                for (int px = x0; px <= x1; px++)
                {
                    float d = Vector2.Distance(new Vector2(px, py), new Vector2(cx, cy));
                    if (d <= radius)
                    {
                        float t = 1f - (d / radius);
                        Color c = col;
                        c.a *= (t * t);
                        BlendPixel(tex, px, py, c);
                    }
                }
            }
        }

        private static void DrawAACircleOutline(Texture2D tex, float cx, float cy, float radius, float thickness, Color col)
        {
            float halfT = thickness * 0.5f;
            int x0 = Mathf.Max(0, Mathf.FloorToInt(cx - radius - halfT - 1));
            int x1 = Mathf.Min(tex.width - 1, Mathf.CeilToInt(cx + radius + halfT + 1));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(cy - radius - halfT - 1));
            int y1 = Mathf.Min(tex.height - 1, Mathf.CeilToInt(cy + radius + halfT + 1));

            for (int py = y0; py <= y1; py++)
            {
                for (int px = x0; px <= x1; px++)
                {
                    float d = Vector2.Distance(new Vector2(px, py), new Vector2(cx, cy));
                    float ringDist = Mathf.Abs(d - radius);
                    float aa = Mathf.Clamp01(halfT + 0.5f - ringDist);
                    if (aa > 0f)
                    {
                        Color c = col;
                        c.a *= aa;
                        BlendPixel(tex, px, py, c);
                    }
                }
            }
        }

        private static void DrawAALine(Texture2D tex, float x0, float y0, float x1, float y1, float thickness, Color col)
        {
            float halfT = thickness * 0.5f;
            int minX = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(x0, x1) - halfT - 1));
            int maxX = Mathf.Min(tex.width - 1, Mathf.CeilToInt(Mathf.Max(x0, x1) + halfT + 1));
            int minY = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(y0, y1) - halfT - 1));
            int maxY = Mathf.Min(tex.height - 1, Mathf.CeilToInt(Mathf.Max(y0, y1) + halfT + 1));

            Vector2 a = new Vector2(x0, y0);
            Vector2 b = new Vector2(x1, y1);
            Vector2 ab = b - a;
            float abLenSq = ab.sqrMagnitude;

            for (int py = minY; py <= maxY; py++)
            {
                for (int px = minX; px <= maxX; px++)
                {
                    Vector2 p = new Vector2(px, py);
                    float t = abLenSq > 0.0001f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / abLenSq) : 0f;
                    Vector2 closest = a + t * ab;
                    float dist = Vector2.Distance(p, closest);
                    float aa = Mathf.Clamp01(halfT + 0.5f - dist);
                    if (aa > 0f)
                    {
                        Color c = col;
                        c.a *= aa;
                        BlendPixel(tex, px, py, c);
                    }
                }
            }
        }

        private static void BlendPixel(Texture2D tex, int x, int y, Color col)
        {
            if (x < 0 || x >= tex.width || y < 0 || y >= tex.height) return;
            if (col.a <= 0.001f) return;

            Color dst = tex.GetPixel(x, y);
            float outA = col.a + dst.a * (1f - col.a);
            if (outA <= 0.0001f) return;

            Color outCol = (col * col.a + dst * dst.a * (1f - col.a)) / outA;
            outCol.a = outA;
            tex.SetPixel(x, y, outCol);
        }

        private static void SaveSprite(Texture2D tex, string path, int ppu, bool tileable = false)
        {
            SaveSprite(tex, path, ppu, Vector4.zero, tileable);
        }

        private static void SaveSprite(Texture2D tex, string path, int ppu, Vector4 border, bool tileable = false)
        {
            byte[] bytes = tex.EncodeToPNG();
            File.WriteAllBytes(path, bytes);

            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                TextureImporterSettings settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                settings.spriteMeshType = SpriteMeshType.FullRect;
                importer.SetTextureSettings(settings);
                importer.spritePixelsPerUnit = ppu;
                importer.spriteBorder = border;
                importer.filterMode = FilterMode.Bilinear;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.wrapMode = tileable ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
                importer.alphaIsTransparency = true;
                importer.SaveAndReimport();
            }
        }
    }
}
#endif
