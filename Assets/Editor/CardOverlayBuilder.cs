#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEngine;
using SukuKataCeria;

// Menu: Tools > Suku Kata Ceria > Build Overlay Prefab
// Membuat Assets/CardOverlay.prefab otomatis (teks suku kata + kata).
public static class CardOverlayBuilder
{
    [MenuItem("Tools/Suku Kata Ceria/Build Overlay Prefab")]
    static void Build()
    {
        var root = new GameObject("CardOverlay");
        var comp = root.AddComponent<CardOverlay>();

        // posisi lokal mengikuti kartu (x = lebar, z = tinggi), teks menghadap ke atas
        var syl  = MakeText(root.transform, "SyllableLabel", new Vector3(0f, 0.005f,  0.012f), 0.9f,  new Color(0.12f, 0.36f, 0.72f));
        var word = MakeText(root.transform, "WordLabel",     new Vector3(0f, 0.005f, -0.025f), 0.35f, new Color(0.78f, 0.13f, 0.18f));

        var so = new SerializedObject(comp);
        so.FindProperty("syllableLabel").objectReferenceValue = syl;
        so.FindProperty("wordLabel").objectReferenceValue = word;
        so.ApplyModifiedPropertiesWithoutUndo();

        PrefabUtility.SaveAsPrefabAsset(root, "Assets/CardOverlay.prefab");
        Object.DestroyImmediate(root);
        AssetDatabase.Refresh();
        Debug.Log("Assets/CardOverlay.prefab dibuat. Seret ke field Overlay Prefab di CardARController.");
    }

    static TextMeshPro MakeText(Transform parent, string name, Vector3 pos, float size, Color color)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        go.transform.localScale = Vector3.one * 0.05f;      // sesuaikan jika terlalu besar/kecil
        var t = go.AddComponent<TextMeshPro>();
        t.fontSize = size * 10f;
        t.fontStyle = FontStyles.Bold;
        t.alignment = TextAlignmentOptions.Center;
        t.color = color;
        t.rectTransform.sizeDelta = new Vector2(2f, 1f);
        t.text = name;
        return t;
    }
}
#endif
