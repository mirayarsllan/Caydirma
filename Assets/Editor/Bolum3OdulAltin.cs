using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Menü: Caydirma > Bolum 3 Odulunu Altin Yap   (level3 açıkken, Play kapalı)
/// Tanıtım kartındaki "Topla" satırını altın yapar: ad "Altın", model Assets/Prefabs/Bolum3/MarketAltin.
/// </summary>
public static class Bolum3OdulAltin
{
    [MenuItem("Caydirma/Bolum 3 Odulunu Altin Yap")]
    private static void Yap()
    {
        BolumTanitimi bt = Object.FindFirstObjectByType<BolumTanitimi>(FindObjectsInactive.Include);
        GameObject altin = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Bolum3/MarketAltin.prefab");
        if (bt == null || altin == null)
        {
            EditorUtility.DisplayDialog("Bölüm 3", bt == null ? "Bu sahnede tanıtım kartı (BolumTanitimi) yok. level3'ü aç." :
                                                   "Assets/Prefabs/Bolum3/MarketAltin bulunamadı.", "Tamam");
            return;
        }

        SerializedObject so = new SerializedObject(bt);
        SerializedProperty ogeler = so.FindProperty("ogeler");
        bool bulundu = false;
        for (int i = 0; i < ogeler.arraySize; i++)
        {
            SerializedProperty o = ogeler.GetArrayElementAtIndex(i);
            if (o.FindPropertyRelative("tur").enumValueIndex != (int)TanitimTuru.Topla) continue;
            o.FindPropertyRelative("ad").stringValue = "Altın";
            o.FindPropertyRelative("model").objectReferenceValue = altin;
            bulundu = true;
        }
        if (!bulundu)
        {
            ogeler.InsertArrayElementAtIndex(0);
            SerializedProperty o = ogeler.GetArrayElementAtIndex(0);
            o.FindPropertyRelative("ad").stringValue = "Altın";
            o.FindPropertyRelative("model").objectReferenceValue = altin;
            o.FindPropertyRelative("tur").enumValueIndex = (int)TanitimTuru.Topla;
        }
        so.ApplyModifiedProperties();
        EditorSceneManager.MarkSceneDirty(bt.gameObject.scene);
        Debug.Log("Bolum3OdulAltin: tanıtım kartında ödül artık Altın. Ctrl+S ile kaydet.");
    }
}
