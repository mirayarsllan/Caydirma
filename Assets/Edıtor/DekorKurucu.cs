using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Menü: Caydirma > Bolum 1 Dekorunu Kur
/// Bölüm 1'i konsept resme (gorseller/tarla.png) benzetir:
/// gökyüzü + güneş, sabah sisi, uzak dağlar, çay terası tepeleri, ev,
/// yol çizgileri, teras taşları, yol kenarı çay öbekleri ve bitişte toplayıcı küfesi.
/// Tekrar basınca eski dekoru silip yeniden kurar. Dekorda collider yok, oyunu etkilemez.
/// </summary>
public static class DekorKurucu
{
    private const string MalzemeKlasoru = "Assets/Materials/Dekor";
    private const float BaslangicZ = -20f;
    private const float BitisZ = 470f;
    private const float YolSonu = 410f;

    [MenuItem("Caydirma/Bolum 1 Dekorunu Kur")]
    private static void Bolum1DekorKur()
    {
        Random.InitState(6); // Her basışta aynı yerleşim çıksın.

        GameObject eski = GameObject.Find("Dekor");
        if (eski != null) Undo.DestroyObjectImmediate(eski);

        GameObject kok = new GameObject("Dekor");
        Undo.RegisterCreatedObjectUndo(kok, "Bolum 1 Dekoru");

        Zemin(Grup("Zemin", kok.transform));
        YolCizgileri(Grup("YolCizgileri", kok.transform));
        TerasTaslari(Grup("TerasTaslari", kok.transform));
        CayObekleri(Grup("CayObekleri", kok.transform));
        Kufe(kok.transform);
        UzakManzara(kok.transform);
        GokyuzuIsikSis();

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
        Debug.Log("Bolum 1 dekoru kuruldu.");
    }

    // ---------------- Parçalar ----------------

    private static void Zemin(Transform grup)
    {
        // Yolun altında ve iki yanında uzanan çimen. Yolun üst yüzeyinden biraz aşağıda.
        Parca(PrimitiveType.Cube, "Cimen", grup, new Vector3(0f, -0.56f, 480f),
              new Vector3(240f, 1f, 1100f), Malzeme("Cimen", "#5f9e3e"), true, false);
    }

    private static void YolCizgileri(Transform grup)
    {
        // 3 şeridi ayıran iki koyu tekerlek izi (x = -1 ve 1).
        Material iz = Malzeme("YolIzi", "#5d3f26");
        foreach (float x in new[] { -1f, 1f })
            Parca(PrimitiveType.Cube, "Iz", grup, new Vector3(x, 0.005f, 200f),
                  new Vector3(0.08f, 0.01f, 420f), iz, true, false);
    }

    private static void TerasTaslari(Transform grup)
    {
        Material[] griler =
        {
            Malzeme("Tas1", "#9a9a90"), Malzeme("Tas2", "#8b8c84"),
            Malzeme("Tas3", "#a8a69c"), Malzeme("Tas4", "#7f8079")
        };

        for (float z = -10f; z < YolSonu; z += 2f)
            foreach (float x in new[] { -3.3f, 3.3f })
                Parca(PrimitiveType.Cube, "Tas", grup, new Vector3(x, 0.2f, z + 1f),
                      new Vector3(0.6f, 0.5f, 1.9f), griler[Random.Range(0, griler.Length)], true, true);
    }

    private static void CayObekleri(Transform grup)
    {
        Material govde = Malzeme("ObekGovde", "#5a3d24");
        Material[] koyular = { Malzeme("ObekKoyu1", "#2f6b25"), Malzeme("ObekKoyu2", "#36782a"), Malzeme("ObekKoyu3", "#2b6222") };
        Material orta = Malzeme("ObekOrta", "#4f9a35");
        Material acik = Malzeme("ObekAcik", "#8fd35f");

        // Yolun iki yanında 3 sıra: yakın sıra küçük ve sık, uzak sıralar büyük ve seyrek.
        float[] uzaklik = { 6.5f, 12f, 19f };
        float[] aralik = { 6f, 8f, 10f };
        float[] boyut = { 1f, 1.3f, 1.6f };

        for (int sira = 0; sira < uzaklik.Length; sira++)
        {
            foreach (int yon in new[] { -1, 1 })
            {
                for (float z = BaslangicZ + Random.Range(0f, aralik[sira]); z < BitisZ; z += aralik[sira] + Random.Range(-1.5f, 1.5f))
                {
                    float x = yon * (uzaklik[sira] + Random.Range(-1f, 1f));
                    float s = boyut[sira] * Random.Range(0.85f, 1.15f);
                    bool golge = sira == 0;

                    GameObject obek = new GameObject("CayObegi");
                    obek.transform.SetParent(grup, false);
                    obek.transform.localPosition = new Vector3(x, 0f, z);
                    Transform t = obek.transform;

                    Parca(PrimitiveType.Cylinder, "Govde", t, new Vector3(0f, 0.6f * s, 0f),
                          new Vector3(0.3f * s, 0.6f * s, 0.3f * s), govde, true, golge);
                    Parca(PrimitiveType.Sphere, "Tac", t, new Vector3(0f, 1.9f * s, 0f),
                          new Vector3(3.2f * s, 1.9f * s, 3.2f * s), koyular[Random.Range(0, koyular.Length)], true, golge);
                    Parca(PrimitiveType.Sphere, "TacUst", t, new Vector3(-0.2f * s, 2.5f * s, -0.3f * s),
                          new Vector3(2.3f * s, 1.1f * s, 2.3f * s), orta, true, false);
                    // Açık yeşil yaprak benekleri
                    for (int i = 0; i < 4; i++)
                    {
                        Vector3 yer = new Vector3(Random.Range(-1.1f, 1.1f) * s, Random.Range(1.6f, 2.6f) * s, -1.2f * s);
                        Parca(PrimitiveType.Sphere, "Yaprak", t, yer,
                              new Vector3(0.45f * s, 0.2f * s, 0.2f * s), acik, true, false);
                    }
                }
            }
        }
    }

    private static void Kufe(Transform kok)
    {
        // Bitiş: toplayıcı küfesi. Varis'in kendi görüntüsü gizlenir, collider'ı (trigger) aynen çalışır.
        GameObject varis = GameObject.Find("Varis");
        Vector3 yer = varis != null ? varis.transform.position : new Vector3(0f, 1f, 395f);
        if (varis != null)
        {
            MeshRenderer r = varis.GetComponent<MeshRenderer>();
            if (r != null) { Undo.RecordObject(r, "Varis gizle"); r.enabled = false; }
        }

        Transform kufe = Grup("Kufe", kok);
        kufe.position = new Vector3(yer.x, 0f, yer.z);
        Parca(PrimitiveType.Cylinder, "Sepet", kufe, new Vector3(0f, 0.6f, 0f),
              new Vector3(5f, 0.6f, 5f), Malzeme("Sepet", "#8a5a2b"), true, true);
        Parca(PrimitiveType.Cylinder, "Yapraklar", kufe, new Vector3(0f, 0.65f, 0f),
              new Vector3(4.5f, 0.62f, 4.5f), Malzeme("ObekOrta", "#4f9a35"), true, false);
    }

    private static void UzakManzara(Transform kok)
    {
        // Bu grup kamerayla ileri gider (ArkaPlanTakip), dağlar hep uzakta kalır.
        Transform uzak = Grup("UzakManzara", kok);
        uzak.gameObject.AddComponent<ArkaPlanTakip>();

        // Dağlar (2 katman, sisle soluklaşır)
        Material dag1 = Malzeme("DagUzak", "#9cb7c4");
        Material dag2 = Malzeme("DagYakin", "#86a9a0");
        Parca(PrimitiveType.Sphere, "Dag", uzak, new Vector3(-90f, 0f, 430f), new Vector3(320f, 150f, 60f), dag1, false, false);
        Parca(PrimitiveType.Sphere, "Dag", uzak, new Vector3(40f, 0f, 450f), new Vector3(260f, 190f, 60f), dag1, false, false);
        Parca(PrimitiveType.Sphere, "Dag", uzak, new Vector3(170f, 0f, 430f), new Vector3(300f, 130f, 60f), dag1, false, false);
        Parca(PrimitiveType.Sphere, "Dag", uzak, new Vector3(-20f, 0f, 380f), new Vector3(420f, 90f, 50f), dag2, false, false);

        // Çay terası tepeleri: her tepe üst üste binen yeşil katmanlar (teras basamakları)
        Tepe(uzak, new Vector3(-115f, -20f, 260f), new Vector3(260f, 75f, 160f), "#5f9e3e", "#3f7a2a");
        Tepe(uzak, new Vector3(115f, -20f, 250f), new Vector3(260f, 75f, 160f), "#5a9a3a", "#3c7628");
        Tepe(uzak, new Vector3(-72f, -8f, 190f), new Vector3(110f, 30f, 70f), "#78b052", "#4f8a35");
        Tepe(uzak, new Vector3(72f, -8f, 190f), new Vector3(110f, 30f, 70f), "#73ab4d", "#4c8632");

        // Tepedeki küçük ev
        Transform ev = Grup("Ev", uzak);
        ev.localPosition = new Vector3(88f, 14f, 225f);
        Parca(PrimitiveType.Cube, "Duvar", ev, new Vector3(0f, 1.5f, 0f), new Vector3(4.4f, 3f, 4f), Malzeme("EvDuvar", "#f4efe4"), false, false);
        Parca(PrimitiveType.Cube, "Cati", ev, new Vector3(0f, 3.2f, 0f), new Vector3(3.4f, 3.4f, 4.4f), Malzeme("EvCati", "#b8432f"), false, false, new Vector3(0f, 0f, 45f));
        Parca(PrimitiveType.Cube, "Kapi", ev, new Vector3(0f, 0.9f, -2.01f), new Vector3(1f, 1.8f, 0.05f), Malzeme("EvKapi", "#6b4a2f"), false, false);

        // Bulutlar
        Material beyaz = Malzeme("Bulut", "#ffffff");
        foreach (Vector3 b in new[] { new Vector3(-120f, 85f, 380f), new Vector3(10f, 100f, 420f), new Vector3(150f, 90f, 390f) })
        {
            Transform bulut = Grup("Bulut", uzak);
            bulut.localPosition = b;
            Parca(PrimitiveType.Sphere, "B", bulut, new Vector3(0f, 0f, 0f), new Vector3(40f, 30f, 20f), beyaz, false, false);
            Parca(PrimitiveType.Sphere, "B", bulut, new Vector3(-24f, -6f, 2f), new Vector3(30f, 22f, 18f), beyaz, false, false);
            Parca(PrimitiveType.Sphere, "B", bulut, new Vector3(24f, -6f, 2f), new Vector3(30f, 22f, 18f), beyaz, false, false);
        }
    }

    private static void Tepe(Transform ebeveyn, Vector3 yer, Vector3 olcek, string acikRenk, string koyuRenk)
    {
        Transform tepe = Grup("Tepe", ebeveyn);
        tepe.localPosition = yer;
        Material acik = Malzeme("Tepe" + acikRenk.Substring(1), acikRenk);
        Material koyu = Malzeme("Tepe" + koyuRenk.Substring(1), koyuRenk);

        // Aşağıdan yukarı küçülen dilimler: açık/koyu sırayla, teras çizgisi gibi görünür.
        int kat = 6;
        for (int i = 0; i < kat; i++)
        {
            float k = 1f - i * 0.12f;
            Parca(PrimitiveType.Sphere, "Teras", tepe, new Vector3(0f, i * olcek.y * 0.075f, 0f),
                  new Vector3(olcek.x * k, olcek.y * k, olcek.z * k), i % 2 == 0 ? acik : koyu, false, false);
        }
    }

    private static void GokyuzuIsikSis()
    {
        // Güneş: sağ-önden gelen sıcak sabah ışığı
        Light gunes = null;
        foreach (Light l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            if (l.type == LightType.Directional) { gunes = l; break; }
        if (gunes != null)
        {
            Undo.RecordObject(gunes, "Gunes");
            Undo.RecordObject(gunes.transform, "Gunes");
            gunes.color = Renk("#fff1cf");
            gunes.intensity = 1.2f;
            gunes.transform.rotation = Quaternion.Euler(28f, 215f, 0f);
            RenderSettings.sun = gunes;
        }

        // Gökyüzü
        Shader gokShader = Shader.Find("Skybox/Procedural");
        if (gokShader != null)
        {
            Material gok = MalzemeAsset("Gokyuzu", gokShader);
            gok.SetFloat("_SunSize", 0.07f);
            gok.SetFloat("_AtmosphereThickness", 0.75f);
            gok.SetColor("_SkyTint", Renk("#8fc8e8"));
            gok.SetColor("_GroundColor", Renk("#dfeee8"));
            gok.SetFloat("_Exposure", 1.3f);
            EditorUtility.SetDirty(gok);
            RenderSettings.skybox = gok;
        }

        // Sabah sisi: yakın her şey net, uzaklar soluk
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = Renk("#e3efe9");
        RenderSettings.fogStartDistance = 60f;
        RenderSettings.fogEndDistance = 520f;

        Camera kamera = Camera.main;
        if (kamera != null)
        {
            Undo.RecordObject(kamera, "Kamera");
            kamera.clearFlags = CameraClearFlags.Skybox;
            kamera.farClipPlane = 1000f;
        }
    }

    // ---------------- Yardımcılar ----------------

    private static Transform Grup(string ad, Transform ebeveyn)
    {
        GameObject g = new GameObject(ad);
        g.transform.SetParent(ebeveyn, false);
        return g.transform;
    }

    private static GameObject Parca(PrimitiveType tip, string ad, Transform ebeveyn, Vector3 konum, Vector3 olcek,
                                    Material malzeme, bool sabit, bool golge, Vector3 aci = default)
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

        if (sabit) GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.BatchingStatic);
        return go;
    }

    private static Material Malzeme(string ad, string hex)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material m = MalzemeAsset(ad, shader);
        Color c = Renk(hex);
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
        if (m.HasProperty("_Color")) m.SetColor("_Color", c);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.1f);
        EditorUtility.SetDirty(m);
        return m;
    }

    private static Material MalzemeAsset(string ad, Shader shader)
    {
        if (!AssetDatabase.IsValidFolder("Assets/Materials")) AssetDatabase.CreateFolder("Assets", "Materials");
        if (!AssetDatabase.IsValidFolder(MalzemeKlasoru)) AssetDatabase.CreateFolder("Assets/Materials", "Dekor");

        string yol = MalzemeKlasoru + "/" + ad + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(yol);
        if (m == null)
        {
            m = new Material(shader);
            AssetDatabase.CreateAsset(m, yol);
        }
        return m;
    }

    private static Color Renk(string hex)
    {
        ColorUtility.TryParseHtmlString(hex, out Color c);
        return c;
    }
}
