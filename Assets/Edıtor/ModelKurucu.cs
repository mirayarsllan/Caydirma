using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using TMPro;
using Object = UnityEngine.Object;
 
/// <summary>
/// Menü: Caydirma > Modelleri Guzellestir
/// Düz küp/küre görünümlerini, basit parçalardan yapılmış modellere çevirir:
///  - Prefab'lar (Assets/Prefabs): CayObegi, Cakil, Kok, Makas, Kus, Damla
///  - Sahnedeki karakter: Player > Gorsel > Tohum ve Yaprak
/// Çarpışma kutuları (collider), tag'ler ve kodlar AYNEN kalır; sadece görünüş değişir.
/// Eski görünüş silinmez, sadece gizlenir. Tekrar basınca modeller yeniden kurulur.
/// </summary>
public static class ModelKurucu
{
    private const string PrefabKlasoru = "Assets/Prefabs/";
    private const string MalzemeKlasoru = "Assets/Materials/Modeller";
 
    [MenuItem("Caydirma/Modelleri Guzellestir")]
    private static void Kur()
    {
        PrefabDuzenle("CayObegi", CayObegi, true);
        PrefabDuzenle("Cakil", Cakil, true);
        PrefabDuzenle("Kok", Kok, true);
        PrefabDuzenle("Makas", Makas, true);
        PrefabDuzenle("Kus", Kus, true);
        PrefabDuzenle("Damla", Damla, false);
 
        if (GameObject.Find("Player") != null)
        {
            KarakterModeli("Tohum", Tohum);
            KarakterModeli("Yaprak", Yaprak);
        }
        else
        {
            // Donusum sahnesi: modeller sahnenin kökünde duruyor (Player yok).
            SahneModeli("Tohum", Tohum);
            SahneModeli("Yaprak", Yaprak);
            SahneModeli("Paket", Paket);
        }
 
        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("ModelKurucu: modeller güzelleştirildi.");
    }
 
    // ================= Modeller (ölçüler metre; b = eski şeklin boyutu) =================
 
    private static void CayObegi(Transform g, Vector3 b)
    {
        Material koyu = Malzeme("ObekKoyu", "#2f6b25");
        Material orta = Malzeme("ObekOrta", "#4f9a35");
        Material acik = Malzeme("ObekAcik", "#8fd35f");
        Material govde = Malzeme("ObekGovde", "#5a3d24");
 
        Parca(PrimitiveType.Cylinder, "Govde", g, new Vector3(0, -b.y * 0.38f, 0), new Vector3(0.25f, b.y * 0.12f, 0.25f), govde);
        Parca(PrimitiveType.Sphere, "TacAlt", g, new Vector3(0, -b.y * 0.12f, 0), new Vector3(b.x * 1.05f, b.y * 0.45f, b.z * 1.05f), koyu);
        Parca(PrimitiveType.Sphere, "TacOrta", g, new Vector3(0, b.y * 0.12f, 0), new Vector3(b.x * 0.95f, b.y * 0.42f, b.z * 0.95f), orta);
        Parca(PrimitiveType.Sphere, "TacUst", g, new Vector3(0, b.y * 0.33f, 0), new Vector3(b.x * 0.65f, b.y * 0.3f, b.z * 0.65f), koyu);
        // Oyuncuya bakan yüzde açık yeşil yaprak benekleri
        Vector3[] benek =
        {
            new Vector3(-0.35f, -0.1f, -0.5f), new Vector3(0.3f, 0f, -0.5f), new Vector3(0f, 0.2f, -0.47f),
            new Vector3(-0.25f, 0.33f, -0.33f), new Vector3(0.25f, -0.2f, -0.5f), new Vector3(0.05f, -0.05f, -0.52f)
        };
        foreach (Vector3 p in benek)
            Parca(PrimitiveType.Sphere, "Yaprak", g, Vector3.Scale(p, b), new Vector3(0.35f, 0.16f, 0.12f), acik, new Vector3(0, 0, UnityEngine.Random.Range(-40f, 40f)));
    }
 
    private static void Cakil(Transform g, Vector3 b)
    {
        Material g1 = Malzeme("Cakil1", "#8b8c84");
        Material g2 = Malzeme("Cakil2", "#a8a69c");
        Material g3 = Malzeme("Cakil3", "#bdbbb2");
        Parca(PrimitiveType.Sphere, "Tas1", g, new Vector3(-b.x * 0.22f, -b.y * 0.05f, 0), new Vector3(b.x * 0.6f, b.y * 1.1f, b.z * 0.95f), g1);
        Parca(PrimitiveType.Sphere, "Tas2", g, new Vector3(b.x * 0.24f, -b.y * 0.12f, b.z * 0.05f), new Vector3(b.x * 0.52f, b.y * 0.85f, b.z * 0.85f), g2);
        Parca(PrimitiveType.Sphere, "Tas3", g, new Vector3(b.x * 0.02f, b.y * 0.12f, -b.z * 0.2f), new Vector3(b.x * 0.32f, b.y * 0.6f, b.z * 0.5f), g3);
    }
 
    private static void Kok(Transform g, Vector3 b)
    {
        Material kahve = Malzeme("KokKahve", "#6b4423");
        Material acik = Malzeme("KokAcik", "#8a5a2b");
        float kalin = Mathf.Min(b.y, b.z);
        // Yolu enine kesen kalın kök
        Parca(PrimitiveType.Cylinder, "Ana", g, Vector3.zero, new Vector3(kalin, b.x * 0.5f, kalin), kahve, new Vector3(0, 0, 90));
        // Boğumlar ve topraktan çıkan ince kökler
        Parca(PrimitiveType.Sphere, "Bogum1", g, new Vector3(-b.x * 0.2f, 0, 0), Vector3.one * kalin * 1.3f, acik);
        Parca(PrimitiveType.Sphere, "Bogum2", g, new Vector3(b.x * 0.28f, 0, 0), Vector3.one * kalin * 1.2f, acik);
        Parca(PrimitiveType.Cylinder, "Ince1", g, new Vector3(-b.x * 0.35f, -kalin * 0.1f, -kalin * 0.6f), new Vector3(kalin * 0.4f, kalin * 1.2f, kalin * 0.4f), kahve, new Vector3(60, 0, 30));
        Parca(PrimitiveType.Cylinder, "Ince2", g, new Vector3(b.x * 0.1f, -kalin * 0.1f, kalin * 0.6f), new Vector3(kalin * 0.4f, kalin * 1.2f, kalin * 0.4f), kahve, new Vector3(-60, 0, -20));
    }
 
    private static void Makas(Transform g, Vector3 b)
    {
        Material metal = Malzeme("MakasMetal", "#c9ccd1", 0.85f, 0.8f);
        Material sap = Malzeme("MakasSap", "#c0392b");
        Material vida = Malzeme("MakasVida", "#333333");
        // Çapraz iki bıçak (oyuncuya dönük)
        Parca(PrimitiveType.Cube, "Bicak1", g, Vector3.zero, new Vector3(b.x * 0.95f, b.y * 0.16f, 0.08f), metal, new Vector3(0, 0, 18));
        Parca(PrimitiveType.Cube, "Bicak2", g, new Vector3(0, 0, -0.05f), new Vector3(b.x * 0.95f, b.y * 0.16f, 0.08f), metal, new Vector3(0, 0, -18));
        // Vida
        Parca(PrimitiveType.Cylinder, "Vida", g, new Vector3(0, 0, -0.1f), new Vector3(0.18f, 0.04f, 0.18f), vida, new Vector3(90, 0, 0));
        // Kırmızı saplar (halka gibi)
        foreach (int yon in new[] { -1, 1 })
            Parca(PrimitiveType.Cylinder, "Sap", g, new Vector3(yon * b.x * 0.52f, 0, -0.02f), new Vector3(0.38f, 0.05f, 0.3f), sap, new Vector3(90, 0, 0));
    }
 
    private static void Kus(Transform g, Vector3 b)
    {
        Material govde = Malzeme("KusGovde", "#3d4a5c");
        Material karin = Malzeme("KusKarin", "#d9d4c7");
        Material gaga = Malzeme("KusGaga", "#f0a020");
        Material beyaz = Malzeme("KusGozBeyaz", "#ffffff");
        Material siyah = Malzeme("KusGozSiyah", "#111111");
 
        Parca(PrimitiveType.Sphere, "Govde", g, Vector3.zero, new Vector3(b.x * 0.55f, b.y * 0.7f, b.z * 0.85f), govde);
        Parca(PrimitiveType.Sphere, "Karin", g, new Vector3(0, -b.y * 0.08f, -b.z * 0.18f), new Vector3(b.x * 0.42f, b.y * 0.5f, b.z * 0.5f), karin);
        // Baş oyuncuya bakar (-Z)
        Vector3 bas = new Vector3(0, b.y * 0.25f, -b.z * 0.38f);
        Parca(PrimitiveType.Sphere, "Bas", g, bas, Vector3.one * b.y * 0.5f, govde);
        Parca(PrimitiveType.Cube, "Gaga", g, bas + new Vector3(0, -b.y * 0.04f, -b.y * 0.27f), new Vector3(0.1f, 0.1f, 0.22f), gaga, new Vector3(0, 0, 45));
        foreach (int yon in new[] { -1, 1 })
        {
            Vector3 goz = bas + new Vector3(yon * b.y * 0.12f, b.y * 0.06f, -b.y * 0.2f);
            Parca(PrimitiveType.Sphere, "Goz", g, goz, Vector3.one * 0.12f, beyaz);
            Parca(PrimitiveType.Sphere, "Bebek", g, goz + new Vector3(0, 0, -0.05f), Vector3.one * 0.06f, siyah);
            // Açık kanatlar
            Parca(PrimitiveType.Sphere, "Kanat", g, new Vector3(yon * b.x * 0.42f, b.y * 0.1f, 0), new Vector3(b.x * 0.6f, b.y * 0.12f, b.z * 0.45f), govde, new Vector3(0, 0, yon * 15f));
        }
        Parca(PrimitiveType.Cube, "Kuyruk", g, new Vector3(0, b.y * 0.05f, b.z * 0.45f), new Vector3(b.x * 0.3f, 0.06f, b.z * 0.3f), govde, new Vector3(-15, 0, 0));
    }
 
    private static void Damla(Transform g, Vector3 b)
    {
        // Damlanın kendi küresi kalır; üstüne sivri uç ve parlak bir ışık lekesi eklenir.
        Material su = Malzeme("DamlaSu", "#4fb3f0", 0f, 0.9f);
        Material parlak = Malzeme("DamlaParlak", "#ffffff", 0f, 0.9f);
        Parca(PrimitiveType.Sphere, "Uc1", g, new Vector3(0, b.y * 0.32f, 0), new Vector3(b.x * 0.7f, b.y * 0.6f, b.z * 0.7f), su);
        Parca(PrimitiveType.Sphere, "Uc2", g, new Vector3(0, b.y * 0.6f, 0), new Vector3(b.x * 0.3f, b.y * 0.45f, b.z * 0.3f), su);
        Parca(PrimitiveType.Sphere, "Parlama", g, new Vector3(-b.x * 0.18f, b.y * 0.12f, -b.z * 0.4f), new Vector3(b.x * 0.18f, b.y * 0.26f, b.z * 0.08f), parlak);
    }
 
    private static void Tohum(Transform g, Vector3 b)
    {
        Material kabuk = Malzeme("TohumKabuk", "#7a4a26");
        Material cizgi = Malzeme("TohumCizgi", "#5a3519");
        Material filiz = Malzeme("TohumFiliz", "#7cc24a");
 
        Parca(PrimitiveType.Sphere, "Kabuk", g, Vector3.zero, new Vector3(b.x * 0.85f, b.y, b.z * 0.85f), kabuk);
        Parca(PrimitiveType.Cube, "Cizgi", g, new Vector3(0, 0, -b.z * 0.36f), new Vector3(0.05f, b.y * 0.8f, 0.05f), cizgi);
        Parca(PrimitiveType.Cube, "Cizgi", g, new Vector3(0, 0, b.z * 0.36f), new Vector3(0.05f, b.y * 0.8f, 0.05f), cizgi);
        // Tepede küçük filiz
        Parca(PrimitiveType.Cylinder, "Sap", g, new Vector3(0, b.y * 0.55f, 0), new Vector3(0.06f, b.y * 0.12f, 0.06f), filiz);
        Parca(PrimitiveType.Sphere, "Yaprakcik", g, new Vector3(-0.1f, b.y * 0.66f, 0), new Vector3(0.22f, 0.08f, 0.12f), filiz, new Vector3(0, 0, 25));
        Parca(PrimitiveType.Sphere, "Yaprakcik", g, new Vector3(0.1f, b.y * 0.66f, 0), new Vector3(0.22f, 0.08f, 0.12f), filiz, new Vector3(0, 0, -25));
    }
 
    private static void Yaprak(Transform g, Vector3 b)
    {
        Material yesil = Malzeme("YaprakYesil", "#4caf50");
        Material damar = Malzeme("YaprakDamar", "#2e7d32");
        Material sap = Malzeme("YaprakSap", "#6b8e23");
 
        float boy = b.y, en = b.x * 0.85f;
        // Yaprak yüzeyi (kameraya dönük), alttan sap
        Parca(PrimitiveType.Sphere, "Yuzey", g, new Vector3(0, boy * 0.05f, 0), new Vector3(en, boy * 0.9f, 0.14f), yesil);
        Parca(PrimitiveType.Cylinder, "Sap", g, new Vector3(0, -boy * 0.43f, 0), new Vector3(0.07f, boy * 0.07f, 0.07f), sap);
        // Orta damar ve yan damarlar (iki yüzde de görünsün)
        foreach (float z in new[] { -0.075f, 0.075f })
        {
            Parca(PrimitiveType.Cube, "Damar", g, new Vector3(0, boy * 0.03f, z), new Vector3(0.05f, boy * 0.8f, 0.02f), damar);
            for (int i = -2; i <= 2; i++)
                foreach (int yon in new[] { -1, 1 })
                    Parca(PrimitiveType.Cube, "YanDamar", g, new Vector3(yon * en * 0.16f, boy * (0.05f + i * 0.14f), z),
                          new Vector3(en * 0.32f, 0.03f, 0.02f), damar, new Vector3(0, 0, yon * 35f));
        }
    }
 
    private static void Paket(Transform g, Vector3 b)
    {
        Material yesil = Malzeme("PaketYesil", "#1f6b3a");
        Material beyaz = Malzeme("PaketBeyaz", "#f4efe4");
        Material altin = Malzeme("PaketAltin", "#d4a017", 0.6f, 0.6f);
 
        Parca(PrimitiveType.Cube, "Kutu", g, Vector3.zero, b, yesil);
        // Altın kapak şeridi ve beyaz etiket (kameraya bakan yüzde)
        Parca(PrimitiveType.Cube, "Kapak", g, new Vector3(0, b.y * 0.44f, 0), new Vector3(b.x * 1.02f, b.y * 0.12f, b.z * 1.02f), altin);
        Parca(PrimitiveType.Cube, "Etiket", g, new Vector3(0, -b.y * 0.05f, -b.z * 0.51f), new Vector3(b.x * 0.8f, b.y * 0.4f, 0.02f), beyaz);
        Parca(PrimitiveType.Sphere, "YaprakSembol", g, new Vector3(0, b.y * 0.27f, -b.z * 0.51f), new Vector3(b.x * 0.18f, b.y * 0.12f, 0.02f), Malzeme("YaprakYesil", "#4caf50"), new Vector3(0, 0, 30));
 
        GameObject yazi = new GameObject("Yazi");
        yazi.transform.SetParent(g, false);
        yazi.transform.localPosition = new Vector3(0, -b.y * 0.05f, -b.z * 0.53f);
        TextMeshPro tmp = yazi.AddComponent<TextMeshPro>();
        tmp.text = "ÇAY";
        tmp.fontSize = b.y * 3f;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Renk("#1f6b3a");
        tmp.rectTransform.sizeDelta = new Vector2(b.x * 0.8f, b.y * 0.4f);
        // Tek satır kalsın, kutuya sığacak kadar küçülsün.
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        tmp.enableAutoSizing = true;
        tmp.fontSizeMin = 0.5f;
        tmp.fontSizeMax = tmp.fontSize;
    }
 
    private static Color Renk(string hex)
    {
        ColorUtility.TryParseHtmlString(hex, out Color c);
        return c;
    }
 
    /// <summary>Donusum sahnesindeki kökteki modeli (Tohum, Yaprak, Paket) güzelleştirir.</summary>
    private static void SahneModeli(string ad, Action<Transform, Vector3> kur)
    {
        GameObject model = null;
        foreach (GameObject kok in EditorSceneManager.GetActiveScene().GetRootGameObjects())
            if (kok.name == ad) { model = kok; break; }
        if (model == null) return;
 
        Transform eski = model.transform.Find("Gorunum");
        if (eski != null) Undo.DestroyObjectImmediate(eski.gameObject);
        Transform g = GorunumHazirla(model.transform, out Vector3 boyut);
        Undo.RegisterCreatedObjectUndo(g.gameObject, "Sahne modeli");
        kur(g, boyut);
        MeshRenderer r = model.GetComponent<MeshRenderer>();
        if (r != null) { Undo.RecordObject(r, "Eski gorunusu gizle"); r.enabled = false; }
    }
 
    // ================= Kurulum yardımcıları =================
 
    private static void PrefabDuzenle(string ad, Action<Transform, Vector3> kur, bool eskiyiGizle)
    {
        string yol = PrefabKlasoru + ad + ".prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(yol) == null)
        {
            Debug.LogWarning("ModelKurucu: prefab bulunamadı: " + yol);
            return;
        }
 
        GameObject kok = PrefabUtility.LoadPrefabContents(yol);
        try
        {
            UnityEngine.Random.InitState(ad.GetHashCode());
            Transform g = GorunumHazirla(kok.transform, out Vector3 boyut);
            kur(g, boyut);
            MeshRenderer r = kok.GetComponent<MeshRenderer>();
            if (r != null) r.enabled = !eskiyiGizle;
            PrefabUtility.SaveAsPrefabAsset(kok, yol);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(kok);
        }
    }
 
    private static void KarakterModeli(string ad, Action<Transform, Vector3> kur)
    {
        GameObject oyuncu = GameObject.Find("Player");
        Transform model = oyuncu != null ? oyuncu.transform.Find("Gorsel/" + ad) : null;
        if (model == null)
        {
            Debug.LogWarning("ModelKurucu: sahnede Player > Gorsel > " + ad + " bulunamadı (level1 sahnesi açık mı?)");
            return;
        }
 
        bool aktifti = model.gameObject.activeSelf;
        Transform eski = model.Find("Gorunum");
        if (eski != null) Undo.DestroyObjectImmediate(eski.gameObject);
 
        Transform g = GorunumHazirla(model, out Vector3 boyut);
        Undo.RegisterCreatedObjectUndo(g.gameObject, "Karakter modeli");
        kur(g, boyut);
 
        MeshRenderer r = model.GetComponent<MeshRenderer>();
        if (r != null) { Undo.RecordObject(r, "Eski gorunusu gizle"); r.enabled = false; }
        model.gameObject.SetActive(aktifti);
    }
 
    /// <summary>
    /// Objenin altına "Gorunum" adlı boş bir grup açar. Grup dünyaya göre döndürülmemiş ve ölçeklenmemiştir,
    /// böylece parçaların ölçüleri doğrudan metre olarak yazılabilir. boyut = eski şeklin dünyadaki boyu.
    /// </summary>
    private static Transform GorunumHazirla(Transform kok, out Vector3 boyut)
    {
        Transform eski = kok.Find("Gorunum");
        if (eski != null) Object.DestroyImmediate(eski.gameObject);
 
        MeshFilter mf = kok.GetComponent<MeshFilter>();
        Vector3 mesh = mf != null && mf.sharedMesh != null ? mf.sharedMesh.bounds.size : Vector3.one;
        Vector3 v = kok.TransformVector(mesh);
        boyut = new Vector3(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));
 
        Transform g = new GameObject("Gorunum").transform;
        g.SetParent(kok, false);
        g.rotation = Quaternion.identity;
        Vector3 olcek = Vector3.one;
        for (int i = 0; i < 3; i++)
        {
            Vector3 eksen = Vector3.zero;
            eksen[i] = 1f;
            float uzunluk = kok.TransformVector(kok.InverseTransformDirection(eksen)).magnitude;
            olcek[i] = uzunluk > 0.0001f ? 1f / uzunluk : 1f;
        }
        g.localScale = olcek;
        return g;
    }
 
    private static void Parca(PrimitiveType tip, string ad, Transform ebeveyn, Vector3 konum, Vector3 olcek,
                              Material malzeme, Vector3 aci = default)
    {
        GameObject go = GameObject.CreatePrimitive(tip);
        go.name = ad;
        go.transform.SetParent(ebeveyn, false);
        go.transform.localPosition = konum;
        go.transform.localEulerAngles = aci;
        go.transform.localScale = olcek;
        Object.DestroyImmediate(go.GetComponent<Collider>()); // Çarpışmayı ana obje yapar, parçalar değil.
        go.GetComponent<MeshRenderer>().sharedMaterial = malzeme;
    }
 
    private static Material Malzeme(string ad, string hex, float metal = 0f, float parlaklik = 0.15f)
    {
        if (!AssetDatabase.IsValidFolder("Assets/Materials")) AssetDatabase.CreateFolder("Assets", "Materials");
        if (!AssetDatabase.IsValidFolder(MalzemeKlasoru)) AssetDatabase.CreateFolder("Assets/Materials", "Modeller");
 
        string yol = MalzemeKlasoru + "/" + ad + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(yol);
        if (m == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            m = new Material(shader);
            AssetDatabase.CreateAsset(m, yol);
        }
        ColorUtility.TryParseHtmlString(hex, out Color c);
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
        if (m.HasProperty("_Color")) m.SetColor("_Color", c);
        if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", metal);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", parlaklik);
        EditorUtility.SetDirty(m);
        return m;
    }
}
 