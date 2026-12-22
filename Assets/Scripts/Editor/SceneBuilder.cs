#if UNITY_EDITOR
using System;
using System.Reflection;
using System.Collections.Generic;
using System.Reflection;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;

namespace SukuKataCeria
{
    public static class SceneBuilder
    {
        const string ScenesFolder = "Assets/Scenes";
        const string FredokaFontPath = "Assets/Fonts/Fredoka.ttf";
        const string FredokaFontAssetPath = "Assets/Fonts/Fredoka SDF.asset";
        const string TmpSettingsPath = "Assets/TextMesh Pro/Resources/TMP Settings.asset";
        const string MascotTexturePath = "Assets/Art/PlaceholderMascotTexture.asset";
        const string MascotSpritePath = "Assets/Art/PlaceholderMascot.asset";
        const string IconTexturePath = "Assets/Art/PlaceholderIconTexture.asset";
        const string IconSpritePath = "Assets/Art/PlaceholderIcon.asset";

        static readonly string[] SceneNames =
        {
            "Menu",
            "LevelMap",
            "ArScan",
            "Quiz",
            "WordBuilder",
            "Result"
        };

        [MenuItem("Tools/Suku Kata Ceria/Build Scenes")]
        public static void BuildScenes()
        {
            EnsureFolder(ScenesFolder);
            ConfigurePortraitOnly();
            ConfigureAndroidBuild();
            var fontAsset = EnsureFredokaFontAsset();
            var mascotSprite = EnsurePlaceholderSprite(
                MascotTexturePath,
                MascotSpritePath,
                true);
            var iconSprite = EnsurePlaceholderSprite(
                IconTexturePath,
                IconSpritePath,
                false);

            var scenePaths = new string[SceneNames.Length];
            for (var i = 0; i < SceneNames.Length; i++)
            {
                scenePaths[i] = BuildScene(
                    SceneNames[i],
                    fontAsset,
                    mascotSprite,
                    iconSprite);
            }

            SetBuildSettings(scenePaths);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            ArScanSetupBuilder.Setup();
            Debug.Log("6 scene Suku Kata Ceria berhasil dibuat, ArScan disiapkan, dan ditambahkan ke Build Settings.");
        }

        static void ConfigurePortraitOnly()
        {
            PlayerSettings.defaultInterfaceOrientation =
                UIOrientation.Portrait;
            PlayerSettings.allowedAutorotateToPortrait = true;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeRight = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = false;
        }

        static void ConfigureAndroidBuild()
        {
            PlayerSettings.SetScriptingBackend(
                BuildTargetGroup.Android,
                ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures =
                AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion =
                AndroidSdkVersions.AndroidApiLevel29;
        }

        static string BuildScene(
            string sceneName,
            TMP_FontAsset fontAsset,
            Sprite mascotSprite,
            Sprite iconSprite)
        {
            var scene = EditorSceneManager.NewScene(
                NewSceneSetup.EmptyScene,
                NewSceneMode.Single);
            var canvas = CreateCanvas();
            var sceneLoader = canvas.gameObject.AddComponent<SceneLoader>();
            CreateBackground(canvas.transform);

            switch (sceneName)
            {
                case "Menu":
                    BuildMenu(canvas.transform, sceneLoader, fontAsset, mascotSprite);
                    break;
                case "LevelMap":
                    BuildLevelMap(canvas.transform, sceneLoader, fontAsset, iconSprite);
                    canvas.gameObject.AddComponent<LevelMapScreen>();
                    break;
                case "ArScan":
                    BuildArScan(canvas.transform, sceneLoader, fontAsset, iconSprite);
                    canvas.gameObject.AddComponent<ArScanScreen>();
                    break;
                case "Quiz":
                    BuildQuiz(canvas.transform, sceneLoader, fontAsset, iconSprite);
                    canvas.gameObject.AddComponent<QuizScreen>();
                    break;
                case "WordBuilder":
                    BuildWordBuilder(canvas.transform, sceneLoader, fontAsset, iconSprite);
                    canvas.gameObject.AddComponent<WordBuilderScreen>();
                    break;
                case "Result":
                    BuildResult(canvas.transform, sceneLoader, fontAsset, mascotSprite);
                    canvas.gameObject.AddComponent<ResultScreen>();
                    break;
                default:
                    throw new ArgumentException(
                        $"Scene tidak dikenal: {sceneName}",
                        nameof(sceneName));
            }

            var scenePath = $"{ScenesFolder}/{sceneName}.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            return scenePath;
        }

        static Canvas CreateCanvas()
        {
            var canvasObject = new GameObject(
                "Canvas",
                typeof(RectTransform),
                typeof(Canvas),
                typeof(CanvasScaler),
                typeof(GraphicRaycaster));
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            var eventSystemObject = new GameObject(
                "EventSystem",
                typeof(EventSystem),
                typeof(InputSystemUIInputModule));
            eventSystemObject.transform.SetParent(canvasObject.transform.parent);

            return canvas;
        }

        static void CreateBackground(Transform parent)
        {
            var background = CreateImage(
                parent,
                "Background",
                null,
                UiTheme.CreamBackground,
                Vector2.zero,
                Vector2.zero);
            var rect = background.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            background.raycastTarget = false;
        }

        static void BuildMenu(
            Transform parent,
            SceneLoader sceneLoader,
            TMP_FontAsset fontAsset,
            Sprite mascotSprite)
        {
            CreateText(
                parent,
                "Title",
                "Suku Kata Ceria",
                fontAsset,
                82f,
                UiTheme.ConsonantBlue,
                new Vector2(0f, 790f),
                new Vector2(920f, 120f));
            CreateText(
                parent,
                "Subtitle",
                "Belajar suku kata dengan kartu",
                fontAsset,
                42f,
                UiTheme.VowelRed,
                new Vector2(0f, 665f),
                new Vector2(900f, 80f));
            CreateImage(
                parent,
                "Mascot",
                mascotSprite,
                Color.white,
                new Vector2(0f, 280f),
                new Vector2(430f, 430f));

            CreateButton(
                parent,
                "Main",
                "Main",
                fontAsset,
                UiTheme.ConsonantBlue,
                new Vector2(0f, -180f),
                new Vector2(760f, 150f),
                new UnityAction(sceneLoader.LoadLevelMap));
            CreateButton(
                parent,
                "Scan",
                "Pindai Kartu",
                fontAsset,
                UiTheme.VowelRed,
                new Vector2(0f, -390f),
                new Vector2(760f, 150f),
                new UnityAction(sceneLoader.LoadArScan));
            CreateButton(
                parent,
                "Rewards",
                "Hadiahku",
                fontAsset,
                UiTheme.Yellow,
                new Vector2(0f, -600f),
                new Vector2(760f, 150f),
                new UnityAction(sceneLoader.LoadResult));
        }

        static void BuildLevelMap(
            Transform parent,
            SceneLoader sceneLoader,
            TMP_FontAsset fontAsset,
            Sprite iconSprite)
        {
            CreateText(
                parent,
                "Title",
                "Peta Level",
                fontAsset,
                76f,
                UiTheme.ConsonantBlue,
                new Vector2(0f, 860f),
                new Vector2(900f, 100f));
            CreateButton(
                parent,
                "Back",
                "Menu",
                fontAsset,
                UiTheme.VowelRed,
                new Vector2(-350f, 745f),
                new Vector2(300f, 100f),
                new UnityAction(sceneLoader.LoadMenu));

            var gridPanel = CreatePanel(
                parent,
                "LevelGrid",
                UiTheme.LightCream,
                new Vector2(0f, -95f),
                new Vector2(1032f, 1684f));
            var layout = gridPanel.gameObject.AddComponent<GridLayoutGroup>();
            layout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            layout.constraintCount = 3;
            layout.cellSize = new Vector2(320f, 220f);
            layout.spacing = new Vector2(24f, 24f);
            layout.padding = new RectOffset(24, 24, 24, 24);
            layout.startCorner = GridLayoutGroup.Corner.UpperLeft;
            layout.startAxis = GridLayoutGroup.Axis.Horizontal;
            layout.childAlignment = TextAnchor.UpperCenter;

            for (var levelNumber = 1; levelNumber <= LevelCatalog.LevelCount; levelNumber++)
            {
                CreateLevelTile(
                    gridPanel.transform,
                    sceneLoader,
                    fontAsset,
                    iconSprite,
                    levelNumber);
            }
        }

        static void CreateLevelTile(
            Transform parent,
            SceneLoader sceneLoader,
            TMP_FontAsset fontAsset,
            Sprite iconSprite,
            int levelNumber)
        {
            UnityAction action = levelNumber == 1
                ? new UnityAction(sceneLoader.LoadArScan)
                : null;
            var button = CreateButton(
                parent,
                $"Level {levelNumber}",
                $"LEVEL {levelNumber}",
                fontAsset,
                UiTheme.GetLevelColor(levelNumber),
                Vector2.zero,
                new Vector2(320f, 220f),
                action);
            button.interactable = levelNumber == 1;

            CreateText(
                button.transform,
                "Stars",
                "0/3",
                fontAsset,
                38f,
                Color.white,
                new Vector2(0f, -65f),
                new Vector2(240f, 60f));

            if (levelNumber > 1)
            {
                CreateImage(
                    button.transform,
                    "Lock",
                    iconSprite,
                    Color.white,
                    new Vector2(110f, 60f),
                    new Vector2(64f, 64f));
            }
        }

        static void BuildArScan(
            Transform parent,
            SceneLoader sceneLoader,
            TMP_FontAsset fontAsset,
            Sprite iconSprite)
        {
            CreateText(
                parent,
                "Title",
                "Pindai Kartu",
                fontAsset,
                76f,
                UiTheme.ConsonantBlue,
                new Vector2(0f, 860f),
                new Vector2(900f, 100f));
            CreateButton(
                parent,
                "Back",
                "Menu",
                fontAsset,
                UiTheme.VowelRed,
                new Vector2(-350f, 745f),
                new Vector2(300f, 100f),
                new UnityAction(sceneLoader.LoadMenu));

            var cameraPanel = CreatePanel(
                parent,
                "CameraPanel",
                UiTheme.LightCream,
                new Vector2(0f, 200f),
                new Vector2(900f, 850f));
            CreateText(
                cameraPanel.transform,
                "CameraLabel",
                "Kamera AR",
                fontAsset,
                54f,
                UiTheme.ConsonantBlue,
                new Vector2(0f, 300f),
                new Vector2(700f, 90f));
            CreateImage(
                cameraPanel.transform,
                "CameraIcon",
                iconSprite,
                UiTheme.ConsonantBlue,
                new Vector2(0f, 40f),
                new Vector2(320f, 320f));

            var cardPanel = CreatePanel(
                parent,
                "CardOverlay",
                Color.white,
                new Vector2(0f, -350f),
                new Vector2(820f, 330f));
            CreateText(
                cardPanel.transform,
                "Syllable",
                "BA",
                fontAsset,
                110f,
                UiTheme.ConsonantBlue,
                new Vector2(0f, 70f),
                new Vector2(700f, 150f));
            CreateText(
                cardPanel.transform,
                "Word",
                "Balon",
                fontAsset,
                60f,
                UiTheme.VowelRed,
                new Vector2(0f, -70f),
                new Vector2(700f, 90f));

            CreateButton(
                parent,
                "Repeat",
                "Ulangi suara",
                fontAsset,
                UiTheme.ConsonantBlue,
                new Vector2(0f, -690f),
                new Vector2(720f, 120f),
                null);
            CreateButton(
                parent,
                "Continue",
                "Lanjut",
                fontAsset,
                UiTheme.VowelRed,
                new Vector2(0f, -850f),
                new Vector2(500f, 120f),
                new UnityAction(sceneLoader.LoadQuiz));
        }

        static void BuildQuiz(
            Transform parent,
            SceneLoader sceneLoader,
            TMP_FontAsset fontAsset,
            Sprite iconSprite)
        {
            CreateText(
                parent,
                "Title",
                "Dengar & Pilih",
                fontAsset,
                76f,
                UiTheme.ConsonantBlue,
                new Vector2(0f, 860f),
                new Vector2(900f, 100f));
            CreateButton(
                parent,
                "Back",
                "Menu",
                fontAsset,
                UiTheme.VowelRed,
                new Vector2(-350f, 745f),
                new Vector2(300f, 100f),
                new UnityAction(sceneLoader.LoadMenu));
            CreateIconButton(
                parent,
                "Sound",
                "Dengar",
                fontAsset,
                iconSprite,
                UiTheme.ConsonantBlue,
                new Vector2(0f, 470f),
                new Vector2(800f, 260f));

            CreateText(
                parent,
                "Question",
                "Soal 1 dari 5",
                fontAsset,
                42f,
                UiTheme.VowelRed,
                new Vector2(0f, 250f),
                new Vector2(500f, 70f));
            CreateProgressBar(
                parent,
                new Vector2(0f, 170f),
                new Vector2(800f, 70f));

            CreateButton(
                parent,
                "Choice1",
                "BA",
                fontAsset,
                UiTheme.Yellow,
                new Vector2(0f, -30f),
                new Vector2(780f, 150f),
                null);
            CreateButton(
                parent,
                "Choice2",
                "BI",
                fontAsset,
                UiTheme.Purple,
                new Vector2(0f, -240f),
                new Vector2(780f, 150f),
                null);
            CreateButton(
                parent,
                "Choice3",
                "BO",
                fontAsset,
                UiTheme.Orange,
                new Vector2(0f, -450f),
                new Vector2(780f, 150f),
                null);
            CreateButton(
                parent,
                "Continue",
                "Lanjut",
                fontAsset,
                UiTheme.VowelRed,
                new Vector2(0f, -760f),
                new Vector2(500f, 120f),
                new UnityAction(sceneLoader.LoadWordBuilder));
        }

        static void BuildWordBuilder(
            Transform parent,
            SceneLoader sceneLoader,
            TMP_FontAsset fontAsset,
            Sprite iconSprite)
        {
            CreateText(
                parent,
                "Title",
                "Susun Kata",
                fontAsset,
                76f,
                UiTheme.ConsonantBlue,
                new Vector2(0f, 860f),
                new Vector2(900f, 100f));
            CreateButton(
                parent,
                "Back",
                "Kuis",
                fontAsset,
                UiTheme.VowelRed,
                new Vector2(-350f, 745f),
                new Vector2(300f, 100f),
                new UnityAction(sceneLoader.LoadQuiz));

            var picturePanel = CreatePanel(
                parent,
                "Picture",
                UiTheme.LightCream,
                new Vector2(0f, 350f),
                new Vector2(700f, 520f));
            CreateImage(
                picturePanel.transform,
                "PictureIcon",
                iconSprite,
                UiTheme.ConsonantBlue,
                new Vector2(0f, 90f),
                new Vector2(260f, 260f));
            CreateText(
                picturePanel.transform,
                "Word",
                "BALON",
                fontAsset,
                72f,
                UiTheme.VowelRed,
                new Vector2(0f, -150f),
                new Vector2(600f, 100f));

            CreateText(
                parent,
                "Instruction",
                "Pilih suku kata",
                fontAsset,
                44f,
                UiTheme.ConsonantBlue,
                new Vector2(0f, 20f),
                new Vector2(650f, 70f));
            CreatePanel(
                parent,
                "Box1",
                Color.white,
                new Vector2(-180f, -150f),
                new Vector2(300f, 180f));
            CreatePanel(
                parent,
                "Box2",
                Color.white,
                new Vector2(180f, -150f),
                new Vector2(300f, 180f));
            CreateText(
                parent,
                "First",
                "BA",
                fontAsset,
                72f,
                UiTheme.ConsonantBlue,
                new Vector2(-180f, -150f),
                new Vector2(300f, 180f));
            CreateText(
                parent,
                "Rest",
                "LON",
                fontAsset,
                72f,
                UiTheme.VowelRed,
                new Vector2(180f, -150f),
                new Vector2(300f, 180f));

            CreateButton(
                parent,
                "Option1",
                "BA",
                fontAsset,
                UiTheme.Yellow,
                new Vector2(-260f, -430f),
                new Vector2(220f, 150f),
                null);
            CreateButton(
                parent,
                "Option2",
                "LON",
                fontAsset,
                UiTheme.Purple,
                new Vector2(0f, -430f),
                new Vector2(220f, 150f),
                null);
            CreateButton(
                parent,
                "Option3",
                "BI",
                fontAsset,
                UiTheme.Orange,
                new Vector2(260f, -430f),
                new Vector2(220f, 150f),
                null);
            CreateButton(
                parent,
                "Check",
                "Periksa",
                fontAsset,
                UiTheme.ConsonantBlue,
                new Vector2(0f, -720f),
                new Vector2(500f, 120f),
                new UnityAction(sceneLoader.LoadResult));
        }

        static void BuildResult(
            Transform parent,
            SceneLoader sceneLoader,
            TMP_FontAsset fontAsset,
            Sprite mascotSprite)
        {
            CreateText(
                parent,
                "Title",
                "Hasil",
                fontAsset,
                76f,
                UiTheme.ConsonantBlue,
                new Vector2(0f, 860f),
                new Vector2(900f, 100f));
            CreateText(
                parent,
                "Stars",
                "3 BINTANG",
                fontAsset,
                82f,
                UiTheme.Yellow,
                new Vector2(0f, 610f),
                new Vector2(800f, 120f));
            CreateText(
                parent,
                "Praise",
                "Hebat!",
                fontAsset,
                64f,
                UiTheme.VowelRed,
                new Vector2(0f, 430f),
                new Vector2(700f, 100f));
            CreateImage(
                parent,
                "Mascot",
                mascotSprite,
                Color.white,
                new Vector2(0f, 80f),
                new Vector2(430f, 430f));
            CreateButton(
                parent,
                "Next",
                "Level berikutnya",
                fontAsset,
                UiTheme.ConsonantBlue,
                new Vector2(0f, -400f),
                new Vector2(760f, 150f),
                new UnityAction(sceneLoader.LoadLevelMap));
            CreateButton(
                parent,
                "Repeat",
                "Ulangi",
                fontAsset,
                UiTheme.VowelRed,
                new Vector2(0f, -610f),
                new Vector2(760f, 150f),
                new UnityAction(sceneLoader.LoadQuiz));
        }

        static Button CreateButton(
            Transform parent,
            string name,
            string label,
            TMP_FontAsset fontAsset,
            Color normalColor,
            Vector2 position,
            Vector2 size,
            UnityAction action)
        {
            var buttonObject = new GameObject(
                name,
                typeof(RectTransform),
                typeof(Image),
                typeof(Button));
            buttonObject.transform.SetParent(parent, false);
            SetRect(buttonObject.GetComponent<RectTransform>(), position, size);

            var image = buttonObject.GetComponent<Image>();
            image.color = normalColor;
            image.raycastTarget = true;

            var button = buttonObject.GetComponent<Button>();
            button.targetGraphic = image;
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = Color.white;
            colors.pressedColor = new Color(0.85f, 0.85f, 0.85f);
            colors.selectedColor = Color.white;
            colors.disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f);
            button.colors = colors;

            CreateText(
                buttonObject.transform,
                "Label",
                label,
                fontAsset,
                50f,
                Color.white,
                Vector2.zero,
                size);

            if (action != null)
            {
                UnityEventTools.AddPersistentListener(button.onClick, action);
            }

            return button;
        }

        static void CreateIconButton(
            Transform parent,
            string name,
            string label,
            TMP_FontAsset fontAsset,
            Sprite iconSprite,
            Color normalColor,
            Vector2 position,
            Vector2 size)
        {
            var button = CreateButton(
                parent,
                name,
                label,
                fontAsset,
                normalColor,
                position,
                size,
                null);
            CreateImage(
                button.transform,
                "Icon",
                iconSprite,
                Color.white,
                new Vector2(-230f, 0f),
                new Vector2(140f, 140f));
        }

        static void CreateProgressBar(
            Transform parent,
            Vector2 position,
            Vector2 size)
        {
            var sliderObject = new GameObject(
                "Progress",
                typeof(RectTransform),
                typeof(Image),
                typeof(Slider));
            sliderObject.transform.SetParent(parent, false);
            SetRect(sliderObject.GetComponent<RectTransform>(), position, size);

            var background = sliderObject.GetComponent<Image>();
            background.color = UiTheme.LightCream;
            background.raycastTarget = false;

            var fillObject = new GameObject(
                "Fill",
                typeof(RectTransform),
                typeof(Image));
            fillObject.transform.SetParent(sliderObject.transform, false);
            var fillRect = fillObject.GetComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
            var fill = fillObject.GetComponent<Image>();
            fill.color = UiTheme.ConsonantBlue;
            fill.raycastTarget = false;

            var slider = sliderObject.GetComponent<Slider>();
            slider.targetGraphic = background;
            slider.fillRect = fillRect;
            slider.handleRect = null;
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = 0f;
            slider.maxValue = 5f;
            slider.wholeNumbers = true;
            slider.value = 1f;
            slider.interactable = false;
        }

        static Image CreatePanel(
            Transform parent,
            string name,
            Color color,
            Vector2 position,
            Vector2 size)
        {
            return CreateImage(
                parent,
                name,
                null,
                color,
                position,
                size);
        }

        static Image CreateImage(
            Transform parent,
            string name,
            Sprite sprite,
            Color color,
            Vector2 position,
            Vector2 size)
        {
            var imageObject = new GameObject(
                name,
                typeof(RectTransform),
                typeof(Image));
            imageObject.transform.SetParent(parent, false);
            SetRect(imageObject.GetComponent<RectTransform>(), position, size);

            var image = imageObject.GetComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            image.preserveAspect = true;
            image.raycastTarget = false;
            return image;
        }

        static TextMeshProUGUI CreateText(
            Transform parent,
            string name,
            string text,
            TMP_FontAsset fontAsset,
            float fontSize,
            Color color,
            Vector2 position,
            Vector2 size)
        {
            var textObject = new GameObject(
                name,
                typeof(RectTransform),
                typeof(TextMeshProUGUI));
            textObject.transform.SetParent(parent, false);
            SetRect(textObject.GetComponent<RectTransform>(), position, size);

            var label = textObject.GetComponent<TextMeshProUGUI>();
            label.fontSharedMaterial = fontAsset.material;
            var serializedLabel = new SerializedObject(label);
            serializedLabel.FindProperty("m_fontAsset").objectReferenceValue =
                fontAsset;
            serializedLabel.FindProperty("m_sharedMaterial").objectReferenceValue =
                fontAsset.material;
            serializedLabel.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(label);
            label.text = text;
            label.fontSize = fontSize;
            label.fontStyle = FontStyles.Bold;
            label.alignment = TextAlignmentOptions.Center;
            label.color = color;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.overflowMode = TextOverflowModes.Overflow;
            label.raycastTarget = false;
            return label;
        }

        static void SetRect(RectTransform rect, Vector2 position, Vector2 size)
        {
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }

        static TMP_FontAsset EnsureFredokaFontAsset()
        {
            EnsureTmpSettings();
            var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
                FredokaFontAssetPath);
            if (existing != null)
            {
                return existing;
            }

            var sourceFont = AssetDatabase.LoadAssetAtPath<Font>(FredokaFontPath);
            if (sourceFont == null)
            {
                throw new InvalidOperationException(
                    $"Font Fredoka tidak ditemukan: {FredokaFontPath}");
            }

            FontEngine.InitializeFontEngine();
            if (FontEngine.LoadFontFace(sourceFont, 90) != FontEngineError.Success)
            {
                throw new InvalidOperationException(
                    "Font Fredoka gagal dimuat.");
            }

            const int atlasWidth = 1024;
            const int atlasHeight = 1024;
            const int atlasPadding = 9;
            var fontAsset = ScriptableObject.CreateInstance<TMP_FontAsset>();
            SetField(fontAsset, "m_Version", "1.1.0");
            fontAsset.faceInfo = FontEngine.GetFaceInfo();
            SetField(fontAsset, "m_SourceFontFile", sourceFont);
            SetField(fontAsset, "m_SourceFontFile_EditorRef", sourceFont);
            SetField(
                fontAsset,
                "m_SourceFontFileGUID",
                AssetDatabase.AssetPathToGUID(FredokaFontPath));
            fontAsset.atlasPopulationMode = AtlasPopulationMode.Dynamic;
            SetField(fontAsset, "m_ClearDynamicDataOnBuild", true);
            SetField(fontAsset, "m_AtlasRenderMode", GlyphRenderMode.SDFAA);
            SetField(fontAsset, "m_AtlasWidth", atlasWidth);
            SetField(fontAsset, "m_AtlasHeight", atlasHeight);
            SetField(fontAsset, "m_AtlasPadding", atlasPadding);
            fontAsset.atlasTextures = new Texture2D[1];

            var atlasTexture = new Texture2D(
                1,
                1,
                TextureFormat.Alpha8,
                false);
            atlasTexture.name = "Fredoka Atlas";
            fontAsset.atlasTextures[0] = atlasTexture;
            SetField(
                fontAsset,
                "m_FreeGlyphRects",
                new List<GlyphRect>
                {
                    new GlyphRect(
                        0,
                        0,
                        atlasWidth - 1,
                        atlasHeight - 1)
                });
            SetField(
                fontAsset,
                "m_UsedGlyphRects",
                new List<GlyphRect>());

            var shader = Shader.Find("Sprites/Default");
            if (shader == null)
            {
                throw new InvalidOperationException(
                    "Shader placeholder untuk font Fredoka tidak ditemukan.");
            }

            var material = new Material(shader);
            material.name = "Fredoka Atlas Material";
            material.SetTexture(ShaderUtilities.ID_MainTex, atlasTexture);
            material.SetFloat(
                ShaderUtilities.ID_TextureWidth,
                atlasWidth);
            material.SetFloat(
                ShaderUtilities.ID_TextureHeight,
                atlasHeight);
            fontAsset.material = material;
            fontAsset.creationSettings = new FontAssetCreationSettings
            {
                sourceFontFileName = sourceFont.name,
                sourceFontFileGUID = AssetDatabase.AssetPathToGUID(
                    FredokaFontPath),
                faceIndex = 0,
                pointSizeSamplingMode = 0,
                pointSize = (int)fontAsset.faceInfo.pointSize,
                padding = atlasPadding,
                paddingMode = 2,
                packingMode = 7,
                atlasWidth = atlasWidth,
                atlasHeight = atlasHeight,
                characterSetSelectionMode = 0,
                characterSequence = string.Empty,
                referencedFontAssetGUID = string.Empty,
                referencedTextAssetGUID = string.Empty,
                fontStyle = 0,
                fontStyleModifier = 0,
                renderMode = (int)GlyphRenderMode.SDFAA,
                includeFontFeatures = true
            };

            AssetDatabase.CreateAsset(fontAsset, FredokaFontAssetPath);
            AssetDatabase.AddObjectToAsset(atlasTexture, fontAsset);
            AssetDatabase.AddObjectToAsset(material, fontAsset);
            AssetDatabase.SaveAssets();
            return fontAsset;
        }

        static void EnsureTmpSettings()
        {
            EnsureFolder("Assets/TextMesh Pro");
            EnsureFolder("Assets/TextMesh Pro/Resources");

            var settings = AssetDatabase.LoadAssetAtPath<TMP_Settings>(
                TmpSettingsPath);
            if (settings == null)
            {
                settings = ScriptableObject.CreateInstance<TMP_Settings>();
                AssetDatabase.CreateAsset(settings, TmpSettingsPath);
            }

            var setVersion = typeof(TMP_Settings).GetMethod(
                "SetAssetVersion",
                BindingFlags.Instance | BindingFlags.NonPublic);
            setVersion?.Invoke(settings, null);
            EditorUtility.SetDirty(settings);
            AssetDatabase.SaveAssets();
        }

        static void SetField(object instance, string fieldName, object value)
        {
            var type = instance.GetType();
            while (type != null)
            {
                var field = type.GetField(
                    fieldName,
                    BindingFlags.Instance |
                    BindingFlags.Public |
                    BindingFlags.NonPublic);
                if (field != null)
                {
                    field.SetValue(instance, value);
                    return;
                }

                type = type.BaseType;
            }

            throw new InvalidOperationException(
                $"Field {fieldName} tidak ditemukan.");
        }

        static Sprite EnsurePlaceholderSprite(
            string texturePath,
            string spritePath,
            bool isMascot)
        {
            var existing = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
            if (existing != null)
            {
                return existing;
            }

            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
            if (texture == null)
            {
                texture = CreatePlaceholderTexture(isMascot);
                texture.name = isMascot
                    ? "Placeholder Mascot Texture"
                    : "Placeholder Icon Texture";
                AssetDatabase.CreateAsset(texture, texturePath);
            }

            var sprite = Sprite.Create(
                texture,
                new Rect(0f, 0f, texture.width, texture.height),
                new Vector2(0.5f, 0.5f),
                100f);
            sprite.name = isMascot
                ? "Placeholder Mascot"
                : "Placeholder Icon";
            AssetDatabase.CreateAsset(sprite, spritePath);
            AssetDatabase.SaveAssets();
            return sprite;
        }

        static Texture2D CreatePlaceholderTexture(bool isMascot)
        {
            const int size = 128;
            var pixels = new Color32[size * size];
            for (var i = 0; i < pixels.Length; i++)
            {
                pixels[i] = new Color32(0, 0, 0, 0);
            }

            if (isMascot)
            {
                FillCircle(pixels, size, 64, 64, 48, new Color32(121, 86, 58, 255));
                FillCircle(pixels, size, 38, 94, 20, new Color32(121, 86, 58, 255));
                FillCircle(pixels, size, 90, 94, 20, new Color32(121, 86, 58, 255));
                FillCircle(pixels, size, 64, 64, 34, new Color32(238, 202, 159, 255));
                FillCircle(pixels, size, 50, 72, 5, new Color32(45, 45, 45, 255));
                FillCircle(pixels, size, 78, 72, 5, new Color32(45, 45, 45, 255));
                FillCircle(pixels, size, 64, 58, 7, new Color32(45, 45, 45, 255));
            }
            else
            {
                FillCircle(pixels, size, 64, 64, 52, UiTheme.ConsonantBlue);
                FillCircle(pixels, size, 64, 64, 28, Color.white);
                FillCircle(pixels, size, 64, 64, 14, UiTheme.Yellow);
            }

            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.SetPixels32(pixels);
            texture.Apply();
            return texture;
        }

        static void FillCircle(
            Color32[] pixels,
            int size,
            int centerX,
            int centerY,
            int radius,
            Color32 color)
        {
            var radiusSquared = radius * radius;
            for (var y = centerY - radius; y <= centerY + radius; y++)
            {
                for (var x = centerX - radius; x <= centerX + radius; x++)
                {
                    if (x < 0 || x >= size || y < 0 || y >= size)
                    {
                        continue;
                    }

                    var dx = x - centerX;
                    var dy = y - centerY;
                    if (dx * dx + dy * dy <= radiusSquared)
                    {
                        pixels[y * size + x] = color;
                    }
                }
            }
        }

        static void SetBuildSettings(string[] scenePaths)
        {
            var entries = new EditorBuildSettingsScene[scenePaths.Length];
            for (var i = 0; i < scenePaths.Length; i++)
            {
                entries[i] = new EditorBuildSettingsScene(scenePaths[i], true);
            }

            EditorBuildSettings.scenes = entries;
        }

        static void EnsureFolder(string folderPath)
        {
            if (AssetDatabase.IsValidFolder(folderPath))
            {
                return;
            }

            var parent = folderPath.Substring(0, folderPath.LastIndexOf('/'));
            var name = folderPath.Substring(folderPath.LastIndexOf('/') + 1);
            AssetDatabase.CreateFolder(parent, name);
        }
    }
}
#endif
