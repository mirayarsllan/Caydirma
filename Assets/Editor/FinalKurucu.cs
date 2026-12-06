using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System;
using System.Collections.Generic;
using System.Globalization;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

/// <summary>
/// Menü: Caydirma > Final Bolumunu Hazirla
/// level1'in kopyası olan level7 sahnesini finale çevirir:
///  - Eski bölüm objelerini siler (Dekor, Engeller, Damlalar, Aromalar, Bantlar)
///  - Yol 800, varış 795, hız 21.3, süre 55, bölüm numarası 7
///  - Player > Gorsel altına ince belli kahvehane bardağı modeli ekler ve başlangıç biçimi yapar ("Devrildin!")
///  - Tekir kediyi, pati uyarısını ve patiyi kurar (Kedi.cs)
///  - Bitişe altın tepsiyi koyar
/// </summary>
public static class FinalKurucu
{
    private const string MalzemeKlasoru = "Assets/Materials/Final";

    [MenuItem("Caydirma/Final Bolumunu Hazirla")]
    private static void Hazirla()
    {
        GameObject player = GameObject.Find("Player");
        GameObject yonetici = GameObject.Find("BolumYoneticisi");
        if (player == null || yonetici == null)
        {
            Debug.LogError("FinalKurucu: Player ve BolumYoneticisi bulunamadı. level7 sahnesi açık mı?");
            return;
        }

        foreach (string ad in new[] { "Dekor", "Engeller", "Damlalar", "Aromalar", "Bantlar", "Kedi" })
        {
            GameObject eski = GameObject.Find(ad);
            if (eski != null) Undo.DestroyObjectImmediate(eski);
        }

        YolVeVaris();
        Ayarla(player.GetComponent<PlayerController>(), "ileriHiz", 21.3f);

        BolumYoneticisi by = yonetici.GetComponent<BolumYoneticisi>();
        Ayarla(by, "bolumNumarasi", 7);
        Ayarla(by, "bolumSuresi", 55f);
        foreach (MonoBehaviour m in yonetici.GetComponents<MonoBehaviour>())
            if (m is BuyumeKosulu || m is YaprakKurumasi) Undo.DestroyObjectImmediate(m);

        Bardak(player);
        KediKur(player.GetComponent<PlayerController>());
        AltinTepsi();

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
        Debug.Log("FinalKurucu: final bölümü hazır. Ctrl+S ile kaydet.");
    }

    // ---------------- Parçalar ----------------

    private static void YolVeVaris()
    {
        GameObject yol = GameObject.Find("Yol");
        if (yol != null)
        {
            Undo.RecordObject(yol.transform, "Yol");
            yol.transform.position = new Vector3(0f, -0.5f, 400f);
            yol.transform.localScale = new Vector3(6f, 1f, 820f);
        }
        GameObject varis = GameObject.Find("Varis");
        if (varis != null)
        {
            Undo.RecordObject(varis.transform, "Varis");
            varis.transform.position = new Vector3(0f, 1f, 795f);
            MeshRenderer r = varis.GetComponent<MeshRenderer>();
            if (r != null) { Undo.RecordObject(r, "Varis gizle"); r.enabled = false; }
        }
    }

    /// <summary>Karakter bardağını (yüz, kollar, bacaklar, buhar, animasyon) verilen objenin altına kurar. Son sahnesi de kullanır.</summary>
    public static GameObject BardakOlustur(Transform ebeveyn)
    {
        GameObject bardak = new GameObject("Bardak");
        Undo.RegisterCreatedObjectUndo(bardak, "Bardak");
        Transform b = bardak.transform;
        b.SetParent(ebeveyn, false);

        Material cay = Isikli("Cay", "#9a2208", 0.25f);                    // tavşan kanı çay, hafif parlak
        cay.SetFloat("_Smoothness", 0.95f);
        Material cayAcik = Malzeme("CayYuzeyi", "#c2401a", 0f, 0.95f);
        Material cam = Saydam("Cam", "#eef8ff", 0.14f);                   // ince belli cam
        cam.SetFloat("_Cull", 0f); // iki yüzü de görünsün
        Material camKenar = Saydam("CamKenar", "#ffffff", 0.6f);
        Material kahve = Malzeme("BardakKol", "#7a2e14", 0f, 0.6f);
        Material beyaz = Malzeme("GozBeyaz", "#ffffff", 0f, 0.6f);
        Material iris = Malzeme("GozIris", "#8a4a12", 0f, 0.8f);
        Material siyah = Malzeme("GozBebek", "#111111", 0f, 0.8f);
        Material ayakkabi = Malzeme("Ayakkabi", "#8a4a2a");
        Material taban = Malzeme("AyakkabiTaban", "#f2f2f2");

        // Gorsel'in merkezi karakterin ortası; y = -1 yer. Bacaklar -1..-0.62, bardak -0.62..0.8.
        // Bardak tek parça, pürüzsüz bir şekil: ince belli profil eğrisi kendi ekseni etrafında döndürülür.
        Parcali(b, "Cay", CayMeshi(), cay);
        Parcali(b, "CayYuzeyi", CayYuzeyMeshi(), cayAcik);
        Parcali(b, "Cam", CamMeshi(), cam);
        Parcali(b, "CamKenar", KenarMeshi(), camKenar);
        Parca(PrimitiveType.Cube, "Parlama", b, new Vector3(-0.25f, 0.1f, 0.3f), new Vector3(0.04f, 0.7f, 0.01f), camKenar, new Vector3(0, -40, 3));

        // Yüz (bardağın önünde, gittiği yöne bakar)
        foreach (int yon in new[] { -1, 1 })
        {
            Vector3 goz = new Vector3(yon * 0.14f, -0.12f, Yaricap(-0.12f) * 0.93f);
            Parca(PrimitiveType.Sphere, "Goz", b, goz, new Vector3(0.2f, 0.22f, 0.08f), beyaz);
            Parca(PrimitiveType.Sphere, "Iris", b, goz + new Vector3(0, 0, 0.035f), new Vector3(0.1f, 0.11f, 0.03f), iris);
            Parca(PrimitiveType.Sphere, "Bebek", b, goz + new Vector3(0, 0, 0.05f), new Vector3(0.05f, 0.06f, 0.02f), siyah);
            Parca(PrimitiveType.Cube, "Kas", b, goz + new Vector3(0, 0.15f, 0), new Vector3(0.14f, 0.03f, 0.03f), kahve, new Vector3(0, 0, yon * -12f));
        }
        for (int i = -2; i <= 2; i++) // gülümseme
            Parca(PrimitiveType.Sphere, "Gulus", b, new Vector3(i * 0.04f, -0.32f + Mathf.Abs(i) * 0.014f, Yaricap(-0.32f) * 0.95f), Vector3.one * 0.03f, kahve);

        // Kollar (omuzdan sallanır)
        Transform solKol = Uzuv(b, "SolKol", new Vector3(-Yaricap(-0.15f), -0.15f, 0), new Vector3(0, 0, -25), kahve, kahve, 0.3f, 0.07f, 0.1f);
        Transform sagKol = Uzuv(b, "SagKol", new Vector3(Yaricap(-0.15f), -0.15f, 0), new Vector3(0, 0, 25), kahve, kahve, 0.3f, 0.07f, 0.1f);
        // Bacaklar ve spor ayakkabılar (kalçadan sallanır)
        Transform solBacak = Bacak(b, "SolBacak", -0.13f, kahve, ayakkabi, taban);
        Transform sagBacak = Bacak(b, "SagBacak", 0.13f, kahve, ayakkabi, taban);

        // Buhar: yumuşak, yükselip dağılan duman (parçacık sistemi)
        Buhar(b);

        BardakAnimasyonu anim = bardak.AddComponent<BardakAnimasyonu>();
        SerializedObject ao = new SerializedObject(anim);
        ao.FindProperty("solKol").objectReferenceValue = solKol;
        ao.FindProperty("sagKol").objectReferenceValue = sagKol;
        ao.FindProperty("solBacak").objectReferenceValue = solBacak;
        ao.FindProperty("sagBacak").objectReferenceValue = sagBacak;
        ao.FindProperty("buharlar").arraySize = 0;
        ao.ApplyModifiedProperties();

        return bardak;
    }

    private static void Bardak(GameObject player)
    {
        Transform gorsel = player.transform.Find("Gorsel");
        if (gorsel == null) { Debug.LogError("FinalKurucu: Player > Gorsel yok."); return; }

        Transform eski = gorsel.Find("Bardak");
        if (eski != null) Undo.DestroyObjectImmediate(eski.gameObject);

        // Düzenleme modunda diğer biçimler (tohum, yaprak) bardağın içinde görünmesin. Oyunda zaten Karakter Bicimi yönetir.
        foreach (Transform cocuk in gorsel)
        {
            Undo.RecordObject(cocuk.gameObject, "Gizle");
            cocuk.gameObject.SetActive(false);
        }

        GameObject bardak = BardakOlustur(gorsel);
        DonusumKurucu.KahvehaneSusle(bardak.transform); // 6. bölümdeki kahvehane bardağı ve tabağı

        // KarakterBicimi'ne kaydet ve başlangıç biçimi yap
        KarakterBicimi kb = player.GetComponent<KarakterBicimi>();
        if (kb == null) return;
        SerializedObject so = new SerializedObject(kb);
        SerializedProperty liste = so.FindProperty("modeller");
        int indeks = -1;
        int hedef = (int)Bicim.KahvehaneBardagi;
        for (int i = 0; i < liste.arraySize; i++)
            if (liste.GetArrayElementAtIndex(i).FindPropertyRelative("bicim").enumValueIndex == hedef) indeks = i;
        if (indeks < 0)
        {
            liste.arraySize++;
            indeks = liste.arraySize - 1;
        }
        SerializedProperty e = liste.GetArrayElementAtIndex(indeks);
        e.FindPropertyRelative("bicim").enumValueIndex = hedef;
        e.FindPropertyRelative("model").objectReferenceValue = bardak;
        e.FindPropertyRelative("carpmaYazisi").stringValue = "Devrildin!";
        so.FindProperty("baslangicBicimi").enumValueIndex = hedef;
        so.ApplyModifiedProperties();
    }

    private static void KediKur(PlayerController oyuncu)
    {
        Material turuncu = Malzeme("KediTuruncu", "#a8835c");
        Material cizgi = Malzeme("KediCizgi", "#4e3b2a");
        Material beyaz = Malzeme("KediBeyaz", "#f3ece0");
        Material pembe = Malzeme("KediPembe", "#f2a0a8");
        Material uyariMalzeme = Isikli("PatiUyari", "#ff5a1f", 2f);

        GameObject kedi = new GameObject("Kedi");
        Undo.RegisterCreatedObjectUndo(kedi, "Kedi");
        Transform k = kedi.transform;
        k.position = new Vector3(0f, 0f, -4.5f);

        Transform govde = Grup("Govde", k);
        Parca(PrimitiveType.Sphere, "Beden", govde, new Vector3(0, 0.75f, 0), new Vector3(0.95f, 0.8f, 1.7f), turuncu);
        for (int i = 0; i < 4; i++) // sırttaki tekir çizgileri
            Parca(PrimitiveType.Cube, "Cizgi", govde, new Vector3(0, 1.13f, -0.5f + i * 0.33f), new Vector3(0.75f, 0.05f, 0.1f), cizgi);
        Parca(PrimitiveType.Sphere, "Bas", govde, new Vector3(0, 1.25f, 0.9f), new Vector3(0.75f, 0.68f, 0.7f), turuncu);
        Parca(PrimitiveType.Cube, "BasCizgi", govde, new Vector3(0, 1.58f, 0.85f), new Vector3(0.1f, 0.04f, 0.4f), cizgi);
        foreach (int yon in new[] { -1, 1 })
        {
            Parca(PrimitiveType.Cube, "Kulak", govde, new Vector3(yon * 0.22f, 1.6f, 0.9f), new Vector3(0.2f, 0.2f, 0.12f), turuncu, new Vector3(0, 0, 45));
            Parca(PrimitiveType.Cube, "KulakIci", govde, new Vector3(yon * 0.22f, 1.6f, 0.95f), new Vector3(0.12f, 0.12f, 0.04f), pembe, new Vector3(0, 0, 45));
            Parca(PrimitiveType.Cylinder, "OnBacak", govde, new Vector3(yon * 0.28f, 0.3f, 0.5f), new Vector3(0.2f, 0.3f, 0.2f), turuncu);
            Parca(PrimitiveType.Cylinder, "ArkaBacak", govde, new Vector3(yon * 0.3f, 0.3f, -0.55f), new Vector3(0.22f, 0.3f, 0.22f), turuncu);
            Parca(PrimitiveType.Sphere, "Ayak", govde, new Vector3(yon * 0.28f, 0.05f, 0.55f), new Vector3(0.24f, 0.12f, 0.3f), beyaz);
        }
        // Yukarı kıvrık kuyruk (kameradan görünür)
        Parca(PrimitiveType.Cylinder, "Kuyruk1", govde, new Vector3(0, 1.05f, -0.95f), new Vector3(0.16f, 0.3f, 0.16f), turuncu, new Vector3(-40, 0, 0));
        Parca(PrimitiveType.Cylinder, "Kuyruk2", govde, new Vector3(0, 1.55f, -1.05f), new Vector3(0.15f, 0.28f, 0.15f), cizgi, new Vector3(10, 0, 0));
        Parca(PrimitiveType.Sphere, "KuyrukUcu", govde, new Vector3(0, 1.85f, -1.0f), Vector3.one * 0.17f, turuncu);

        // Pati: yukarıdan inen kocaman kedi patisi (yukarıdan bakınca pembe tabanlar görünür)
        Transform pati = Grup("Pati", k);
        Parca(PrimitiveType.Sphere, "Avuc", pati, Vector3.zero, new Vector3(1.2f, 0.45f, 1.3f), turuncu);
        Parca(PrimitiveType.Sphere, "Taban", pati, new Vector3(0, 0.18f, -0.1f), new Vector3(0.55f, 0.12f, 0.5f), pembe);
        for (int i = -1; i <= 1; i++)
            Parca(PrimitiveType.Sphere, "Parmak", pati, new Vector3(i * 0.35f, 0.15f, 0.45f), new Vector3(0.3f, 0.2f, 0.3f), beyaz);

        // Uyarı şeridi
        GameObject uyari = GameObject.CreatePrimitive(PrimitiveType.Cube);
        uyari.name = "PatiUyarisi";
        uyari.transform.SetParent(k, false);
        uyari.transform.localScale = new Vector3(1.8f, 0.02f, 5f);
        Object.DestroyImmediate(uyari.GetComponent<Collider>());
        uyari.GetComponent<MeshRenderer>().sharedMaterial = uyariMalzeme;

        Kedi bilesen = kedi.AddComponent<Kedi>();
        SerializedObject so = new SerializedObject(bilesen);
        so.FindProperty("oyuncu").objectReferenceValue = oyuncu;
        so.FindProperty("pati").objectReferenceValue = pati;
        so.FindProperty("uyari").objectReferenceValue = uyari.GetComponent<MeshRenderer>();
        so.FindProperty("govde").objectReferenceValue = govde;
        so.ApplyModifiedProperties();
    }

    private static void AltinTepsi()
    {
        Material altin = Malzeme("Altin", "#d4a017", 1f, 0.8f);
        Material masa = Malzeme("Kilim", "#b33a2e");
        GameObject t = new GameObject("AltinTepsi");
        Undo.RegisterCreatedObjectUndo(t, "Altin tepsi");
        t.transform.position = new Vector3(0f, 0f, 797f);
        Parca(PrimitiveType.Cube, "Masa", t.transform, new Vector3(0, 0.25f, 0), new Vector3(7f, 0.5f, 5f), masa);
        Parca(PrimitiveType.Cylinder, "Tepsi", t.transform, new Vector3(0, 0.55f, 0), new Vector3(4f, 0.06f, 4f), altin);
        Parca(PrimitiveType.Cylinder, "TepsiKenar", t.transform, new Vector3(0, 0.62f, 0), new Vector3(4.2f, 0.04f, 4.2f), altin);
    }

    // ---------------- Torna (döndürme) ile pürüzsüz bardak ----------------

    // İnce belli çay bardağının profili: (yükseklik y, yarıçap r). Alttan üste.
    private static readonly Vector2[] Profil =
    {
        new Vector2(-0.62f, 0.22f), new Vector2(-0.56f, 0.32f), new Vector2(-0.42f, 0.40f), new Vector2(-0.24f, 0.41f),
        new Vector2(-0.06f, 0.35f), new Vector2(0.12f, 0.29f), new Vector2(0.30f, 0.31f), new Vector2(0.55f, 0.38f),
        new Vector2(0.80f, 0.43f)
    };

    /// <summary>Verilen yükseklikte bardağın yarıçapı (profil noktaları arasında yumuşak geçiş).</summary>
    internal static float Yaricap(float y)
    {
        if (y <= Profil[0].x) return Profil[0].y;
        for (int i = 0; i < Profil.Length - 1; i++)
            if (y <= Profil[i + 1].x)
            {
                float t = Mathf.InverseLerp(Profil[i].x, Profil[i + 1].x, y);
                Vector2 p0 = Profil[Mathf.Max(i - 1, 0)], p1 = Profil[i], p2 = Profil[i + 1], p3 = Profil[Mathf.Min(i + 2, Profil.Length - 1)];
                // Catmull-Rom: noktalardan geçen yumuşak eğri
                return 0.5f * (2f * p1.y + (-p0.y + p2.y) * t + (2f * p0.y - 5f * p1.y + 4f * p2.y - p3.y) * t * t
                             + (-p0.y + 3f * p1.y - 3f * p2.y + p3.y) * t * t * t);
            }
        return Profil[Profil.Length - 1].y;
    }

    /// <summary>Profili Y ekseni etrafında döndürüp mesh yapar ve proje içine kaydeder.</summary>
    // Bardağın parçaları. Çay ağzına kadar dolu (üstte ince bir cam payı kalır).
    internal static Mesh CayMeshi() => TornaMesh("BardakCayDolu", -0.6f, 0.7f, 0.93f, true, true);
    internal static Mesh CayYuzeyMeshi() => TornaMesh("BardakCayYuzeyiDolu", 0.695f, 0.71f, 0.95f, true, false);
    internal static Mesh CamMeshi() => TornaMesh("BardakCam", -0.62f, 0.8f, 1f, false, true);
    internal static Mesh KenarMeshi() => TornaMesh("BardakKenar", 0.77f, 0.8f, 1.01f, false, false);

    /// <summary>
    /// Mesh daha önce kaydedildiyse onu kullanır. (Eskiden her bardakta silip yeniden yapıyordu;
    /// bu yüzden önceki bardakların çayı ve camı kayboluyordu.)
    /// </summary>
    private static Mesh TornaMesh(string ad, float yAlt, float yUst, float olcek, bool ustKapak, bool altKapak)
    {
        Mesh kayitli = AssetDatabase.LoadAssetAtPath<Mesh>(MalzemeKlasoru + "/" + ad + ".asset");
        if (kayitli != null) return kayitli;

        const int halka = 40, dilim = 48;
        var v = new System.Collections.Generic.List<Vector3>();
        var n = new System.Collections.Generic.List<Vector3>();
        var uv = new System.Collections.Generic.List<Vector2>();
        var tri = new System.Collections.Generic.List<int>();

        for (int i = 0; i <= halka; i++)
        {
            float y = Mathf.Lerp(yAlt, yUst, i / (float)halka);
            float r = Yaricap(y) * olcek;
            float egim = (Yaricap(y + 0.01f) - Yaricap(y - 0.01f)) / 0.02f * olcek;
            for (int j = 0; j <= dilim; j++)
            {
                float a = j / (float)dilim * Mathf.PI * 2f;
                v.Add(new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r));
                n.Add(new Vector3(Mathf.Cos(a), -egim, Mathf.Sin(a)).normalized);
                uv.Add(new Vector2(j / (float)dilim, i / (float)halka));
            }
        }
        for (int i = 0; i < halka; i++)
            for (int j = 0; j < dilim; j++)
            {
                int a0 = i * (dilim + 1) + j, a1 = a0 + 1, b0 = a0 + dilim + 1, b1 = b0 + 1;
                tri.AddRange(new[] { a0, b0, a1, a1, b0, b1 });
            }

        if (ustKapak) Kapak(v, n, uv, tri, yUst, Yaricap(yUst) * olcek, dilim, true);
        if (altKapak) Kapak(v, n, uv, tri, yAlt, Yaricap(yAlt) * olcek, dilim, false);

        Mesh mesh = new Mesh { name = ad };
        mesh.SetVertices(v); mesh.SetNormals(n); mesh.SetUVs(0, uv); mesh.SetTriangles(tri, 0);
        mesh.RecalculateBounds();

        string yol = MalzemeKlasoru + "/" + ad + ".asset";
        if (!AssetDatabase.IsValidFolder("Assets/Materials")) AssetDatabase.CreateFolder("Assets", "Materials");
        if (!AssetDatabase.IsValidFolder(MalzemeKlasoru)) AssetDatabase.CreateFolder("Assets/Materials", "Final");
        AssetDatabase.CreateAsset(mesh, yol);
        return mesh;
    }

    private static void Kapak(System.Collections.Generic.List<Vector3> v, System.Collections.Generic.List<Vector3> n,
                              System.Collections.Generic.List<Vector2> uv, System.Collections.Generic.List<int> tri,
                              float y, float r, int dilim, bool ust)
    {
        int merkez = v.Count;
        Vector3 normal = ust ? Vector3.up : Vector3.down;
        v.Add(new Vector3(0, y, 0)); n.Add(normal); uv.Add(new Vector2(0.5f, 0.5f));
        for (int j = 0; j <= dilim; j++)
        {
            float a = j / (float)dilim * Mathf.PI * 2f;
            v.Add(new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r)); n.Add(normal);
            uv.Add(new Vector2(0.5f + Mathf.Cos(a) * 0.5f, 0.5f + Mathf.Sin(a) * 0.5f));
        }
        for (int j = 0; j < dilim; j++)
        {
            if (ust) tri.AddRange(new[] { merkez, merkez + j + 2, merkez + j + 1 });
            else tri.AddRange(new[] { merkez, merkez + j + 1, merkez + j + 2 });
        }
    }

    private static void Parcali(Transform ebeveyn, string ad, Mesh mesh, Material m)
    {
        GameObject go = new GameObject(ad);
        go.transform.SetParent(ebeveyn, false);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        go.AddComponent<MeshRenderer>().sharedMaterial = m;
    }

    /// <summary>Çayın üstünden yükselen ince, dağılan buhar.</summary>
    private static void Buhar(Transform ebeveyn)
    {
        GameObject go = new GameObject("Buhar");
        go.transform.SetParent(ebeveyn, false);
        go.transform.localPosition = new Vector3(0f, 0.72f, 0f);
        go.transform.localEulerAngles = new Vector3(-90f, 0f, 0f); // yukarı doğru

        ParticleSystem ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var ana = ps.main;
        ana.loop = true;
        ana.startLifetime = 1.6f;
        ana.startSpeed = 0.5f;
        ana.startSize = 0.18f;
        ana.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        ana.startColor = new Color(1f, 1f, 1f, 0.5f);
        ana.gravityModifier = -0.03f;
        ana.simulationSpace = ParticleSystemSimulationSpace.Local;
        ana.maxParticles = 60;

        var yayim = ps.emission;
        yayim.rateOverTime = 14f;

        var sekil = ps.shape;
        sekil.shapeType = ParticleSystemShapeType.Cone;
        sekil.angle = 8f;
        sekil.radius = 0.22f;

        // Yükseldikçe büyür ve saydamlaşıp kaybolur
        var boyut = ps.sizeOverLifetime;
        boyut.enabled = true;
        boyut.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.6f), new Keyframe(1f, 2.6f)));

        var renk = ps.colorOverLifetime;
        renk.enabled = true;
        Gradient g = new Gradient();
        g.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.45f, 0.25f), new GradientAlphaKey(0f, 1f) });
        renk.color = g;

        // Kıvrıla kıvrıla yükselsin
        var gurultu = ps.noise;
        gurultu.enabled = true;
        gurultu.strength = 0.25f;
        gurultu.frequency = 1.2f;

        var don = ps.rotationOverLifetime;
        don.enabled = true;
        don.z = new ParticleSystem.MinMaxCurve(-0.8f, 0.8f);

        ParticleSystemRenderer r = go.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = DumanMalzemesi();
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        ps.Play();
    }

    private static Material DumanMalzemesi()
    {
        string yol = MalzemeKlasoru + "/Duman.mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(yol);
        if (m == null)
        {
            Shader s = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (s == null) s = Shader.Find("Particles/Standard Unlit");
            m = new Material(s);
            AssetDatabase.CreateAsset(m, yol);
        }
        Texture2D yumusak = AssetDatabase.GetBuiltinExtraResource<Texture2D>("Default-Particle.psd");
        if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", yumusak);
        if (m.HasProperty("_MainTex")) m.SetTexture("_MainTex", yumusak);
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", Color.white);
        m.SetFloat("_Surface", 1f);
        m.SetFloat("_Blend", 0f);
        m.SetOverrideTag("RenderType", "Transparent");
        m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
        m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        m.SetFloat("_ZWrite", 0f);
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        EditorUtility.SetDirty(m);
        return m;
    }


    // ======================= YERLEŞİM VE DEKOR (B) =======================
    // Görsel: gündüz, taş döşeme sahil yolu, solda kilim örtülü masalar ve ağaçlar, sağda taş deniz duvarı, martılar, vapurlar.
    // Engeller çay bahçesinde karşına çıkabilecek şeyler: sandalye, saksı, semaverli masa, sarkık ışık zinciri.

    private const string FinalPrefabKlasoru = "Assets/Prefabs/Final/";

    private static readonly Dictionary<string, (string prefab, float y)> Turler = new Dictionary<string, (string, float)>
    {
        { "Sandalye",   ("Final/Sandalye",    0.5f) },  // alçak → zıpla
        { "Saksi",      ("Final/Saksi",       0.45f) }, // alçak → zıpla
        { "Masa",       ("Final/Masa",        1.1f) },  // semaverli masa, şeridi kapatır → yana kaç
        { "Isik",       ("Final/IsikZinciri", 2.0f) },  // sarkık ışık zinciri → eğil
        { "Kasa",       ("Bolum2/Kasa",       0.4f) },  // fabrikadan hatıra → zıpla
        { "Cakil",      ("Cakil",             0.3f) },  // tarladan hatıra → zıpla
        { "Marti",      ("Final/Marti",       0f) },    // simit kapmaya dalan martı → eğil ya da kaç
        { "Leke",       ("Final/CayLekesi",   0.02f) }, // dökülmüş çay → yavaşlatır, kedi yaklaşır
        { "Simit",      ("Final/Simit",       1.0f) },
        { "SimitHava",  ("Final/Simit",       2.3f) },  // zıplayarak alınır
        { "SimitAlt",   ("Final/Simit",       0.5f) },  // ışık zincirinin altında, eğilerek alınır
    };

    // Finalin ödülü: SİMİT (martılar da simit kapmak için dalar). 26 simit, en fazla 20'si toplanabilir.
    private const string Yerlesim = @"
// --- A: Bahçeye giriş ---
40   -          Simit      -
70   -          Simit      -
100  Kasa       Saksi      Simit
130  Masa       Simit      Masa
160  Sandalye   Sandalye   Sandalye
160  -          SimitHava  -
190  Simit      Marti      Simit
220  Isik       Isik       Isik
220  -          SimitAlt   -
250  Leke       Simit      -
// --- B: Masaların arasından ---
280  Saksi      Cakil      Saksi
280  SimitHava  -          -
310  Simit      Sandalye   Simit
340  Masa       Simit      Masa
370  Isik       Isik       Isik
400  Simit      Kasa       Simit
430  Masa       Masa       Simit
460  Sandalye   Marti      Sandalye
460  -          -          SimitHava
490  Simit      Leke       Simit
// --- C: Denize doğru son koşu ---
530  Masa       Sandalye   Masa
530  -          SimitHava  -
560  Isik       Isik       Isik
590  Simit      Marti      Simit
620  Cakil      Saksi      Kasa
620  -          SimitHava  -
650  Masa       Simit      Masa
680  Isik       Isik       Isik
710  Sandalye   Kasa       Sandalye
740  Simit      Leke       Simit
";

    // ---------- Malzemeler (görseldeki renkler) ----------
    internal static Material Kilim() => Malzeme("Kilim", "#b33a2e");
    internal static Material KilimDesen() => Malzeme("KilimDesen", "#2b3a67");
    internal static Material KilimKenar() => Malzeme("KilimKenar", "#f1e4c8");
    internal static Material Tahta() => Malzeme("SandalyeTahta", "#9a6332");
    private static Material Pismis() => Malzeme("Saksi", "#c0623a");
    internal static Material Yesil() => Malzeme("Bitki", "#4f9a35");
    internal static Material Altin() => Malzeme("Altin", "#d4a017", 1f, 0.8f);
    private static Material Gumus() => Malzeme("Gumus", "#c9ccd1", 1f, 0.8f);

    [MenuItem("Caydirma/Final Engel Prefablarini Olustur")]
    private static void FinalPrefablari()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs")) AssetDatabase.CreateFolder("Assets", "Prefabs");
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs/Final")) AssetDatabase.CreateFolder("Assets/Prefabs", "Final");

        EngelKaydet("Sandalye", new Vector3(1.2f, 1f, 1f), g => SandalyeModeli(g, new Vector3(0, -0.5f, 0), 0f));
        EngelKaydet("Saksi", new Vector3(1f, 0.9f, 1f), g => SaksiModeli(g, new Vector3(0, -0.45f, 0), 1f));
        EngelKaydet("Masa", new Vector3(1.8f, 2.2f, 1.6f), g =>
        {
            MasaModeli(g, new Vector3(0, -1.1f, 0), true);
            SemaverModeli(g, new Vector3(-0.35f, -0.1f, 0.2f));
        });
        EngelKaydet("IsikZinciri", new Vector3(1.9f, 0.8f, 0.3f), g =>
        {
            Material kablo = Malzeme("Kablo", "#2f2622");
            Material ampul = Isikli("Ampul", "#ffd37a", 3f);
            for (int i = 0; i <= 8; i++)
            {
                float t = i / 8f;
                float x = Mathf.Lerp(-1.1f, 1.1f, t);
                float y = 0.3f - Mathf.Sin(t * Mathf.PI) * 0.5f;
                Parca(PrimitiveType.Sphere, "Ampul", g, new Vector3(x, y - 0.08f, 0), new Vector3(0.14f, 0.18f, 0.14f), ampul);
                if (i < 8)
                {
                    float x2 = Mathf.Lerp(-1.1f, 1.1f, (i + 1) / 8f);
                    float y2 = 0.3f - Mathf.Sin((i + 1) / 8f * Mathf.PI) * 0.5f;
                    Vector3 orta = new Vector3((x + x2) / 2f, (y + y2) / 2f, 0);
                    float aci = Mathf.Atan2(y2 - y, x2 - x) * Mathf.Rad2Deg;
                    Parca(PrimitiveType.Cube, "Kablo", g, orta, new Vector3(Mathf.Sqrt((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y)), 0.03f, 0.03f), kablo, new Vector3(0, 0, aci));
                }
            }
        });
        YeniEngeller();

        // Ödül: simit (trigger + Odul)
        GameObject simit = new GameObject("Simit");
        SphereCollider sc = simit.AddComponent<SphereCollider>();
        sc.radius = 0.4f; sc.isTrigger = true;
        simit.AddComponent<Odul>();
        Transform sg = Grup("Gorunum", simit.transform);
        Material hamur = Malzeme("SimitHamur", "#b8732e", 0f, 0.5f);
        Material susam = Malzeme("Susam", "#f3e2b8");
        for (int i = 0; i < 16; i++)
        {
            float a = i / 16f * Mathf.PI * 2f;
            Vector3 k = new Vector3(Mathf.Cos(a) * 0.27f, Mathf.Sin(a) * 0.27f, 0f);
            Parca(PrimitiveType.Sphere, "Halka", sg, k, Vector3.one * 0.2f, hamur);
            Parca(PrimitiveType.Sphere, "Susam", sg, k * 1.08f + new Vector3(0, 0, -0.08f), new Vector3(0.04f, 0.025f, 0.02f), susam, new Vector3(0, 0, a * Mathf.Rad2Deg));
            Parca(PrimitiveType.Sphere, "Susam", sg, k * 0.92f + new Vector3(0, 0, -0.09f), new Vector3(0.035f, 0.022f, 0.02f), susam, new Vector3(0, 0, a * Mathf.Rad2Deg + 60f));
        }
        PrefabUtility.SaveAsPrefabAsset(simit, FinalPrefabKlasoru + "Simit.prefab");
        Object.DestroyImmediate(simit);

        AssetDatabase.SaveAssets();
    }

    // ---------- Çay bahçesine özel yeni engeller: martı, dökülmüş çay ----------
    private static void YeniEngeller()
    {
        Material beyaz = Malzeme("Marti", "#f5f5f5");
        Material gri = Malzeme("MartiKanat", "#9aa3ab");
        Material koyu = Malzeme("MartiKanatUcu", "#3b3f44");
        Material gaga = Malzeme("MartiGaga", "#f0a020");
        Material goz = Malzeme("MartiGoz", "#111111");
        Material golgeM = Saydam("MartiGolgesi", "#000000", 0.4f);

        // MARTI: kök yolda (y 0); martı yukarıdan dalar, gölgesi yolda uyarı verir
        {
            GameObject kok = new GameObject("Marti");
            Transform kus = Grup("Kus", kok.transform);
            kus.gameObject.tag = "Engel";
            BoxCollider bc = kus.gameObject.AddComponent<BoxCollider>();
            bc.isTrigger = true; bc.size = new Vector3(1.3f, 0.6f, 1.1f);
            Rigidbody rb = kus.gameObject.AddComponent<Rigidbody>(); rb.isKinematic = true; rb.useGravity = false;

            Parca(PrimitiveType.Sphere, "Govde", kus, Vector3.zero, new Vector3(0.5f, 0.45f, 1.1f), beyaz);
            Parca(PrimitiveType.Sphere, "Bas", kus, new Vector3(0, 0.18f, 0.55f), Vector3.one * 0.36f, beyaz);
            Parca(PrimitiveType.Cube, "Gaga", kus, new Vector3(0, 0.14f, 0.8f), new Vector3(0.08f, 0.08f, 0.26f), gaga);
            Parca(PrimitiveType.Sphere, "GozSol", kus, new Vector3(-0.15f, 0.25f, 0.65f), Vector3.one * 0.06f, goz);
            Parca(PrimitiveType.Sphere, "GozSag", kus, new Vector3(0.15f, 0.25f, 0.65f), Vector3.one * 0.06f, goz);
            Parca(PrimitiveType.Cube, "Kuyruk", kus, new Vector3(0, 0.02f, -0.6f), new Vector3(0.3f, 0.05f, 0.3f), gri);
            // Gagasında simit (simit kapmaya geldi)
            Material hamur = Malzeme("SimitHamur", "#b8732e", 0f, 0.5f);
            for (int i = 0; i < 10; i++)
            {
                float a = i / 10f * Mathf.PI * 2f;
                Parca(PrimitiveType.Sphere, "Simit", kus, new Vector3(Mathf.Cos(a) * 0.17f, 0.05f + Mathf.Sin(a) * 0.17f, 0.98f), Vector3.one * 0.11f, hamur);
            }
            Transform[] kanatlar = new Transform[2];
            for (int i = 0; i < 2; i++)
            {
                int yon = i == 0 ? -1 : 1;
                Transform kanat = Grup(i == 0 ? "KanatSol" : "KanatSag", kus);
                kanat.localPosition = new Vector3(yon * 0.22f, 0.1f, 0f);
                Parca(PrimitiveType.Cube, "Kanat", kanat, new Vector3(yon * 0.75f, 0f, 0f), new Vector3(1.5f, 0.05f, 0.5f), gri);
                Parca(PrimitiveType.Cube, "Uc", kanat, new Vector3(yon * 1.4f, 0f, -0.05f), new Vector3(0.35f, 0.051f, 0.4f), koyu);
                kanatlar[i] = kanat;
            }

            GameObject gl = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            gl.name = "Golge";
            gl.transform.SetParent(kok.transform, false);
            gl.transform.localPosition = new Vector3(0f, 0.03f, 0f);
            gl.transform.localScale = new Vector3(1.7f, 0.005f, 1.4f);
            Object.DestroyImmediate(gl.GetComponent<Collider>());
            gl.GetComponent<MeshRenderer>().sharedMaterial = golgeM;

            DalanMarti dm = kok.AddComponent<DalanMarti>();
            SerializedObject so = new SerializedObject(dm);
            so.FindProperty("kus").objectReferenceValue = kus;
            so.FindProperty("golge").objectReferenceValue = gl.GetComponent<MeshRenderer>();
            SerializedProperty k = so.FindProperty("kanatlar");
            k.arraySize = 2;
            k.GetArrayElementAtIndex(0).objectReferenceValue = kanatlar[0];
            k.GetArrayElementAtIndex(1).objectReferenceValue = kanatlar[1];
            so.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SaveAsPrefabAsset(kok, FinalPrefabKlasoru + "Marti.prefab");
            Object.DestroyImmediate(kok);
        }

        // DÖKÜLMÜŞ ÇAY: devrilmiş bardak ve tavşan kanı çay gölü (BalLekesi: yavaşlatır, kedi yaklaşır)
        {
            Material cay = Malzeme("DokulmusCay", "#a4300f", 0f, 0.95f);
            Material cayAcik = Malzeme("DokulmusCayAcik", "#c9541e", 0f, 0.95f);
            GameObject s = new GameObject("CayLekesi");
            Transform g = Grup("Gorunum", s.transform);
            Parca(PrimitiveType.Cylinder, "Leke", g, Vector3.zero, new Vector3(1.6f, 0.01f, 4.5f), cay);
            Parca(PrimitiveType.Cylinder, "Leke2", g, new Vector3(-0.4f, 0.005f, 1.6f), new Vector3(0.9f, 0.01f, 1.3f), cay);
            Parca(PrimitiveType.Cylinder, "Parlak", g, new Vector3(0.25f, 0.012f, -0.6f), new Vector3(0.5f, 0.005f, 1.2f), cayAcik);
            // Devrik ince belli bardak ve tabağı
            Parca(PrimitiveType.Cylinder, "Tabak", g, new Vector3(0.55f, 0.02f, -2.4f), new Vector3(0.6f, 0.02f, 0.6f), Malzeme("TabakPorselen", "#fbfaf6", 0f, 0.8f));
            Parca(PrimitiveType.Cylinder, "DevrikBardak", g, new Vector3(0.2f, 0.13f, -1.9f), new Vector3(0.22f, 0.22f, 0.22f), Saydam("DevrikCam", "#eef8ff", 0.45f), new Vector3(90, 30, 0));
            s.AddComponent<BalLekesi>();
            PrefabUtility.SaveAsPrefabAsset(s, FinalPrefabKlasoru + "CayLekesi.prefab");
            Object.DestroyImmediate(s);
        }
    }

    private static void EngelKaydet(string ad, Vector3 boyut, Action<Transform> gorunum)
    {
        GameObject kok = new GameObject(ad);
        kok.AddComponent<BoxCollider>().size = boyut;
        kok.tag = "Engel";
        gorunum(Grup("Gorunum", kok.transform));
        PrefabUtility.SaveAsPrefabAsset(kok, FinalPrefabKlasoru + ad + ".prefab");
        Object.DestroyImmediate(kok);
    }

    // ---------- Modeller (taban noktası 'yer' = zemin) ----------
    internal static void SandalyeModeli(Transform g, Vector3 yer, float yon)
    {
        Transform t = Grup("Sandalye", g);
        t.localPosition = yer;
        t.localEulerAngles = new Vector3(0, yon, 0);
        Material tahta = Tahta();
        foreach (float x in new[] { -0.4f, 0.4f })
            foreach (float z in new[] { -0.35f, 0.35f })
                Parca(PrimitiveType.Cube, "Ayak", t, new Vector3(x, 0.25f, z), new Vector3(0.08f, 0.5f, 0.08f), tahta);
        Parca(PrimitiveType.Cube, "Oturak", t, new Vector3(0, 0.52f, 0), new Vector3(0.95f, 0.07f, 0.85f), tahta);
        foreach (float x in new[] { -0.4f, 0.4f })
            Parca(PrimitiveType.Cube, "ArkaDikme", t, new Vector3(x, 0.78f, 0.38f), new Vector3(0.08f, 0.5f, 0.08f), tahta);
        for (int i = 0; i < 3; i++)
            Parca(PrimitiveType.Cube, "Cita", t, new Vector3(0, 0.68f + i * 0.13f, 0.38f), new Vector3(0.8f, 0.06f, 0.04f), tahta);
    }

    internal static void SaksiModeli(Transform g, Vector3 yer, float olcek)
    {
        Transform t = Grup("Saksi", g);
        t.localPosition = yer;
        t.localScale = Vector3.one * olcek;
        Parca(PrimitiveType.Cylinder, "Saksi", t, new Vector3(0, 0.25f, 0), new Vector3(0.7f, 0.25f, 0.7f), Pismis());
        Parca(PrimitiveType.Cylinder, "Kenar", t, new Vector3(0, 0.5f, 0), new Vector3(0.78f, 0.04f, 0.78f), Pismis());
        Material yesil = Yesil();
        Parca(PrimitiveType.Sphere, "Bitki", t, new Vector3(0, 0.75f, 0), new Vector3(0.8f, 0.5f, 0.8f), yesil);
        for (int i = 0; i < 6; i++)
        {
            float a = i * 60f;
            Parca(PrimitiveType.Sphere, "Yaprak", t, new Vector3(Mathf.Cos(a * Mathf.Deg2Rad) * 0.3f, 0.85f, Mathf.Sin(a * Mathf.Deg2Rad) * 0.3f),
                  new Vector3(0.45f, 0.1f, 0.18f), yesil, new Vector3(0, -a, 30));
        }
    }

    internal static void MasaModeli(Transform g, Vector3 yer, bool bardakli)
    {
        Transform t = Grup("Masa", g);
        t.localPosition = yer;
        Parca(PrimitiveType.Cylinder, "Ayak", t, new Vector3(0, 0.45f, 0), new Vector3(0.12f, 0.45f, 0.12f), Tahta());
        Parca(PrimitiveType.Cube, "Ortu", t, new Vector3(0, 0.93f, 0), new Vector3(1.6f, 0.06f, 1.4f), Kilim());
        // Kilim sarkıntısı ve desen
        foreach (int yon in new[] { -1, 1 })
        {
            Parca(PrimitiveType.Cube, "Sarkinti", t, new Vector3(0, 0.78f, yon * 0.71f), new Vector3(1.6f, 0.3f, 0.02f), Kilim());
            Parca(PrimitiveType.Cube, "Sarkinti", t, new Vector3(yon * 0.81f, 0.78f, 0), new Vector3(0.02f, 0.3f, 1.4f), Kilim());
            Parca(PrimitiveType.Cube, "Kenar", t, new Vector3(0, 0.66f, yon * 0.715f), new Vector3(1.6f, 0.05f, 0.02f), KilimKenar());
            Parca(PrimitiveType.Cube, "Kenar", t, new Vector3(yon * 0.815f, 0.66f, 0), new Vector3(0.02f, 0.05f, 1.4f), KilimKenar());
        }
        Parca(PrimitiveType.Cube, "Desen", t, new Vector3(0, 0.965f, 0), new Vector3(0.5f, 0.01f, 0.5f), KilimDesen(), new Vector3(0, 45, 0));
        Parca(PrimitiveType.Cube, "DesenKenar", t, new Vector3(0, 0.962f, 0), new Vector3(1.4f, 0.01f, 1.2f), KilimKenar());
        Parca(PrimitiveType.Cube, "DesenIc", t, new Vector3(0, 0.964f, 0), new Vector3(1.3f, 0.01f, 1.1f), Kilim());
        if (bardakli)
        {
            Parca(PrimitiveType.Cylinder, "Tepsi", t, new Vector3(0.35f, 0.98f, -0.2f), new Vector3(0.5f, 0.02f, 0.5f), Gumus());
            Parca(PrimitiveType.Cylinder, "Bardak", t, new Vector3(0.3f, 1.08f, -0.2f), new Vector3(0.12f, 0.09f, 0.12f), Malzeme("MasaCay", "#9a2208"));
        }
    }

    internal static void SemaverModeli(Transform g, Vector3 yer)
    {
        Transform t = Grup("Semaver", g);
        t.localPosition = yer;
        Material altin = Altin();
        Parca(PrimitiveType.Cylinder, "Taban", t, new Vector3(0, 0.05f, 0), new Vector3(0.35f, 0.05f, 0.35f), altin);
        Parca(PrimitiveType.Sphere, "Govde", t, new Vector3(0, 0.4f, 0), new Vector3(0.5f, 0.65f, 0.5f), altin);
        Parca(PrimitiveType.Cylinder, "Boyun", t, new Vector3(0, 0.8f, 0), new Vector3(0.22f, 0.1f, 0.22f), altin);
        Parca(PrimitiveType.Sphere, "Demlik", t, new Vector3(0, 0.98f, 0), new Vector3(0.3f, 0.25f, 0.3f), Malzeme("Demlik", "#f5f5f0"));
        Parca(PrimitiveType.Cube, "Musluk", t, new Vector3(0, 0.35f, -0.3f), new Vector3(0.05f, 0.05f, 0.15f), altin);
        foreach (int yon in new[] { -1, 1 })
            Parca(PrimitiveType.Cube, "Kulp", t, new Vector3(yon * 0.3f, 0.55f, 0), new Vector3(0.04f, 0.2f, 0.04f), altin);
    }

    [MenuItem("Caydirma/Final Dekorunu ve Yerlesimini Kur")]
    private static void DekorVeYerlesim()
    {
        FinalPrefablari();

        foreach (string ad in new[] { "Dekor", "Engeller", "Oduller" })
        {
            GameObject eski = GameObject.Find(ad);
            if (eski != null) Undo.DestroyObjectImmediate(eski);
        }
        Transform engeller = YeniGrup("Engeller");
        Transform oduller = YeniGrup("Oduller");
        float[] seritX = { -2f, 0f, 2f };
        int engel = 0, odul = 0;

        foreach (string ham in Yerlesim.Split('\n'))
        {
            string satir = ham.Trim();
            if (satir.Length == 0 || satir.StartsWith("//")) continue;
            string[] p = satir.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
            if (p.Length != 4) continue;
            float z = float.Parse(p[0], CultureInfo.InvariantCulture);
            for (int s = 0; s < 3; s++)
            {
                if (p[s + 1] == "-" || !Turler.TryGetValue(p[s + 1], out var bilgi)) continue;
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/" + bilgi.prefab + ".prefab");
                if (prefab == null) { Debug.LogWarning("FinalKurucu: prefab yok: " + bilgi.prefab); continue; }
                bool odulMu = bilgi.prefab.EndsWith("Simit");
                GameObject o = (GameObject)PrefabUtility.InstantiatePrefab(prefab, odulMu ? oduller : engeller);
                o.transform.position = new Vector3(seritX[s], bilgi.y, z);
                o.name = p[s + 1] + "_Z" + z;
                if (odulMu) odul++; else engel++;
            }
        }

        CayBahcesiDekoru(YeniGrup("Dekor"));
        Gunduz();

        // Oyuncu bardağı: 6. bölümdeki kahvehane bardağı (kırmızı oval desenli tabak) ile aynı olsun
        GameObject oyuncuBardak = GameObject.Find("Player/Gorsel/Bardak");
        if (oyuncuBardak != null && oyuncuBardak.transform.Find("KahvehaneTabagi") == null)
        {
            Undo.RegisterFullObjectHierarchyUndo(oyuncuBardak, "Kahvehane bardagi");
            DonusumKurucu.KahvehaneSusle(oyuncuBardak.transform);
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
        Debug.Log($"FinalKurucu: {engel} engel, {odul} ödül ve çay bahçesi dekoru kuruldu.");
    }

    private static void CayBahcesiDekoru(Transform kok)
    {
        Random.InitState(7);
        Material tas = Malzeme("ParkeTas", "#cfc6b5");
        Material tasKoyu = Malzeme("ParkeTasKoyu", "#c2b8a5"); // şerit çizgisi: yola yakın, göz yormayan ton
        Material kenarTas = Malzeme("KenarTas", "#b3a48a");
        Material duvar1 = Malzeme("DenizDuvari1", "#c9bb9f");
        Material duvar2 = Malzeme("DenizDuvari2", "#b5a688");
        Material deniz = Malzeme("Deniz", "#3f9fd8", 0f, 0.95f);
        Material govde = Malzeme("AgacGovde", "#5a3d24");
        Material[] yapraklar = { Malzeme("Agac1", "#4f8f33"), Malzeme("Agac2", "#5fa83d"), Malzeme("Agac3", "#3f7f2e") };
        Material kablo = Malzeme("Kablo", "#2f2622");
        Material ampul = Isikli("Ampul", "#ffd37a", 3f);

        // Yol: taş döşeme (parke), şerit aralarında koyu taş sırası, kenarlarda bordür
        GameObject yol = GameObject.Find("Yol");
        if (yol != null)
        {
            MeshRenderer yr = yol.GetComponent<MeshRenderer>();
            Undo.RecordObject(yr, "Yol rengi");
            yr.sharedMaterial = tas;
        }
        foreach (float x in new[] { -1f, 1f })
            Parca(PrimitiveType.Cube, "TasSirasi", kok, new Vector3(x, 0.005f, 400f), new Vector3(0.12f, 0.01f, 820f), tasKoyu);

        // Sol ve sağ: geniş taş döşeme alan (masalar burada)
        Parca(PrimitiveType.Cube, "SolZemin", kok, new Vector3(-53f, -0.53f, 400f), new Vector3(100f, 1f, 1000f), kenarTas);
        Parca(PrimitiveType.Cube, "SagZemin", kok, new Vector3(5.5f, -0.53f, 400f), new Vector3(5f, 1f, 1000f), kenarTas);
        // Sağda taş deniz duvarı ve deniz
        for (float z = -10f; z < 820f; z += 2f)
            Parca(PrimitiveType.Cube, "DuvarTasi", kok, new Vector3(8.4f, 0.4f, z + 1f), new Vector3(0.8f, 0.8f, 1.95f), Random.value < 0.5f ? duvar1 : duvar2);
        Parca(PrimitiveType.Cube, "Deniz", kok, new Vector3(260f, -0.9f, 500f), new Vector3(500f, 0.2f, 1600f), deniz);
        Parca(PrimitiveType.Cube, "DenizOn", kok, new Vector3(0f, -0.9f, 1100f), new Vector3(1000f, 0.2f, 600f), deniz);

        // Sol: kilim örtülü masalar, sandalyeler, semaverler, saksılar ve ağaçlar
        for (float z = 10f; z < 790f; z += 12f)
        {
            Transform masa = Grup("BahceMasasi", kok);
            masa.position = new Vector3(-6.5f + Random.Range(-0.6f, 0.6f), 0f, z + Random.Range(-2f, 2f));
            MasaModeli(masa, Vector3.zero, true);
            if (Random.value < 0.35f) SemaverModeli(masa, new Vector3(-0.35f, 1f, 0.2f));
            SandalyeModeli(masa, new Vector3(-1.2f, 0, 0), 90f);
            SandalyeModeli(masa, new Vector3(1.2f, 0, 0), -90f);
            if (Random.value < 0.5f) SaksiModeli(kok, new Vector3(-4.2f, 0, z + 5f), Random.Range(0.8f, 1.2f));

            Transform agac = Grup("Agac", kok);
            agac.position = new Vector3(Random.Range(-14f, -9.5f), 0f, z + Random.Range(0f, 6f));
            float s = Random.Range(1f, 1.4f);
            Parca(PrimitiveType.Cylinder, "Govde", agac, new Vector3(0, 1.8f * s, 0), new Vector3(0.45f * s, 1.8f * s, 0.45f * s), govde);
            Parca(PrimitiveType.Sphere, "Tac", agac, new Vector3(0, 4.4f * s, 0), new Vector3(5f * s, 3.2f * s, 5f * s), yapraklar[Random.Range(0, 3)]);
            Parca(PrimitiveType.Sphere, "Tac2", agac, new Vector3(1f * s, 5.2f * s, -0.6f * s), new Vector3(3f * s, 2.2f * s, 3f * s), yapraklar[Random.Range(0, 3)]);
        }

        // Ağaçların arasında ışık zinciri (sol tarafta, yol boyunca)
        for (float z = 0f; z < 790f; z += 8f)
            for (int i = 0; i <= 6; i++)
            {
                float t = i / 6f;
                float y = 4.2f - Mathf.Sin(t * Mathf.PI) * 0.7f;
                Parca(PrimitiveType.Sphere, "Ampul", kok, new Vector3(-8f, y, z + t * 8f), Vector3.one * 0.18f, ampul);
                if (i < 6) Parca(PrimitiveType.Cube, "Kablo", kok, new Vector3(-8f, y + 0.08f, z + (t + 1f / 12f) * 8f), new Vector3(0.02f, 0.02f, 1.35f), kablo);
            }

        // Sağ: duvar dibinde saksılar ve birkaç masa
        for (float z = 25f; z < 790f; z += 35f)
            SaksiModeli(kok, new Vector3(7.4f, 0, z), 1.1f);
        for (float z = 60f; z < 790f; z += 70f)
        {
            Transform masa = Grup("KiyiMasasi", kok);
            masa.position = new Vector3(5.6f, 0f, z);
            MasaModeli(masa, Vector3.zero, true);
            SandalyeModeli(masa, new Vector3(0, 0, 1.1f), 180f);
            SandalyeModeli(masa, new Vector3(0, 0, -1.1f), 0f);
        }

        // Uzak manzara: vapurlar, karşı kıyı ve martılar (kamerayla ilerler)
        Transform uzak = Grup("UzakManzara", kok);
        uzak.gameObject.AddComponent<ArkaPlanTakip>();
        Material beyaz = Malzeme("VapurGovde", "#f2f2f0");
        Material siyah = Malzeme("VapurBaca", "#222222");
        Material lacivert = Malzeme("VapurSerit", "#1f3a5f");
        Material kiyi = Malzeme("KarsiKiyi", "#7f9aa8");
        foreach (Vector3 v in new[] { new Vector3(60f, 0f, 200f), new Vector3(130f, 0f, 320f) })
        {
            Transform vapur = Grup("Vapur", uzak);
            vapur.localPosition = v;
            vapur.localEulerAngles = new Vector3(0, 70f, 0);
            Parca(PrimitiveType.Cube, "Govde", vapur, new Vector3(0, 1.5f, 0), new Vector3(6f, 3f, 24f), beyaz);
            Parca(PrimitiveType.Cube, "Serit", vapur, new Vector3(0, 0.6f, 0), new Vector3(6.05f, 0.8f, 24.05f), lacivert);
            Parca(PrimitiveType.Cube, "Kat", vapur, new Vector3(0, 4f, 0), new Vector3(5f, 2f, 16f), beyaz);
            Parca(PrimitiveType.Cylinder, "Baca", vapur, new Vector3(0, 6.5f, 0), new Vector3(1.6f, 1.5f, 1.6f), siyah);
        }
        Parca(PrimitiveType.Sphere, "KarsiKiyi", uzak, new Vector3(120f, -10f, 480f), new Vector3(600f, 50f, 60f), kiyi);

        Material martiBeyaz = Malzeme("Marti", "#f5f5f5");
        Material martiGri = Malzeme("MartiKanat", "#9aa3ab");
        Material martiGaga = Malzeme("MartiGaga", "#f0a020");
        foreach (Vector3 m in new[] { new Vector3(-6f, 14f, 40f), new Vector3(8f, 18f, 60f), new Vector3(20f, 12f, 35f) })
        {
            Transform pivot = Grup("MartiDonusu", uzak);
            pivot.localPosition = m;
            pivot.gameObject.AddComponent<Donme>().Ayarla(Vector3.up, Random.Range(15f, 30f));
            Transform marti = Grup("Marti", pivot);
            marti.localPosition = new Vector3(7f, 0, 0);
            Parca(PrimitiveType.Sphere, "Govde", marti, Vector3.zero, new Vector3(0.5f, 0.45f, 1.2f), martiBeyaz);
            Parca(PrimitiveType.Sphere, "Bas", marti, new Vector3(0, 0.15f, 0.6f), Vector3.one * 0.38f, martiBeyaz);
            Parca(PrimitiveType.Cube, "Gaga", marti, new Vector3(0, 0.12f, 0.85f), new Vector3(0.08f, 0.08f, 0.25f), martiGaga);
            foreach (int yon in new[] { -1, 1 })
                Parca(PrimitiveType.Cube, "Kanat", marti, new Vector3(yon * 0.9f, 0.15f, 0), new Vector3(1.6f, 0.05f, 0.5f), martiGri, new Vector3(0, 0, yon * 15f));
        }
    }

    internal static void Gunduz()
    {
        Light gunes = null;
        foreach (Light l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            if (l.type == LightType.Directional) { gunes = l; break; }
        if (gunes != null)
        {
            Undo.RecordObject(gunes, "Gunes");
            Undo.RecordObject(gunes.transform, "Gunes");
            ColorUtility.TryParseHtmlString("#fff3d6", out Color c);
            gunes.color = c;
            gunes.intensity = 1.3f;
            gunes.transform.rotation = Quaternion.Euler(40f, 210f, 0f); // sağ önden gelen öğle güneşi
            RenderSettings.sun = gunes;
        }

        Shader gok = Shader.Find("Skybox/Procedural");
        if (gok != null)
        {
            string yol = MalzemeKlasoru + "/Gokyuzu.mat";
            Material m = AssetDatabase.LoadAssetAtPath<Material>(yol);
            if (m == null) { m = new Material(gok); AssetDatabase.CreateAsset(m, yol); }
            ColorUtility.TryParseHtmlString("#7fc4ea", out Color tint);
            ColorUtility.TryParseHtmlString("#e8eef0", out Color zemin);
            m.SetColor("_SkyTint", tint);
            m.SetColor("_GroundColor", zemin);
            m.SetFloat("_AtmosphereThickness", 0.8f);
            m.SetFloat("_SunSize", 0.06f);
            m.SetFloat("_Exposure", 1.3f);
            EditorUtility.SetDirty(m);
            RenderSettings.skybox = m;
        }

        ColorUtility.TryParseHtmlString("#dcebf2", out Color sis);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = sis;
        RenderSettings.fogStartDistance = 90f;
        RenderSettings.fogEndDistance = 650f;

        Camera kamera = Camera.main;
        if (kamera != null)
        {
            Undo.RecordObject(kamera, "Kamera");
            kamera.clearFlags = CameraClearFlags.Skybox;
            kamera.farClipPlane = 1000f;
        }
    }

    private static Transform YeniGrup(string ad)
    {
        GameObject g = new GameObject(ad);
        Undo.RegisterCreatedObjectUndo(g, ad);
        return g.transform;
    }

    // ---------------- Yardımcılar ----------------

    /// <summary>Omuzdan sarkan kol: pivot (döner nokta) + kol + yumruk.</summary>
    private static Transform Uzuv(Transform ebeveyn, string ad, Vector3 omuz, Vector3 aci, Material kolM, Material elM, float boy, float kalinlik, float el)
    {
        Transform pivot = Grup(ad, ebeveyn);
        pivot.localPosition = omuz;
        Transform ic = Grup("Aci", pivot);
        ic.localEulerAngles = aci;
        Parca(PrimitiveType.Cylinder, "Kol", ic, new Vector3(0, -boy / 2f, 0), new Vector3(kalinlik, boy / 2f, kalinlik), kolM);
        Parca(PrimitiveType.Sphere, "Yumruk", ic, new Vector3(0, -boy, 0), Vector3.one * el, elM);
        return pivot;
    }

    /// <summary>Kalçadan sarkan bacak + spor ayakkabı.</summary>
    private static Transform Bacak(Transform ebeveyn, string ad, float x, Material bacakM, Material ayakkabiM, Material tabanM)
    {
        Transform pivot = Grup(ad, ebeveyn);
        pivot.localPosition = new Vector3(x, -0.6f, 0);
        Parca(PrimitiveType.Cylinder, "Bacak", pivot, new Vector3(0, -0.15f, 0), new Vector3(0.07f, 0.15f, 0.07f), bacakM);
        Parca(PrimitiveType.Sphere, "Ayakkabi", pivot, new Vector3(0, -0.32f, 0.05f), new Vector3(0.16f, 0.12f, 0.26f), ayakkabiM);
        Parca(PrimitiveType.Cube, "Taban", pivot, new Vector3(0, -0.37f, 0.05f), new Vector3(0.16f, 0.04f, 0.27f), tabanM);
        return pivot;
    }

    /// <summary>URP'de yarı saydam malzeme (cam, buhar).</summary>
    internal static Material Saydam(string ad, string hex, float alfa)
    {
        Material m = Malzeme(ad, hex, 0f, 0.95f);
        ColorUtility.TryParseHtmlString(hex, out Color c);
        c.a = alfa;
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
        if (m.HasProperty("_Color")) m.SetColor("_Color", c);
        m.SetFloat("_Surface", 1f);
        m.SetFloat("_Blend", 0f);
        m.SetOverrideTag("RenderType", "Transparent");
        m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
        m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        m.SetFloat("_ZWrite", 0f);
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        EditorUtility.SetDirty(m);
        return m;
    }

    private static void Ayarla(Object hedef, string alan, float deger)
    {
        if (hedef == null) return;
        SerializedObject so = new SerializedObject(hedef);
        SerializedProperty p = so.FindProperty(alan);
        if (p == null) return;
        if (p.propertyType == SerializedPropertyType.Integer) p.intValue = Mathf.RoundToInt(deger);
        else p.floatValue = deger;
        so.ApplyModifiedProperties();
    }

    internal static Transform Grup(string ad, Transform ebeveyn)
    {
        Transform t = new GameObject(ad).transform;
        t.SetParent(ebeveyn, false);
        return t;
    }

    internal static void Parca(PrimitiveType tip, string ad, Transform ebeveyn, Vector3 konum, Vector3 olcek, Material m, Vector3 aci = default)
    {
        GameObject go = GameObject.CreatePrimitive(tip);
        go.name = ad;
        go.transform.SetParent(ebeveyn, false);
        go.transform.localPosition = konum;
        go.transform.localEulerAngles = aci;
        go.transform.localScale = olcek;
        Object.DestroyImmediate(go.GetComponent<Collider>());
        go.GetComponent<MeshRenderer>().sharedMaterial = m;
    }

    internal static Material Isikli(string ad, string hex, float guc)
    {
        Material m = Malzeme(ad, hex);
        ColorUtility.TryParseHtmlString(hex, out Color c);
        m.EnableKeyword("_EMISSION");
        if (m.HasProperty("_EmissionColor")) m.SetColor("_EmissionColor", c * guc);
        EditorUtility.SetDirty(m);
        return m;
    }

    internal static Material Malzeme(string ad, string hex, float metal = 0f, float parlaklik = 0.15f)
    {
        if (!AssetDatabase.IsValidFolder("Assets/Materials")) AssetDatabase.CreateFolder("Assets", "Materials");
        if (!AssetDatabase.IsValidFolder(MalzemeKlasoru)) AssetDatabase.CreateFolder("Assets/Materials", "Final");
        string yol = MalzemeKlasoru + "/" + ad + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(yol);
        if (m == null)
        {
            Shader s = Shader.Find("Universal Render Pipeline/Lit");
            if (s == null) s = Shader.Find("Standard");
            m = new Material(s);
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
