#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

namespace GravitySwitch.EditorTools
{
    /// <summary>
    /// Generates high-resolution, anti-aliased (Bilinear) futuristic spacecraft UI assets,
    /// custom angular panels, asymmetric buttons, vector sci-fi icons, game logo emblem,
    /// 5 sector environment thumbnails, and cinematic orbital station/planet artwork.
    /// Inspired by Dead Space, Portal, and Metroid Dread.
    /// </summary>
    public static class FuturisticSciFiUIGenerator
    {
        // Master Sci-Fi Cyan & Crimson Red Accent Palette (Inspired by User Reference Images)
        public static readonly Color32 DeepNavy       = new Color32(0x06, 0x0B, 0x16, 0xFF); // #060B16 (Background)
        public static readonly Color32 MetallicSlate  = new Color32(0x0D, 0x18, 0x2E, 0xFF); // #0D182E (Capsule/Panel)
        public static readonly Color32 ElectricCyan   = new Color32(0x00, 0xE5, 0xFF, 0xFF); // #00E5FF (Primary Cyan Accent)
        public static readonly Color32 CoolWhite      = new Color32(0xF0, 0xF8, 0xFF, 0xFF); // #F0F8FF (Primary Text)
        public static readonly Color32 WarningOrange  = new Color32(0xFF, 0x2A, 0x4B, 0xFF); // #FF2A4B (Crimson Red Accent)
        public static readonly Color32 EmergencyRed   = new Color32(0xFF, 0x2A, 0x4B, 0xFF); // #FF2A4B (Crimson Red Accent)
        public static readonly Color32 EnergyViolet   = new Color32(0x00, 0xE5, 0xFF, 0xFF); // #00E5FF (Cyan Accent)
        public static readonly Color32 SlateDark      = new Color32(0x08, 0x11, 0x22, 0xFF);
        public static readonly Color32 SlateLight     = new Color32(0x1E, 0x3F, 0x66, 0xFF); // #1E3F66 (Border)

        public static void GenerateAllHighResUIAssets()
        {
            GenerateCinematicPlanetAndStation();
            GenerateGameLogoEmblem();
            GenerateAngularPanels();
            GenerateAngularButtons();
            GenerateSectorThumbnails();
            GenerateVectorIcons();
        }

        // ================= 1. CINEMATIC PLANET & ORBITAL STATION =================
        public static void GenerateCinematicPlanetAndStation()
        {
            // A. High-Res Gas Giant Planet & Orbital Ring Superstructure (512x512)
            int size = 512;
            Texture2D planetTex = CreateSmoothTexture(size, size);
            float cx = 256f, cy = 256f, r = 152f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x - cx;
                    float dy = y - cy;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);

                    // Outer atmospheric halo glow
                    if (dist > r && dist <= r + 26f)
                    {
                        float haloT = 1f - ((dist - r) / 26f);
                        float angleFactor = Mathf.Clamp01((-dx * 0.6f + dy * 0.6f) / r + 0.5f);
                        float alpha = Mathf.Pow(haloT, 2.2f) * 0.55f * angleFactor;
                        Color haloCol = Color.Lerp(EnergyViolet, ElectricCyan, angleFactor);
                        haloCol.a = alpha;
                        BlendPixel(planetTex, x, y, haloCol);
                    }

                    if (dist <= r + 1.0f)
                    {
                        float edgeAA = Mathf.Clamp01((r + 0.5f) - dist);
                        float nx = dx / r;
                        float ny = dy / r;
                        float nz = Mathf.Sqrt(Mathf.Max(0f, 1f - nx * nx - ny * ny));

                        // Sun direction from top-left (-0.55, 0.52, 0.65)
                        float lx = -0.55f, ly = 0.52f, lz = 0.65f;
                        float nDotL = Mathf.Clamp01(nx * lx + ny * ly + nz * lz);
                        float smoothLight = Mathf.SmoothStep(0.02f, 0.95f, nDotL);

                        // Multi-layered atmospheric turbulent bands
                        float lat = ny + Mathf.Sin(nx * 4.5f + ny * 3f) * 0.035f;
                        float band1 = Mathf.Sin(lat * 22f);
                        float band2 = Mathf.Cos(lat * 45f + nx * 2.5f);
                        float storm = Mathf.Exp(-((nx + 0.25f) * (nx + 0.25f) * 18f + (ny - 0.18f) * (ny - 0.18f) * 42f));

                        Color baseAtmo = Color.Lerp(DeepNavy, MetallicSlate, 0.45f + 0.35f * band1);
                        baseAtmo = Color.Lerp(baseAtmo, new Color32(0x16, 0x3D, 0x5E, 0xFF), Mathf.Clamp01(band2 * 0.5f + 0.3f));
                        baseAtmo = Color.Lerp(baseAtmo, EnergyViolet, Mathf.Clamp01(-band1 * 0.28f));
                        baseAtmo = Color.Lerp(baseAtmo, WarningOrange, storm * 0.45f);

                        // Terminator & daylight coloring
                        Color litSurface = Color.Lerp(baseAtmo, ElectricCyan, smoothLight * 0.55f);
                        litSurface = Color.Lerp(litSurface, CoolWhite, Mathf.Pow(smoothLight, 3.2f) * 0.45f);

                        // Rim Fresnel scattering
                        float fresnel = Mathf.Pow(1f - nz, 2.8f) * Mathf.Clamp01(nDotL + 0.25f);
                        litSurface = Color.Lerp(litSurface, ElectricCyan, fresnel * 0.85f);

                        // Night side city/auroral glow & shadow
                        Color nightSide = Color.Lerp(new Color32(0x04, 0x08, 0x11, 0xFF), baseAtmo, 0.15f);
                        Color finalCol = Color.Lerp(nightSide, litSurface, smoothLight);
                        finalCol.a = edgeAA;
                        BlendPixel(planetTex, x, y, finalCol);
                    }
                }
            }

            // Planetary Ring System + Orbital Station Silhouette
            float ringInner = 186f;
            float ringOuter = 248f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x - cx;
                    float dy = y - cy;
                    float rx = dx * 0.88f + dy * 0.47f;
                    float ry = (-dx * 0.47f + dy * 0.88f) * 3.3f;
                    float ringDist = Mathf.Sqrt(rx * rx + ry * ry);

                    if (ringDist >= ringInner && ringDist <= ringOuter)
                    {
                        bool inPlanet = (dx * dx + dy * dy) <= (r * r);
                        if (inPlanet && ry < 0f) continue; // Behind upper hemisphere

                        // Ring fine divisions
                        float normR = (ringDist - ringInner) / (ringOuter - ringInner);
                        if (normR > 0.38f && normR < 0.44f) continue; // Main Cassini gap
                        if (normR > 0.72f && normR < 0.75f) continue; // Outer division

                        float fineWaves = 0.7f + 0.3f * Mathf.Sin(normR * 65f);
                        float envelope = Mathf.Sin(normR * Mathf.PI);
                        // Planet shadow on back ring
                        float shadow = (ry < 0f && dx > 20f && Mathf.Abs(dy + dx * 0.4f) < 60f) ? 0.25f : 1.0f;

                        float alpha = envelope * fineWaves * 0.55f * shadow;
                        Color ringColor = Color.Lerp(ElectricCyan, EnergyViolet, normR * 0.65f);
                        ringColor = Color.Lerp(ringColor, CoolWhite, (1f - normR) * 0.35f);
                        ringColor.a = alpha;
                        BlendPixel(planetTex, x, y, ringColor);
                    }
                }
            }

            planetTex.Apply();
            SaveSmoothSprite(planetTex, "Assets/Art/Environment/Background/planet_gas_giant.png", 64, Vector4.zero);

            // B. High-Res Spacecraft Observation Viewport & Orbital Superstructure (512x320)
            Texture2D winTex = CreateSmoothTexture(512, 320);
            ClearTex(winTex, new Color32(0, 0, 0, 0));

            // Top and bottom angular armored bulkheads
            for (int y = 0; y < 320; y++)
            {
                for (int x = 0; x < 512; x++)
                {
                    bool isTopBar = y >= 292;
                    bool isBotBar = y <= 28;
                    bool isLeftPillar = x <= 22;
                    bool isRightPillar = x >= 490;

                    // Corner diagonal gussets
                    bool isTLGusset = (x + (320 - y)) < 82;
                    bool isTRGusset = ((512 - x) + (320 - y)) < 82;
                    bool isBLGusset = (x + y) < 82;
                    bool isBRGusset = ((512 - x) + y) < 82;

                    if (isTopBar || isBotBar || isLeftPillar || isRightPillar || isTLGusset || isTRGusset || isBLGusset || isBRGusset)
                    {
                        float grad = Mathf.Clamp01((float)y / 320f);
                        Color hullCol = Color.Lerp(DeepNavy, MetallicSlate, 0.35f + 0.25f * grad);
                        // Subtle panel seam grid
                        if (x % 64 == 0 || y % 64 == 0)
                            hullCol = Color.Lerp(hullCol, DeepNavy, 0.5f);
                        winTex.SetPixel(x, y, hullCol);
                    }
                }
            }

            // Crisp cyan & slate inner viewport trim lines
            DrawSmoothLine(winTex, 22, 28, 490, 28, 1.5f, new Color32(0x00, 0xD9, 0xFF, 0x88));
            DrawSmoothLine(winTex, 22, 292, 490, 292, 1.5f, new Color32(0x00, 0xD9, 0xFF, 0x88));
            DrawSmoothLine(winTex, 22, 28, 22, 292, 1.5f, new Color32(0x00, 0xD9, 0xFF, 0x66));
            DrawSmoothLine(winTex, 490, 28, 490, 292, 1.5f, new Color32(0x00, 0xD9, 0xFF, 0x66));

            // Viewport HUD reticle telemetry markings on the right glass
            DrawSmoothCircleOutline(winTex, 360f, 168f, 95f, 1.0f, new Color32(0x00, 0xD9, 0xFF, 0x22));
            DrawSmoothCircleOutline(winTex, 360f, 168f, 125f, 1.0f, new Color32(0x94, 0x66, 0xFF, 0x1A));

            // Status beacon LEDs along bulkhead
            for (int lx = 96; lx <= 416; lx += 80)
            {
                FillSmoothRect(winTex, lx, 300, 14, 3, ElectricCyan);
                FillSmoothRect(winTex, lx, 16, 14, 3, (lx == 256) ? WarningOrange : ElectricCyan);
            }

            winTex.Apply();
            SaveSmoothSprite(winTex, "Assets/Art/Environment/Background/station_window_frame.png", 32, new Vector4(84, 32, 84, 32));
        }

        // ================= 2. CUSTOM FUTURISTIC GAME LOGO EMBLEM =================
        public static void GenerateGameLogoEmblem()
        {
            // 512x160 Futuristic Angular Emblem + Trajectory Frame
            Texture2D logoTex = CreateSmoothTexture(512, 160);
            ClearTex(logoTex, new Color32(0, 0, 0, 0));

            float ecx = 74f, ecy = 80f;

            // Outer orbital ring & angular hexagon shield
            DrawSmoothCircleOutline(logoTex, ecx, ecy, 58f, 2.2f, new Color32(0x26, 0x39, 0x4A, 0xEE));
            DrawSmoothCircleOutline(logoTex, ecx, ecy, 48f, 1.8f, new Color32(0x00, 0xD9, 0xFF, 0xBB));
            DrawSmoothCircleOutline(logoTex, ecx, ecy, 36f, 1.2f, new Color32(0x94, 0x66, 0xFF, 0x99));

            // Dual Opposing Gravity Chevrons inside the Emblem Core
            // Top Upward Chevron (Electric Cyan #00D9FF)
            DrawSmoothLine(logoTex, ecx - 22f, ecy + 4f, ecx, ecy + 26f, 4.2f, ElectricCyan);
            DrawSmoothLine(logoTex, ecx, ecy + 26f, ecx + 22f, ecy + 4f, 4.2f, ElectricCyan);
            DrawSmoothLine(logoTex, ecx - 12f, ecy - 2f, ecx, ecy + 12f, 2.5f, CoolWhite);
            DrawSmoothLine(logoTex, ecx, ecy + 12f, ecx + 12f, ecy - 2f, 2.5f, CoolWhite);

            // Bottom Downward Chevron (Energy Violet #9466FF & Warning Orange accent)
            DrawSmoothLine(logoTex, ecx - 22f, ecy - 4f, ecx, ecy - 26f, 4.2f, EnergyViolet);
            DrawSmoothLine(logoTex, ecx, ecy - 26f, ecx + 22f, ecy - 4f, 4.2f, EnergyViolet);

            // Center singularity core dot
            FillSmoothCircle(logoTex, ecx, ecy, 4.5f, CoolWhite);

            // Angular technical framing extending right for the typography block
            DrawSmoothLine(logoTex, 142f, 134f, 485f, 134f, 2.0f, new Color32(0x00, 0xD9, 0xFF, 0xAA));
            DrawSmoothLine(logoTex, 485f, 134f, 502f, 117f, 2.0f, new Color32(0x00, 0xD9, 0xFF, 0xAA));
            FillSmoothRect(logoTex, 142, 132, 48, 4, ElectricCyan);

            DrawSmoothLine(logoTex, 142f, 26f, 465f, 26f, 1.5f, new Color32(0x26, 0x39, 0x4A, 0xDD));
            FillSmoothRect(logoTex, 142, 25, 32, 3, EnergyViolet);
            FillSmoothRect(logoTex, 180, 25, 16, 3, WarningOrange);

            logoTex.Apply();
            SaveSmoothSprite(logoTex, "Assets/Art/UI/logo_gravity_switch.png", 100, Vector4.zero);
        }

        // ================= 3. ANGULAR SCI-FI PANELS =================
        public static void GenerateAngularPanels()
        {
            // Main 9-Sliced Angular Sci-Fi Panel (128x128, border: 28,28,28,28)
            int w = 128, h = 128;
            Texture2D panelTex = CreateSmoothTexture(w, h);
            ClearTex(panelTex, new Color32(0, 0, 0, 0));

            Color topBg = new Color32(0x0B, 0x15, 0x28, 0xF6);
            Color botBg = new Color32(0x06, 0x0B, 0x16, 0xFA);

            // Chamfered polygon fill (top-left & bottom-right 18px chamfer, top-right & bottom-left 14px chamfer)
            DrawChamferedBox(panelTex, 2, 2, w - 4, h - 4, 18f, 14f, 18f, 14f, topBg, botBg, new Color32(0x16, 0x35, 0x54, 0xFF), 2.0f, false);

            // Top-Left glowing Cyan corner bracket
            DrawSmoothLine(panelTex, 3f, h - 21f, 21f, h - 3f, 2.8f, ElectricCyan);
            DrawSmoothLine(panelTex, 21f, h - 3f, 48f, h - 3f, 2.8f, ElectricCyan);
            DrawSmoothLine(panelTex, 3f, h - 21f, 3f, h - 48f, 2.8f, ElectricCyan);

            // Bottom-Right glowing Crimson Red corner bracket
            DrawSmoothLine(panelTex, w - 21f, 3f, w - 3f, 21f, 2.8f, EmergencyRed);
            DrawSmoothLine(panelTex, w - 48f, 3f, w - 21f, 3f, 2.8f, EmergencyRed);
            DrawSmoothLine(panelTex, w - 3f, 21f, w - 3f, 48f, 2.8f, EmergencyRed);

            // Dual Cyan & Crimson Red accent tabs on opposite corners
            FillSmoothRect(panelTex, w - 42, h - 5, 22, 3, ElectricCyan);
            FillSmoothRect(panelTex, 20, 3, 22, 3, EmergencyRed);

            panelTex.Apply();
            SaveSmoothSprite(panelTex, "Assets/Art/UI/panel_frame_scifi.png", 100, new Vector4(28, 28, 28, 28));
        }

        // ================= 4. CHAMFERED HEXAGONAL SCI-FI CAPSULE BUTTONS (REF IMAGE 2) =================
        public static void GenerateAngularButtons()
        {
            int w = 256, h = 64;

            // 1. Normal Button: Chamfered Hexagonal Capsule (Deep Indigo-Navy -> Deep Teal-Cyan with Stepped Top Notch & Cyan/Red Accents)
            Texture2D btnNormal = CreateSmoothTexture(w, h);
            ClearTex(btnNormal, new Color32(0, 0, 0, 0));
            DrawHexCapsuleButton(btnNormal, w, h,
                new Color32(0x0B, 0x13, 0x2B, 0xF8), // Left Deep Indigo-Navy
                new Color32(0x09, 0x2F, 0x48, 0xF8), // Right Deep Cyan-Teal
                new Color32(0x00, 0xC8, 0xEE, 0xEE), // Crisp Cyan Outer Frame
                ElectricCyan,                        // Top stepped notch glow
                EmergencyRed);                       // Bottom-right crimson micro-accent
            btnNormal.Apply();
            SaveSmoothSprite(btnNormal, "Assets/Art/UI/btn_scifi_normal.png", 100, new Vector4(28, 20, 28, 20));

            // 2. Hover / Glow Button: High-intensity Cyan & Crimson Red Dual-Accent Capsule
            Texture2D btnGlow = CreateSmoothTexture(w, h);
            ClearTex(btnGlow, new Color32(0, 0, 0, 0));
            DrawHexCapsuleButton(btnGlow, w, h,
                new Color32(0x10, 0x22, 0x42, 0xFC),
                new Color32(0x0D, 0x46, 0x66, 0xFC),
                ElectricCyan,
                CoolWhite,
                EmergencyRed);
            btnGlow.Apply();
            SaveSmoothSprite(btnGlow, "Assets/Art/UI/btn_scifi_glow.png", 100, new Vector4(28, 20, 28, 20));

            // 3. Pressed Button: Active Crimson Red & Cyan Surge Capsule
            Texture2D btnPress = CreateSmoothTexture(w, h);
            ClearTex(btnPress, new Color32(0, 0, 0, 0));
            DrawHexCapsuleButton(btnPress, w, h,
                new Color32(0x1C, 0x12, 0x2C, 0xFC),
                new Color32(0x32, 0x14, 0x2A, 0xFC),
                EmergencyRed,
                ElectricCyan,
                EmergencyRed);
            btnPress.Apply();
            SaveSmoothSprite(btnPress, "Assets/Art/UI/btn_scifi_pressed.png", 100, new Vector4(28, 20, 28, 20));
        }

        private static void DrawHexCapsuleButton(Texture2D tex, int w, int h, Color leftFill, Color rightFill, Color borderCol, Color topNotchCol, Color redAccentCol)
        {
            float chamfer = 18f;
            int x0 = 2, y0 = 2, bw = w - 4, bh = h - 4;
            int x1 = x0 + bw, y1 = y0 + bh;

            for (int y = y0; y < y1; y++)
            {
                for (int x = x0; x < x1; x++)
                {
                    float u = (float)(x - x0) / Mathf.Max(1, bw - 1);
                    Color baseFill = Color.Lerp(leftFill, rightFill, u);

                    float dLeft = x - x0;
                    float dRight = (x1 - 1) - x;
                    float dBot = y - y0;
                    float dTop = (y1 - 1) - y;

                    // Stepped recess notch at top-left (x: 42..106) like Reference Image 2
                    if (x >= 42 && x <= 106)
                    {
                        float stepDepth = 3f;
                        if (x < 48) stepDepth = (x - 42) * 0.5f;
                        else if (x > 100) stepDepth = (106 - x) * 0.5f;
                        dTop -= stepDepth;
                    }

                    float dTL = (dLeft + dTop - chamfer) * 0.7071f;
                    float dTR = (dRight + dTop - chamfer) * 0.7071f;
                    float dBR = (dRight + dBot - chamfer) * 0.7071f;
                    float dBL = (dLeft + dBot - chamfer) * 0.7071f;

                    float minEdge = Mathf.Min(Mathf.Min(dLeft, dRight), Mathf.Min(dBot, dTop));
                    float minCorner = Mathf.Min(Mathf.Min(dTL, dTR), Mathf.Min(dBR, dBL));
                    float distInside = Mathf.Min(minEdge, minCorner);

                    if (distInside >= -0.5f)
                    {
                        float outerAlpha = Mathf.Clamp01(distInside + 0.5f);
                        float borderFactor = 1f - Mathf.Clamp01(distInside - 2.2f + 0.5f);
                        Color finalCol = Color.Lerp(baseFill, borderCol, borderFactor);
                        finalCol.a *= outerAlpha;
                        BlendPixel(tex, x, y, finalCol);
                    }
                }
            }

            // Glowing Cyan bar seated inside the top stepped notch (x: 48..100)
            FillSmoothRect(tex, 48, h - 6, 52, 3, topNotchCol);
            // Glowing Cyan bottom-left tab (x: 22..46) like Reference Image 2
            FillSmoothRect(tex, 22, 3, 24, 3, ElectricCyan);
            // Glowing Crimson Red bottom-right accent tab (x: w - 48..w - 24)
            FillSmoothRect(tex, w - 48, 3, 24, 3, redAccentCol);
        }

        // ================= 5. FIVE UNIQUE SECTOR THUMBNAILS (320x180) =================
        public static void GenerateSectorThumbnails()
        {
            int w = 320, h = 180;

            // --- SECTOR 01: TRAINING MODULE ---
            Texture2D prev1 = CreateSmoothTexture(w, h);
            FillGradient(prev1, new Color32(0x06, 0x10, 0x1E, 0xFF), new Color32(0x0D, 0x22, 0x38, 0xFF));
            DrawPerspectiveGrid(prev1, new Color32(0x00, 0xD9, 0xFF, 0x22), 24);
            // Architectural floor & ceiling decks
            FillSmoothRect(prev1, 0, 0, w, 22, MetallicSlate);
            FillSmoothRect(prev1, 0, 20, w, 2, ElectricCyan);
            FillSmoothRect(prev1, 0, h - 22, w, 22, MetallicSlate);
            FillSmoothRect(prev1, 0, h - 22, w, 2, ElectricCyan);
            // Staggered training platforms
            FillSmoothRect(prev1, 28, 46, 95, 14, SlateLight);
            FillSmoothRect(prev1, 28, 58, 95, 2, ElectricCyan);
            FillSmoothRect(prev1, 180, 96, 105, 14, SlateLight);
            FillSmoothRect(prev1, 180, 96, 105, 2, ElectricCyan);
            // Glowing Gravity Inversion Vector Arrows
            for (int i = 0; i < 3; i++)
            {
                float ay = 55f + i * 24f;
                DrawSmoothLine(prev1, 142f, ay, 152f, ay + 10f, 2.5f, ElectricCyan);
                DrawSmoothLine(prev1, 152f, ay + 10f, 162f, ay, 2.5f, ElectricCyan);
            }
            // Beacon & Airlock silhouette
            FillSmoothCircle(prev1, 255f, 122f, 12f, new Color32(0x00, 0xD9, 0xFF, 0x44));
            FillSmoothCircle(prev1, 255f, 122f, 5f, CoolWhite);
            DrawThumbnailVignette(prev1, ElectricCyan);
            prev1.Apply();
            SaveSmoothSprite(prev1, "Assets/Art/UI/card_preview_level01.png", 100, Vector4.zero);

            // --- SECTOR 02: REACTOR ROOM ---
            Texture2D prev2 = CreateSmoothTexture(w, h);
            FillGradient(prev2, new Color32(0x08, 0x0D, 0x1A, 0xFF), new Color32(0x1C, 0x16, 0x24, 0xFF));
            // Magnetic Reactor Core Column in Center
            FillSmoothCircle(prev2, 160f, 90f, 64f, new Color32(0xFF, 0xAD, 0x42, 0x22));
            FillSmoothCircle(prev2, 160f, 90f, 44f, new Color32(0x00, 0xD9, 0xFF, 0x35));
            FillSmoothRect(prev2, 136, 20, 48, 140, SlateDark);
            FillSmoothRect(prev2, 146, 30, 28, 120, ElectricCyan);
            FillSmoothRect(prev2, 153, 35, 14, 110, CoolWhite);
            // Containment rings around reactor
            for (int ry = 45; ry <= 135; ry += 30)
            {
                FillSmoothRect(prev2, 126, ry, 68, 8, MetallicSlate);
                FillSmoothRect(prev2, 126, ry + 3, 68, 2, WarningOrange);
            }
            // Flanking catwalks & red laser beams
            FillSmoothRect(prev2, 16, 56, 84, 12, MetallicSlate);
            FillSmoothRect(prev2, 220, 112, 84, 12, MetallicSlate);
            DrawSmoothLine(prev2, 75f, 20f, 75f, 160f, 2.5f, EmergencyRed);
            DrawSmoothLine(prev2, 245f, 20f, 245f, 160f, 2.5f, EmergencyRed);
            FillSmoothRect(prev2, 0, 0, w, 20, MetallicSlate);
            FillSmoothRect(prev2, 0, h - 20, w, 20, MetallicSlate);
            DrawThumbnailVignette(prev2, WarningOrange);
            prev2.Apply();
            SaveSmoothSprite(prev2, "Assets/Art/UI/card_preview_level02.png", 100, Vector4.zero);

            // --- SECTOR 03: POWER GRID ---
            Texture2D prev3 = CreateSmoothTexture(w, h);
            FillGradient(prev3, new Color32(0x07, 0x0C, 0x18, 0xFF), new Color32(0x12, 0x24, 0x36, 0xFF));
            // Diagonal structural truss beams
            for (int tx = 0; tx < w; tx += 64)
            {
                DrawSmoothLine(prev3, tx, 20, tx + 64, 160, 2.0f, new Color32(0x26, 0x39, 0x4A, 0x66));
                DrawSmoothLine(prev3, tx + 64, 20, tx, 160, 2.0f, new Color32(0x26, 0x39, 0x4A, 0x66));
            }
            // High-voltage electric floor arcs at bottom
            FillSmoothRect(prev3, 0, 0, w, 18, SlateDark);
            for (int ex = 10; ex < w - 20; ex += 18)
            {
                DrawSmoothLine(prev3, ex, 20f, ex + 9f, 32f, 2.0f, ElectricCyan);
                DrawSmoothLine(prev3, ex + 9f, 32f, ex + 18f, 20f, 2.0f, CoolWhite);
            }
            // Suspended power catwalks & hanging lasers
            FillSmoothRect(prev3, 30, 82, 75, 12, MetallicSlate);
            FillSmoothRect(prev3, 30, 92, 75, 2, ElectricCyan);
            FillSmoothRect(prev3, 130, 102, 75, 12, MetallicSlate);
            FillSmoothRect(prev3, 130, 112, 75, 2, ElectricCyan);
            FillSmoothRect(prev3, 225, 76, 70, 12, MetallicSlate);
            DrawSmoothLine(prev3, 116f, 95f, 116f, 162f, 3.0f, EmergencyRed);
            DrawSmoothLine(prev3, 214f, 22f, 214f, 95f, 3.0f, EmergencyRed);
            FillSmoothRect(prev3, 0, h - 18, w, 18, MetallicSlate);
            DrawThumbnailVignette(prev3, ElectricCyan);
            prev3.Apply();
            SaveSmoothSprite(prev3, "Assets/Art/UI/card_preview_level03.png", 100, Vector4.zero);

            // --- SECTOR 04: QUANTUM CORE ---
            Texture2D prev4 = CreateSmoothTexture(w, h);
            FillGradient(prev4, new Color32(0x08, 0x09, 0x1A, 0xFF), new Color32(0x1E, 0x14, 0x38, 0xFF));
            // Quantum Resonance Accelerator Rings
            for (int r = 22; r <= 74; r += 16)
            {
                Color ringCol = (r % 32 == 6) ? ElectricCyan : EnergyViolet;
                ringCol.a = 0.65f;
                DrawSmoothCircleOutline(prev4, 160f, 90f, r, 2.4f, ringCol);
            }
            // Horizontal particle accelerator beam
            FillSmoothRect(prev4, 0, 87, w, 6, new Color32(0x94, 0x66, 0xFF, 0x55));
            FillSmoothRect(prev4, 0, 89, w, 2, CoolWhite);
            FillSmoothCircle(prev4, 160f, 90f, 14f, ElectricCyan);
            FillSmoothCircle(prev4, 160f, 90f, 7f, CoolWhite);
            // Sweeping dynamic laser barriers
            DrawSmoothLine(prev4, 72f, 80f, 72f, 158f, 3.0f, EmergencyRed);
            DrawSmoothLine(prev4, 248f, 22f, 248f, 100f, 3.0f, EmergencyRed);
            FillSmoothRect(prev4, 0, 0, w, 20, MetallicSlate);
            FillSmoothRect(prev4, 0, 18, w, 2, EnergyViolet);
            FillSmoothRect(prev4, 0, h - 20, w, 20, MetallicSlate);
            FillSmoothRect(prev4, 0, h - 20, w, 2, EnergyViolet);
            DrawThumbnailVignette(prev4, EnergyViolet);
            prev4.Apply();
            SaveSmoothSprite(prev4, "Assets/Art/UI/card_preview_level04.png", 100, Vector4.zero);

            // --- SECTOR 05: ESCAPE POD BAY ---
            Texture2D prev5 = CreateSmoothTexture(w, h);
            FillGradient(prev5, new Color32(0x16, 0x0A, 0x12, 0xFF), new Color32(0x2A, 0x11, 0x1C, 0xFF));
            // Hangar window overlooking stars
            FillSmoothRect(prev5, 30, 40, 260, 100, DeepNavy);
            for (int s = 0; s < 35; s++)
            {
                int sx = 35 + ((s * 67) % 250);
                int sy = 45 + ((s * 43) % 90);
                FillSmoothCircle(prev5, sx, sy, 1.2f, CoolWhite);
            }
            // Orbital Escape Pod Silhouette on Right Launch Pad
            DrawChamferedBox(prev5, 185, 48, 96, 62, 18f, 24f, 8f, 8f, SlateLight, MetallicSlate, ElectricCyan, 2.0f, false);
            DrawChamferedBox(prev5, 215, 64, 42, 26, 6f, 10f, 6f, 6f, ElectricCyan, ElectricCyan, CoolWhite, 1.5f, false);
            // Thruster plume
            FillSmoothCircle(prev5, 180f, 76f, 14f, new Color32(0xFF, 0xAD, 0x42, 0x88));
            FillSmoothCircle(prev5, 182f, 76f, 7f, CoolWhite);
            // Sweeping red gauntlet lasers on left approach
            DrawSmoothLine(prev5, 65f, 22f, 65f, 115f, 3.0f, EmergencyRed);
            DrawSmoothLine(prev5, 115f, 65f, 115f, 158f, 3.0f, EmergencyRed);
            FillSmoothRect(prev5, 0, 0, w, 22, MetallicSlate);
            FillSmoothRect(prev5, 0, 20, w, 2, EmergencyRed);
            FillSmoothRect(prev5, 0, h - 22, w, 22, MetallicSlate);
            FillSmoothRect(prev5, 0, h - 22, w, 2, WarningOrange);
            DrawThumbnailVignette(prev5, EmergencyRed);
            prev5.Apply();
            SaveSmoothSprite(prev5, "Assets/Art/UI/card_preview_level05.png", 100, Vector4.zero);
        }

        // ================= 6. CUSTOM SCI-FI VECTOR ICONS (64x64) =================
        public static void GenerateVectorIcons()
        {
            int s = 64;

            // 1. Lock Icon (Hexagonal Security Seal + Padlock in Emergency Red)
            Texture2D lockTex = CreateSmoothTexture(s, s);
            ClearTex(lockTex, new Color32(0, 0, 0, 0));
            DrawSmoothCircleOutline(lockTex, 32f, 32f, 28f, 2.0f, new Color32(0xFF, 0x40, 0x57, 0x66));
            DrawChamferedBox(lockTex, 18, 12, 28, 22, 4f, 4f, 4f, 4f, MetallicSlate, DeepNavy, EmergencyRed, 2.0f, false);
            // Shackle arc
            for (int a = 0; a <= 180; a += 4)
            {
                float rad = a * Mathf.Deg2Rad;
                float px = 32f + Mathf.Cos(rad) * 9f;
                float py = 36f + Mathf.Sin(rad) * 10f;
                FillSmoothCircle(lockTex, px, py, 1.8f, EmergencyRed);
            }
            FillSmoothCircle(lockTex, 32f, 23f, 3.2f, EmergencyRed);
            lockTex.Apply();
            SaveSmoothSprite(lockTex, "Assets/Art/UI/icon_lock.png", 100, Vector4.zero);

            // 2. Unlock Icon (Active Electric Cyan Security Seal)
            Texture2D unlockTex = CreateSmoothTexture(s, s);
            ClearTex(unlockTex, new Color32(0, 0, 0, 0));
            DrawSmoothCircleOutline(unlockTex, 32f, 32f, 28f, 2.0f, new Color32(0x00, 0xD9, 0xFF, 0x66));
            DrawChamferedBox(unlockTex, 18, 12, 28, 22, 4f, 4f, 4f, 4f, MetallicSlate, DeepNavy, ElectricCyan, 2.0f, false);
            for (int a = 25; a <= 180; a += 4)
            {
                float rad = a * Mathf.Deg2Rad;
                float px = 30f + Mathf.Cos(rad) * 9f;
                float py = 39f + Mathf.Sin(rad) * 10f;
                FillSmoothCircle(unlockTex, px, py, 1.8f, ElectricCyan);
            }
            FillSmoothCircle(unlockTex, 32f, 23f, 3.2f, ElectricCyan);
            unlockTex.Apply();
            SaveSmoothSprite(unlockTex, "Assets/Art/UI/icon_unlock.png", 100, Vector4.zero);

            // 3. Star Filled (Angular Sci-Fi Commendation Diamond Star)
            Texture2D starFull = CreateSmoothTexture(s, s);
            ClearTex(starFull, new Color32(0, 0, 0, 0));
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float dx = Mathf.Abs(x - 32f);
                    float dy = Mathf.Abs(y - 32f);
                    float d = Mathf.Pow(dx, 0.72f) + Mathf.Pow(dy, 0.72f);
                    if (d <= 6.2f)
                        BlendPixel(starFull, x, y, CoolWhite);
                    else if (d <= 8.8f)
                        BlendPixel(starFull, x, y, WarningOrange);
                    else if (d <= 11.2f)
                    {
                        Color glow = ElectricCyan;
                        glow.a = Mathf.Clamp01((11.2f - d) / 2.4f);
                        BlendPixel(starFull, x, y, glow);
                    }
                }
            }
            starFull.Apply();
            SaveSmoothSprite(starFull, "Assets/Art/UI/icon_star_filled.png", 100, Vector4.zero);

            // 4. Star Empty (Recessed Metallic Slate Diamond Slot)
            Texture2D starEmpty = CreateSmoothTexture(s, s);
            ClearTex(starEmpty, new Color32(0, 0, 0, 0));
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float dx = Mathf.Abs(x - 32f);
                    float dy = Mathf.Abs(y - 32f);
                    float d = Mathf.Pow(dx, 0.72f) + Mathf.Pow(dy, 0.72f);
                    if (d >= 7.2f && d <= 9.2f)
                        BlendPixel(starEmpty, x, y, new Color32(0x26, 0x39, 0x4A, 0xCC));
                }
            }
            starEmpty.Apply();
            SaveSmoothSprite(starEmpty, "Assets/Art/UI/icon_star_empty.png", 100, Vector4.zero);

            // 5. Gravity Direction Vector Arrow Icon (HUD Compass)
            Texture2D gravArrow = CreateSmoothTexture(s, s);
            ClearTex(gravArrow, new Color32(0, 0, 0, 0));
            DrawSmoothCircleOutline(gravArrow, 32f, 32f, 27f, 2.2f, new Color32(0x00, 0xD9, 0xFF, 0x88));
            // Downward default vector arrow (rotates 180 deg when inverted)
            DrawSmoothLine(gravArrow, 32f, 48f, 32f, 16f, 3.5f, CoolWhite);
            DrawSmoothLine(gravArrow, 18f, 28f, 32f, 14f, 3.8f, ElectricCyan);
            DrawSmoothLine(gravArrow, 46f, 28f, 32f, 14f, 3.8f, ElectricCyan);
            // Upper wing chevron
            DrawSmoothLine(gravArrow, 22f, 42f, 32f, 34f, 2.5f, EnergyViolet);
            DrawSmoothLine(gravArrow, 42f, 42f, 32f, 34f, 2.5f, EnergyViolet);
            gravArrow.Apply();
            SaveSmoothSprite(gravArrow, "Assets/Art/UI/icon_gravity_arrow.png", 100, Vector4.zero);

            // 6. Play / Launch Icon (Angular Dual Chevron)
            Texture2D playIcon = CreateSmoothTexture(s, s);
            ClearTex(playIcon, new Color32(0, 0, 0, 0));
            DrawSmoothLine(playIcon, 20f, 16f, 38f, 32f, 3.6f, ElectricCyan);
            DrawSmoothLine(playIcon, 38f, 32f, 20f, 48f, 3.6f, ElectricCyan);
            DrawSmoothLine(playIcon, 32f, 20f, 46f, 32f, 2.8f, CoolWhite);
            DrawSmoothLine(playIcon, 46f, 32f, 32f, 44f, 2.8f, CoolWhite);
            playIcon.Apply();
            SaveSmoothSprite(playIcon, "Assets/Art/UI/icon_play.png", 100, Vector4.zero);

            // 7. Sectors Grid Icon
            Texture2D secIcon = CreateSmoothTexture(s, s);
            ClearTex(secIcon, new Color32(0, 0, 0, 0));
            DrawChamferedBox(secIcon, 12, 34, 18, 18, 3f, 3f, 3f, 3f, ElectricCyan, ElectricCyan, CoolWhite, 1.5f, false);
            DrawChamferedBox(secIcon, 34, 34, 18, 18, 3f, 3f, 3f, 3f, MetallicSlate, MetallicSlate, ElectricCyan, 1.5f, false);
            DrawChamferedBox(secIcon, 12, 12, 18, 18, 3f, 3f, 3f, 3f, MetallicSlate, MetallicSlate, ElectricCyan, 1.5f, false);
            DrawChamferedBox(secIcon, 34, 12, 18, 18, 3f, 3f, 3f, 3f, EnergyViolet, EnergyViolet, ElectricCyan, 1.5f, false);
            secIcon.Apply();
            SaveSmoothSprite(secIcon, "Assets/Art/UI/icon_sectors.png", 100, Vector4.zero);

            // 8. Settings Sliders Icon
            Texture2D setIcon = CreateSmoothTexture(s, s);
            ClearTex(setIcon, new Color32(0, 0, 0, 0));
            for (int i = 0; i < 3; i++)
            {
                float ry = 18f + i * 14f;
                DrawSmoothLine(setIcon, 14f, ry, 50f, ry, 2.5f, MetallicSlate);
                float kx = (i == 0) ? 38f : (i == 1) ? 24f : 42f;
                FillSmoothCircle(setIcon, kx, ry, 4.5f, ElectricCyan);
            }
            setIcon.Apply();
            SaveSmoothSprite(setIcon, "Assets/Art/UI/icon_settings.png", 100, Vector4.zero);

            // 9. Credits / Terminal Icon
            Texture2D credIcon = CreateSmoothTexture(s, s);
            ClearTex(credIcon, new Color32(0, 0, 0, 0));
            DrawSmoothCircleOutline(credIcon, 32f, 32f, 20f, 2.5f, EnergyViolet);
            FillSmoothCircle(credIcon, 32f, 40f, 2.8f, CoolWhite);
            FillSmoothRect(credIcon, 30, 21, 4, 14, ElectricCyan);
            credIcon.Apply();
            SaveSmoothSprite(credIcon, "Assets/Art/UI/icon_credits.png", 100, Vector4.zero);

            // 10. Quit / Power Standby Icon
            Texture2D quitIcon = CreateSmoothTexture(s, s);
            ClearTex(quitIcon, new Color32(0, 0, 0, 0));
            DrawSmoothCircleOutline(quitIcon, 32f, 30f, 18f, 2.8f, EmergencyRed);
            FillSmoothRect(quitIcon, 26, 40, 12, 12, new Color32(0, 0, 0, 0));
            DrawSmoothLine(quitIcon, 32f, 30f, 32f, 50f, 3.2f, CoolWhite);
            quitIcon.Apply();
            SaveSmoothSprite(quitIcon, "Assets/Art/UI/icon_quit.png", 100, Vector4.zero);
        }

        // ================= ANTI-ALIASED VECTOR DRAWING HELPERS =================
        private static Texture2D CreateSmoothTexture(int w, int h)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;
            return tex;
        }

        private static void ClearTex(Texture2D tex, Color32 col)
        {
            Color32[] pixels = new Color32[tex.width * tex.height];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = col;
            tex.SetPixels32(pixels);
        }

        private static void FillGradient(Texture2D tex, Color32 bottomCol, Color32 topCol)
        {
            int w = tex.width, h = tex.height;
            for (int y = 0; y < h; y++)
            {
                Color c = Color.Lerp(bottomCol, topCol, (float)y / (h - 1));
                for (int x = 0; x < w; x++)
                {
                    tex.SetPixel(x, y, c);
                }
            }
        }

        private static void DrawPerspectiveGrid(Texture2D tex, Color gridCol, int step)
        {
            int w = tex.width, h = tex.height;
            for (int x = 0; x < w; x += step)
            {
                for (int y = 0; y < h; y++) BlendPixel(tex, x, y, gridCol);
            }
            for (int y = 0; y < h; y += step)
            {
                for (int x = 0; x < w; x++) BlendPixel(tex, x, y, gridCol);
            }
        }

        private static void DrawThumbnailVignette(Texture2D tex, Color accentCol)
        {
            int w = tex.width, h = tex.height;
            // Subtle inner framing border
            for (int x = 0; x < w; x++)
            {
                BlendPixel(tex, x, 0, accentCol);
                BlendPixel(tex, x, h - 1, accentCol);
            }
            for (int y = 0; y < h; y++)
            {
                BlendPixel(tex, 0, y, accentCol);
                BlendPixel(tex, w - 1, y, accentCol);
            }
        }

        private static void DrawChamferedBox(Texture2D tex, int x0, int y0, int bw, int bh,
            float chamferTL, float chamferTR, float chamferBR, float chamferBL,
            Color topFill, Color botFill, Color borderCol, float borderWidth, bool scanlines)
        {
            int x1 = x0 + bw;
            int y1 = y0 + bh;

            for (int y = y0; y < y1; y++)
            {
                float v = (float)(y - y0) / Mathf.Max(1, bh - 1);
                Color baseFill = Color.Lerp(botFill, topFill, v);
                if (scanlines && (y % 4 == 0))
                {
                    baseFill = Color.Lerp(baseFill, DeepNavy, 0.14f);
                }

                for (int x = x0; x < x1; x++)
                {
                    float dLeft = x - x0;
                    float dRight = (x1 - 1) - x;
                    float dBot = y - y0;
                    float dTop = (y1 - 1) - y;

                    // 45-degree corner chamfer signed distances
                    float dTL = (dLeft + dTop - chamferTL) * 0.7071f;
                    float dTR = (dRight + dTop - chamferTR) * 0.7071f;
                    float dBR = (dRight + dBot - chamferBR) * 0.7071f;
                    float dBL = (dLeft + dBot - chamferBL) * 0.7071f;

                    float minEdge = Mathf.Min(Mathf.Min(dLeft, dRight), Mathf.Min(dBot, dTop));
                    float minCorner = Mathf.Min(Mathf.Min(dTL, dTR), Mathf.Min(dBR, dBL));
                    float distInside = Mathf.Min(minEdge, minCorner);

                    if (distInside >= -0.5f)
                    {
                        float outerAlpha = Mathf.Clamp01(distInside + 0.5f);
                        float borderFactor = 1f - Mathf.Clamp01(distInside - borderWidth + 0.5f);
                        Color finalCol = Color.Lerp(baseFill, borderCol, borderFactor);
                        finalCol.a *= outerAlpha;
                        BlendPixel(tex, x, y, finalCol);
                    }
                }
            }
        }

        private static void FillSmoothRect(Texture2D tex, int rx, int ry, int rw, int rh, Color col)
        {
            int xMax = Mathf.Min(tex.width, rx + rw);
            int yMax = Mathf.Min(tex.height, ry + rh);
            for (int y = Mathf.Max(0, ry); y < yMax; y++)
            {
                for (int x = Mathf.Max(0, rx); x < xMax; x++)
                {
                    BlendPixel(tex, x, y, col);
                }
            }
        }

        private static void FillSmoothCircle(Texture2D tex, float cx, float cy, float radius, Color col)
        {
            int x0 = Mathf.Max(0, Mathf.FloorToInt(cx - radius - 1));
            int x1 = Mathf.Min(tex.width - 1, Mathf.CeilToInt(cx + radius + 1));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(cy - radius - 1));
            int y1 = Mathf.Min(tex.height - 1, Mathf.CeilToInt(cy + radius + 1));

            for (int y = y0; y <= y1; y++)
            {
                for (int x = x0; x <= x1; x++)
                {
                    float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
                    float aa = Mathf.Clamp01(radius + 0.5f - d);
                    if (aa > 0f)
                    {
                        Color c = col;
                        c.a *= aa;
                        BlendPixel(tex, x, y, c);
                    }
                }
            }
        }

        private static void DrawSmoothCircleOutline(Texture2D tex, float cx, float cy, float radius, float thickness, Color col)
        {
            float halfT = thickness * 0.5f;
            int x0 = Mathf.Max(0, Mathf.FloorToInt(cx - radius - halfT - 1));
            int x1 = Mathf.Min(tex.width - 1, Mathf.CeilToInt(cx + radius + halfT + 1));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(cy - radius - halfT - 1));
            int y1 = Mathf.Min(tex.height - 1, Mathf.CeilToInt(cy + radius + halfT + 1));

            for (int y = y0; y <= y1; y++)
            {
                for (int x = x0; x <= x1; x++)
                {
                    float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
                    float ringDist = Mathf.Abs(d - radius);
                    float aa = Mathf.Clamp01(halfT + 0.5f - ringDist);
                    if (aa > 0f)
                    {
                        Color c = col;
                        c.a *= aa;
                        BlendPixel(tex, x, y, c);
                    }
                }
            }
        }

        private static void DrawSmoothLine(Texture2D tex, float x0, float y0, float x1, float y1, float thickness, Color col)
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

            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    Vector2 p = new Vector2(x, y);
                    float t = abLenSq > 0.0001f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / abLenSq) : 0f;
                    Vector2 closest = a + t * ab;
                    float dist = Vector2.Distance(p, closest);
                    float aa = Mathf.Clamp01(halfT + 0.5f - dist);
                    if (aa > 0f)
                    {
                        Color c = col;
                        c.a *= aa;
                        BlendPixel(tex, x, y, c);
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

        private static void SaveSmoothSprite(Texture2D tex, string path, int ppu, Vector4 border)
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
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.alphaIsTransparency = true;
                importer.SaveAndReimport();
            }
        }
    }
}
#endif

