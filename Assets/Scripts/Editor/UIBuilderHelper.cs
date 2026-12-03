#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEditor;
using GravitySwitch.UI;

namespace GravitySwitch.EditorTools
{
    /// <summary>
    /// Utility class for generating responsive Futuristic Spacecraft uGUI components,
    /// angular panels, icon buttons, mission cards, sliders, dropdowns, keycaps, and canvas hierarchies.
    /// </summary>
    public static class UIBuilderHelper
    {
        private static Font defaultFont;

        // Master Sci-Fi Cyan & Crimson Red Accent Color Palette (Reference Image 1 & 2)
        public static readonly Color32 BackgroundColor = new Color32(0x06, 0x0B, 0x16, 0xFF); // #060B16 (Deep Space Navy)
        public static readonly Color32 PanelColor      = new Color32(0x0D, 0x18, 0x2E, 0xFF); // #0D182E (Capsule/Panel Navy)
        public static readonly Color32 ElevatedColor   = new Color32(0x14, 0x26, 0x44, 0xFF); // #142644 (Elevated Indigo)
        public static readonly Color32 BorderColor     = new Color32(0x1E, 0x3F, 0x66, 0xFF); // #1E3F66 (Tech Frame Border)
        public static readonly Color32 PrimaryAccent   = new Color32(0x00, 0xE5, 0xFF, 0xFF); // #00E5FF (Electric Cyan)
        public static readonly Color32 PrimaryText     = new Color32(0xF0, 0xF8, 0xFF, 0xFF); // #F0F8FF (Ice White)
        public static readonly Color32 SecondaryText   = new Color32(0x7A, 0x94, 0xB0, 0xFF); // #7A94B0 (Muted Steel)
        public static readonly Color32 SuccessColor    = new Color32(0x00, 0xE5, 0xFF, 0xFF); // #00E5FF (Cyan Accent)
        public static readonly Color32 WarningColor    = new Color32(0xFF, 0x2A, 0x4B, 0xFF); // #FF2A4B (Crimson Red Accent)
        public static readonly Color32 DangerColor     = new Color32(0xFF, 0x2A, 0x4B, 0xFF); // #FF2A4B (Crimson Red Accent)

        // Backwards compatibility aliases
        public static readonly Color32 DeepNavy      = BackgroundColor;
        public static readonly Color32 MetallicSlate = PanelColor;
        public static readonly Color32 ElectricCyan  = PrimaryAccent;
        public static readonly Color32 CoolWhite     = PrimaryText;
        public static readonly Color32 WarningOrange = WarningColor;
        public static readonly Color32 EmergencyRed  = DangerColor;
        public static readonly Color32 EnergyViolet  = PrimaryAccent;

        public static Font GetDefaultFont()
        {
            if (defaultFont == null)
            {
                defaultFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                if (defaultFont == null)
                {
                    defaultFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
                }
            }
            return defaultFont;
        }

        public static GameObject CreateCanvasRoot(string name)
        {
            GameObject canvasGo = new GameObject(name);
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 50;

            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            canvasGo.AddComponent<GraphicRaycaster>();
            return canvasGo;
        }

        public static void EnsureEventSystem()
        {
            if (Object.FindFirstObjectByType<EventSystem>() == null)
            {
                GameObject esGo = new GameObject("EventSystem");
                esGo.AddComponent<EventSystem>();
                esGo.AddComponent<InputSystemUIInputModule>();
            }
        }

        public static GameObject CreatePanel(GameObject parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax, Color color, Sprite sprite = null)
        {
            GameObject panelGo = new GameObject(name);
            panelGo.transform.SetParent(parent.transform, false);

            RectTransform rt = panelGo.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;

            Image img = panelGo.AddComponent<Image>();
            img.color = color;
            img.raycastTarget = false;
            if (sprite != null)
            {
                img.sprite = sprite;
                img.type = Image.Type.Sliced;
            }
            return panelGo;
        }

        public static Image CreateImage(GameObject parent, string name, Sprite sprite, Color color, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 sizeDelta, bool sliced = false)
        {
            GameObject imgGo = new GameObject(name);
            imgGo.transform.SetParent(parent.transform, false);

            RectTransform rt = imgGo.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = sizeDelta;

            Image img = imgGo.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.raycastTarget = false;
            if (sliced && sprite != null)
            {
                img.type = Image.Type.Sliced;
            }
            return img;
        }

        public static Text CreateText(GameObject parent, string name, string content, int fontSize, TextAnchor alignment, Color color, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 sizeDelta)
        {
            GameObject textGo = new GameObject(name);
            textGo.transform.SetParent(parent.transform, false);

            RectTransform rt = textGo.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = sizeDelta;

            Text txt = textGo.AddComponent<Text>();
            txt.font = GetDefaultFont();
            txt.text = content;
            txt.fontSize = fontSize;
            txt.alignment = alignment;
            txt.color = color;
            txt.raycastTarget = false;
            txt.supportRichText = true;
            return txt;
        }

        public static Button CreateStyledButton(GameObject parent, string name, string label, Vector2 anchoredPos, Vector2 sizeDelta, Color normalColor, Color textColor, Sprite normalSprite = null, Sprite iconSprite = null, Vector2 hoverSlide = default, int fontSize = 22)
        {
            if (normalSprite == null)
            {
                normalSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/btn_scifi_normal.png");
            }
            Sprite glowSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/btn_scifi_glow.png");
            Sprite pressSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/btn_scifi_pressed.png");

            GameObject btnGo = new GameObject(name);
            btnGo.transform.SetParent(parent.transform, false);

            RectTransform rt = btnGo.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = sizeDelta;

            Image img = btnGo.AddComponent<Image>();
            img.color = Color.white;
            if (normalSprite != null)
            {
                img.sprite = normalSprite;
                img.type = Image.Type.Sliced;
            }
            else
            {
                img.color = normalColor;
            }

            Button btn = btnGo.AddComponent<Button>();
            if (normalSprite != null && glowSprite != null && pressSprite != null)
            {
                btn.transition = Selectable.Transition.SpriteSwap;
                SpriteState st = new SpriteState
                {
                    highlightedSprite = glowSprite,
                    pressedSprite = pressSprite,
                    selectedSprite = glowSprite
                };
                btn.spriteState = st;
            }
            else
            {
                ColorBlock colors = btn.colors;
                colors.normalColor = normalColor;
                colors.highlightedColor = ElectricCyan;
                colors.pressedColor = EmergencyRed;
                colors.selectedColor = ElectricCyan;
                btn.colors = colors;
            }

            bool isRedButton = (textColor.r > 0.8f && textColor.g < 0.4f);
            Color32 primaryPipCol = isRedButton ? DangerColor : PrimaryAccent;
            Color32 secondaryPipCol = isRedButton ? PrimaryAccent : DangerColor;

            // Left power accent bar
            GameObject accentGo = new GameObject("AccentBar");
            accentGo.transform.SetParent(btnGo.transform, false);
            RectTransform accentRt = accentGo.AddComponent<RectTransform>();
            accentRt.anchorMin = new Vector2(0f, 0.22f);
            accentRt.anchorMax = new Vector2(0f, 0.78f);
            accentRt.anchoredPosition = new Vector2(10f, 0f);
            accentRt.sizeDelta = new Vector2(4f, 0f);
            Image accentImg = accentGo.AddComponent<Image>();
            accentImg.color = primaryPipCol;
            accentImg.raycastTarget = false;

            // Optional Vector Icon on Left + 3 Tech Square Pips (▪ ▪ ▪) from Reference Image 2
            Image iconImg = null;
            if (iconSprite != null)
            {
                GameObject iconGo = new GameObject("Icon");
                iconGo.transform.SetParent(btnGo.transform, false);
                RectTransform iconRt = iconGo.AddComponent<RectTransform>();
                iconRt.anchorMin = new Vector2(0f, 0.5f);
                iconRt.anchorMax = new Vector2(0f, 0.5f);
                iconRt.anchoredPosition = new Vector2(42f, 0f);
                iconRt.sizeDelta = new Vector2(30f, 30f);
                iconImg = iconGo.AddComponent<Image>();
                iconImg.sprite = iconSprite;
                iconImg.color = primaryPipCol;
                iconImg.raycastTarget = false;

                // 3 Small Tech Square Indicator Pips (▪ ▪ ▪) like Reference Image 2
                for (int p = 0; p < 3; p++)
                {
                    GameObject pipGo = new GameObject($"TechPip_{p + 1}");
                    pipGo.transform.SetParent(btnGo.transform, false);
                    RectTransform pipRt = pipGo.AddComponent<RectTransform>();
                    pipRt.anchorMin = new Vector2(0f, 0.5f);
                    pipRt.anchorMax = new Vector2(0f, 0.5f);
                    pipRt.anchoredPosition = new Vector2(82f + p * 14f, 0f);
                    pipRt.sizeDelta = new Vector2(7f, 7f);
                    Image pipImg = pipGo.AddComponent<Image>();
                    pipImg.color = (p == 2) ? secondaryPipCol : new Color32(primaryPipCol.r, primaryPipCol.g, primaryPipCol.b, (byte)(p == 0 ? 240 : 170));
                    pipImg.raycastTarget = false;
                }
            }

            // Clean Single Uppercase Label (No subtitles!)
            GameObject labelGo = new GameObject("Text");
            labelGo.transform.SetParent(btnGo.transform, false);
            RectTransform labelRt = labelGo.AddComponent<RectTransform>();
            labelRt.anchorMin = Vector2.zero;
            labelRt.anchorMax = Vector2.one;
            labelRt.offsetMin = new Vector2(iconSprite != null ? 124f : 18f, 0f);
            labelRt.offsetMax = new Vector2(-24f, 0f);

            Text labelTxt = labelGo.AddComponent<Text>();
            labelTxt.font = GetDefaultFont();
            labelTxt.text = label.ToUpperInvariant();
            labelTxt.fontSize = fontSize;
            labelTxt.fontStyle = FontStyle.Bold;
            labelTxt.alignment = TextAnchor.MiddleCenter;
            labelTxt.color = textColor;
            labelTxt.raycastTarget = false;

            // Interactive feedback
            UIButtonFeedback feedback = btnGo.AddComponent<UIButtonFeedback>();
            feedback.SetBorderGraphic(img, accentImg, iconImg, hoverSlide);

            return btn;
        }

        /// <summary>
        /// Creates the geometric rotated 45-degree Diamond Collage Cluster inspired by Reference Image 1,
        /// with Electric Cyan (#00E5FF) and Crimson Red (#FF2A4B) accents.
        /// </summary>
        public static GameObject CreateDiamondCluster(GameObject parent, string name, Vector2 anchoredPos, Sprite centerArtSprite = null)
        {
            GameObject clusterRoot = new GameObject(name);
            clusterRoot.transform.SetParent(parent.transform, false);
            RectTransform rootRt = clusterRoot.AddComponent<RectTransform>();
            rootRt.anchorMin = new Vector2(0.5f, 0.5f);
            rootRt.anchorMax = new Vector2(0.5f, 0.5f);
            rootRt.anchoredPosition = anchoredPos;
            rootRt.sizeDelta = new Vector2(520f, 380f);

            // 1. Main Central Diamond (210x210 rotated 45 deg)
            GameObject mainBorder = CreateRotatedDiamond(clusterRoot, "MainDiamond_Border", new Vector2(40f, 0f), 216f, PrimaryAccent);
            GameObject mainInner = CreateRotatedDiamond(clusterRoot, "MainDiamond_Fill", new Vector2(40f, 0f), 206f, new Color32(0x0B, 0x1D, 0x36, 0xEE));
            if (centerArtSprite != null)
            {
                Image artImg = mainInner.GetComponent<Image>();
                artImg.sprite = centerArtSprite;
                artImg.color = new Color32(0xCC, 0xF2, 0xFF, 0xEE);
            }

            // 2. Left Overlapping Diamond (124x124 rotated 45 deg) with Cyan/Navy fill
            CreateRotatedDiamond(clusterRoot, "LeftDiamond_Border", new Vector2(-95f, 18f), 128f, PrimaryAccent);
            CreateRotatedDiamond(clusterRoot, "LeftDiamond_Fill", new Vector2(-95f, 18f), 120f, new Color32(0x12, 0x38, 0x5C, 0xDD));

            // 3. Top-Right Accent Diamond (74x74 rotated 45 deg) with Crimson Red border
            CreateRotatedDiamond(clusterRoot, "TopRightDiamond_Border", new Vector2(148f, 78f), 76f, DangerColor);
            CreateRotatedDiamond(clusterRoot, "TopRightDiamond_Fill", new Vector2(148f, 78f), 70f, new Color32(0x2A, 0x10, 0x24, 0xDD));

            // 4. Bottom-Left & Bottom-Right Medium Diamonds
            CreateRotatedDiamond(clusterRoot, "BotLeftDiamond", new Vector2(-78f, -76f), 46f, new Color32(0x00, 0xE5, 0xFF, 0x88));
            CreateRotatedDiamond(clusterRoot, "BotRightDiamond", new Vector2(146f, -64f), 52f, new Color32(0xFF, 0x2A, 0x4B, 0x99));
            CreateRotatedDiamond(clusterRoot, "TopMidDiamond", new Vector2(-32f, 76f), 36f, new Color32(0xF0, 0xF8, 0xFF, 0xCC));

            // 5. Trailing Satellite Micro-Diamonds on Left & Right (Reference Image 1)
            CreateRotatedDiamond(clusterRoot, "Sat_1", new Vector2(-185f, 26f), 34f, new Color32(0xF0, 0xF8, 0xFF, 0xCC));
            CreateRotatedDiamond(clusterRoot, "Sat_2", new Vector2(-192f, -12f), 20f, PrimaryAccent);
            CreateRotatedDiamond(clusterRoot, "Sat_3", new Vector2(-248f, 82f), 20f, DangerColor);
            CreateRotatedDiamond(clusterRoot, "Sat_4", new Vector2(-298f, 64f), 22f, new Color32(0xF0, 0xF8, 0xFF, 0xAA));
            CreateRotatedDiamond(clusterRoot, "Sat_5", new Vector2(195f, -72f), 24f, PrimaryAccent);

            return clusterRoot;
        }

        private static GameObject CreateRotatedDiamond(GameObject parent, string name, Vector2 pos, float size, Color color)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(size, size);
            rt.localRotation = Quaternion.Euler(0f, 0f, 45f);

            Image img = go.AddComponent<Image>();
            img.color = color;
            img.raycastTarget = false;
            return go;
        }

        public static GameObject CreateKeycapHint(GameObject parent, string name, string keyLabel, string actionLabel, Vector2 anchoredPos, float keyWidth = 54f, float totalWidth = 175f)
        {
            GameObject rootGo = new GameObject(name);
            rootGo.transform.SetParent(parent.transform, false);
            RectTransform rootRt = rootGo.AddComponent<RectTransform>();
            rootRt.anchorMin = new Vector2(0.5f, 0.5f);
            rootRt.anchorMax = new Vector2(0.5f, 0.5f);
            rootRt.anchoredPosition = anchoredPos;
            rootRt.sizeDelta = new Vector2(totalWidth, 30f);

            // Keycap Box
            Sprite btnSp = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/btn_scifi_normal.png");
            GameObject keyBox = CreatePanel(rootGo, "KeyBox", new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, Vector2.zero, Color.white, btnSp);
            RectTransform keyRt = keyBox.GetComponent<RectTransform>();
            keyRt.anchoredPosition = new Vector2(keyWidth * 0.5f, 0f);
            keyRt.sizeDelta = new Vector2(keyWidth, 26f);

            Text kTxt = CreateText(keyBox, "KeyText", keyLabel, 13, TextAnchor.MiddleCenter, ElectricCyan, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            kTxt.fontStyle = FontStyle.Bold;

            // Action Label
            Text aTxt = CreateText(rootGo, "ActionText", actionLabel, 13, TextAnchor.MiddleLeft, CoolWhite, new Vector2(0f, 0f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero);
            aTxt.rectTransform.offsetMin = new Vector2(keyWidth + 8f, 0f);
            aTxt.rectTransform.offsetMax = Vector2.zero;
            aTxt.fontStyle = FontStyle.Bold;

            return rootGo;
        }

        public static Slider CreateStyledSlider(GameObject parent, string name, string labelText, float initialValue, Vector2 anchoredPos, Vector2 sizeDelta, out Text valueDisplay)
        {
            GameObject rootGo = new GameObject(name);
            rootGo.transform.SetParent(parent.transform, false);

            RectTransform rootRt = rootGo.AddComponent<RectTransform>();
            rootRt.anchorMin = new Vector2(0.5f, 0.5f);
            rootRt.anchorMax = new Vector2(0.5f, 0.5f);
            rootRt.anchoredPosition = anchoredPos;
            rootRt.sizeDelta = sizeDelta;

            // Subtle Row Backing Plate
            CreatePanel(rootGo, "RowPlate", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color32(0x11, 0x1D, 0x2B, 0xAA));
            CreatePanel(rootGo, "LeftTick", new Vector2(0f, 0.15f), new Vector2(0f, 0.85f), Vector2.zero, new Vector2(3f, 0f), ElectricCyan);

            // Label on the left
            Text lbl = CreateText(rootGo, "Label", labelText, 18, TextAnchor.MiddleLeft, CoolWhite, new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(125f, 0f), new Vector2(220f, sizeDelta.y));
            lbl.fontStyle = FontStyle.Bold;

            // Percentage value on the right
            valueDisplay = CreateText(rootGo, "ValueText", $"{Mathf.RoundToInt(initialValue * 100f)}%", 18, TextAnchor.MiddleRight, ElectricCyan, new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(-45f, 0f), new Vector2(80f, sizeDelta.y));
            valueDisplay.fontStyle = FontStyle.Bold;

            // Slider track container
            GameObject sliderGo = new GameObject("Slider");
            sliderGo.transform.SetParent(rootGo.transform, false);
            RectTransform sliderRt = sliderGo.AddComponent<RectTransform>();
            sliderRt.anchorMin = new Vector2(0.38f, 0.32f);
            sliderRt.anchorMax = new Vector2(0.84f, 0.68f);
            sliderRt.offsetMin = Vector2.zero;
            sliderRt.offsetMax = Vector2.zero;

            Slider slider = sliderGo.AddComponent<Slider>();
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = initialValue;

            // Background Track
            GameObject bgGo = new GameObject("Background");
            bgGo.transform.SetParent(sliderGo.transform, false);
            RectTransform bgRt = bgGo.AddComponent<RectTransform>();
            bgRt.anchorMin = Vector2.zero;
            bgRt.anchorMax = Vector2.one;
            bgRt.offsetMin = Vector2.zero;
            bgRt.offsetMax = Vector2.zero;
            Image bgImg = bgGo.AddComponent<Image>();
            bgImg.color = DeepNavy;

            // Fill Area
            GameObject fillAreaGo = new GameObject("Fill Area");
            fillAreaGo.transform.SetParent(sliderGo.transform, false);
            RectTransform fillAreaRt = fillAreaGo.AddComponent<RectTransform>();
            fillAreaRt.anchorMin = Vector2.zero;
            fillAreaRt.anchorMax = Vector2.one;
            fillAreaRt.offsetMin = new Vector2(2f, 2f);
            fillAreaRt.offsetMax = new Vector2(-2f, -2f);

            GameObject fillGo = new GameObject("Fill");
            fillGo.transform.SetParent(fillAreaGo.transform, false);
            RectTransform fillRt = fillGo.AddComponent<RectTransform>();
            fillRt.sizeDelta = Vector2.zero;
            Image fillImg = fillGo.AddComponent<Image>();
            fillImg.color = ElectricCyan;
            slider.fillRect = fillRt;

            // Handle Slide Area
            GameObject handleAreaGo = new GameObject("Handle Slide Area");
            handleAreaGo.transform.SetParent(sliderGo.transform, false);
            RectTransform handleAreaRt = handleAreaGo.AddComponent<RectTransform>();
            handleAreaRt.anchorMin = Vector2.zero;
            handleAreaRt.anchorMax = Vector2.one;
            handleAreaRt.offsetMin = Vector2.zero;
            handleAreaRt.offsetMax = Vector2.zero;

            GameObject handleGo = new GameObject("Handle");
            handleGo.transform.SetParent(handleAreaGo.transform, false);
            RectTransform handleRt = handleGo.AddComponent<RectTransform>();
            handleRt.sizeDelta = new Vector2(16f, 28f);
            Image handleImg = handleGo.AddComponent<Image>();
            handleImg.color = CoolWhite;
            slider.handleRect = handleRt;
            slider.targetGraphic = handleImg;

            return slider;
        }

        public static Toggle CreateStyledToggle(GameObject parent, string name, string labelText, bool initialValue, Vector2 anchoredPos, Vector2 sizeDelta)
        {
            GameObject rootGo = new GameObject(name);
            rootGo.transform.SetParent(parent.transform, false);

            RectTransform rootRt = rootGo.AddComponent<RectTransform>();
            rootRt.anchorMin = new Vector2(0.5f, 0.5f);
            rootRt.anchorMax = new Vector2(0.5f, 0.5f);
            rootRt.anchoredPosition = anchoredPos;
            rootRt.sizeDelta = sizeDelta;

            CreatePanel(rootGo, "RowPlate", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color32(0x11, 0x1D, 0x2B, 0xAA));
            CreatePanel(rootGo, "LeftTick", new Vector2(0f, 0.15f), new Vector2(0f, 0.85f), Vector2.zero, new Vector2(3f, 0f), EnergyViolet);

            Toggle toggle = rootGo.AddComponent<Toggle>();
            toggle.isOn = initialValue;

            // Label
            Text lbl = CreateText(rootGo, "Label", labelText, 18, TextAnchor.MiddleLeft, CoolWhite, new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(125f, 0f), new Vector2(220f, sizeDelta.y));
            lbl.fontStyle = FontStyle.Bold;

            // Background box
            GameObject bgGo = new GameObject("Background");
            bgGo.transform.SetParent(rootGo.transform, false);
            RectTransform bgRt = bgGo.AddComponent<RectTransform>();
            bgRt.anchorMin = new Vector2(0.61f, 0.5f);
            bgRt.anchorMax = new Vector2(0.61f, 0.5f);
            bgRt.anchoredPosition = Vector2.zero;
            bgRt.sizeDelta = new Vector2(68f, 30f);
            Image bgImg = bgGo.AddComponent<Image>();
            bgImg.color = MetallicSlate;

            // Checkmark (Active indicator pill)
            GameObject checkGo = new GameObject("Checkmark");
            checkGo.transform.SetParent(bgGo.transform, false);
            RectTransform checkRt = checkGo.AddComponent<RectTransform>();
            checkRt.anchorMin = Vector2.zero;
            checkRt.anchorMax = Vector2.one;
            checkRt.offsetMin = new Vector2(4f, 4f);
            checkRt.offsetMax = new Vector2(-4f, -4f);
            Image checkImg = checkGo.AddComponent<Image>();
            checkImg.color = ElectricCyan;

            Text activeLbl = CreateText(checkGo, "OnText", "ACTIVE", 11, TextAnchor.MiddleCenter, DeepNavy, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            activeLbl.fontStyle = FontStyle.Bold;

            toggle.targetGraphic = bgImg;
            toggle.graphic = checkImg;

            return toggle;
        }

        public static Dropdown CreateStyledDropdown(GameObject parent, string name, string labelText, Vector2 anchoredPos, Vector2 sizeDelta)
        {
            GameObject rootGo = new GameObject(name);
            rootGo.transform.SetParent(parent.transform, false);

            RectTransform rootRt = rootGo.AddComponent<RectTransform>();
            rootRt.anchorMin = new Vector2(0.5f, 0.5f);
            rootRt.anchorMax = new Vector2(0.5f, 0.5f);
            rootRt.anchoredPosition = anchoredPos;
            rootRt.sizeDelta = sizeDelta;

            CreatePanel(rootGo, "RowPlate", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color32(0x11, 0x1D, 0x2B, 0xAA));
            CreatePanel(rootGo, "LeftTick", new Vector2(0f, 0.15f), new Vector2(0f, 0.85f), Vector2.zero, new Vector2(3f, 0f), WarningOrange);

            // Label
            Text lbl = CreateText(rootGo, "Label", labelText, 18, TextAnchor.MiddleLeft, CoolWhite, new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(125f, 0f), new Vector2(220f, sizeDelta.y));
            lbl.fontStyle = FontStyle.Bold;

            // Dropdown main box
            GameObject ddGo = new GameObject("Dropdown");
            ddGo.transform.SetParent(rootGo.transform, false);
            RectTransform ddRt = ddGo.AddComponent<RectTransform>();
            ddRt.anchorMin = new Vector2(0.38f, 0.5f);
            ddRt.anchorMax = new Vector2(0.95f, 0.5f);
            ddRt.anchoredPosition = Vector2.zero;
            ddRt.sizeDelta = new Vector2(0f, 36f);

            Image ddImg = ddGo.AddComponent<Image>();
            ddImg.color = MetallicSlate;

            Dropdown dropdown = ddGo.AddComponent<Dropdown>();
            dropdown.targetGraphic = ddImg;

            // Label of dropdown
            GameObject ddLabelGo = new GameObject("Label");
            ddLabelGo.transform.SetParent(ddGo.transform, false);
            RectTransform ddLabelRt = ddLabelGo.AddComponent<RectTransform>();
            ddLabelRt.anchorMin = Vector2.zero;
            ddLabelRt.anchorMax = Vector2.one;
            ddLabelRt.offsetMin = new Vector2(14f, 2f);
            ddLabelRt.offsetMax = new Vector2(-30f, -2f);

            Text ddLabel = ddLabelGo.AddComponent<Text>();
            ddLabel.font = GetDefaultFont();
            ddLabel.fontSize = 16;
            ddLabel.fontStyle = FontStyle.Bold;
            ddLabel.alignment = TextAnchor.MiddleLeft;
            ddLabel.color = CoolWhite;
            dropdown.captionText = ddLabel;

            // Arrow
            CreateText(ddGo, "Arrow", "▼", 13, TextAnchor.MiddleCenter, ElectricCyan, new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(-15f, 0f), new Vector2(25f, 36f));

            // Template container
            GameObject templateGo = new GameObject("Template");
            templateGo.transform.SetParent(ddGo.transform, false);
            RectTransform templateRt = templateGo.AddComponent<RectTransform>();
            templateRt.anchorMin = new Vector2(0f, 0f);
            templateRt.anchorMax = new Vector2(1f, 0f);
            templateRt.pivot = new Vector2(0.5f, 1f);
            templateRt.anchoredPosition = Vector2.zero;
            templateRt.sizeDelta = new Vector2(0f, 150f);

            Image templateImg = templateGo.AddComponent<Image>();
            templateImg.color = DeepNavy;

            ScrollRect scrollRect = templateGo.AddComponent<ScrollRect>();
            scrollRect.horizontal = false;
            scrollRect.movementType = ScrollRect.MovementType.Clamped;

            // Viewport
            GameObject viewportGo = new GameObject("Viewport");
            viewportGo.transform.SetParent(templateGo.transform, false);
            RectTransform viewportRt = viewportGo.AddComponent<RectTransform>();
            viewportRt.anchorMin = Vector2.zero;
            viewportRt.anchorMax = Vector2.one;
            viewportRt.sizeDelta = Vector2.zero;
            viewportGo.AddComponent<Mask>().showMaskGraphic = false;
            viewportGo.AddComponent<Image>().color = Color.white;
            scrollRect.viewport = viewportRt;

            // Content
            GameObject contentGo = new GameObject("Content");
            contentGo.transform.SetParent(viewportGo.transform, false);
            RectTransform contentRt = contentGo.AddComponent<RectTransform>();
            contentRt.anchorMin = new Vector2(0f, 1f);
            contentRt.anchorMax = new Vector2(1f, 1f);
            contentRt.pivot = new Vector2(0.5f, 1f);
            contentRt.sizeDelta = new Vector2(0f, 36f);
            scrollRect.content = contentRt;

            // Item template
            GameObject itemGo = new GameObject("Item");
            itemGo.transform.SetParent(contentRt.transform, false);
            RectTransform itemRt = itemGo.AddComponent<RectTransform>();
            itemRt.anchorMin = new Vector2(0f, 0.5f);
            itemRt.anchorMax = new Vector2(1f, 0.5f);
            itemRt.sizeDelta = new Vector2(0f, 34f);

            Toggle itemToggle = itemGo.AddComponent<Toggle>();

            GameObject itemBg = new GameObject("Item Background");
            itemBg.transform.SetParent(itemGo.transform, false);
            RectTransform itemBgRt = itemBg.AddComponent<RectTransform>();
            itemBgRt.anchorMin = Vector2.zero;
            itemBgRt.anchorMax = Vector2.one;
            itemBgRt.sizeDelta = Vector2.zero;
            Image itemBgImg = itemBg.AddComponent<Image>();
            itemBgImg.color = MetallicSlate;
            itemToggle.targetGraphic = itemBgImg;

            GameObject itemLabelGo = new GameObject("Item Label");
            itemLabelGo.transform.SetParent(itemGo.transform, false);
            RectTransform itemLabelRt = itemLabelGo.AddComponent<RectTransform>();
            itemLabelRt.anchorMin = Vector2.zero;
            itemLabelRt.anchorMax = Vector2.one;
            itemLabelRt.offsetMin = new Vector2(14f, 0f);
            itemLabelRt.offsetMax = new Vector2(-14f, 0f);

            Text itemLabel = itemLabelGo.AddComponent<Text>();
            itemLabel.font = GetDefaultFont();
            itemLabel.fontSize = 15;
            itemLabel.alignment = TextAnchor.MiddleLeft;
            itemLabel.color = CoolWhite;

            dropdown.template = templateRt;
            dropdown.itemText = itemLabel;
            templateGo.SetActive(false);

            return dropdown;
        }

        public static LevelSelectCard CreateLevelSelectCard(GameObject parent, string name, int levelNum, string title, string scene, string desc, Vector2 anchoredPos, Sprite preview, Sprite starFull, Sprite starEmpty, Sprite lockIcon, Sprite unlockIcon, Sprite cardFrame, Sprite btnSprite)
        {
            GameObject cardGo = new GameObject(name);
            cardGo.transform.SetParent(parent.transform, false);

            RectTransform cardRt = cardGo.AddComponent<RectTransform>();
            cardRt.anchorMin = new Vector2(0.5f, 0.5f);
            cardRt.anchorMax = new Vector2(0.5f, 0.5f);
            cardRt.anchoredPosition = anchoredPos;
            cardRt.sizeDelta = new Vector2(262f, 430f);

            // Card background frame (9-sliced angular plate)
            Image frameImg = cardGo.AddComponent<Image>();
            frameImg.color = CoolWhite;
            if (cardFrame != null)
            {
                frameImg.sprite = cardFrame;
                frameImg.type = Image.Type.Sliced;
            }

            LevelSelectCard card = cardGo.AddComponent<LevelSelectCard>();
            Color32 diffColor = LevelSelectCard.GetDifficultyColor(levelNum);

            // Top Accent Strip (Cyan or Crimson Red)
            GameObject accentStripGo = CreatePanel(cardGo, "HeaderAccent", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, Vector2.zero, diffColor);
            RectTransform accentStripRt = accentStripGo.GetComponent<RectTransform>();
            accentStripRt.anchoredPosition = new Vector2(0f, -8f);
            accentStripRt.sizeDelta = new Vector2(180f, 4f);
            Image headerAccentImg = accentStripGo.GetComponent<Image>();

            // Level Number (Y: -30)
            Text levelNumTxt = CreateText(cardGo, "LevelNumber", $"{levelNum:D2}", 22, TextAnchor.MiddleCenter, PrimaryAccent, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -30f), new Vector2(230f, 26f));
            levelNumTxt.fontStyle = FontStyle.Bold;

            // Level Title (Y: -58)
            Text titleTxt = CreateText(cardGo, "Title", title.ToUpperInvariant(), 17, TextAnchor.MiddleCenter, PrimaryText, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -58f), new Vector2(242f, 26f));
            titleTxt.fontStyle = FontStyle.Bold;

            // Environment Thumbnail Frame (Y: -148, size 232x134)
            GameObject previewBorderGo = CreatePanel(cardGo, "PreviewBorder", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, Vector2.zero, BorderColor);
            RectTransform pbRt = previewBorderGo.GetComponent<RectTransform>();
            pbRt.anchoredPosition = new Vector2(0f, -148f);
            pbRt.sizeDelta = new Vector2(236f, 138f);

            GameObject previewGo = new GameObject("Preview");
            previewGo.transform.SetParent(cardGo.transform, false);
            RectTransform prevRt = previewGo.AddComponent<RectTransform>();
            prevRt.anchorMin = new Vector2(0.5f, 1f);
            prevRt.anchorMax = new Vector2(0.5f, 1f);
            prevRt.anchoredPosition = new Vector2(0f, -148f);
            prevRt.sizeDelta = new Vector2(232f, 134f);

            Image prevImg = previewGo.AddComponent<Image>();
            if (preview != null) prevImg.sprite = preview;

            // Locked Security Overlay inside Thumbnail
            GameObject lockOverlayGo = new GameObject("LockedOverlay");
            lockOverlayGo.transform.SetParent(previewGo.transform, false);
            RectTransform lockRt = lockOverlayGo.AddComponent<RectTransform>();
            lockRt.anchorMin = Vector2.zero;
            lockRt.anchorMax = Vector2.one;
            lockRt.offsetMin = Vector2.zero;
            lockRt.offsetMax = Vector2.zero;

            Image lockBgImg = lockOverlayGo.AddComponent<Image>();
            lockBgImg.color = new Color32(0x06, 0x0B, 0x16, 0xEE);

            GameObject lockIconGo = new GameObject("LockIcon");
            lockIconGo.transform.SetParent(lockOverlayGo.transform, false);
            RectTransform lockIconRt = lockIconGo.AddComponent<RectTransform>();
            lockIconRt.anchorMin = new Vector2(0.5f, 0.5f);
            lockIconRt.anchorMax = new Vector2(0.5f, 0.5f);
            lockIconRt.anchoredPosition = Vector2.zero;
            lockIconRt.sizeDelta = new Vector2(44f, 44f);

            Image lockIconImg = lockIconGo.AddComponent<Image>();
            if (lockIcon != null) lockIconImg.sprite = lockIcon;
            lockIconImg.color = DangerColor;

            // 5-Segment Square Tech Pips (Centered at Y: -236, Reference Image 2 style)
            Text diffTxt = CreateText(cardGo, "DifficultyLabel", "", 1, TextAnchor.MiddleCenter, new Color(0, 0, 0, 0), Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero);
            Image[] diffBars = new Image[5];
            for (int b = 0; b < 5; b++)
            {
                GameObject barGo = CreatePanel(cardGo, $"DiffBar_{b + 1}", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, Vector2.zero, (b < levelNum) ? diffColor : new Color32(0x16, 0x29, 0x47, 0xAA));
                RectTransform barRt = barGo.GetComponent<RectTransform>();
                barRt.anchoredPosition = new Vector2((b - 2) * 20f, -236f);
                barRt.sizeDelta = new Vector2(12f, 12f);
                diffBars[b] = barGo.GetComponent<Image>();
            }

            // Star Rating Row (3 stars, Y: -278)
            Image[] starImgs = new Image[3];
            GameObject starsRowGo = new GameObject("StarRating");
            starsRowGo.transform.SetParent(cardGo.transform, false);
            RectTransform starsRt = starsRowGo.AddComponent<RectTransform>();
            starsRt.anchorMin = new Vector2(0.5f, 1f);
            starsRt.anchorMax = new Vector2(0.5f, 1f);
            starsRt.anchoredPosition = new Vector2(0f, -278f);
            starsRt.sizeDelta = new Vector2(130f, 30f);

            for (int s = 0; s < 3; s++)
            {
                GameObject sGo = new GameObject($"Star_{s + 1}");
                sGo.transform.SetParent(starsRowGo.transform, false);
                RectTransform sRt = sGo.AddComponent<RectTransform>();
                sRt.anchorMin = new Vector2(0.5f, 0.5f);
                sRt.anchorMax = new Vector2(0.5f, 0.5f);
                sRt.anchoredPosition = new Vector2((s - 1) * 40f, 0f);
                sRt.sizeDelta = new Vector2(28f, 28f);

                Image sImg = sGo.AddComponent<Image>();
                sImg.sprite = starEmpty;
                sImg.color = new Color32(0x1E, 0x3F, 0x66, 0x88);
                starImgs[s] = sImg;
            }

            // Hidden legacy text holders (keeps serialized bindings safe while keeping UI ultra-clean with NO small descriptions)
            Text statusTxt = CreateText(cardGo, "StatusBadge", "", 1, TextAnchor.MiddleCenter, new Color(0, 0, 0, 0), Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero);
            Text descTxt = CreateText(cardGo, "Description", "", 1, TextAnchor.MiddleCenter, new Color(0, 0, 0, 0), Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero);

            // Launch Button at bottom: Just "START" (or "LOCKED")
            Button launchBtn = CreateStyledButton(cardGo, "LaunchButton", "START", new Vector2(0f, -155f), new Vector2(226f, 54f), PanelColor, PrimaryAccent, btnSprite, null, default, 19);
            Text launchBtnTxt = launchBtn.GetComponentInChildren<Text>();

            // Setup Card serialized properties
            SerializedObject sCard = new SerializedObject(card);
            sCard.FindProperty("levelNumber").intValue = levelNum;
            sCard.FindProperty("levelTitle").stringValue = title;
            sCard.FindProperty("sceneName").stringValue = scene;
            sCard.FindProperty("levelDescription").stringValue = desc;

            sCard.FindProperty("levelNumberText").objectReferenceValue = levelNumTxt;
            sCard.FindProperty("levelTitleText").objectReferenceValue = titleTxt;
            sCard.FindProperty("descriptionText").objectReferenceValue = descTxt;
            sCard.FindProperty("previewImage").objectReferenceValue = prevImg;
            sCard.FindProperty("cardFrameImage").objectReferenceValue = frameImg;
            sCard.FindProperty("lockIconImage").objectReferenceValue = lockIconImg;
            sCard.FindProperty("statusBadgeText").objectReferenceValue = statusTxt;
            sCard.FindProperty("launchButton").objectReferenceValue = launchBtn;
            sCard.FindProperty("launchButtonText").objectReferenceValue = launchBtnTxt;
            sCard.FindProperty("lockedOverlay").objectReferenceValue = lockOverlayGo;

            sCard.FindProperty("difficultyText").objectReferenceValue = diffTxt;
            sCard.FindProperty("headerAccentImage").objectReferenceValue = headerAccentImg;

            SerializedProperty diffArrProp = sCard.FindProperty("difficultyBarImages");
            diffArrProp.arraySize = 5;
            for (int i = 0; i < 5; i++)
            {
                diffArrProp.GetArrayElementAtIndex(i).objectReferenceValue = diffBars[i];
            }

            sCard.FindProperty("starFilledSprite").objectReferenceValue = starFull;
            sCard.FindProperty("starEmptySprite").objectReferenceValue = starEmpty;
            sCard.FindProperty("lockSprite").objectReferenceValue = lockIcon;
            sCard.FindProperty("unlockSprite").objectReferenceValue = unlockIcon;

            SerializedProperty starArrProp = sCard.FindProperty("starImages");
            starArrProp.arraySize = 3;
            for (int i = 0; i < 3; i++)
            {
                starArrProp.GetArrayElementAtIndex(i).objectReferenceValue = starImgs[i];
            }

            sCard.ApplyModifiedPropertiesWithoutUndo();

            return card;
        }
    }
}
#endif
