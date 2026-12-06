using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Menü: Caydirma > Bolum 1 Varisini Susle  (level1 sahnesi açıkken, Play kapalıyken)
/// Bölüm 1'in bitişini doldurur: çay dallarından varış kemeri + "ÇAY ALIM YERİ" tabelası,
/// dolu küfeler, yaprak çuvalları, kantar ve yaprak kamyonu (yaprak fabrikaya bununla gider).
/// Tekrar basınca eskisini silip yeniden kurar. Hiçbir parçada collider yok, oyunu etkilemez.
/// </summary>
public static class Bolum1VarisKurucu
{
    private const string MalzemeKlasoru = "Assets/Materials/Dekor";

    [MenuItem("Caydirma/Bolum 1 Varisini Susle")]
    private static void Kur()
    {
        Random.InitState(11);

        GameObject eski = GameObject.Find("VarisDekoru");
        if (eski != null) Undo.DestroyObjectImmediate(eski);

        GameObject varis = GameObject.Find("Varis");
        float vz = varis != null ? varis.transform.position.z : 395f;

        GameObject kok = new GameObject("VarisDekoru");
        Undo.RegisterCreatedObjectUndo(kok, "Bolum 1 Varis Dekoru");

        ObekleriTemizle(vz);
        Kemer(kok.transform, vz - 10f);
        Kufeler(kok.transform, vz);
        Cuvallar(kok.transform, vz);
        Kantar(kok.transform, new Vector3(-6.5f, 0f, vz + 1f));
        Kamyon(kok.transform, new Vector3(8.5f, 0f, vz + 9f));

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
        Debug.Log("Bolum 1 varis dekoru kuruldu. Sahneyi kaydetmeyi unutma (Ctrl+S).");
    }

    // Varış alanına denk gelen yakın çay öbeklerini gizler ki eşyalar içlerine gömülmesin.
    private static void ObekleriTemizle(float vz)
    {
        GameObject obekler = GameObject.Find("Dekor/CayObekleri");
        if (obekler == null) return;
        foreach (Transform t in obekler.transform)
        {
            Vector3 p = t.position;
            bool alanda = Mathf.Abs(p.x) < 13f && p.z > vz - 6f && p.z < vz + 20f;
            if (alanda && t.gameObject.activeSelf)
            {
                Undo.RecordObject(t.gameObject, "Obek gizle");
                t.gameObject.SetActive(false);
            }
        }
    }

    // ---------------- Varış kemeri ----------------

    private static void Kemer(Transform kok, float z)
    {
        Transform k = Grup("Kemer", kok);
        k.position = new Vector3(0f, 0f, z);
        Material ahsap = Malzeme("KemerAhsap", "#6b4a2f");
        Material[] yesiller = { Malzeme("ObekKoyu1", "#2f6b25"), Malzeme("ObekOrta", "#4f9a35"), Malzeme("ObekAcik", "#8fd35f") };

        foreach (int yon in new[] { -1, 1 })
        {
            Parca(PrimitiveType.Cylinder, "Direk", k, new Vector3(yon * 3.9f, 2.8f, 0f), new Vector3(0.35f, 2.8f, 0.35f), ahsap, true);
            // Direğe sarılan yapraklar
            for (float y = 0.6f; y < 5.4f; y += 0.7f)
                Parca(PrimitiveType.Sphere, "Yaprak", k, new Vector3(yon * 3.9f + Random.Range(-0.2f, 0.2f), y, Random.Range(-0.2f, 0.2f)),
                      Vector3.one * Random.Range(0.55f, 0.8f), yesiller[Random.Range(0, yesiller.Length)], false);
        }
        Parca(PrimitiveType.Cube, "Kiris", k, new Vector3(0f, 5.6f, 0f), new Vector3(8.4f, 0.35f, 0.35f), ahsap, true);
        // Kirişin üstünde çay dalı çelengi
        for (float x = -4.1f; x <= 4.1f; x += 0.55f)
            Parca(PrimitiveType.Sphere, "Celenk", k, new Vector3(x, 5.8f + Random.Range(-0.05f, 0.15f), Random.Range(-0.15f, 0.15f)),
                  Vector3.one * Random.Range(0.6f, 0.85f), yesiller[Random.Range(0, yesiller.Length)], false);

        // Tabela (kirişten sarkar)
        Parca(PrimitiveType.Cube, "Pano", k, new Vector3(0f, 4.55f, 0f), new Vector3(5.2f, 1.2f, 0.15f), Malzeme("TabelaAhsap", "#8a5a2b"), true);
        Parca(PrimitiveType.Cube, "Cerceve", k, new Vector3(0f, 4.55f, 0.02f), new Vector3(5.4f, 1.4f, 0.12f), ahsap, false);
        foreach (int yon in new[] { -1, 1 })
            Parca(PrimitiveType.Cube, "Ip", k, new Vector3(yon * 2.2f, 5.25f, 0f), new Vector3(0.05f, 0.5f, 0.05f), ahsap, false);
        Yazi(k, new Vector3(0f, 4.55f, -0.1f), "ÇAY ALIM YERİ", new Vector2(5f, 1f), Renk("#fff4d6"));
    }

    // ---------------- Küfeler ve çuvallar ----------------

    private static void Kufeler(Transform kok, float vz)
    {
        Transform g = Grup("Kufeler", kok);
        Material sepet = Malzeme("Sepet", "#8a5a2b");
        Material sepetKoyu = Malzeme("SepetKoyu", "#6e4521");
        Material yaprak = Malzeme("ObekOrta", "#4f9a35");
        Vector3[] yerler =
        {
            new Vector3(5.2f, 0f, vz - 2f), new Vector3(6.4f, 0f, vz - 0.5f), new Vector3(5.6f, 0f, vz + 1.2f),
            new Vector3(-5.2f, 0f, vz - 3f), new Vector3(-5.8f, 0f, vz + 4f), new Vector3(4.8f, 0f, vz + 4.5f)
        };
        foreach (Vector3 p in yerler)
        {
            Transform kf = Grup("Kufe", g);
            kf.position = p;
            kf.localEulerAngles = new Vector3(0f, Random.Range(0f, 360f), 0f);
            float s = Random.Range(0.85f, 1.1f);
            // Küfe: aşağı doğru daralan sepet
            Parca(PrimitiveType.Cylinder, "Alt", kf, new Vector3(0f, 0.35f * s, 0f), new Vector3(0.7f, 0.35f, 0.7f) * s, sepetKoyu, true);
            Parca(PrimitiveType.Cylinder, "Ust", kf, new Vector3(0f, 0.85f * s, 0f), new Vector3(0.9f, 0.2f, 0.9f) * s, sepet, true);
            Parca(PrimitiveType.Sphere, "Yapraklar", kf, new Vector3(0f, 1.05f * s, 0f), new Vector3(0.85f, 0.4f, 0.85f) * s, yaprak, false);
        }
    }

    private static void Cuvallar(Transform kok, float vz)
    {
        Transform g = Grup("Cuvallar", kok);
        Material cuval = Malzeme("Cuval", "#d9c9a3");
        Material ip = Malzeme("CuvalIp", "#8b6f47");
        Vector3[] yerler =
        {
            new Vector3(-7.6f, 0f, vz - 1f), new Vector3(-8.5f, 0f, vz - 0.2f), new Vector3(-8f, 0f, vz + 0.9f),
            new Vector3(-8.1f, 0.75f, vz - 0.5f)
        };
        foreach (Vector3 p in yerler)
        {
            Transform c = Grup("Cuval", g);
            c.position = p;
            c.localEulerAngles = new Vector3(0f, Random.Range(0f, 360f), 0f);
            Parca(PrimitiveType.Capsule, "Govde", c, new Vector3(0f, 0.5f, 0f), new Vector3(0.8f, 0.55f, 0.7f), cuval, true);
            Parca(PrimitiveType.Cylinder, "Ip", c, new Vector3(0f, 0.98f, 0f), new Vector3(0.3f, 0.05f, 0.3f), ip, false);
        }
    }

    // ---------------- Kantar ----------------

    private static void Kantar(Transform kok, Vector3 yer)
    {
        Transform k = Grup("Kantar", kok);
        k.position = yer;
        Material metal = Malzeme("KantarMetal", "#5b6770");
        Material beyaz = Malzeme("KantarKadran", "#f4efe4");
        Material kirmizi = Malzeme("KantarIbre", "#c0392b");

        Parca(PrimitiveType.Cube, "Tabla", k, new Vector3(0f, 0.15f, 0f), new Vector3(1.6f, 0.3f, 1.6f), metal, true);
        Parca(PrimitiveType.Cube, "Kolon", k, new Vector3(0f, 1.1f, 0.7f), new Vector3(0.2f, 1.8f, 0.2f), metal, true);
        // Kadran yola (oyuncuya) baksın: -z yönü
        Parca(PrimitiveType.Cylinder, "Kadran", k, new Vector3(0f, 2.2f, 0.62f), new Vector3(0.9f, 0.05f, 0.9f), beyaz, true, new Vector3(90f, 0f, 0f));
        Parca(PrimitiveType.Cylinder, "Cember", k, new Vector3(0f, 2.2f, 0.66f), new Vector3(1f, 0.04f, 1f), metal, false, new Vector3(90f, 0f, 0f));
        Parca(PrimitiveType.Cube, "Ibre", k, new Vector3(0.12f, 2.32f, 0.56f), new Vector3(0.05f, 0.38f, 0.02f), kirmizi, false, new Vector3(0f, 0f, -35f));
        // Tablada tartılan bir küfe
        Parca(PrimitiveType.Cylinder, "Kufe", k, new Vector3(0f, 0.7f, -0.1f), new Vector3(0.8f, 0.4f, 0.8f), Malzeme("Sepet", "#8a5a2b"), true);
        Parca(PrimitiveType.Sphere, "Yapraklar", k, new Vector3(0f, 1.1f, -0.1f), new Vector3(0.75f, 0.35f, 0.75f), Malzeme("ObekOrta", "#4f9a35"), false);
    }

    // ---------------- Kamyon ----------------

    private static void Kamyon(Transform kok, Vector3 yer)
    {
        Transform k = Grup("Kamyon", kok);
        k.position = yer;
        k.localEulerAngles = new Vector3(0f, -15f, 0f);
        Material kabin = Malzeme("KamyonKabin", "#2a6f9f");
        Material cam = Malzeme("KamyonCam", "#bfe3f2");
        Material kasa = Malzeme("KamyonKasa", "#a06a35");
        Material lastik = Malzeme("Lastik", "#222222");
        Material yaprak = Malzeme("ObekKoyu2", "#36782a");

        Parca(PrimitiveType.Cube, "Sasi", k, new Vector3(0f, 0.7f, 0f), new Vector3(2.3f, 0.3f, 6f), lastik, true);
        Parca(PrimitiveType.Cube, "Kabin", k, new Vector3(0f, 1.6f, -2.2f), new Vector3(2.2f, 1.6f, 1.6f), kabin, true);
        Parca(PrimitiveType.Cube, "OnCam", k, new Vector3(0f, 1.95f, -3.01f), new Vector3(1.8f, 0.7f, 0.05f), cam, false);
        Parca(PrimitiveType.Cube, "KasaTaban", k, new Vector3(0f, 1f, 0.9f), new Vector3(2.3f, 0.2f, 4.2f), kasa, true);
        foreach (int yon in new[] { -1, 1 })
            Parca(PrimitiveType.Cube, "KasaYan", k, new Vector3(yon * 1.1f, 1.45f, 0.9f), new Vector3(0.1f, 0.8f, 4.2f), kasa, true);
        Parca(PrimitiveType.Cube, "KasaArka", k, new Vector3(0f, 1.45f, 2.95f), new Vector3(2.3f, 0.8f, 0.1f), kasa, true);
        // Kasada yığılı yaprak
        for (int i = 0; i < 6; i++)
            Parca(PrimitiveType.Sphere, "Yaprak", k, new Vector3(Random.Range(-0.6f, 0.6f), 1.8f, 0.9f + (i - 2.5f) * 0.65f),
                  new Vector3(1.4f, 0.7f, 1.1f), yaprak, false);
        // Tekerlekler
        foreach (float tz in new[] { -2.1f, 1.9f })
            foreach (int yon in new[] { -1, 1 })
                Parca(PrimitiveType.Cylinder, "Teker", k, new Vector3(yon * 1.15f, 0.5f, tz), new Vector3(0.95f, 0.15f, 0.95f), lastik, true, new Vector3(0f, 0f, 90f));
    }

    // ---------------- Yardımcılar ----------------

    private static Transform Grup(string ad, Transform ebeveyn)
    {
        GameObject g = new GameObject(ad);
        g.transform.SetParent(ebeveyn, false);
        return g.transform;
    }

    private static GameObject Parca(PrimitiveType tip, string ad, Transform ebeveyn, Vector3 konum, Vector3 olcek,
                                    Material malzeme, bool golge, Vector3 aci = default)
    {
        GameObject go = GameObject.CreatePrimitive(tip);
        go.name = ad;
        go.transform.SetParent(ebeveyn, false);
        go.transform.localPosition = konum;
        go.transform.localEulerAngles = aci;
        go.transform.localScale = olcek;
        Object.DestroyImmediate(go.GetComponent<Collider>()); // Süs: çarpışma yok.
        MeshRenderer r = go.GetComponent<MeshRenderer>();
        r.sharedMaterial = malzeme;
        r.shadowCastingMode = golge ? ShadowCastingMode.On : ShadowCastingMode.Off;
        return go;
    }

    private static void Yazi(Transform ebeveyn, Vector3 konum, string metin, Vector2 kutu, Color renk)
    {
        GameObject go = new GameObject("Yazi");
        go.transform.SetParent(ebeveyn, false);
        go.transform.localPosition = konum;
        TextMeshPro tmp = go.AddComponent<TextMeshPro>();
        tmp.text = metin;
        tmp.fontSize = 8f;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = renk;
        tmp.rectTransform.sizeDelta = kutu;
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        tmp.enableAutoSizing = true;
        tmp.fontSizeMin = 0.5f;
        tmp.fontSizeMax = 8f;
    }

    private static Material Malzeme(string ad, string hex)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (!AssetDatabase.IsValidFolder("Assets/Materials")) AssetDatabase.CreateFolder("Assets", "Materials");
        if (!AssetDatabase.IsValidFolder(MalzemeKlasoru)) AssetDatabase.CreateFolder("Assets/Materials", "Dekor");
        string yol = MalzemeKlasoru + "/" + ad + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(yol);
        if (m == null) { m = new Material(shader); AssetDatabase.CreateAsset(m, yol); }
        Color c = Renk(hex);
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
        if (m.HasProperty("_Color")) m.SetColor("_Color", c);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.1f);
        EditorUtility.SetDirty(m);
        return m;
    }

    private static Color Renk(string hex)
    {
        ColorUtility.TryParseHtmlString(hex, out Color c);
        return c;
    }
}
