using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;
using TMPro;

/// <summary>
/// 5. bölüm: GÜN TABAĞI (Nisa). Altın günü: dantel örtülü, sarma/kek/börek dolu gün masası. Menüler:
///  Caydirma > Bolum 5 > 1 Bolumu Hazirla           (level7'nin kopyası olan level5 sahnesinde: kediyi ve finali siler, ayarlar, çiçekli bardak)
///  Caydirma > Bolum 5 > 2 Prefablari Olustur        (Assets/Prefabs/Bolum5)
///  Caydirma > Bolum 5 > 3 Dekoru ve Yerlesimi Kur  (dantel örtü, ALTIN GÜNÜ süsü, teyzeler, gün yemekleri, engeller, çeyrek altınlar, gümüş tepsi)
/// Ortak scriptler: UzananEl.cs (çatallar) ve BalLekesi.cs (şerbet) 4. bölümle aynı.
/// </summary>
public static class Bolum5Kurucu
{
    private const string PrefabKlasoru = "Assets/Prefabs/Bolum5/";
    private const string MalzemeKlasoru = "Assets/Materials/Bolum5";
    private const float YolUzunlugu = 600f;

    // ------------------------------------------------------------------
    // YERLEŞİM: her satır "Z  Sol  Orta  Sag"   ("-" = boş)
    //  Kek       : kalıp kek, şeridi kapatır → kaç
    //  Sarma     : yaprak sarma tabağı → zıpla        Pogaca : poğaça sepeti → zıpla
    //  Borek     : İKİ şeritlik, alçak ve uzun börek tepsisi → zıpla. Sol sütun = sol+orta, Sag sütun = orta+sağ
    //  Catal     : masanın o yanından sarmaya uzanan çatal (Sol ya da Sag sütununa) → kay ya da kaç
    //  Serbet    : dökülmüş şerbet → yavaşlatır
    //  Kahkaha   : YENİLİK. "Ha-ha-ha!" balonu, 1 sn sonra sarsıntı: o anda havada ol! (hangi sütuna yazıldığı fark etmez)
    //  Altin / AltinHava / AltinAlt : ödül (çeyrek altın). 24 tane, en fazla 20'si toplanabilir.
    // ------------------------------------------------------------------
    private const string Yerlesim = @"
// --- A: Gün masasına giriş ---
30   -          Altin      -
55   Sarma      Altin      Sarma
80   Kek        Kek        Altin
95   -          Kahkaha    -
105  -          AltinHava  -
140  Catal      -          Altin
140  AltinAlt   -          -
165  Pogaca     Pogaca     Altin
165  AltinHava  -          -
190  -          Kek        Kek
190  Altin      -          -
// --- B: Kalabalık sofra ---
220  Catal      Altin      -
245  Serbet     -          Borek
245  -          AltinHava  -
270  -          Kahkaha    -
285  Altin      Altin      Sarma
310  -          -          Kek
310  Altin      -          -
335  Catal      -          Catal
335  -          Altin      -
360  Sarma      Pogaca     Sarma
360  -          AltinHava  -
// --- C: Tepsiye doğru ---
390  Kek        -          Serbet
390  -          -          Altin
410  -          Kahkaha    -
430  Borek      -          Altin
430  -          AltinHava  -
455  Catal      -          Catal
455  -          Altin      -
480  -          Kek        Kek
480  Altin      -          -
505  -          Kahkaha    -
525  Pogaca     Sarma      Pogaca
525  -          AltinHava  -
550  Catal      Altin      -
550  AltinAlt   -          -
";

    private static readonly Dictionary<string, (string prefab, float y)> Turler = new Dictionary<string, (string, float)>
    {
        { "Kek",       ("Kek",       1.1f) },
        { "Sarma",     ("Sarma",     0.35f) },
        { "Pogaca",    ("Pogaca",    0.45f) },
        { "Borek",     ("Borek",     0.2f) },
        { "Catal",     ("Catal",     2.0f) },
        { "Serbet",    ("Serbet",    0.02f) },
        { "Kahkaha",   ("Kahkaha",   0f) },
        { "Altin",     ("Altin",     1.0f) },
        { "AltinHava", ("Altin",     2.3f) },
        { "AltinAlt",  ("Altin",     0.5f) },
    };

    // ================== 1. Bölümü hazırla ==================

    [MenuItem("Caydirma/Bolum 5/1 Bolumu Hazirla")]
    private static void Hazirla()
    {
        GameObject player = GameObject.Find("Player");
        GameObject yonetici = GameObject.Find("BolumYoneticisi");
        if (player == null || yonetici == null)
        {
            EditorUtility.DisplayDialog("Bolum 5", "Player ve BolumYoneticisi bulunamadı. level7'nin kopyası olan level5 sahnesini aç.", "Tamam");
            return;
        }

        foreach (string ad in new[] { "Dekor", "Engeller", "Oduller", "Kedi", "AltinTepsi", "Damlalar", "Aromalar", "Bantlar" })
        {
            GameObject eski;
            while ((eski = GameObject.Find(ad)) != null) Undo.DestroyObjectImmediate(eski); // kopyaların hepsi
        }

        GameObject yol = GameObject.Find("Yol");
        if (yol != null)
        {
            Undo.RecordObject(yol.transform, "Yol");
            yol.transform.position = new Vector3(0f, -0.5f, YolUzunlugu / 2f);
            yol.transform.localScale = new Vector3(6f, 1f, YolUzunlugu + 20f);
        }
        GameObject varis = GameObject.Find("Varis");
        if (varis != null)
        {
            Undo.RecordObject(varis.transform, "Varis");
            varis.transform.position = new Vector3(0f, 1f, YolUzunlugu - 5f);
        }

        Ayarla(player.GetComponent<PlayerController>(), "ileriHiz", 17.6f);
        BolumYoneticisi by = yonetici.GetComponent<BolumYoneticisi>();
        Ayarla(by, "bolumNumarasi", 5);
        Ayarla(by, "bolumSuresi", 50f);
        Ayarla(by, "ikiYildizIcinOdul", 11);
        Ayarla(by, "ucYildizIcinOdul", 18);

        // Karakter: çiçekli tabağının üstünde kayan bardak (Bicim = CicekliBardak)
        Transform gorsel = player.transform.Find("Gorsel");
        Transform bardak = gorsel != null ? gorsel.Find("Bardak") : null;
        KarakterBicimi kb = player.GetComponent<KarakterBicimi>();
        if (gorsel == null || bardak == null || kb == null)
        {
            Debug.LogWarning("Bolum5Kurucu: Player > Gorsel > Bardak bulunamadı. Sahne level7'nin kopyası mı?");
        }
        else
        {
            Transform eski = gorsel.Find("CicekliBardak");
            if (eski != null) Undo.DestroyObjectImmediate(eski.gameObject);
            GameObject cicekli = Object.Instantiate(bardak.gameObject, gorsel);
            Undo.RegisterCreatedObjectUndo(cicekli, "Cicekli bardak");
            cicekli.name = "CicekliBardak";
            cicekli.SetActive(true);
            DonusumKurucu.CicekliTabak(cicekli.transform, false);
            Undo.RecordObject(bardak.gameObject, "Gizle");
            bardak.gameObject.SetActive(false);

            SerializedObject so = new SerializedObject(kb);
            SerializedProperty liste = so.FindProperty("modeller");
            int hedef = (int)Bicim.CicekliBardak, indeks = -1;
            for (int i = 0; i < liste.arraySize; i++)
                if (liste.GetArrayElementAtIndex(i).FindPropertyRelative("bicim").enumValueIndex == hedef) indeks = i;
            if (indeks < 0) { liste.arraySize++; indeks = liste.arraySize - 1; }
            SerializedProperty k = liste.GetArrayElementAtIndex(indeks);
            k.FindPropertyRelative("bicim").enumValueIndex = hedef;
            k.FindPropertyRelative("model").objectReferenceValue = cicekli;
            k.FindPropertyRelative("carpmaYazisi").stringValue = "Devrildin!";
            so.FindProperty("baslangicBicimi").enumValueIndex = hedef;
            so.ApplyModifiedProperties();
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("Bolum5Kurucu: 5. bölüm hazır (yol 600, hız 17.6, süre 50). Şimdi 3 numaralı menü.");
    }

    // ================== 2. Prefablar ==================

    [MenuItem("Caydirma/Bolum 5/2 Prefablari Olustur")]
    private static void Prefablar()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs")) AssetDatabase.CreateFolder("Assets", "Prefabs");
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs/Bolum5")) AssetDatabase.CreateFolder("Assets/Prefabs", "Bolum5");

        Material krema = Malzeme("PastaKrema", "#fbe7ee", 0f, 0.5f);
        Material pembe = Malzeme("PastaPembe", "#f7c6d6", 0f, 0.5f);
        Material beyaz = Malzeme("PastaBeyaz", "#ffffff", 0f, 0.5f);
        Material kiraz = Malzeme("Kiraz", "#d32f2f", 0f, 0.9f);
        Material kristal = FinalKurucu.Saydam("Kristal", "#cfe9f7", 0.45f);
        Material gumus = Malzeme("Gumus5", "#c9ccd1", 1f, 0.85f);
        Material borek = Malzeme("Borek", "#d99a4e", 0f, 0.4f);
        Material borekCizgi = Malzeme("BorekCizgi", "#a8692e");
        Material dantel = Malzeme("Dantel", "#fbf6ec", 0f, 0.3f);
        Material tahta = Malzeme("SpatulaSap", "#6b3f22");
        Material ten = Malzeme("Ten5", "#f1c9a5");
        Material kazak = Malzeme("TeyzeKazak", "#7b4fa0");
        Material bilezik = Malzeme("Bilezik", "#f2c230", 1f, 0.8f);
        Material serbet = Isikli("Serbet", "#e8a13a", 0.3f);
        Material altin = Isikli("CeyrekAltin", "#f2c230", 0.35f);
        altin.SetFloat("_Metallic", 1f); altin.SetFloat("_Smoothness", 0.85f);
        Material golge = FinalKurucu.Saydam("CatalGolgesi", "#000000", 0.35f);
        Material[] seker = { Malzeme("Bonbon1", "#e91e63"), Malzeme("Bonbon2", "#ffeb3b"), Malzeme("Bonbon3", "#4caf50"), Malzeme("Bonbon4", "#03a9f4") };

        Material kek = Malzeme("Kek", "#b8742e", 0f, 0.35f);
        Material kekKoyu = Malzeme("KekKoyu", "#8f5520", 0f, 0.35f);
        Material sos = Malzeme("KekSos", "#fffaf0", 0f, 0.6f);
        Material sarma = Malzeme("Sarma", "#5b6e2a", 0f, 0.55f);
        Material sarmaDamar = Malzeme("SarmaDamar", "#7d9140", 0f, 0.55f);
        Material limon = Malzeme("Limon", "#ffe14d", 0f, 0.6f);
        Material sepet = Malzeme("Sepet", "#c08a4a", 0f, 0.3f);
        Material pogacaM = Malzeme("Pogaca", "#e7a94a", 0f, 0.45f);
        Material susam = Malzeme("Susam5", "#3a2a1a");

        // Kek: kalıp kek, kek standının üstünde. Şeridi kapatır, kaç
        Engel("Kek", new Vector3(1.7f, 2.2f, 1.7f), g =>
        {
            P(PrimitiveType.Cylinder, "StandAyak", g, new Vector3(0, -0.95f, 0), new Vector3(0.25f, 0.15f, 0.25f), gumus);
            P(PrimitiveType.Cylinder, "Stand", g, new Vector3(0, -0.78f, 0), new Vector3(1.8f, 0.03f, 1.8f), gumus);
            P(PrimitiveType.Cylinder, "Kek", g, new Vector3(0, -0.15f, 0), new Vector3(1.5f, 0.6f, 1.5f), kek);
            for (int i = 0; i < 12; i++) // kalıp olukları
            {
                float a = i / 12f * Mathf.PI * 2f;
                P(PrimitiveType.Cube, "Oluk", g, new Vector3(Mathf.Cos(a) * 0.74f, -0.15f, Mathf.Sin(a) * 0.74f), new Vector3(0.08f, 1.2f, 0.08f), kekKoyu, new Vector3(0, -a * Mathf.Rad2Deg, 0));
                P(PrimitiveType.Capsule, "Sos", g, new Vector3(Mathf.Cos(a) * 0.72f, 0.3f, Mathf.Sin(a) * 0.72f), new Vector3(0.18f, 0.25f, 0.18f), sos);
            }
            P(PrimitiveType.Cylinder, "SosUst", g, new Vector3(0, 0.47f, 0), new Vector3(1.45f, 0.03f, 1.45f), sos);
            P(PrimitiveType.Cylinder, "Delik", g, new Vector3(0, 0.5f, 0), new Vector3(0.35f, 0.02f, 0.35f), kekKoyu);
            for (int i = 0; i < 9; i++)
            {
                float a = i / 9f * Mathf.PI * 2f;
                P(PrimitiveType.Sphere, "Findik", g, new Vector3(Mathf.Cos(a) * 0.45f, 0.53f, Mathf.Sin(a) * 0.45f), Vector3.one * 0.12f, kekKoyu);
            }
        });

        // Sarma tabağı: yaprak sarmalar piramit gibi dizili, limon dilimi. Zıpla
        Engel("Sarma", new Vector3(1.6f, 0.7f, 1.3f), g =>
        {
            P(PrimitiveType.Cylinder, "Tabak", g, new Vector3(0, -0.32f, 0), new Vector3(1.6f, 0.03f, 1.3f), Malzeme("Porselen5", "#ffffff", 0f, 0.7f));
            P(PrimitiveType.Cylinder, "TabakKenar", g, new Vector3(0, -0.3f, 0), new Vector3(1.65f, 0.01f, 1.35f), Malzeme("PorselenMavi", "#3a62a8"));
            int n = 0;
            for (int kat = 0; kat < 3; kat++)
                for (int i = 0; i < 4 - kat; i++)
                    for (int sira = 0; sira < 2; sira++)
                    {
                        float x = (i - (3 - kat) / 2f) * 0.3f;
                        Vector3 yer = new Vector3(x, -0.2f + kat * 0.17f, -0.2f + sira * 0.4f - kat * 0.05f);
                        P(PrimitiveType.Capsule, "Sarma", g, yer, new Vector3(0.17f, 0.17f, 0.17f), sarma, new Vector3(90, 0, 0));
                        if ((n++ % 2) == 0) P(PrimitiveType.Cube, "Damar", g, yer + new Vector3(0, 0.08f, 0), new Vector3(0.02f, 0.01f, 0.3f), sarmaDamar);
                    }
            P(PrimitiveType.Sphere, "Limon", g, new Vector3(0.65f, -0.22f, 0.3f), new Vector3(0.3f, 0.12f, 0.15f), limon);
        });

        // Poğaça sepeti: zıpla
        Engel("Pogaca", new Vector3(1.4f, 0.9f, 1.1f), g =>
        {
            P(PrimitiveType.Cylinder, "Sepet", g, new Vector3(0, -0.25f, 0), new Vector3(1.3f, 0.2f, 1.0f), sepet);
            for (int i = 0; i < 6; i++)
            {
                float a = i / 6f * Mathf.PI * 2f;
                P(PrimitiveType.Sphere, "Pogaca", g, new Vector3(Mathf.Cos(a) * 0.38f, 0.05f, Mathf.Sin(a) * 0.28f), new Vector3(0.4f, 0.28f, 0.34f), pogacaM);
            }
            P(PrimitiveType.Sphere, "Pogaca", g, new Vector3(0, 0.25f, 0), new Vector3(0.42f, 0.3f, 0.36f), pogacaM);
            for (int i = 0; i < 10; i++)
                P(PrimitiveType.Sphere, "Susam", g, new Vector3(Random.Range(-0.4f, 0.4f), 0.33f, Random.Range(-0.25f, 0.25f)), new Vector3(0.04f, 0.02f, 0.03f), susam);
        });

        // Börek tepsisi: İKİ şerit genişliğinde, alçak ve uzun, kare kesilmiş. Zıpla
        Engel("Borek", new Vector3(3.8f, 0.4f, 2.6f), g =>
        {
            P(PrimitiveType.Cube, "Tepsi", g, new Vector3(0, -0.15f, 0), new Vector3(3.9f, 0.1f, 2.7f), gumus);
            P(PrimitiveType.Cube, "Borek", g, new Vector3(0, 0f, 0), new Vector3(3.7f, 0.25f, 2.5f), borek);
            for (int i = 1; i < 6; i++)
                P(PrimitiveType.Cube, "DilimX", g, new Vector3(-1.85f + i * 3.7f / 6f, 0.13f, 0), new Vector3(0.04f, 0.02f, 2.5f), borekCizgi);
            for (int i = 1; i < 4; i++)
                P(PrimitiveType.Cube, "DilimZ", g, new Vector3(0, 0.13f, -1.25f + i * 2.5f / 4f), new Vector3(3.7f, 0.02f, 0.04f), borekCizgi);
            for (int i = 0; i < 40; i++)
                P(PrimitiveType.Sphere, "Corekotu", g, new Vector3(Random.Range(-1.8f, 1.8f), 0.13f, Random.Range(-1.2f, 1.2f)), new Vector3(0.05f, 0.02f, 0.03f), susam);
        });

        // Uzanan tatlı çatalı (bilezikli el): UzananEl ile çalışır
        {
            GameObject kok = new GameObject("Catal");
            Transform el = FinalKurucu.Grup("El", kok.transform);
            el.localPosition = new Vector3(3.2f, 0f, 0f);
            P(PrimitiveType.Cylinder, "Kol", el, new Vector3(-0.9f, 0, 0), new Vector3(0.4f, 0.9f, 0.4f), kazak, new Vector3(0, 0, 90));
            P(PrimitiveType.Cylinder, "Bilezik", el, new Vector3(-1.85f, 0, 0), new Vector3(0.42f, 0.05f, 0.42f), bilezik, new Vector3(0, 0, 90));
            P(PrimitiveType.Sphere, "El", el, new Vector3(-2.05f, 0, 0), new Vector3(0.4f, 0.3f, 0.45f), ten);
            P(PrimitiveType.Cube, "CatalSap", el, new Vector3(-2.75f, 0, 0), new Vector3(1.1f, 0.06f, 0.1f), gumus);
            for (int i = 0; i < 3; i++)
                P(PrimitiveType.Cube, "Dis", el, new Vector3(-3.45f, 0, -0.1f + i * 0.1f), new Vector3(0.35f, 0.04f, 0.03f), gumus);
            P(PrimitiveType.Capsule, "CataldakiSarma", el, new Vector3(-3.45f, 0.05f, 0f), new Vector3(0.17f, 0.2f, 0.17f), sarma, new Vector3(0, 0, 90));
            el.gameObject.tag = "Engel";
            BoxCollider bc = el.gameObject.AddComponent<BoxCollider>();
            bc.isTrigger = true; bc.center = new Vector3(-1.8f, 0, 0); bc.size = new Vector3(3.6f, 0.5f, 0.5f);
            Rigidbody rb = el.gameObject.AddComponent<Rigidbody>(); rb.isKinematic = true; rb.useGravity = false;

            const float hedefX = 1.2f; // yalnız kenardaki şeridin üstüne uzanır
            float uc = hedefX - 3.6f, kenar = -0.1f;
            GameObject gl = GameObject.CreatePrimitive(PrimitiveType.Cube);
            gl.name = "Golge";
            gl.transform.SetParent(kok.transform, false);
            gl.transform.localPosition = new Vector3((uc + kenar) / 2f, -1.98f, 0f);
            gl.transform.localScale = new Vector3(kenar - uc, 0.01f, 0.6f);
            Object.DestroyImmediate(gl.GetComponent<Collider>());
            gl.GetComponent<MeshRenderer>().sharedMaterial = golge;

            UzananEl ue = kok.AddComponent<UzananEl>();
            SerializedObject so = new SerializedObject(ue);
            so.FindProperty("el").objectReferenceValue = el;
            so.FindProperty("golge").objectReferenceValue = gl.GetComponent<MeshRenderer>();
            so.FindProperty("hedefX").floatValue = hedefX;
            so.ApplyModifiedPropertiesWithoutUndo();
            Kaydet(kok);
        }

        // Dökülmüş şerbet: yavaşlatır (BalLekesi ile çalışır)
        {
            GameObject s = new GameObject("Serbet");
            Transform g = FinalKurucu.Grup("Gorunum", s.transform);
            P(PrimitiveType.Cylinder, "Leke", g, Vector3.zero, new Vector3(1.6f, 0.01f, 4.5f), serbet);
            P(PrimitiveType.Cylinder, "Leke2", g, new Vector3(-0.4f, 0.005f, -1.5f), new Vector3(0.9f, 0.01f, 1.4f), serbet);
            s.AddComponent<BalLekesi>();
            Kaydet(s);
        }

        // Kahkaha işareti (görünmez)
        {
            GameObject k = new GameObject("Kahkaha");
            k.AddComponent<KahkahaSarsintisi>();
            Kaydet(k);
        }

        // Ödül: çeyrek altın
        {
            GameObject a = new GameObject("Altin");
            BoxCollider bc = a.AddComponent<BoxCollider>();
            bc.size = new Vector3(0.8f, 0.8f, 0.3f); bc.isTrigger = true;
            a.AddComponent<Odul>();
            Transform g = FinalKurucu.Grup("Gorunum", a.transform);
            P(PrimitiveType.Cylinder, "Para", g, Vector3.zero, new Vector3(0.6f, 0.04f, 0.6f), altin, new Vector3(90, 0, 0));
            P(PrimitiveType.Cylinder, "Kabartma", g, new Vector3(0, 0, -0.045f), new Vector3(0.4f, 0.01f, 0.4f), altin, new Vector3(90, 0, 0));
            P(PrimitiveType.Cube, "Yildiz", g, new Vector3(0, 0, -0.055f), new Vector3(0.18f, 0.18f, 0.01f), Isikli("AltinParilti", "#fff6b8", 1f), new Vector3(0, 0, 45));
            Kaydet(a);
        }

        AssetDatabase.SaveAssets();
        Debug.Log("Bolum5Kurucu: prefablar " + PrefabKlasoru + " içinde.");
    }

    // ================== 3. Dekor ve yerleşim ==================

    [MenuItem("Caydirma/Bolum 5/3 Dekoru ve Yerlesimi Kur")]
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
                if (!Turler.TryGetValue(tur, out var bilgi)) { Debug.LogWarning("Bolum5Kurucu: bilinmeyen ad " + tur); continue; }
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabKlasoru + bilgi.prefab + ".prefab");
                if (prefab == null) { Debug.LogWarning("Bolum5Kurucu: prefab yok: " + bilgi.prefab); continue; }

                bool odulMu = bilgi.prefab == "Altin";
                GameObject o = (GameObject)PrefabUtility.InstantiatePrefab(prefab, odulMu ? oduller : engeller);
                o.name = tur + "_Z" + z;
                Vector3 yer = new Vector3(seritX[s], bilgi.y, z);

                if (tur == "Borek") yer.x = s == 0 ? -1f : s == 2 ? 1f : 0f; // iki şeridin ortasına
                if (tur == "Kahkaha") yer.x = 0f;
                if (tur == "Catal")
                {
                    bool sol = s == 0;
                    yer.x = sol ? -3.2f : 3.2f;
                    o.transform.rotation = Quaternion.Euler(0f, sol ? 180f : 0f, 0f);
                }
                o.transform.position = yer;
                if (odulMu) odul++; else engel++;
            }
        }

        Salon(YeniGrup("Dekor"));

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
        Debug.Log($"Bolum5Kurucu: {engel} engel, {odul} çeyrek altın ve salon dekoru kuruldu.");
    }

    private static void Salon(Transform kok)
    {
        Random.InitState(55);
        float L = YolUzunlugu + 20f, zm = YolUzunlugu / 2f;

        Material dantelYol = DantelMalzeme("DantelOrtu", 3f, L / 2f);
        Material dantelYan = DantelMalzeme("DantelOrtuYan", 2f, L / 2f);
        GameObject yol = GameObject.Find("Yol");
        if (yol != null)
        {
            MeshRenderer r = yol.GetComponent<MeshRenderer>();
            Undo.RecordObject(r, "Yol malzemesi");
            r.sharedMaterial = dantelYol;
        }

        Material sacak = Malzeme("DantelSacak", "#f7f1e6");
        Material hali = Malzeme("Hali", "#9c2f2f");
        Material haliKenar = Malzeme("HaliKenar", "#e0b04a");
        Material duvar = Malzeme("DuvarKagidi", "#e9c9a0");
        Material duvarCizgi = Malzeme("DuvarKagidiCizgi", "#dcb488");
        Material sandalyeAhsap = Malzeme("SandalyeAhsap", "#7a4a26", 0f, 0.4f);
        Material minder = Malzeme("SandalyeMinder", "#a3414e", 0f, 0.3f);
        Material lambri = Malzeme("Lambri", "#8a5a34", 0f, 0.35f);
        Material lambriKoyu = Malzeme("LambriKoyu", "#6b4123", 0f, 0.35f);
        Material pencereCam = Isikli("PencereGok5", "#bfe6ff", 0.9f);
        Material kasa = Malzeme("PencereKasa", "#fbf8f2", 0f, 0.4f);
        Material perde = Malzeme("Perde5", "#e8b4b8", 0f, 0.2f);
        Material saksi = Malzeme("Saksi5", "#c0623a");
        Material yaprak = Malzeme("SaksiYaprak", "#4f9a35");
        Material cicek = Malzeme("SaksiCicek", "#e91e63");
        Material cerceve = Malzeme("Cerceve", "#b8860b", 0.6f, 0.6f);
        Material resim = Malzeme("Resim", "#7fb7a8");
        Material koyuMetal = Malzeme("SaatIbre", "#222222");
        Material porselen = Malzeme("Porselen5", "#ffffff", 0f, 0.7f);
        Material mavi = Malzeme("PorselenMavi", "#3a62a8");
        Material kristal = FinalKurucu.Saydam("Kristal", "#cfe9f7", 0.45f);
        Material kurabiye = Malzeme("Kurabiye", "#e8c07a");
        Material cay = Malzeme("MasaCay5", "#9a2208", 0f, 0.9f);
        Material gumus = Malzeme("Gumus5", "#c9ccd1", 1f, 0.85f);
        Material ahsap = Malzeme("Bufe", "#6b3f22", 0f, 0.4f);
        Material cam = FinalKurucu.Saydam("BufeCam", "#cfe6ee", 0.35f);
        Material avize = Malzeme("Avize", "#d4a017", 1f, 0.8f);
        Material ampul = Isikli("AvizeAmpul", "#fff3c8", 2f);

        // Yan sehpa yüzeyleri (dantel) ve sarkan sacak
        foreach (int yon in new[] { -1, 1 })
        {
            GameObject yan = GameObject.CreatePrimitive(PrimitiveType.Cube);
            yan.name = "YanSehpa";
            yan.transform.SetParent(kok, false);
            yan.transform.position = new Vector3(yon * 4.5f, -0.5f, zm);
            yan.transform.localScale = new Vector3(3f, 1f, L);
            Object.DestroyImmediate(yan.GetComponent<Collider>());
            yan.GetComponent<MeshRenderer>().sharedMaterial = dantelYan;
            FinalKurucu.Parca(PrimitiveType.Cube, "Sacak", kok, new Vector3(yon * 6.02f, -0.7f, zm), new Vector3(0.04f, 1.4f, L), sacak);
            // Duvar kağıdı ve çizgileri
            FinalKurucu.Parca(PrimitiveType.Cube, "Duvar", kok, new Vector3(yon * 16f, 3f, zm), new Vector3(0.5f, 14f, L + 40f), duvar);
            for (float z = 0f; z < L; z += 4f)
                FinalKurucu.Parca(PrimitiveType.Cube, "DuvarCizgi", kok, new Vector3(yon * 15.7f, 3f, z), new Vector3(0.05f, 14f, 0.3f), duvarCizgi);
            // Masanın etrafında sandalyeler (boş, misafirler kalkmış gibi)
            for (float z = 6f; z < L - 10f; z += 7f)
            {
                Transform s = FinalKurucu.Grup("Sandalye", kok);
                s.position = new Vector3(yon * 7f, -3f, z);
                s.rotation = Quaternion.Euler(0f, yon > 0 ? -90f : 90f, 0f); // masaya dönük
                FinalKurucu.Parca(PrimitiveType.Cube, "Oturak", s, new Vector3(0, 1.75f, 0), new Vector3(1.6f, 0.18f, 1.5f), sandalyeAhsap);
                FinalKurucu.Parca(PrimitiveType.Cube, "Minder", s, new Vector3(0, 1.88f, 0), new Vector3(1.45f, 0.1f, 1.35f), minder);
                foreach (float lx in new[] { -0.7f, 0.7f })
                    foreach (float lz in new[] { -0.6f, 0.6f })
                        FinalKurucu.Parca(PrimitiveType.Cube, "Ayak", s, new Vector3(lx, 0.85f, lz), new Vector3(0.14f, 1.7f, 0.14f), sandalyeAhsap);
                // sırt: masadan uzak tarafta (-z yerel), iki dikme + oymalı çubuklar
                foreach (float lx in new[] { -0.7f, 0.7f })
                    FinalKurucu.Parca(PrimitiveType.Cube, "SirtDikme", s, new Vector3(lx, 3.0f, -0.65f), new Vector3(0.14f, 2.3f, 0.14f), sandalyeAhsap);
                FinalKurucu.Parca(PrimitiveType.Cube, "SirtUst", s, new Vector3(0, 4.05f, -0.65f), new Vector3(1.55f, 0.3f, 0.14f), sandalyeAhsap);
                for (int c = -1; c <= 1; c++)
                    FinalKurucu.Parca(PrimitiveType.Cube, "SirtCubuk", s, new Vector3(c * 0.35f, 3.0f, -0.65f), new Vector3(0.09f, 1.8f, 0.09f), sandalyeAhsap);
            }

            // Ev duvarı: alt kısım ahşap lambri, pencereler + perdeler, tablolar, saat, raf, saksılar
            FinalKurucu.Parca(PrimitiveType.Cube, "Lambri", kok, new Vector3(yon * 15.65f, -1.2f, zm), new Vector3(0.2f, 3.6f, L + 40f), lambri);
            FinalKurucu.Parca(PrimitiveType.Cube, "LambriUst", kok, new Vector3(yon * 15.5f, 0.65f, zm), new Vector3(0.25f, 0.15f, L + 40f), lambriKoyu);
            for (float z = 15f; z < L; z += 30f)
            {
                // pencere: gökyüzü camı, beyaz kasa, iki yanda perde
                FinalKurucu.Parca(PrimitiveType.Cube, "PencereCam", kok, new Vector3(yon * 15.6f, 4.5f, z), new Vector3(0.1f, 4f, 5f), pencereCam);
                FinalKurucu.Parca(PrimitiveType.Cube, "KasaUst", kok, new Vector3(yon * 15.5f, 6.55f, z), new Vector3(0.2f, 0.2f, 5.4f), kasa);
                FinalKurucu.Parca(PrimitiveType.Cube, "KasaAlt", kok, new Vector3(yon * 15.5f, 2.45f, z), new Vector3(0.35f, 0.2f, 5.6f), kasa);
                FinalKurucu.Parca(PrimitiveType.Cube, "KasaOrta", kok, new Vector3(yon * 15.5f, 4.5f, z), new Vector3(0.2f, 4f, 0.15f), kasa);
                FinalKurucu.Parca(PrimitiveType.Cube, "KasaYatay", kok, new Vector3(yon * 15.5f, 4.5f, z), new Vector3(0.2f, 0.12f, 5f), kasa);
                foreach (float pz in new[] { -3f, 3f })
                    FinalKurucu.Parca(PrimitiveType.Cube, "Perde", kok, new Vector3(yon * 15.3f, 4.2f, z + pz), new Vector3(0.15f, 5.2f, 1.4f), perde);
                FinalKurucu.Parca(PrimitiveType.Cylinder, "PerdeCubuk", kok, new Vector3(yon * 15.3f, 6.9f, z), new Vector3(0.12f, 4.2f, 0.12f), kasa, new Vector3(90, 0, 0));
                // pencere önünde saksı çiçeği
                FinalKurucu.Parca(PrimitiveType.Cylinder, "Saksi", kok, new Vector3(yon * 15.2f, 2.85f, z + 1.2f), new Vector3(0.6f, 0.3f, 0.6f), saksi);
                FinalKurucu.Parca(PrimitiveType.Sphere, "Cicek", kok, new Vector3(yon * 15.2f, 3.4f, z + 1.2f), new Vector3(0.8f, 0.6f, 0.8f), yaprak);
                FinalKurucu.Parca(PrimitiveType.Sphere, "CicekRenk", kok, new Vector3(yon * 15.0f, 3.6f, z + 1.1f), Vector3.one * 0.25f, cicek);

                // pencereler arasında: tablo ya da saat ya da tabak rafı
                float az = z + 15f;
                switch (Mathf.RoundToInt(az / 30f) % 3)
                {
                    case 0: // çerçeveli tablo
                        FinalKurucu.Parca(PrimitiveType.Cube, "Cerceve", kok, new Vector3(yon * 15.55f, 4.5f, az), new Vector3(0.12f, 2.6f, 3.4f), cerceve);
                        FinalKurucu.Parca(PrimitiveType.Cube, "Resim", kok, new Vector3(yon * 15.48f, 4.5f, az), new Vector3(0.05f, 2.1f, 2.9f), resim);
                        FinalKurucu.Parca(PrimitiveType.Sphere, "ResimGunes", kok, new Vector3(yon * 15.44f, 5.0f, az + 0.8f), new Vector3(0.05f, 0.5f, 0.5f), cicek);
                        break;
                    case 1: // duvar saati
                        FinalKurucu.Parca(PrimitiveType.Cylinder, "SaatKasa", kok, new Vector3(yon * 15.5f, 5f, az), new Vector3(1.8f, 0.1f, 1.8f), cerceve, new Vector3(0, 0, 90));
                        FinalKurucu.Parca(PrimitiveType.Cylinder, "SaatYuz", kok, new Vector3(yon * 15.42f, 5f, az), new Vector3(1.5f, 0.05f, 1.5f), porselen, new Vector3(0, 0, 90));
                        FinalKurucu.Parca(PrimitiveType.Cube, "Akrep", kok, new Vector3(yon * 15.37f, 5.25f, az), new Vector3(0.03f, 0.5f, 0.06f), koyuMetal);
                        FinalKurucu.Parca(PrimitiveType.Cube, "Yelkovan", kok, new Vector3(yon * 15.37f, 5f, az + 0.3f), new Vector3(0.03f, 0.06f, 0.6f), koyuMetal);
                        break;
                    default: // duvar rafı ve süs tabakları
                        FinalKurucu.Parca(PrimitiveType.Cube, "Raf", kok, new Vector3(yon * 15.3f, 4f, az), new Vector3(0.6f, 0.12f, 3.5f), lambriKoyu);
                        for (int k = -1; k <= 1; k++)
                        {
                            FinalKurucu.Parca(PrimitiveType.Cylinder, "SusTabak", kok, new Vector3(yon * 15.45f, 4.6f, az + k * 1.1f), new Vector3(0.9f, 0.03f, 0.9f), porselen, new Vector3(0, 0, 80 * yon));
                            FinalKurucu.Parca(PrimitiveType.Cylinder, "SusTabakDesen", kok, new Vector3(yon * 15.43f, 4.6f, az + k * 1.1f), new Vector3(0.6f, 0.035f, 0.6f), mavi, new Vector3(0, 0, 80 * yon));
                        }
                        break;
                }
                // duvar aplik lambası
                FinalKurucu.Parca(PrimitiveType.Sphere, "Aplik", kok, new Vector3(yon * 15.3f, 6.3f, az - 3f), new Vector3(0.5f, 0.6f, 0.5f), ampul);
            }
        }
        FinalKurucu.Parca(PrimitiveType.Cube, "Hali", kok, new Vector3(0, -3f, zm), new Vector3(34f, 0.2f, L + 40f), hali);
        for (float z = 10f; z < L; z += 30f)
            FinalKurucu.Parca(PrimitiveType.Cube, "HaliDesen", kok, new Vector3(0, -2.88f, z), new Vector3(30f, 0.05f, 0.6f), haliKenar);

        // Sehpanın iki yanında ikramlıklar
        for (float z = 8f; z < YolUzunlugu - 10f; z += Random.Range(5f, 8f))
            foreach (int yon in new[] { -1, 1 })
            {
                Transform t = FinalKurucu.Grup("Ikram", kok);
                t.position = new Vector3(yon * Random.Range(3.7f, 5.4f), 0f, z + Random.Range(-1.5f, 1.5f));
                switch (Random.Range(0, 6))
                {
                    case 0: // kurabiye tabağı
                        FinalKurucu.Parca(PrimitiveType.Cylinder, "Tabak", t, new Vector3(0, 0.03f, 0), new Vector3(1.2f, 0.03f, 1.2f), porselen);
                        FinalKurucu.Parca(PrimitiveType.Cylinder, "Kenar", t, new Vector3(0, 0.05f, 0), new Vector3(1.25f, 0.01f, 1.25f), mavi);
                        for (int i = 0; i < 6; i++)
                            FinalKurucu.Parca(PrimitiveType.Cylinder, "Kurabiye", t, new Vector3(Random.Range(-0.35f, 0.35f), 0.1f + i * 0.02f, Random.Range(-0.35f, 0.35f)), new Vector3(0.3f, 0.04f, 0.3f), kurabiye);
                        break;
                    case 1: // yaprak sarma tabağı
                        FinalKurucu.Parca(PrimitiveType.Cylinder, "Tabak", t, new Vector3(0, 0.03f, 0), new Vector3(1.2f, 0.03f, 1.2f), porselen);
                        FinalKurucu.Parca(PrimitiveType.Cylinder, "Kenar", t, new Vector3(0, 0.05f, 0), new Vector3(1.25f, 0.01f, 1.25f), mavi);
                        for (int i = 0; i < 7; i++)
                            FinalKurucu.Parca(PrimitiveType.Capsule, "Sarma", t, new Vector3(-0.35f + (i % 4) * 0.23f, 0.12f + (i / 4) * 0.12f, -0.12f + (i / 4) * 0.12f), new Vector3(0.13f, 0.14f, 0.13f), Malzeme("Sarma", "#5b6e2a", 0f, 0.55f), new Vector3(90, 0, 0));
                        break;
                    case 4: // mercimek köftesi + marul
                        FinalKurucu.Parca(PrimitiveType.Cylinder, "Tabak", t, new Vector3(0, 0.03f, 0), new Vector3(1.2f, 0.03f, 1.2f), porselen);
                        FinalKurucu.Parca(PrimitiveType.Cylinder, "Marul", t, new Vector3(0, 0.06f, 0), new Vector3(0.9f, 0.01f, 0.9f), Malzeme("Marul", "#6fbf4a"));
                        for (int i = 0; i < 6; i++)
                            FinalKurucu.Parca(PrimitiveType.Capsule, "Kofte", t, new Vector3(Mathf.Cos(i) * 0.3f, 0.12f, Mathf.Sin(i) * 0.3f), new Vector3(0.14f, 0.1f, 0.14f), Malzeme("Kofte", "#e0803a"), new Vector3(90, i * 30f, 0));
                        break;
                    case 5: // kalıp kek dilimleri
                        FinalKurucu.Parca(PrimitiveType.Cylinder, "Tabak", t, new Vector3(0, 0.03f, 0), new Vector3(1.2f, 0.03f, 1.2f), porselen);
                        for (int i = 0; i < 3; i++)
                            FinalKurucu.Parca(PrimitiveType.Cube, "KekDilimi", t, new Vector3(-0.3f + i * 0.3f, 0.18f, 0), new Vector3(0.2f, 0.3f, 0.45f), Malzeme("Kek", "#b8742e", 0f, 0.35f), new Vector3(0, 10f, -12f));
                        break;
                    case 2: // misafir çay bardağı
                        FinalKurucu.Parca(PrimitiveType.Cylinder, "Tabak", t, new Vector3(0, 0.02f, 0), new Vector3(0.6f, 0.02f, 0.6f), porselen);
                        FinalKurucu.Parca(PrimitiveType.Cylinder, "Cay", t, new Vector3(0, 0.25f, 0), new Vector3(0.25f, 0.22f, 0.25f), cay);
                        break;
                    default: // börek dilimleri
                        FinalKurucu.Parca(PrimitiveType.Cylinder, "Tabak", t, new Vector3(0, 0.03f, 0), new Vector3(1.2f, 0.03f, 1.2f), porselen);
                        FinalKurucu.Parca(PrimitiveType.Cube, "Borek", t, new Vector3(0, 0.12f, 0), new Vector3(0.7f, 0.18f, 0.5f), Malzeme("Borek", "#d99a4e", 0f, 0.4f));
                        break;
                }
            }

        // ALTIN GÜNÜ bayrak süsü: yolun üstünde, aralıklarla
        Material[] bayrak = { Malzeme("Bayrak1", "#e91e63"), Malzeme("Bayrak2", "#f2c230"), Malzeme("Bayrak3", "#7b4fa0"), Malzeme("Bayrak4", "#2e7d6b"), Malzeme("Bayrak5", "#e08a1e") };
        Material ip = Malzeme("BayrakIp", "#b8860b", 0.5f, 0.5f);
        string harfler = "  ALTIN GÜNÜ  ";
        for (float z = 25f; z < YolUzunlugu; z += 90f)
        {
            Transform d = FinalKurucu.Grup("AltinGunuSusu", kok);
            d.position = new Vector3(0f, 0f, z);
            int n = harfler.Length;
            for (int i = 0; i < n; i++)
            {
                float t01 = (i + 0.5f) / n;
                float x = Mathf.Lerp(-7f, 7f, t01);
                float y = 6.2f - Mathf.Sin(t01 * Mathf.PI) * 1.0f;   // ortası sarkık
                Transform f = FinalKurucu.Grup("Bayrak", d);
                f.localPosition = new Vector3(x, y, 0f);
                FinalKurucu.Parca(PrimitiveType.Cube, "Ucgen", f, new Vector3(0, -0.35f, 0), new Vector3(0.6f, 0.6f, 0.03f), bayrak[i % bayrak.Length], new Vector3(0, 0, 45));
                if (harfler[i] != ' ')
                {
                    GameObject h = new GameObject("Harf");
                    h.transform.SetParent(f, false);
                    h.transform.localPosition = new Vector3(0, -0.25f, -0.03f);
                    TextMeshPro tmp = h.AddComponent<TextMeshPro>();
                    tmp.text = harfler[i].ToString();
                    tmp.fontSize = 4f;
                    tmp.fontStyle = FontStyles.Bold;
                    tmp.alignment = TextAlignmentOptions.Center;
                    tmp.color = Color.white;
                    tmp.rectTransform.sizeDelta = new Vector2(0.6f, 0.6f);
                    tmp.textWrappingMode = TextWrappingModes.NoWrap;
                }
            }
            FinalKurucu.Parca(PrimitiveType.Cylinder, "Ip", d, new Vector3(0, 5.85f, 0), new Vector3(0.03f, 7.2f, 0.03f), ip, new Vector3(0, 0, 90));
        }

        // Avizeler
        for (float z = 40f; z < L; z += 80f)
        {
            Transform a = FinalKurucu.Grup("Avize", kok);
            a.position = new Vector3(0, 9f, z);
            FinalKurucu.Parca(PrimitiveType.Cylinder, "Govde", a, Vector3.zero, new Vector3(2.5f, 0.15f, 2.5f), avize);
            for (int i = 0; i < 8; i++)
            {
                float ang = i / 8f * Mathf.PI * 2f;
                FinalKurucu.Parca(PrimitiveType.Sphere, "Ampul", a, new Vector3(Mathf.Cos(ang) * 1.2f, -0.3f, Mathf.Sin(ang) * 1.2f), Vector3.one * 0.35f, ampul);
            }
        }

        // Bitiş: ev sahibinin gümüş çay tepsisi ve arkada vitrinli büfe
        Transform bitis = FinalKurucu.Grup("GumusTepsi", kok);
        bitis.position = new Vector3(0, 0, YolUzunlugu + 3f);
        FinalKurucu.Parca(PrimitiveType.Cylinder, "Tepsi", bitis, new Vector3(0, 0.05f, 0), new Vector3(4.5f, 0.05f, 3f), gumus);
        FinalKurucu.Parca(PrimitiveType.Cylinder, "TepsiKenar", bitis, new Vector3(0, 0.12f, 0), new Vector3(4.7f, 0.03f, 3.1f), gumus);
        for (int i = -2; i <= 2; i++)
            FinalKurucu.Parca(PrimitiveType.Cylinder, "Cay", bitis, new Vector3(i * 0.75f, 0.5f, 0.4f), new Vector3(0.35f, 0.4f, 0.35f), cay);

        Transform bufe = FinalKurucu.Grup("Bufe", kok);
        bufe.position = new Vector3(0, -3f, YolUzunlugu + 25f);
        FinalKurucu.Parca(PrimitiveType.Cube, "Govde", bufe, new Vector3(0, 4.5f, 0), new Vector3(14f, 9f, 1.5f), ahsap);
        for (int i = -1; i <= 1; i++)
        {
            FinalKurucu.Parca(PrimitiveType.Cube, "Cam", bufe, new Vector3(i * 4.5f, 6f, -0.8f), new Vector3(4f, 5f, 0.1f), cam);
            for (int r = 0; r < 3; r++)
                for (int j = -1; j <= 1; j++)
                    FinalKurucu.Parca(PrimitiveType.Cylinder, "Tabak", bufe, new Vector3(i * 4.5f + j * 1.2f, 4.3f + r * 1.5f, -0.6f), new Vector3(0.9f, 0.02f, 0.9f), porselen, new Vector3(90, 0, 0));
        }
        FinalKurucu.Parca(PrimitiveType.Cube, "ArkaDuvar", kok, new Vector3(0, 3f, YolUzunlugu + 27f), new Vector3(34f, 14f, 0.5f), duvar);

        Aksam();
    }

    /// <summary>Sıcak, yumuşak salon ışığı.</summary>
    private static void Aksam()
    {
        foreach (Light l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            if (l.type == LightType.Directional)
            {
                Undo.RecordObject(l, "Isik"); Undo.RecordObject(l.transform, "Isik");
                ColorUtility.TryParseHtmlString("#ffe7c2", out Color c);
                l.color = c; l.intensity = 1.15f;
                l.transform.rotation = Quaternion.Euler(55f, 20f, 0f);
            }
        ColorUtility.TryParseHtmlString("#f3dcc0", out Color arka);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = arka;
        RenderSettings.fogStartDistance = 70f;
        RenderSettings.fogEndDistance = 260f;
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
        if (p == null) { Debug.LogWarning("Bolum5Kurucu: alan yok: " + alan); return; }
        if (p.propertyType == SerializedPropertyType.Integer) p.intValue = Mathf.RoundToInt(deger);
        else p.floatValue = deger;
        so.ApplyModifiedProperties();
    }

    private static void Klasor()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Materials")) AssetDatabase.CreateFolder("Assets", "Materials");
        if (!AssetDatabase.IsValidFolder(MalzemeKlasoru)) AssetDatabase.CreateFolder("Assets/Materials", "Bolum5");
    }

    private static Material Malzeme(string ad, string hex, float metal = 0f, float parlaklik = 0.15f)
    {
        Klasor();
        string yol = MalzemeKlasoru + "/" + ad + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(yol);
        if (m == null)
        {
            m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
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

    /// <summary>Krem rengi dantel deseni: ortası dolu küçük halkalar. 32x32 doku, tekrar eder.</summary>
    private static Material DantelMalzeme(string ad, float enTekrar, float boyTekrar)
    {
        Klasor();
        string dokuYolu = MalzemeKlasoru + "/Dantel.png";
        if (AssetDatabase.LoadAssetAtPath<Texture2D>(dokuYolu) == null)
        {
            ColorUtility.TryParseHtmlString("#fffdf8", out Color zemin);
            ColorUtility.TryParseHtmlString("#e3d6bd", out Color desen);
            ColorUtility.TryParseHtmlString("#efe5d2", out Color ic);
            const int N = 32;
            Texture2D t = new Texture2D(N, N, TextureFormat.RGBA32, false);
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(N / 2f, N / 2f));
                    Color c = zemin;
                    if (Mathf.Abs(d - 11f) < 1.2f) c = desen;
                    else if (d < 4f) c = ic;
                    else if (Mathf.Abs(d - 6.5f) < 0.6f) c = desen;
                    t.SetPixel(x, y, c);
                }
            t.Apply();
            File.WriteAllBytes(dokuYolu, t.EncodeToPNG());
            Object.DestroyImmediate(t);
            AssetDatabase.ImportAsset(dokuYolu);
            TextureImporter ti = (TextureImporter)AssetImporter.GetAtPath(dokuYolu);
            ti.wrapMode = TextureWrapMode.Repeat;
            ti.filterMode = FilterMode.Bilinear;
            ti.SaveAndReimport();
        }
        Material m = Malzeme(ad, "#ffffff", 0f, 0.1f);
        m.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(dokuYolu));
        m.SetTextureScale("_BaseMap", new Vector2(enTekrar, boyTekrar));
        EditorUtility.SetDirty(m);
        return m;
    }
}
