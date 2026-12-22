#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SukuKataCeria
{
    public static class ArScanSetupBuilder
    {
        const string ScenePath = "Assets/Scenes/ArScan.unity";
        const string LibraryFolder = "Assets/AR";
        const string LibraryPath = "Assets/AR/CardReferenceImageLibrary.asset";
        const string OverlayPath = "Assets/CardOverlay.prefab";

        [MenuItem("Tools/Suku Kata Ceria/Setup ArScan")]
        public static void Setup()
        {
            EnsureFolder("Assets");
            EnsureFolder(LibraryFolder);
            BuildOverlayPrefab();
            var library = BuildReferenceImageLibrary();

            var scene = EditorSceneManager.OpenScene(
                ScenePath,
                OpenSceneMode.Single);
            SetupArObjects(library);
            EnsureUrpArBackgroundRendererFeature();
            EnsureArCoreDepthOptional();
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("ArScan berhasil disiapkan lengkap dengan ARCameraBackground dan URP ARBackgroundRendererFeature.");
        }

        static void BuildOverlayPrefab()
        {
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(OverlayPath);
            if (existing != null)
            {
                var prefabRoot = PrefabUtility.LoadPrefabContents(OverlayPath);
                var oldAudioSource = prefabRoot.GetComponent<AudioSource>();
                if (oldAudioSource != null)
                {
                    UnityEngine.Object.DestroyImmediate(oldAudioSource);
                }

                PrefabUtility.SaveAsPrefabAsset(prefabRoot, OverlayPath);
                PrefabUtility.UnloadPrefabContents(prefabRoot);
                return;
            }

            var root = new GameObject("CardOverlay");
            var overlay = root.AddComponent<CardOverlay>();

            var syllableLabel = CreateText(
                root.transform,
                "SyllableLabel",
                "BA",
                1.2f,
                UiTheme.ConsonantBlue,
                new Vector3(0f, 0.01f, 0.12f));
            var wordLabel = CreateText(
                root.transform,
                "WordLabel",
                "Balon",
                0.55f,
                UiTheme.VowelRed,
                new Vector3(0f, 0.01f, -0.12f));

            var serializedOverlay = new SerializedObject(overlay);
            serializedOverlay.FindProperty("syllableLabel").objectReferenceValue =
                syllableLabel;
            serializedOverlay.FindProperty("wordLabel").objectReferenceValue =
                wordLabel;
            serializedOverlay.ApplyModifiedPropertiesWithoutUndo();

            PrefabUtility.SaveAsPrefabAsset(root, OverlayPath);
            UnityEngine.Object.DestroyImmediate(root);
        }

        static TextMeshPro CreateText(
            Transform parent,
            string objectName,
            string text,
            float size,
            Color color,
            Vector3 position)
        {
            var textObject = new GameObject(objectName);
            textObject.transform.SetParent(parent, false);
            textObject.transform.localPosition = position;
            textObject.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            textObject.transform.localScale = Vector3.one * 0.05f;

            var label = textObject.AddComponent<TextMeshPro>();
            label.text = text;
            label.fontSize = size * 10f;
            label.fontStyle = FontStyles.Bold;
            label.alignment = TextAlignmentOptions.Center;
            label.color = color;
            label.rectTransform.sizeDelta = new Vector2(2f, 1f);
            return label;
        }

        static UnityEngine.Object BuildReferenceImageLibrary()
        {
            var libraryType = FindType(
                "UnityEngine.XR.ARSubsystems.XRReferenceImageLibrary");
            if (libraryType == null)
            {
                Debug.LogWarning(
                    "XRReferenceImageLibrary belum tersedia. Buku manual akan dicatat di MANUAL_STEPS.md.");
                return null;
            }

            var existing = AssetDatabase.LoadAssetAtPath(
                LibraryPath,
                libraryType);
            if (existing != null)
            {
                return existing;
            }

            var library = ScriptableObject.CreateInstance(libraryType);
            library.name = "CardReferenceImageLibrary";
            AssetDatabase.CreateAsset(library, LibraryPath);

            var entryProperty = new SerializedObject(library)
                .FindProperty("m_ReferenceImages");
            if (entryProperty == null)
            {
                Debug.LogWarning(
                    "Field entry Reference Image Library tidak dikenali. Tambahkan gambar manual.");
                return library;
            }

            var textures = GetCardTextures();
            foreach (var texture in textures)
            {
                var index = entryProperty.arraySize;
                entryProperty.InsertArrayElementAtIndex(index);
                var entry = entryProperty.GetArrayElementAtIndex(index);
                SetReferenceName(entry, texture.name);
                SetReferenceTexture(entry, texture);
                SetReferenceSize(entry, texture);
            }

            entryProperty.serializedObject.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(library);
            AssetDatabase.SaveAssets();
            return library;
        }

        static List<Texture2D> GetCardTextures()
        {
            var textures = new List<Texture2D>();
            var guids = AssetDatabase.FindAssets(
                "t:Texture2D",
                new[] { "Assets/Art/CardImages" });
            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                if (texture != null)
                {
                    textures.Add(texture);
                }
            }

            return textures
                .OrderBy(texture => texture.name, StringComparer.Ordinal)
                .ToList();
        }

        static void SetReferenceName(
            SerializedProperty entry,
            string name)
        {
            SetStringProperty(entry, "m_Name", name);
            SetStringProperty(entry, "m_SerializedName", name);
        }

        static void SetReferenceTexture(
            SerializedProperty entry,
            Texture2D texture)
        {
            var textureProperty = entry.FindPropertyRelative("m_Texture");
            if (textureProperty != null)
            {
                textureProperty.objectReferenceValue = texture;
                return;
            }

            var guid = AssetDatabase.AssetPathToGUID(
                AssetDatabase.GetAssetPath(texture));
            SetStringProperty(entry, "m_TextureGuid", guid);
            SetStringProperty(entry, "m_SerializedTextureGuid", guid);
        }

        static void SetReferenceSize(
            SerializedProperty entry,
            Texture2D texture)
        {
            var width = 0.0635f;
            var height = texture.height == 0
                ? 0.089f
                : width * texture.height / texture.width;

            var specifiedSize = entry.FindPropertyRelative("m_SpecifiedSize");
            if (specifiedSize != null)
            {
                if (specifiedSize.propertyType == SerializedPropertyType.Vector2)
                {
                    specifiedSize.vector2Value = new Vector2(width, height);
                }
                else if (specifiedSize.propertyType ==
                         SerializedPropertyType.Float)
                {
                    specifiedSize.floatValue = width;
                }
            }

            var size = entry.FindPropertyRelative("m_Size");
            if (size != null && size.propertyType == SerializedPropertyType.Vector2)
            {
                size.vector2Value = new Vector2(width, height);
            }
        }

        static void SetStringProperty(
            SerializedProperty parent,
            string propertyName,
            string value)
        {
            var property = parent.FindPropertyRelative(propertyName);
            if (property != null &&
                property.propertyType == SerializedPropertyType.String)
            {
                property.stringValue = value;
            }
        }

        static void SetupArObjects(UnityEngine.Object library)
        {
            var arSessionType = FindType(
                "UnityEngine.XR.ARFoundation.ARSession");
            var xrOriginType = FindType("Unity.XR.CoreUtils.XROrigin")
                ?? FindType("UnityEngine.XR.ARFoundation.XROrigin");
            var trackedManagerType = FindType(
                "UnityEngine.XR.ARFoundation.ARTrackedImageManager");

            if (arSessionType != null &&
                GameObject.Find("AR Session") == null)
            {
                var sessionObject = new GameObject("AR Session");
                sessionObject.AddComponent(arSessionType);
            }

            var originObject = GameObject.Find("XR Origin");
            if (xrOriginType == null)
            {
                Debug.LogWarning(
                    "XROrigin belum tersedia. Pasang paket AR Foundation 6 dan jalankan setup ulang.");
                return;
            }

            if (originObject == null)
            {
                originObject = new GameObject("XR Origin");
                originObject.AddComponent(xrOriginType);

                var cameraObject = new GameObject(
                    "AR Camera",
                    typeof(Camera),
                    typeof(AudioListener));
                cameraObject.tag = "MainCamera";
                cameraObject.transform.SetParent(originObject.transform, false);

                var cam = cameraObject.GetComponent<Camera>();
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = Color.black;
                cam.nearClipPlane = 0.1f;
                cam.farClipPlane = 20f;

                SetObjectReference(
                    originObject,
                    xrOriginType,
                    new[] { "Camera", "camera", "m_Camera", "m_CameraObject" },
                    cam);
            }

            var manager = originObject.GetComponent(trackedManagerType);
            if (manager == null && trackedManagerType != null)
            {
                manager = originObject.AddComponent(trackedManagerType);
            }

            if (manager != null)
            {
                SetObjectReference(
                    manager.gameObject,
                    trackedManagerType,
                    new[] { "referenceLibrary", "m_ReferenceLibrary" },
                    library);

                SetIntProperty(
                    manager.gameObject,
                    trackedManagerType,
                    new[] { "maxNumberOfMovingImages", "m_MaxNumberOfMovingImages" },
                    0);
            }

            var controllerType = FindType(
                "SukuKataCeria.CardARController");
            if (controllerType != null &&
                originObject.GetComponent(controllerType) == null)
            {
                var controller = originObject.AddComponent(controllerType);
                var overlayObject = AssetDatabase.LoadAssetAtPath<GameObject>(
                    OverlayPath);
                var overlay = overlayObject != null
                    ? overlayObject.GetComponent<CardOverlay>()
                    : null;
                var serializedController = new SerializedObject(
                    (UnityEngine.Component)controller);
                var field = serializedController.FindProperty("overlayPrefab");
                if (field != null)
                {
                    field.objectReferenceValue = overlay;
                    serializedController.ApplyModifiedPropertiesWithoutUndo();
                }
            }

            var cameraTransform = originObject.transform.Find("AR Camera");
            if (cameraTransform != null)
            {
                var arCameraManagerType = FindType(
                    "UnityEngine.XR.ARFoundation.ARCameraManager");
                if (arCameraManagerType != null &&
                    cameraTransform.GetComponent(arCameraManagerType) == null)
                {
                    cameraTransform.gameObject.AddComponent(arCameraManagerType);
                }

                var arCameraBgType = FindType(
                    "UnityEngine.XR.ARFoundation.ARCameraBackground");
                if (arCameraBgType != null &&
                    cameraTransform.GetComponent(arCameraBgType) == null)
                {
                    cameraTransform.gameObject.AddComponent(arCameraBgType);
                }

                var trackedPoseDriverType = FindType(
                    "UnityEngine.InputSystem.XR.TrackedPoseDriver");
                if (trackedPoseDriverType != null &&
                    cameraTransform.GetComponent(trackedPoseDriverType) == null)
                {
                    cameraTransform.gameObject.AddComponent(trackedPoseDriverType);
                }
            }
        }

        static void EnsureUrpArBackgroundRendererFeature()
        {
            var featureType = FindType(
                "UnityEngine.XR.ARFoundation.ARBackgroundRendererFeature");
            if (featureType == null)
            {
                Debug.LogWarning("ARBackgroundRendererFeature tidak ditemukan.");
                return;
            }

            var rendererPaths = new[]
            {
                "Assets/Settings/Mobile_Renderer.asset",
                "Assets/Settings/PC_Renderer.asset"
            };

            foreach (var path in rendererPaths)
            {
                var rendererData = AssetDatabase.LoadAssetAtPath<ScriptableObject>(path);
                if (rendererData == null)
                {
                    continue;
                }

                var serialized = new SerializedObject(rendererData);
                var featuresProp = serialized.FindProperty("m_RendererFeatures");
                if (featuresProp == null)
                {
                    continue;
                }

                var alreadyExists = false;
                for (var i = 0; i < featuresProp.arraySize; i++)
                {
                    var elem = featuresProp.GetArrayElementAtIndex(i).objectReferenceValue;
                    if (elem != null && elem.GetType() == featureType)
                    {
                        alreadyExists = true;
                        break;
                    }
                }

                if (alreadyExists)
                {
                    continue;
                }

                var feature = ScriptableObject.CreateInstance(featureType);
                feature.name = "ARBackgroundRendererFeature";
                AssetDatabase.AddObjectToAsset(feature, rendererData);
                featuresProp.InsertArrayElementAtIndex(featuresProp.arraySize);
                featuresProp.GetArrayElementAtIndex(featuresProp.arraySize - 1).objectReferenceValue = feature;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(rendererData);
                Debug.Log($"ARBackgroundRendererFeature ditambahkan ke {path}");
            }
        }

        static void EnsureArCoreDepthOptional()
        {
            var settings = AssetDatabase.LoadAssetAtPath<ScriptableObject>(
                "Assets/XR/Settings/ARCoreSettings.asset");
            if (settings == null)
            {
                return;
            }

            var serialized = new SerializedObject(settings);
            var reqProp = serialized.FindProperty("m_Requirement");
            if (reqProp != null && reqProp.intValue == 0)
            {
                // Set Requirement to Optional (1) so app doesn't force Google Play Services for AR on unsupported devices.
                reqProp.intValue = 1;
            }

            var depthProp = serialized.FindProperty("m_Depth");
            if (depthProp != null && depthProp.intValue == 0)
            {
                // Set Depth to Optional (1) so devices without Depth API can still open AR camera.
                depthProp.intValue = 1;
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(settings);
        }

        static void SetObjectReference(
            GameObject target,
            Type componentType,
            IEnumerable<string> propertyNames,
            UnityEngine.Object value)
        {
            var component = target.GetComponent(componentType);
            if (component == null)
            {
                return;
            }

            var serialized = new SerializedObject(component);
            foreach (var propertyName in propertyNames)
            {
                var property = serialized.FindProperty(propertyName);
                if (property != null)
                {
                    property.objectReferenceValue = value;
                    serialized.ApplyModifiedPropertiesWithoutUndo();
                    return;
                }
            }

            foreach (var field in componentType.GetFields(
                         System.Reflection.BindingFlags.Instance |
                         System.Reflection.BindingFlags.Public |
                         System.Reflection.BindingFlags.NonPublic))
            {
                if (propertyNames.Contains(field.Name) &&
                    typeof(UnityEngine.Object).IsAssignableFrom(field.FieldType))
                {
                    field.SetValue(component, value);
                    EditorUtility.SetDirty(component);
                    return;
                }
            }
        }

        static void SetIntProperty(
            GameObject target,
            Type componentType,
            IEnumerable<string> propertyNames,
            int value)
        {
            var component = target.GetComponent(componentType);
            if (component == null)
            {
                return;
            }

            var serialized = new SerializedObject(component);
            foreach (var propertyName in propertyNames)
            {
                var property = serialized.FindProperty(propertyName);
                if (property != null)
                {
                    property.intValue = value;
                    serialized.ApplyModifiedPropertiesWithoutUndo();
                    return;
                }
            }
        }

        static Type FindType(string fullName)
        {
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                var type = assembly.GetType(fullName);
                if (type != null)
                {
                    return type;
                }
            }

            return null;
        }

        static void EnsureFolder(string folderPath)
        {
            if (AssetDatabase.IsValidFolder(folderPath))
            {
                return;
            }

            var slash = folderPath.LastIndexOf('/');
            var parent = folderPath.Substring(0, slash);
            var name = folderPath.Substring(slash + 1);
            AssetDatabase.CreateFolder(parent, name);
        }
    }
}
#endif
