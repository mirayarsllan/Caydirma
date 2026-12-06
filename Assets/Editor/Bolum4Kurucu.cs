using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

/// <summary>
/// 4. bölüm: GELENEKSEL TÜRK EVİNDE 8-10 KİŞİLİK SERPME KAHVALTI SOFRASI.
/// Menüler:
///  Caydirma > Bolum 4 > 1 Bolumu Hazirla           (level7'nin kopyası olan level4 sahnesinde: kediyi ve finali siler, ayarlar)
///  Caydirma > Bolum 4 > 2 Prefablari Olustur        (Assets/Prefabs/Bolum4)
///  Caydirma > Bolum 4 > 3 Dekoru ve Yerlesimi Kur  (geleneksel Türk evi, 8-10 kişilik sofra, uzanan kişiler, engeller & şekerler)
/// </summary>
public static class Bolum4Kurucu
{
    private const string PrefabKlasoru = "Assets/Prefabs/Bolum4/";
    private const string MalzemeKlasoru = "Assets/Materials/Bolum4";
    private const float YolUzunlugu = 260f;

    // ------------------------------------------------------------------
    // YERLEŞİM: her satır "Z  Sol  Orta  Sag"   ("-" = boş)
    //  Caydanlik : şeridi kapatır → yana kaç      Tuzluk, Simit : zıpla
    //  Zeytin    : yuvarlanarak gelir → zıpla/kaç ZeytinSol / ZeytinSag : yuvarlanırken şerit değiştirir
    //  Kasik     : köprü kaşık → altından kay      El : masanın o yanından uzanan el (Sol ya da Sag sütununa yaz) → kay/kaç
    //  UzunEl    : iki şeridi birden kapatan el    Menemen : aralıklarla yağ sıçratan tava → sıçrama yokken geç
    //  Bal       : bal lekesi → yavaşlatır         Seker / SekerHava / SekerAlt : toplanabilir küp şeker ödülü
    // ------------------------------------------------------------------
    private const string Yerlesim = @"
// --- A: Serpme sofraya giriş ---
20   -          Seker      -
36   Tuzluk     Seker      -
52   -          Caydanlik  Seker
68   Bal        -          Zeytin
84   Seker      Kasik      Seker
84   -          SekerAlt   -
100  ZeytinSol  -          Tuzluk
116  El         Seker      -
132  -          Simit      Seker
132  -          SekerHava  -
// --- B: Kalabalık serpme sofra ---
148  Caydanlik  Seker      ZeytinSag
164  -          Menemen    Seker
180  Seker      Tuzluk     El
180  -          -          SekerAlt
196  Zeytin     Bal        Seker
212  Kasik      Seker      Caydanlik
212  SekerAlt   -          -
// --- C: Demliğe doğru ---
224  -          Simit      Menemen
234  Seker      UzunEl     -
234  -          SekerHava  -
244  -          Seker      -
";

    private static readonly Dictionary<string, (string prefab, float y)> Turler = new Dictionary<string, (string, float)>
    {
        { "Caydanlik", ("Caydanlik", 1.1f) },
        { "Tuzluk",    ("Tuzluk",    0.5f) },
        { "Simit",     ("SimitEngel", 0.5f) },
        { "Zeytin",    ("Zeytin",    0.4f) },
        { "ZeytinSol", ("Zeytin",    0.4f) },
        { "ZeytinSag", ("Zeytin",    0.4f) },
        { "Kasik",     ("Kasik",     2.0f) },
        { "El",        ("El",        2.0f) },
        { "UzunEl",    ("UzunEl",    2.0f) },
        { "Menemen",   ("Menemen",   0.02f) },
        { "Bal",       ("Bal",       0.02f) },
        { "Seker",     ("Seker",     1.0f) },
        { "SekerHava", ("Seker",     2.3f) },
        { "SekerAlt",  ("Seker",     0.5f) },
    };

    // ================== 1. Bölümü hazırla ==================

    [MenuItem("Caydirma/Bolum 4/1 Bolumu Hazirla")]
    private static void Hazirla()
    {
        GameObject player = GameObject.Find("Player");
        GameObject yonetici = GameObject.Find("BolumYoneticisi");
        if (player == null || yonetici == null)
        {
            EditorUtility.DisplayDialog("Bolum 4", "Player ve BolumYoneticisi bulunamadı. level7'nin kopyası olan level4 sahnesini aç.", "Tamam");
            return;
        }

        foreach (string ad in new[] { "Dekor", "Engeller", "Oduller", "Kedi", "AltinTepsi", "Damlalar", "Aromalar", "Bantlar" })
        {
            GameObject eski = GameObject.Find(ad);
            if (eski != null) Undo.DestroyObjectImmediate(eski);
        }

        GameObject yol = GameObject.Find("Yol");
        if (yol != null)
        {
            Undo.RecordObject(yol.transform, "Yol");
            yol.transform.position = new Vector3(0f, -0.5f, YolUzunlugu / 2f);
            yol.transform.localScale = new Vector3(6.8f, 1f, YolUzunlugu + 16f);
        }
        GameObject varis = GameObject.Find("Varis");
        if (varis != null)
        {
            Undo.RecordObject(varis.transform, "Varis");
            varis.transform.position = new Vector3(0f, 1f, YolUzunlugu - 4f);
        }

        Ayarla(player.GetComponent<PlayerController>(), "ileriHiz", 15f);
        BolumYoneticisi by = yonetici.GetComponent<BolumYoneticisi>();
        Ayarla(by, "bolumNumarasi", 4);
        Ayarla(by, "bolumSuresi", 35f);
        Ayarla(by, "ikiYildizIcinOdul", 8);
        Ayarla(by, "ucYildizIcinOdul", 14);

        KarakterBicimi kb = player.GetComponent<KarakterBicimi>();
        Transform bardak = player.transform.Find("Gorsel/Bardak");
        if (kb != null && bardak != null)
        {
            SerializedObject so = new SerializedObject(kb);
            SerializedProperty liste = so.FindProperty("modeller");
            int hedef = (int)Bicim.Bardak, indeks = -1;
            for (int i = 0; i < liste.arraySize; i++)
            {
                SerializedProperty e = liste.GetArrayElementAtIndex(i);
                if (e.FindPropertyRelative("model").objectReferenceValue == bardak.gameObject)
                    e.FindPropertyRelative("bicim").enumValueIndex = hedef;
                if (e.FindPropertyRelative("bicim").enumValueIndex == hedef) indeks = i;
            }
            if (indeks < 0) { liste.arraySize++; indeks = liste.arraySize - 1; }
            SerializedProperty k = liste.GetArrayElementAtIndex(indeks);
            k.FindPropertyRelative("bicim").enumValueIndex = hedef;
            k.FindPropertyRelative("model").objectReferenceValue = bardak.gameObject;
            k.FindPropertyRelative("carpmaYazisi").stringValue = "Devrildin!";
            so.FindProperty("baslangicBicimi").enumValueIndex = hedef;
            so.ApplyModifiedProperties();
        }
        else Debug.LogWarning("Bolum4Kurucu: Player > Gorsel > Bardak bulunamadı. Sahne level7'nin kopyası mı?");

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("Bolum4Kurucu: 4. bölüm hazır (sofra uzunluğu 260, hız 15, süre 35). Şimdi 2 ve 3 numaralı menüler.");
    }

    // ================== 2. Prefablar ==================

    [MenuItem("Caydirma/Bolum 4/2 Prefablari Olustur")]
    private static void Prefablar()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs")) AssetDatabase.CreateFolder("Assets", "Prefabs");
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs/Bolum4")) AssetDatabase.CreateFolder("Assets", "Bolum4");

        Material metal = Malzeme("CaydanlikMetal", "#cfd4d9", 0.9f, 0.85f);
        Material koyu = Malzeme("Siyah", "#222222", 0f, 0.5f);
        Material cam = FinalKurucu.Saydam("TuzlukCam", "#e6f2fa", 0.45f);
        Material tuz = Malzeme("Tuz", "#ffffff");
        Material biber = Malzeme("Biber", "#3a3a3a");
        Material hamur = Malzeme("SimitHamur4", "#b8732e", 0f, 0.5f);
        Material susam = Malzeme("Susam4", "#f3e2b8");
        Material zeytin = Malzeme("Zeytin", "#1f1f1f", 0f, 0.85f);
        Material parlak = Malzeme("ZeytinParlak", "#ffffff", 0f, 0.9f);
        Material bal = Isikli("Bal", "#e8a13a", 0.25f);
        Material ten = Malzeme("Ten", "#f1c9a5");
        Material kazak = Malzeme("Kazak", "#4a78c2");
        Material ekmek = Malzeme("Ekmek", "#e3b06b");
        Material tava = Malzeme("Tava", "#2b2b2b", 0.5f, 0.5f);
        Material menemen = Malzeme("Menemen", "#e2582a", 0f, 0.6f);
        Material yumurta = Malzeme("Yumurta", "#ffd23f", 0f, 0.6f);
        Material yag = Isikli("Yag", "#ffb300", 0.6f);
        Material seker = Isikli("Seker", "#ffffff", 0.7f);
        Material hale = FinalKurucu.Saydam("SekerHale", "#ffd54a", 0.35f);
        Material golge = FinalKurucu.Saydam("ElGolgesi", "#000000", 0.35f);

        Engel("Caydanlik", new Vector3(1.6f, 2.2f, 1.6f), g =>
        {
            P(PrimitiveType.Sphere, "Govde", g, new Vector3(0, -0.45f, 0), new Vector3(1.5f, 1.2f, 1.5f), metal);
            P(PrimitiveType.Cylinder, "Taban", g, new Vector3(0, -1.0f, 0), new Vector3(1.2f, 0.08f, 1.2f), metal);
            P(PrimitiveType.Sphere, "Demlik", g, new Vector3(0, 0.45f, 0), new Vector3(1.0f, 0.75f, 1.0f), metal);
            P(PrimitiveType.Sphere, "Topuz", g, new Vector3(0, 0.88f, 0), Vector3.one * 0.18f, koyu);
            P(PrimitiveType.Cylinder, "Emzik", g, new Vector3(0.75f, -0.25f, 0), new Vector3(0.15f, 0.35f, 0.15f), metal, new Vector3(0, 0, -50));
            P(PrimitiveType.Cube, "Kulp", g, new Vector3(0, 0.15f, 0), new Vector3(1.1f, 0.06f, 0.06f), koyu);
        });

        Engel("Tuzluk", new Vector3(0.9f, 1f, 0.6f), g =>
        {
            foreach (var (x, m) in new[] { (-0.22f, tuz), (0.22f, biber) })
            {
                P(PrimitiveType.Cylinder, "Icerik", g, new Vector3(x, -0.25f, 0), new Vector3(0.33f, 0.22f, 0.33f), m);
                P(PrimitiveType.Cylinder, "Cam", g, new Vector3(x, -0.12f, 0), new Vector3(0.38f, 0.36f, 0.38f), cam);
                P(PrimitiveType.Sphere, "Kapak", g, new Vector3(x, 0.28f, 0), new Vector3(0.38f, 0.22f, 0.38f), metal);
            }
        });

        Engel("SimitEngel", new Vector3(1f, 1f, 0.35f), g =>
        {
            for (int i = 0; i < 18; i++)
            {
                float a = i / 18f * Mathf.PI * 2f;
                Vector3 k = new Vector3(Mathf.Cos(a) * 0.36f, Mathf.Sin(a) * 0.36f, 0f);
                P(PrimitiveType.Sphere, "Halka", g, k, Vector3.one * 0.26f, hamur);
                P(PrimitiveType.Sphere, "Susam", g, k * 1.1f + new Vector3(0, 0, -0.11f), new Vector3(0.05f, 0.03f, 0.02f), susam, new Vector3(0, 0, a * Mathf.Rad2Deg));
            }
        });

        {
            GameObject z = new GameObject("Zeytin");
            z.tag = "Engel";
            SphereCollider sc = z.AddComponent<SphereCollider>();
            sc.radius = 0.38f; sc.isTrigger = true;
            Rigidbody rb = z.AddComponent<Rigidbody>(); rb.isKinematic = true; rb.useGravity = false;
            Transform g = FinalKurucu.Grup("Gorunum", z.transform);
            P(PrimitiveType.Sphere, "Zeytin", g, Vector3.zero, new Vector3(0.7f, 0.7f, 0.85f), zeytin);
            P(PrimitiveType.Sphere, "Parlama", g, new Vector3(-0.15f, 0.2f, -0.25f), new Vector3(0.14f, 0.09f, 0.05f), parlak);
            YuvarlananZeytin yz = z.AddComponent<YuvarlananZeytin>();
            SerializedObject so = new SerializedObject(yz);
            so.FindProperty("gorunum").objectReferenceValue = g;
            so.ApplyModifiedPropertiesWithoutUndo();
            Kaydet(z);
        }

        Engel("Kasik", new Vector3(1.9f, 0.5f, 0.6f), g =>
        {
            P(PrimitiveType.Cylinder, "Sap", g, new Vector3(0.25f, 0, 0), new Vector3(0.12f, 0.75f, 0.06f), metal, new Vector3(0, 0, 90));
            P(PrimitiveType.Sphere, "Kepce", g, new Vector3(-0.75f, -0.02f, 0), new Vector3(0.6f, 0.12f, 0.45f), metal);
            P(PrimitiveType.Sphere, "Bal", g, new Vector3(-0.75f, 0.02f, 0), new Vector3(0.48f, 0.06f, 0.35f), bal);
            P(PrimitiveType.Cylinder, "BalDamlasi", g, new Vector3(-0.75f, -0.3f, 0), new Vector3(0.05f, 0.25f, 0.05f), bal);
        });

        ElPrefabi("El", 1.2f, ten, kazak, ekmek, golge);
        ElPrefabi("UzunEl", -0.8f, ten, kazak, ekmek, golge);

        {
            GameObject t = new GameObject("Menemen");
            Transform g = FinalKurucu.Grup("Gorunum", t.transform);
            P(PrimitiveType.Cylinder, "Tava", g, new Vector3(0, 0.05f, 0), new Vector3(1.6f, 0.05f, 1.6f), tava);
            Transform ust = FinalKurucu.Grup("Kabarcik", g);
            ust.localPosition = new Vector3(0, 0.1f, 0);
            P(PrimitiveType.Cylinder, "Menemen", ust, Vector3.zero, new Vector3(1.45f, 0.03f, 1.45f), menemen);
            for (int i = 0; i < 5; i++)
            {
                float a = i * 72f * Mathf.Deg2Rad;
                P(PrimitiveType.Sphere, "Yumurta", ust, new Vector3(Mathf.Cos(a) * 0.4f, 0.03f, Mathf.Sin(a) * 0.4f), new Vector3(0.28f, 0.06f, 0.28f), yumurta);
            }
            P(PrimitiveType.Cylinder, "Sap", g, new Vector3(1.3f, 0.08f, 0), new Vector3(0.12f, 0.5f, 0.12f), tava, new Vector3(0, 0, 90));

            Transform damlalar = FinalKurucu.Grup("Damlalar", t.transform);
            Random.InitState(4);
            for (int i = 0; i < 14; i++)
                P(PrimitiveType.Sphere, "Yag", damlalar, new Vector3(Random.Range(-0.6f, 0.6f), Random.Range(0.3f, 1.8f), Random.Range(-0.6f, 0.6f)), Vector3.one * Random.Range(0.1f, 0.18f), yag);

            GameObject alan = new GameObject("Sicrama");
            alan.transform.SetParent(t.transform, false);
            alan.tag = "Engel";
            BoxCollider bc = alan.AddComponent<BoxCollider>();
            bc.isTrigger = true; bc.size = new Vector3(1.5f, 2f, 1.5f); bc.center = new Vector3(0, 1f, 0);
            Rigidbody rb = alan.AddComponent<Rigidbody>(); rb.isKinematic = true; rb.useGravity = false;

            MenemenSicramasi ms = t.AddComponent<MenemenSicramasi>();
            SerializedObject so = new SerializedObject(ms);
            so.FindProperty("sicramaAlani").objectReferenceValue = bc;
            so.FindProperty("damlalar").objectReferenceValue = damlalar;
            so.FindProperty("kabarcik").objectReferenceValue = ust;
            so.ApplyModifiedPropertiesWithoutUndo();
            Kaydet(t);
        }

        {
            GameObject b = new GameObject("Bal");
            Transform g = FinalKurucu.Grup("Gorunum", b.transform);
            P(PrimitiveType.Cylinder, "Leke", g, Vector3.zero, new Vector3(1.7f, 0.01f, 5f), bal);
            P(PrimitiveType.Cylinder, "Leke2", g, new Vector3(0.4f, 0.005f, 1.8f), new Vector3(1.0f, 0.01f, 1.6f), bal);
            for (int i = 0; i < 4; i++)
                P(PrimitiveType.Sphere, "Parilti", g, new Vector3(Random.Range(-0.5f, 0.5f), 0.02f, Random.Range(-2f, 2f)), new Vector3(0.25f, 0.01f, 0.08f), Isikli("BalParilti", "#fff3c8", 0.6f));
            b.AddComponent<BalLekesi>();
            Kaydet(b);
        }

        {
            GameObject s = new GameObject("Seker");
            BoxCollider bc = s.AddComponent<BoxCollider>();
            bc.size = Vector3.one * 0.75f; bc.isTrigger = true;
            s.AddComponent<Odul>();
            Transform g = FinalKurucu.Grup("Gorunum", s.transform);
            P(PrimitiveType.Cube, "Kup", g, Vector3.zero, Vector3.one * 0.58f, seker, new Vector3(20, 30, 10));
            P(PrimitiveType.Sphere, "Hale", g, Vector3.zero, Vector3.one * 1.1f, hale);
            for (int i = 0; i < 4; i++)
                P(PrimitiveType.Sphere, "Parilti", g, new Vector3(0.4f * (i - 1.5f), 0.45f - 0.12f * (i % 2), -0.2f), Vector3.one * 0.09f, Isikli("SekerParilti", "#ffe680", 2f));
            Kaydet(s);
        }

        AssetDatabase.SaveAssets();
        Debug.Log("Bolum4Kurucu: prefablar " + PrefabKlasoru + " içinde.");
    }

    private static void ElPrefabi(string ad, float hedefX, Material ten, Material kazak, Material ekmek, Material golgeM)
    {
        GameObject kok = new GameObject(ad);
        Transform el = FinalKurucu.Grup("El", kok.transform);
        el.localPosition = new Vector3(3.2f, 0f, 0f);
        P(PrimitiveType.Cylinder, "Kol", el, new Vector3(-1.5f, 0, 0), new Vector3(0.45f, 1.6f, 0.45f), kazak, new Vector3(0, 0, 90));
        P(PrimitiveType.Sphere, "Avuc", el, new Vector3(-3.15f, 0, 0), new Vector3(0.45f, 0.3f, 0.5f), ten);
        for (int i = 0; i < 4; i++)
            P(PrimitiveType.Capsule, "Parmak", el, new Vector3(-3.45f, 0, -0.18f + i * 0.12f), new Vector3(0.08f, 0.14f, 0.08f), ten, new Vector3(0, 0, 90));
        P(PrimitiveType.Cube, "EkmekDilimi", el, new Vector3(-3.35f, 0.15f, 0), new Vector3(0.45f, 0.08f, 0.4f), ekmek);
        el.gameObject.tag = "Engel";
        BoxCollider bc = el.gameObject.AddComponent<BoxCollider>();
        bc.isTrigger = true; bc.center = new Vector3(-1.75f, 0, 0); bc.size = new Vector3(3.5f, 0.55f, 0.6f);
        Rigidbody rb = el.gameObject.AddComponent<Rigidbody>(); rb.isKinematic = true; rb.useGravity = false;

        float uc = hedefX - 3.45f, kenar = -0.1f;
        GameObject golge = GameObject.CreatePrimitive(PrimitiveType.Cube);
        golge.name = "Golge";
        golge.transform.SetParent(kok.transform, false);
        golge.transform.localPosition = new Vector3((uc + kenar) / 2f, -1.98f, 0f);
        golge.transform.localScale = new Vector3(kenar - uc, 0.01f, 0.8f);
        Object.DestroyImmediate(golge.GetComponent<Collider>());
        golge.GetComponent<MeshRenderer>().sharedMaterial = golgeM;

        UzananEl ue = kok.AddComponent<UzananEl>();
        SerializedObject so = new SerializedObject(ue);
        so.FindProperty("el").objectReferenceValue = el;
        so.FindProperty("golge").objectReferenceValue = golge.GetComponent<MeshRenderer>();
        so.FindProperty("hedefX").floatValue = hedefX;
        so.ApplyModifiedPropertiesWithoutUndo();
        Kaydet(kok);
    }

    // ================== 3. Dekor ve yerleşim ==================

    [MenuItem("Caydirma/Bolum 4/3 Dekoru ve Yerlesimi Kur")]
    private static void DekorVeYerlesim()
    {
        Prefablar();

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
                string tur = p[s + 1];
                if (tur == "-") continue;
                if (!Turler.TryGetValue(tur, out var bilgi)) { Debug.LogWarning("Bolum4Kurucu: bilinmeyen ad " + tur); continue; }
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabKlasoru + bilgi.prefab + ".prefab");
                if (prefab == null) { Debug.LogWarning("Bolum4Kurucu: prefab yok: " + bilgi.prefab); continue; }

                bool odulMu = bilgi.prefab == "Seker";
                GameObject o = (GameObject)PrefabUtility.InstantiatePrefab(prefab, odulMu ? oduller : engeller);
                o.name = tur + "_Z" + z;
                Vector3 yer = new Vector3(seritX[s], bilgi.y, z);

                if (tur == "El" || tur == "UzunEl")
                {
                    bool sol = s == 0;
                    yer.x = sol ? -3.2f : 3.2f;
                    o.transform.rotation = Quaternion.Euler(0f, sol ? 180f : 0f, 0f);
                }
                if (tur == "ZeytinSol" || tur == "ZeytinSag")
                {
                    YuvarlananZeytin yz = o.GetComponent<YuvarlananZeytin>();
                    SerializedObject so = new SerializedObject(yz);
                    so.FindProperty("seritDegistir").intValue = tur == "ZeytinSol" ? -1 : 1;
                    so.ApplyModifiedProperties();
                }
                if (tur == "Menemen")
                {
                    SerializedObject so = new SerializedObject(o.GetComponent<MenemenSicramasi>());
                    so.FindProperty("baslangicKaymasi").floatValue = (z * 0.37f) % 3f;
                    so.ApplyModifiedProperties();
                }
                o.transform.position = yer;
                if (!odulMu && tur != "Menemen" && tur != "Bal" && tur != "El" && tur != "UzunEl")
                    GolgeEkle(o.transform, bilgi.y, tur == "Caydanlik" ? 1.9f : 1.3f);
                if (odulMu) odul++; else engel++;
            }
        }

        Mutfak(YeniGrup("Dekor"));

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
        Debug.Log($"Bolum4Kurucu: {engel} engel, {odul} küp şeker, geleneksel Türk evi, 8-10 kişilik sofra ve uzanan kişiler kuruldu.");
    }

    private static void GolgeEkle(Transform engel, float yukseklik, float boyut)
    {
        GameObject g = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        g.name = "YerGolgesi";
        Object.DestroyImmediate(g.GetComponent<Collider>());
        g.transform.SetParent(engel, true);
        g.transform.position = engel.position + new Vector3(0f, -yukseklik + 0.015f, 0f);
        g.transform.rotation = Quaternion.identity;
        Vector3 ebeveyn = engel.lossyScale;
        g.transform.localScale = new Vector3(boyut / ebeveyn.x, 0.005f / ebeveyn.y, boyut / ebeveyn.z);
        g.GetComponent<MeshRenderer>().sharedMaterial = FinalKurucu.Saydam("EngelGolgesi", "#2a1208", 0.45f);
    }

    /// <summary>Üçgen (beşik) ev çatısı ve ahşap mahya kirişi oluşturur.</summary>
    private static void UcgenCatiEkle(Transform kok, float length, float zCenter, float halfSpan, float wallTopY, float peakY, Material catiKaplama, Material mahyaAhsap)
    {
        Transform cati = FinalKurucu.Grup("UcgenCati", kok);
        float rise = peakY - wallTopY;
        float slopeLen = Mathf.Sqrt(halfSpan * halfSpan + rise * rise);
        float angle = Mathf.Atan2(rise, halfSpan) * Mathf.Rad2Deg;
        float midY = (wallTopY + peakY) * 0.5f;

        FinalKurucu.Parca(PrimitiveType.Cube, "CatiSol", cati, new Vector3(-halfSpan * 0.5f, midY, zCenter), new Vector3(slopeLen + 0.4f, 0.26f, length), catiKaplama, new Vector3(0f, 0f, angle));
        FinalKurucu.Parca(PrimitiveType.Cube, "CatiSag", cati, new Vector3(halfSpan * 0.5f, midY, zCenter), new Vector3(slopeLen + 0.4f, 0.26f, length), catiKaplama, new Vector3(0f, 0f, -angle));

        FinalKurucu.Parca(PrimitiveType.Cube, "MahyaKirisi", cati, new Vector3(0f, peakY + 0.08f, zCenter), new Vector3(0.45f, 0.3f, length), mahyaAhsap);
        for (float z = 14f; z < length - 6f; z += 26f)
        {
            FinalKurucu.Parca(PrimitiveType.Cube, "MakasSol", cati, new Vector3(-halfSpan * 0.5f, midY - 0.18f, z), new Vector3(slopeLen, 0.18f, 0.35f), mahyaAhsap, new Vector3(0f, 0f, angle));
            FinalKurucu.Parca(PrimitiveType.Cube, "MakasSag", cati, new Vector3(halfSpan * 0.5f, midY - 0.18f, z), new Vector3(slopeLen, 0.18f, 0.35f), mahyaAhsap, new Vector3(0f, 0f, -angle));
        }
    }

    /// <summary>Avize gövdesi ve sahneyi gerçekten aydınlatan sıcak Point Light oluşturur.</summary>
    private static void GercekAvizeIsigiEkle(Transform kok, Vector3 konum, float yHariciKabloBoyu, Material kabloM, Material ampulM, Color isikRengi, float guc, float menzil)
    {
        Transform a = FinalKurucu.Grup("Avize", kok);
        a.position = konum;

        FinalKurucu.Parca(PrimitiveType.Cylinder, "Kablo", a, new Vector3(0f, yHariciKabloBoyu * 0.5f, 0f), new Vector3(0.05f, yHariciKabloBoyu, 0.05f), kabloM);
        FinalKurucu.Parca(PrimitiveType.Cylinder, "Sapka", a, new Vector3(0f, 0.08f, 0f), new Vector3(1.35f, 0.14f, 1.35f), kabloM);
        FinalKurucu.Parca(PrimitiveType.Sphere, "Ampul", a, new Vector3(0f, -0.06f, 0f), new Vector3(0.55f, 0.4f, 0.55f), ampulM);

        GameObject lightObj = new GameObject("GercekIsik");
        lightObj.transform.SetParent(a, false);
        lightObj.transform.localPosition = new Vector3(0f, -0.45f, 0f);
        Light pl = lightObj.AddComponent<Light>();
        pl.type = LightType.Point;
        pl.color = isikRengi;
        pl.intensity = guc;
        pl.range = menzil;
        pl.shadows = LightShadows.None;
    }

    /// <summary>Masanın yanında büyük ahşap sandalyeler oluşturur.</summary>
    private static void SandalyeEkle(Transform kok, Vector3 konum, int yon, Material ahsap)
    {
        Transform s = FinalKurucu.Grup("Sandalye", kok);
        s.position = konum;
        s.rotation = Quaternion.Euler(0f, yon < 0 ? 90f : -90f, 0f);
        s.localScale = Vector3.one * 1.35f;

        P(PrimitiveType.Cube, "Oturak", s, new Vector3(0f, -1.85f, 0f), new Vector3(1.65f, 0.16f, 1.65f), ahsap);
        foreach (float bx in new[] { -0.68f, 0.68f })
            foreach (float bz in new[] { -0.68f, 0.68f })
                P(PrimitiveType.Cylinder, "Bacak", s, new Vector3(bx, -2.42f, bz), new Vector3(0.14f, 1.0f, 0.14f), ahsap);

        foreach (float bx in new[] { -0.64f, 0.64f })
            P(PrimitiveType.Cube, "SirtDikme", s, new Vector3(bx, -0.95f, -0.72f), new Vector3(0.16f, 1.8f, 0.16f), ahsap);

        P(PrimitiveType.Cube, "SirtUst", s, new Vector3(0f, -0.22f, -0.72f), new Vector3(1.5f, 0.28f, 0.14f), ahsap);
        P(PrimitiveType.Cube, "SirtOrta", s, new Vector3(0f, -0.82f, -0.72f), new Vector3(1.5f, 0.24f, 0.14f), ahsap);
    }

    /// <summary>
    /// Sandalyede oturan kişi oluşturur; uzanmaModu true ise bir kolunu masadaki bala veya ekmeğe uzatır.
    /// </summary>
    private static void MasadaOturanKisiEkle(Transform kok, Vector3 konum, int yon, bool uzaniyor, Material ten, Material kiyafet, Material sac, Material hedefNesne)
    {
        Transform kisi = FinalKurucu.Grup(uzaniyor ? "UzanarakYiyenKisi" : "OturanKisi", kok);
        kisi.position = konum;
        // yon < 0 ise sol taraftadır ve masanın ortasına (+X) bakar; yon > 0 ise sağ taraftadır ve (-X) bakar
        kisi.rotation = Quaternion.Euler(0f, yon < 0 ? 90f : -90f, 0f);

        // Gövde, baş, saç ve omuzlar
        P(PrimitiveType.Cube, "Govde", kisi, new Vector3(0f, -0.95f, 0f), new Vector3(0.95f, 1.25f, 0.55f), kiyafet);
        P(PrimitiveType.Sphere, "Bas", kisi, new Vector3(0f, -0.05f, 0.05f), new Vector3(0.58f, 0.64f, 0.58f), ten);
        P(PrimitiveType.Sphere, "Sac", kisi, new Vector3(0f, 0.08f, -0.05f), new Vector3(0.62f, 0.56f, 0.64f), sac);

        if (uzaniyor)
        {
            // Sol kol masaya doğru ileri uzanır (yerel +Z masaya doğru yönelir)
            P(PrimitiveType.Cylinder, "UzanilanKol", kisi, new Vector3(-0.56f, -0.68f, 0.72f), new Vector3(0.22f, 1.45f, 0.22f), kiyafet, new Vector3(72f, 0f, 12f));
            P(PrimitiveType.Sphere, "UzanilanEl", kisi, new Vector3(-0.66f, -0.35f, 1.38f), new Vector3(0.28f, 0.24f, 0.32f), ten);
            // Uzandığı yerde küçük bal kasesi veya ekmek parçası
            P(PrimitiveType.Cylinder, "UzanilanHedef", kisi, new Vector3(-0.68f, -0.18f, 1.62f), new Vector3(0.45f, 0.16f, 0.45f), hedefNesne);

            // Sağ kol tabak yanında durur
            P(PrimitiveType.Cylinder, "SagKol", kisi, new Vector3(0.56f, -0.82f, 0.25f), new Vector3(0.22f, 0.9f, 0.22f), kiyafet, new Vector3(35f, 0f, -10f));
            P(PrimitiveType.Sphere, "SagEl", kisi, new Vector3(0.62f, -1.18f, 0.52f), new Vector3(0.24f, 0.22f, 0.26f), ten);
        }
        else
        {
            // İki kol da masaya doğru hafifçe dayanmış oturur
            P(PrimitiveType.Cylinder, "SolKol", kisi, new Vector3(-0.56f, -0.85f, 0.28f), new Vector3(0.22f, 0.88f, 0.22f), kiyafet, new Vector3(38f, 0f, 10f));
            P(PrimitiveType.Sphere, "SolEl", kisi, new Vector3(-0.62f, -1.18f, 0.55f), new Vector3(0.24f, 0.22f, 0.26f), ten);

            P(PrimitiveType.Cylinder, "SagKol", kisi, new Vector3(0.56f, -0.85f, 0.28f), new Vector3(0.22f, 0.88f, 0.22f), kiyafet, new Vector3(38f, 0f, -10f));
            P(PrimitiveType.Sphere, "SagEl", kisi, new Vector3(0.62f, -1.18f, 0.55f), new Vector3(0.24f, 0.22f, 0.26f), ten);
        }
    }

    /// <summary>Ev oturma grubu koltuğu oluşturur.</summary>
    private static void KoltukEkle(Transform kok, Vector3 konum, Vector3 aci, Material kumas, Material ahsap, Material kirlent)
    {
        Transform k = FinalKurucu.Grup("SalonKoltugu", kok);
        k.position = konum;
        k.rotation = Quaternion.Euler(aci);

        P(PrimitiveType.Cube, "KoltukAlt", k, new Vector3(0f, -2.65f, 0f), new Vector3(4.8f, 0.35f, 2.0f), ahsap);
        P(PrimitiveType.Cube, "OturmaMindieri", k, new Vector3(0f, -2.2f, 0.08f), new Vector3(4.6f, 0.55f, 1.8f), kumas);
        P(PrimitiveType.Cube, "Sirtlik", k, new Vector3(0f, -1.55f, -0.7f), new Vector3(4.7f, 1.25f, 0.45f), kumas);
        foreach (float kx in new[] { -2.25f, 2.25f })
            P(PrimitiveType.Cube, "Kolcak", k, new Vector3(kx, -1.85f, 0.05f), new Vector3(0.38f, 0.95f, 1.85f), kumas);

        foreach (float px in new[] { -1.4f, 1.4f })
            P(PrimitiveType.Cube, "Kirlent", k, new Vector3(px, -1.68f, -0.35f), new Vector3(0.65f, 0.58f, 0.25f), kirlent, new Vector3(-12f, 0f, 0f));
    }

    /// <summary>Televizyon ünitesi, ekranlı televizyon ve önündeki TV sehpası.</summary>
    private static void TvUnitesiVeSehpaEkle(Transform kok, Vector3 konum, Vector3 aci, Material uniteAhsap, Material ekran, Material cerceve, Material sehpaAhsap)
    {
        Transform u = FinalKurucu.Grup("TvUnitesiVeSehpa", kok);
        u.position = konum;
        u.rotation = Quaternion.Euler(aci);

        P(PrimitiveType.Cube, "UniteAlt", u, new Vector3(0f, -2.35f, 0f), new Vector3(5.8f, 1.3f, 1.25f), uniteAhsap);
        P(PrimitiveType.Cube, "UniteUstRaf", u, new Vector3(0f, -1.62f, 0f), new Vector3(6.0f, 0.14f, 1.35f), sehpaAhsap);

        P(PrimitiveType.Cube, "TvGovde", u, new Vector3(0f, -0.35f, -0.1f), new Vector3(4.8f, 2.4f, 0.18f), cerceve);
        P(PrimitiveType.Cube, "TvEkran", u, new Vector3(0f, -0.35f, 0.01f), new Vector3(4.5f, 2.12f, 0.05f), ekran);
        P(PrimitiveType.Cube, "TvAyak", u, new Vector3(0f, -1.52f, -0.05f), new Vector3(1.1f, 0.16f, 0.45f), cerceve);

        P(PrimitiveType.Cube, "SehpaUst", u, new Vector3(0f, -2.25f, 2.4f), new Vector3(3.6f, 0.14f, 1.7f), sehpaAhsap);
        foreach (float sx in new[] { -1.55f, 1.55f })
            foreach (float sz in new[] { 1.75f, 3.05f })
                P(PrimitiveType.Cylinder, "SehpaBacak", u, new Vector3(sx, -2.62f, sz), new Vector3(0.12f, 0.72f, 0.12f), uniteAhsap);
    }

    /// <summary>Tabak yanında çatal, bıçak ve küçük çay kaşığı ekler.</summary>
    private static void CatalKasikTakimiEkle(Transform ebeveyn, Vector3 konum, Material celik)
    {
        Transform t = FinalKurucu.Grup("CatalKasik", ebeveyn);
        t.localPosition = konum;

        P(PrimitiveType.Cube, "CatalSap", t, new Vector3(-0.68f, 0.04f, 0f), new Vector3(0.06f, 0.03f, 0.42f), celik);
        for (int i = 0; i < 3; i++)
            P(PrimitiveType.Cube, "CatalDis", t, new Vector3(-0.73f + i * 0.05f, 0.04f, 0.25f), new Vector3(0.02f, 0.03f, 0.14f), celik);

        P(PrimitiveType.Cube, "BicakSap", t, new Vector3(0.68f, 0.04f, -0.05f), new Vector3(0.07f, 0.03f, 0.32f), celik);
        P(PrimitiveType.Cube, "BicakAgiz", t, new Vector3(0.68f, 0.04f, 0.18f), new Vector3(0.08f, 0.025f, 0.18f), celik);

        P(PrimitiveType.Cube, "CayKasigiSap", t, new Vector3(0.45f, 0.04f, 0.46f), new Vector3(0.04f, 0.02f, 0.22f), celik, new Vector3(0f, 25f, 0f));
        P(PrimitiveType.Sphere, "CayKasigiBas", t, new Vector3(0.51f, 0.045f, 0.58f), new Vector3(0.08f, 0.025f, 0.1f), celik, new Vector3(0f, 25f, 0f));
    }

    /// <summary>Geleneksel Türk evi içinde 8-10 kişilik sofra, uzanan kişiler ve serpme kahvaltılıklar kurar.</summary>
    private static void Mutfak(Transform kok)
    {
        Random.InitState(44);
        float L = YolUzunlugu + 16f, zm = YolUzunlugu / 2f;
        float wallSpan = 17.5f;
        float wallTopY = 6.8f;
        float roofPeakY = 10.6f;

        Material kareliRunner = KareliMalzeme("KareliRunner", 2.0f, L / 4.2f);
        Material kareliYan = KareliMalzeme("KareliOrtuYan", 1.2f, L / 4.2f);
        GameObject yol = GameObject.Find("Yol");
        if (yol != null)
        {
            MeshRenderer r = yol.GetComponent<MeshRenderer>();
            Undo.RecordObject(r, "Runner malzemesi");
            r.sharedMaterial = kareliRunner;
        }

        Material sarkinti = Malzeme("OrtuKenar", "#b83434");
        Material ahsap = Malzeme("MasaAhsap", "#8b5a2b", 0f, 0.35f);
        Material koyuAhsap = Malzeme("KoyuAhsap", "#5c3618", 0f, 0.35f);
        Material sandalyeAhsap = Malzeme("SandalyeAhsap", "#9e6632", 0f, 0.35f);
        Material koltukKumas = Malzeme("SalonKoltukKumas", "#a84632", 0f, 0.15f);
        Material kirlentRenk = Malzeme("SalonKirlent", "#e8c488", 0f, 0.15f);
        Material salonHali = Malzeme("SalonHali", "#7d2e26", 0f, 0.1f);
        Material haliKenar = Malzeme("HaliKenar", "#e8c88b", 0f, 0.15f);
        Material tvUniteRenk = Malzeme("TvUniteAhsap", "#5c381c", 0f, 0.35f);
        Material tvEkranIsik = Isikli("TvEkranIsik", "#7eb3d6", 0.85f);
        Material tvCerceve = Malzeme("TvCerceve", "#222222", 0.3f, 0.5f);
        Material catiKaplama = Malzeme("UcgenCatiKaplama", "#9e4b2a", 0f, 0.25f);
        Material ampulIsik = Isikli("AmpulIsik", "#ffe4a3", 1.8f);
        Material celik = Malzeme("CatalKasikCelik", "#d8dde2", 0.85f, 0.8f);
        Material kilim = Malzeme("MutfakKilim", "#b84a39", 0f, 0.15f);
        Material zemin = Malzeme("MutfakZemin", "#c2915f");
        Material duvar = Malzeme("MutfakDuvar", "#f7e5c6");
        Material altDuvar = Malzeme("DuvarAltAhsap", "#7a4922", 0f, 0.25f);
        Material rafAhsap = Malzeme("RafAhsap", "#8c582b", 0f, 0.3f);
        Material porselen = Malzeme("Porselen", "#ffffff", 0f, 0.7f);
        Material peynir = Malzeme("Peynir", "#fffbea");
        Material zeytinSiyah = Malzeme("Zeytin", "#1f1f1f", 0f, 0.85f);
        Material zeytinYesil = Malzeme("ZeytinYesil", "#6f8f3a", 0f, 0.7f);
        Material domates = Malzeme("Domates", "#e53935", 0f, 0.6f);
        Material salatalik = Malzeme("Salatalik", "#6fbf4a");
        Material salam = Malzeme("Salam4", "#b83227", 0f, 0.55f);
        Material sucuk = Malzeme("Sucuk4", "#8e241b", 0f, 0.6f);
        Material yumurta = Malzeme("Yumurta", "#ffd23f", 0f, 0.6f);
        Material menemen = Malzeme("Menemen", "#e2582a", 0f, 0.6f);
        Material tava = Malzeme("Tava", "#2b2b2b", 0.5f, 0.5f);
        Material recel = Malzeme("Recel", "#b3123a", 0f, 0.8f);
        Material altin = Malzeme("RecelKapak", "#f2c230", 0.6f, 0.6f);
        Material bal = Isikli("Bal", "#e8a13a", 0.25f);
        Material ekmekParca = Malzeme("EkmekDilimKisi", "#d99b52");
        Material cay = Malzeme("MasaCay4", "#9a2208", 0f, 0.9f);
        Material simitHamur = Malzeme("SimitHamur4", "#b8732e", 0f, 0.5f);
        Material gok = Isikli("PencereGok", "#ffe7b3", 1.25f);
        Material perde = Malzeme("Perde", "#c95b38");
        Material saksi = Malzeme("Saksi4", "#c0623a");
        Material yesil = Malzeme("Bitki4", "#4f9a35");

        Material kisiTen = Malzeme("KisiTen", "#f0c39c");
        Material kisiKiyafet1 = Malzeme("KisiKiyafet1", "#3e6990");
        Material kisiKiyafet2 = Malzeme("KisiKiyafet2", "#b85d3b");
        Material kisiKiyafet3 = Malzeme("KisiKiyafet3", "#587d52");
        Material kisiSac1 = Malzeme("KisiSac1", "#2b1d14");
        Material kisiSac2 = Malzeme("KisiSac2", "#6e472b");
        Material[] kisiKiyafetler = { kisiKiyafet1, kisiKiyafet2, kisiKiyafet3 };
        Material[] kisiSaclar = { kisiSac1, kisiSac2 };

        ColorUtility.TryParseHtmlString("#ffdfa0", out Color sicakLambaRengi);

        // Runner kenar şeritleri
        foreach (int rYon in new[] { -1, 1 })
            FinalKurucu.Parca(PrimitiveType.Cube, "RunnerKenar", kok, new Vector3(rYon * 3.36f, 0.01f, zm), new Vector3(0.08f, 0.02f, L), sarkinti);

        // Üçgen ev çatısı ve gerçek aydınlatmalar
        UcgenCatiEkle(kok, L + 32f, zm, wallSpan, wallTopY, roofPeakY, catiKaplama, koyuAhsap);
        for (float z = 18f; z < L; z += 28f)
        {
            GercekAvizeIsigiEkle(kok, new Vector3(0f, 6.2f, z), 2.8f, koyuAhsap, ampulIsik, sicakLambaRengi, 28f, 34f);
            GercekAvizeIsigiEkle(kok, new Vector3(-11.5f, 5.8f, z + 10f), 2.4f, koyuAhsap, ampulIsik, sicakLambaRengi, 18f, 24f);
            GercekAvizeIsigiEkle(kok, new Vector3(11.5f, 5.8f, z + 10f), 2.4f, koyuAhsap, ampulIsik, sicakLambaRengi, 18f, 24f);
        }

        // 8-10 kişilik masanın sandalyeleri ve oturan/uzanan kişiler
        float[] masaKisiZ = { 35f, 85f, 135f, 185f, 235f }; // Her iki yanda 5'er sandalye = 10 kişilik düzen
        int kisiSayaci = 0;

        foreach (int yon in new[] { -1, 1 })
        {
            GameObject yan = GameObject.CreatePrimitive(PrimitiveType.Cube);
            yan.name = "YanMasa";
            yan.transform.SetParent(kok, false);
            yan.transform.position = new Vector3(yon * 5.4f, -0.5f, zm);
            yan.transform.localScale = new Vector3(3.8f, 1f, L);
            Object.DestroyImmediate(yan.GetComponent<Collider>());
            yan.GetComponent<MeshRenderer>().sharedMaterial = kareliYan;

            FinalKurucu.Parca(PrimitiveType.Cube, "MasaAltAhsap", kok, new Vector3(yon * 5.4f, -1.05f, zm), new Vector3(3.9f, 0.12f, L), ahsap);
            FinalKurucu.Parca(PrimitiveType.Cube, "Sarkinti", kok, new Vector3(yon * 7.32f, -0.6f, zm), new Vector3(0.05f, 1.2f, L), sarkinti);

            // 8-10 kişilik kahvaltı masası sandalyeleri ve masada oturan kişiler
            for (int idx = 0; idx < masaKisiZ.Length; idx++)
            {
                float z = masaKisiZ[idx];
                FinalKurucu.Parca(PrimitiveType.Cube, "MasaAyak", kok, new Vector3(yon * 6.85f, -2.0f, z), new Vector3(0.28f, 1.9f, 0.28f), ahsap);
                Vector3 sandalyeKonum = new Vector3(yon * 8.7f, 0f, z);
                SandalyeEkle(kok, sandalyeKonum, yon, sandalyeAhsap);

                // Kişilerin çoğu masada oturuyor; bazıları bala veya ekmeğe uzanıyor
                bool kisiVar = kisiSayaci < 9 || idx < 4; // En az 8-9 kişi masada
                if (kisiVar)
                {
                    bool uzaniyor = (kisiSayaci % 2 == 0);
                    Material hedefNesne = (kisiSayaci % 4 == 0) ? bal : ekmekParca;
                    MasadaOturanKisiEkle(
                        kok,
                        new Vector3(yon * 8.65f, 0f, z),
                        yon,
                        uzaniyor,
                        kisiTen,
                        kisiKiyafetler[kisiSayaci % kisiKiyafetler.Length],
                        kisiSaclar[kisiSayaci % kisiSaclar.Length],
                        hedefNesne
                    );
                    kisiSayaci++;
                }
            }

            // Yan salon alanı: halı, oturma grubu koltukları ve TV ünitesi + TV sehpası
            for (float z = 28f; z < YolUzunlugu - 20f; z += 56f)
            {
                FinalKurucu.Parca(PrimitiveType.Cube, "SalonHaliBordur", kok, new Vector3(yon * 13.8f, -2.885f, z + 6f), new Vector3(7.6f, 0.02f, 12.6f), haliKenar);
                FinalKurucu.Parca(PrimitiveType.Cube, "SalonHali", kok, new Vector3(yon * 13.8f, -2.875f, z + 6f), new Vector3(7.2f, 0.025f, 12.0f), salonHali);

                KoltukEkle(kok, new Vector3(yon * 11.4f, 0f, z), new Vector3(0f, yon < 0 ? 90f : -90f, 0f), koltukKumas, koyuAhsap, kirlentRenk);
                KoltukEkle(kok, new Vector3(yon * 14.2f, 0f, z + 11f), new Vector3(0f, yon < 0 ? -90f : 90f, 0f), koltukKumas, koyuAhsap, kirlentRenk);

                TvUnitesiVeSehpaEkle(kok, new Vector3(yon * 16.4f, 0f, z + 26f), new Vector3(0f, yon < 0 ? -90f : 90f, 0f), tvUniteRenk, tvEkranIsik, tvCerceve, rafAhsap);
            }

            // Geleneksel Türk evi duvarı: ahşap lambri, süpürgelik, duvar çıtası ve ahşap dikmeler
            FinalKurucu.Parca(PrimitiveType.Cube, "Duvar", kok, new Vector3(yon * wallSpan, wallTopY * 0.5f - 1.5f, zm), new Vector3(0.5f, wallTopY + 1.5f, L + 32f), duvar);
            FinalKurucu.Parca(PrimitiveType.Cube, "AltAhşapLambri", kok, new Vector3(yon * (wallSpan - 0.25f), -1.1f, zm), new Vector3(0.14f, 3.8f, L + 32f), altDuvar);
            FinalKurucu.Parca(PrimitiveType.Cube, "Supurgelik", kok, new Vector3(yon * (wallSpan - 0.28f), -2.6f, zm), new Vector3(0.14f, 0.8f, L + 32f), koyuAhsap);
            FinalKurucu.Parca(PrimitiveType.Cube, "DuvarCita", kok, new Vector3(yon * (wallSpan - 0.28f), 1.3f, zm), new Vector3(0.12f, 0.2f, L + 32f), koyuAhsap);

            for (float z = 14f; z < L; z += 28f)
                FinalKurucu.Parca(PrimitiveType.Cube, "AhşapDikme", kok, new Vector3(yon * (wallSpan - 0.26f), wallTopY * 0.5f - 1.5f, z), new Vector3(0.18f, wallTopY + 1.5f, 0.35f), koyuAhsap);
        }

        FinalKurucu.Parca(PrimitiveType.Cube, "Zemin", kok, new Vector3(0, -3f, zm), new Vector3(36f, 0.2f, L + 32f), zemin);
        FinalKurucu.Parca(PrimitiveType.Cube, "Kilim", kok, new Vector3(0, -2.88f, zm), new Vector3(15f, 0.02f, L), kilim);

        // Serpme kahvaltı sofrası: zengin kahvaltılıklar + çatal, bıçak, çay kaşığı
        for (float z = 8f; z < YolUzunlugu - 8f; z += Random.Range(4.4f, 6.2f))
            foreach (int yon in new[] { -1, 1 })
            {
                Vector3 yer = new Vector3(yon * Random.Range(4.1f, 6.4f), 0f, z + Random.Range(-1.0f, 1.0f));
                Transform t = FinalKurucu.Grup("SerpmeKahvalti", kok);
                t.position = yer;
                t.localScale = Vector3.one * 1.42f;

                switch (Random.Range(0, 12))
                {
                    case 0: // beyaz peynir + salam + çatal/bıçak/çay kaşığı
                        FinalKurucu.Parca(PrimitiveType.Cylinder, "Tabak", t, new Vector3(0, 0.03f, 0), new Vector3(1.35f, 0.035f, 1.35f), porselen);
                        FinalKurucu.Parca(PrimitiveType.Cube, "Peynir", t, new Vector3(-0.24f, 0.18f, 0), new Vector3(0.48f, 0.26f, 0.48f), peynir);
                        for (int i = 0; i < 4; i++)
                            FinalKurucu.Parca(PrimitiveType.Cylinder, "Salam", t, new Vector3(0.26f, 0.065f + i * 0.018f, -0.12f + (i % 2) * 0.24f), new Vector3(0.36f, 0.025f, 0.36f), salam);
                        CatalKasikTakimiEkle(t, Vector3.zero, celik);
                        break;

                    case 1: // serpme zeytin kasesi (siyah + yeşil) + çay kaşığı
                        FinalKurucu.Parca(PrimitiveType.Sphere, "Kase", t, new Vector3(0, 0.16f, 0), new Vector3(1.05f, 0.38f, 1.05f), porselen);
                        for (int i = 0; i < 5; i++)
                            FinalKurucu.Parca(PrimitiveType.Sphere, "ZeytinSiyah", t, new Vector3(Random.Range(-0.24f, 0.1f), 0.35f, Random.Range(-0.24f, 0.24f)), new Vector3(0.16f, 0.14f, 0.19f), zeytinSiyah);
                        for (int i = 0; i < 4; i++)
                            FinalKurucu.Parca(PrimitiveType.Sphere, "ZeytinYesil", t, new Vector3(Random.Range(0.05f, 0.28f), 0.35f, Random.Range(-0.22f, 0.22f)), new Vector3(0.16f, 0.14f, 0.19f), zeytinYesil);
                        P(PrimitiveType.Cube, "CayKasigi", t, new Vector3(0.55f, 0.05f, 0.25f), new Vector3(0.05f, 0.025f, 0.28f), celik, new Vector3(0f, 30f, 0f));
                        break;

                    case 2: // domates, salatalık, bal + çatal/kaşık
                        FinalKurucu.Parca(PrimitiveType.Cylinder, "Tabak", t, new Vector3(0, 0.03f, 0), new Vector3(1.35f, 0.035f, 1.35f), porselen);
                        for (int i = 0; i < 4; i++)
                            FinalKurucu.Parca(PrimitiveType.Cylinder, "Domates", t, new Vector3(-0.34f + i * 0.22f, 0.075f, 0.18f), new Vector3(0.26f, 0.035f, 0.26f), domates);
                        for (int i = 0; i < 4; i++)
                            FinalKurucu.Parca(PrimitiveType.Cylinder, "Salatalik", t, new Vector3(-0.34f + i * 0.22f, 0.075f, -0.2f), new Vector3(0.22f, 0.035f, 0.22f), salatalik);
                        FinalKurucu.Parca(PrimitiveType.Cylinder, "BalKase", t, new Vector3(0, 0.1f, 0), new Vector3(0.46f, 0.09f, 0.46f), bal);
                        CatalKasikTakimiEkle(t, Vector3.zero, celik);
                        break;

                    case 3: // reçel kavanozu + çay kaşığı
                        FinalKurucu.Parca(PrimitiveType.Cylinder, "Kavanoz", t, new Vector3(0, 0.34f, 0), new Vector3(0.52f, 0.34f, 0.52f), recel);
                        FinalKurucu.Parca(PrimitiveType.Cylinder, "Kapak", t, new Vector3(0, 0.71f, 0), new Vector3(0.55f, 0.06f, 0.55f), altin);
                        P(PrimitiveType.Cube, "CayKasigi", t, new Vector3(0.45f, 0.05f, 0.2f), new Vector3(0.05f, 0.025f, 0.28f), celik, new Vector3(0f, -25f, 0f));
                        break;

                    case 4: // sucuklu yumurta tavası + çatal
                        FinalKurucu.Parca(PrimitiveType.Cylinder, "Tava", t, new Vector3(0, 0.05f, 0), new Vector3(1.42f, 0.05f, 1.42f), tava);
                        FinalKurucu.Parca(PrimitiveType.Cylinder, "YumurtaBeyazi", t, new Vector3(0, 0.1f, 0), new Vector3(1.2f, 0.035f, 1.2f), peynir);
                        for (int i = 0; i < 3; i++)
                        {
                            float a = i * 120f * Mathf.Deg2Rad;
                            FinalKurucu.Parca(PrimitiveType.Sphere, "Sari", t, new Vector3(Mathf.Cos(a) * 0.26f, 0.13f, Mathf.Sin(a) * 0.26f), new Vector3(0.26f, 0.07f, 0.26f), yumurta);
                            FinalKurucu.Parca(PrimitiveType.Cylinder, "SucukDilim", t, new Vector3(Mathf.Cos(a + 0.6f) * 0.4f, 0.12f, Mathf.Sin(a + 0.6f) * 0.4f), new Vector3(0.25f, 0.035f, 0.25f), sucuk);
                        }
                        FinalKurucu.Parca(PrimitiveType.Cylinder, "Sap", t, new Vector3(1.05f, 0.09f, 0), new Vector3(0.11f, 0.5f, 0.11f), tava, new Vector3(0, 0, 90));
                        P(PrimitiveType.Cube, "CatalSap", t, new Vector3(-0.95f, 0.04f, 0f), new Vector3(0.06f, 0.03f, 0.42f), celik);
                        break;

                    case 5: // sıcak menemen tavası + çatal
                        FinalKurucu.Parca(PrimitiveType.Cylinder, "Tava", t, new Vector3(0, 0.05f, 0), new Vector3(1.42f, 0.05f, 1.42f), tava);
                        FinalKurucu.Parca(PrimitiveType.Cylinder, "MenemenHarci", t, new Vector3(0, 0.11f, 0), new Vector3(1.22f, 0.045f, 1.22f), menemen);
                        FinalKurucu.Parca(PrimitiveType.Cylinder, "Sap", t, new Vector3(1.05f, 0.09f, 0), new Vector3(0.11f, 0.5f, 0.11f), tava, new Vector3(0, 0, 90));
                        P(PrimitiveType.Cube, "CatalSap", t, new Vector3(-0.95f, 0.04f, 0f), new Vector3(0.06f, 0.03f, 0.42f), celik);
                        break;

                    case 6: // çay bardağı + çay kaşığı + simit tabağı
                        FinalKurucu.Parca(PrimitiveType.Cylinder, "Tabak", t, new Vector3(-0.38f, 0.02f, 0), new Vector3(0.64f, 0.025f, 0.64f), porselen);
                        FinalKurucu.Parca(PrimitiveType.Cylinder, "Cay", t, new Vector3(-0.38f, 0.26f, 0), new Vector3(0.27f, 0.24f, 0.27f), cay);
                        P(PrimitiveType.Cube, "CayKasigi", t, new Vector3(-0.12f, 0.045f, 0.22f), new Vector3(0.045f, 0.022f, 0.25f), celik, new Vector3(0f, 35f, 0f));
                        FinalKurucu.Parca(PrimitiveType.Cylinder, "SimitTabak", t, new Vector3(0.35f, 0.03f, 0), new Vector3(1.05f, 0.035f, 1.05f), porselen);
                        for (int i = 0; i < 10; i++)
                        {
                            float a = i / 10f * Mathf.PI * 2f;
                            FinalKurucu.Parca(PrimitiveType.Sphere, "Simit", t, new Vector3(0.35f + Mathf.Cos(a) * 0.24f, 0.12f, Mathf.Sin(a) * 0.24f), Vector3.one * 0.18f, simitHamur);
                        }
                        break;

                    case 7: // Kaymak, bal ve reçel
                        FinalKurucu.Parca(PrimitiveType.Cylinder, "KaymakTabagi", t,
                            new Vector3(-0.35f, 0.04f, 0f),
                            new Vector3(0.75f, 0.04f, 0.75f), porselen);

                        FinalKurucu.Parca(PrimitiveType.Sphere, "Kaymak", t,
                            new Vector3(-0.35f, 0.13f, 0f),
                            new Vector3(0.55f, 0.16f, 0.55f),
                            Malzeme("Kaymak", "#fff4dc"));

                        FinalKurucu.Parca(PrimitiveType.Cylinder, "BalKasesi", t,
                            new Vector3(0.4f, 0.12f, 0f),
                            new Vector3(0.48f, 0.12f, 0.48f), bal);
                        break;

                    case 8: // Patates kızartması
                        FinalKurucu.Parca(PrimitiveType.Cylinder, "PatatesTabagi", t,
                            Vector3.zero, new Vector3(1.1f, 0.04f, 1.1f), porselen);

                        for (int i = 0; i < 9; i++)
                        {
                            FinalKurucu.Parca(PrimitiveType.Cube, "PatatesKizartmasi", t,
                                new Vector3(Random.Range(-0.3f, 0.3f), 0.16f,
                                    Random.Range(-0.3f, 0.3f)),
                                new Vector3(0.12f, 0.12f, 0.48f),
                                Malzeme("PatatesKizartmasi", "#e9a52c"),
                                new Vector3(0f, Random.Range(-35f, 35f), 0f));
                        }

                        FinalKurucu.Parca(PrimitiveType.Sphere, "Ketcap", t,
                            new Vector3(0.35f, 0.13f, 0.25f),
                            new Vector3(0.28f, 0.08f, 0.28f),
                            Malzeme("Ketcap", "#c51d24"));
                        break;

                    case 9: // Hamur kızartması
                        FinalKurucu.Parca(PrimitiveType.Cylinder, "HamurTabagi", t,
                            Vector3.zero, new Vector3(1.2f, 0.04f, 1.2f), porselen);

                        for (int i = 0; i < 6; i++)
                        {
                            FinalKurucu.Parca(PrimitiveType.Sphere, "HamurKizartmasi", t,
                                new Vector3(Random.Range(-0.3f, 0.3f), 0.17f,
                                    Random.Range(-0.3f, 0.3f)),
                                new Vector3(0.32f, 0.15f, 0.28f),
                                Malzeme("HamurKizartma", "#d99a45"));
                        }
                        break;

                    case 10: // Ekmek dilimleri
                        FinalKurucu.Parca(PrimitiveType.Cylinder, "EkmekTabagi", t,
                            Vector3.zero, new Vector3(1.15f, 0.04f, 1.15f), porselen);

                        for (int i = 0; i < 5; i++)
                        {
                            FinalKurucu.Parca(PrimitiveType.Cube, "EkmekDilimi", t,
                                new Vector3(-0.3f + i * 0.14f, 0.14f, 0f),
                                new Vector3(0.32f, 0.13f, 0.55f),
                                Malzeme("EkmekRenk", "#c58b4d"),
                                new Vector3(0f, i * 8f, 0f));
                        }
                        break;

                    case 11: // Çay bardakları
                        for (int i = 0; i < 2; i++)
                        {
                            float x = i == 0 ? -0.3f : 0.3f;

                            FinalKurucu.Parca(PrimitiveType.Cylinder, "CayTabagi", t,
                                new Vector3(x, 0.03f, 0f),
                                new Vector3(0.42f, 0.025f, 0.42f), porselen);

                            FinalKurucu.Parca(PrimitiveType.Cylinder, "InceBelliCay", t,
                                new Vector3(x, 0.25f, 0f),
                                new Vector3(0.22f, 0.23f, 0.22f), cay);
                        }
                        break;

                    default: // serpme börek / ekmek sepeti + kaşar peynir küpleri
                        FinalKurucu.Parca(PrimitiveType.Cylinder, "Sepet", t, new Vector3(0, 0.14f, 0), new Vector3(1.1f, 0.28f, 1.1f), ahsap);
                        for (int i = 0; i < 4; i++)
                            FinalKurucu.Parca(PrimitiveType.Cube, "BorekDilimi", t, new Vector3(-0.22f + i * 0.15f, 0.28f, (i % 2) * 0.12f - 0.06f), new Vector3(0.24f, 0.14f, 0.36f), simitHamur, new Vector3(0f, i * 18f, 8f));
                        FinalKurucu.Parca(PrimitiveType.Cube, "KasarKup", t, new Vector3(0.35f, 0.12f, 0.28f), new Vector3(0.24f, 0.22f, 0.24f), yumurta);
                        break;
                }
            }

        // Bitiş: demlik ve çay tabağı
        Transform bitis = FinalKurucu.Grup("DemlikVeTabak", kok);
        bitis.position = new Vector3(0f, 0f, YolUzunlugu + 1.5f);
        FinalKurucu.Parca(PrimitiveType.Cylinder, "CayTabagi", bitis, new Vector3(0, 0.03f, -1.5f), new Vector3(2.4f, 0.045f, 2.4f), porselen);
        FinalKurucu.Parca(PrimitiveType.Cylinder, "TabakKenar", bitis, new Vector3(0, 0.075f, -1.5f), new Vector3(2.5f, 0.02f, 2.5f), sarkinti);
        FinalKurucu.Parca(PrimitiveType.Sphere, "Demlik", bitis, new Vector3(0, 1.55f, 2f), new Vector3(3.2f, 2.75f, 3.2f), porselen);
        FinalKurucu.Parca(PrimitiveType.Cylinder, "DemlikEmzik", bitis, new Vector3(-2.0f, 1.85f, 2f), new Vector3(0.32f, 0.85f, 0.32f), porselen, new Vector3(0, 0, 50));
        FinalKurucu.Parca(PrimitiveType.Sphere, "DemlikKapak", bitis, new Vector3(0, 3.0f, 2f), new Vector3(1.25f, 0.55f, 1.25f), porselen);
        FinalKurucu.Parca(PrimitiveType.Sphere, "Desen", bitis, new Vector3(0, 1.55f, 0.55f), new Vector3(0.85f, 0.85f, 0.05f), sarkinti);

        // Arka duvar ve pencere
        Transform pencere = FinalKurucu.Grup("Pencere", kok);
        pencere.position = new Vector3(0f, 0f, YolUzunlugu + 16f);
        FinalKurucu.Parca(PrimitiveType.Cube, "ArkaDuvar", pencere, new Vector3(0, wallTopY * 0.5f - 1.5f, 0.5f), new Vector3(wallSpan * 2f + 1f, wallTopY + 1.5f, 0.5f), duvar);
        FinalKurucu.Parca(PrimitiveType.Cube, "Cerceve", pencere, new Vector3(0, 4f, 0.2f), new Vector3(11f, 7f, 0.2f), rafAhsap);
        FinalKurucu.Parca(PrimitiveType.Cube, "Gok", pencere, new Vector3(0, 4f, 0.1f), new Vector3(10f, 6f, 0.1f), gok);
        FinalKurucu.Parca(PrimitiveType.Cube, "Kayit", pencere, new Vector3(0, 4f, 0f), new Vector3(0.3f, 6f, 0.1f), rafAhsap);
        FinalKurucu.Parca(PrimitiveType.Cube, "Kayit", pencere, new Vector3(0, 4f, 0f), new Vector3(10f, 0.3f, 0.1f), rafAhsap);
        foreach (int yon in new[] { -1, 1 })
        {
            FinalKurucu.Parca(PrimitiveType.Cube, "Perde", pencere, new Vector3(yon * 6.3f, 4f, -0.2f), new Vector3(2f, 7.5f, 0.15f), perde);
            FinalKurucu.Parca(PrimitiveType.Cylinder, "Saksi", pencere, new Vector3(yon * 3.5f, 1.2f, -0.6f), new Vector3(1.2f, 0.5f, 1.2f), saksi);
            FinalKurucu.Parca(PrimitiveType.Sphere, "Cicek", pencere, new Vector3(yon * 3.5f, 2.1f, -0.6f), new Vector3(1.6f, 1.2f, 1.6f), yesil);
        }

        Sabah();
    }

    private static void Sabah()
    {
        foreach (Light l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            if (l.type == LightType.Directional)
            {
                Undo.RecordObject(l, "Isik"); Undo.RecordObject(l.transform, "Isik");
                ColorUtility.TryParseHtmlString("#ffeac2", out Color c);
                l.color = c; l.intensity = 1.25f;
                l.transform.rotation = Quaternion.Euler(48f, -22f, 0f);
            }
        ColorUtility.TryParseHtmlString("#fbe9c6", out Color arka);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = arka;
        RenderSettings.fogStartDistance = 60f;
        RenderSettings.fogEndDistance = 230f;
        Camera k = Camera.main;
        if (k != null)
        {
            Undo.RecordObject(k, "Kamera");
            k.clearFlags = CameraClearFlags.SolidColor;
            k.backgroundColor = arka;
        }
    }

    // ================== Yardımcılar ==================

    private static void Engel(string ad, Vector3 boyut, Action<Transform> gorunum)
    {
        GameObject kok = new GameObject(ad);
        kok.AddComponent<BoxCollider>().size = boyut;
        kok.tag = "Engel";
        gorunum(FinalKurucu.Grup("Gorunum", kok.transform));
        Kaydet(kok);
    }

    private static void Kaydet(GameObject kok)
    {
        PrefabUtility.SaveAsPrefabAsset(kok, PrefabKlasoru + kok.name + ".prefab");
        Object.DestroyImmediate(kok);
    }

    private static void P(PrimitiveType tip, string ad, Transform ebeveyn, Vector3 konum, Vector3 olcek, Material m, Vector3 aci = default)
        => FinalKurucu.Parca(tip, ad, ebeveyn, konum, olcek, m, aci);

    private static Transform YeniGrup(string ad)
    {
        GameObject g = new GameObject(ad);
        Undo.RegisterCreatedObjectUndo(g, ad);
        return g.transform;
    }

    private static void Ayarla(Object hedef, string alan, float deger)
    {
        if (hedef == null) return;
        SerializedObject so = new SerializedObject(hedef);
        SerializedProperty p = so.FindProperty(alan);
        if (p == null) { Debug.LogWarning("Bolum4Kurucu: alan yok: " + alan); return; }
        if (p.propertyType == SerializedPropertyType.Integer) p.intValue = Mathf.RoundToInt(deger);
        else p.floatValue = deger;
        so.ApplyModifiedProperties();
    }

    private static void Klasor()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Materials")) AssetDatabase.CreateFolder("Assets", "Materials");
        if (!AssetDatabase.IsValidFolder(MalzemeKlasoru)) AssetDatabase.CreateFolder("Assets/Materials", "Bolum4");
    }

    private static Material Malzeme(string ad, string hex, float metal = 0f, float parlaklik = 0.15f)
    {
        Klasor();
        string yol = MalzemeKlasoru + "/" + ad + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(yol);
        if (m == null)
        {
            Shader s = Shader.Find("Universal Render Pipeline/Lit");
            m = new Material(s);
            AssetDatabase.CreateAsset(m, yol);
        }
        ColorUtility.TryParseHtmlString(hex, out Color c);
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
        m.SetFloat("_Metallic", metal);
        m.SetFloat("_Smoothness", parlaklik);
        EditorUtility.SetDirty(m);
        return m;
    }

    private static Material Isikli(string ad, string hex, float guc)
    {
        Material m = Malzeme(ad, hex);
        ColorUtility.TryParseHtmlString(hex, out Color c);
        m.EnableKeyword("_EMISSION");
        m.SetColor("_EmissionColor", c * guc);
        m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
        EditorUtility.SetDirty(m);
        return m;
    }

    private static Material KareliMalzeme(string ad, float enTekrar, float boyTekrar)
    {
        Klasor();
        string dokuYolu = MalzemeKlasoru + "/KareliYumusak.png";
        if (AssetDatabase.LoadAssetAtPath<Texture2D>(dokuYolu) == null)
        {
            ColorUtility.TryParseHtmlString("#e9a09a", out Color kirmizi);
            ColorUtility.TryParseHtmlString("#fbf3e6", out Color beyaz);
            const int N = 64;
            Texture2D t = new Texture2D(N, N, TextureFormat.RGBA32, false);
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                    t.SetPixel(x, y, ((x < N / 2) == (y < N / 2)) ? kirmizi : beyaz);
            t.Apply();
            File.WriteAllBytes(dokuYolu, t.EncodeToPNG());
            Object.DestroyImmediate(t);
            AssetDatabase.ImportAsset(dokuYolu);
            TextureImporter ti = (TextureImporter)AssetImporter.GetAtPath(dokuYolu);
            ti.filterMode = FilterMode.Trilinear;
            ti.anisoLevel = 8;
            ti.wrapMode = TextureWrapMode.Repeat;
            ti.mipmapEnabled = true;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.SaveAndReimport();
        }
        Texture2D doku = AssetDatabase.LoadAssetAtPath<Texture2D>(dokuYolu);
        Material m = Malzeme(ad, "#ffffff", 0f, 0.1f);
        m.SetTexture("_BaseMap", doku);
        m.SetTextureScale("_BaseMap", new Vector2(enTekrar, boyTekrar));
        EditorUtility.SetDirty(m);
        return m;
    }
}