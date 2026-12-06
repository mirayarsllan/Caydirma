using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using TMPro;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

/// <summary>
/// 6. bölüm: KAHVEHANE (Nisa). Mahalle kahvehanesi; bardak ortadaki tek uzun tahta masanın üstünde ilerler. Menüler:
///  Caydirma > Bolum 6 > 1 Bolumu Hazirla           (level7'nin kopyası olan level6 sahnesinde: kediyi ve finali siler, ayarlar, kahvehane bardağı)
///  Caydirma > Bolum 6 > 2 Prefablari Olustur        (Assets/Prefabs/Bolum6)
///  Caydirma > Bolum 6 > 3 Dekoru ve Yerlesimi Kur  (masa, kahvehane, yan masalarda tavla/okey, engeller, çay fişleri, çay ocağı)
/// Scriptler: ZiplayanZar.cs (yenilik), AskiliTepsi.cs; ortak: UzananEl.cs (okeycinin kolu), BalLekesi.cs (kahve telvesi).
/// </summary>
public static class Bolum6Kurucu
{
    private const string PrefabKlasoru = "Assets/Prefabs/Bolum6/";
    private const string MalzemeKlasoru = "Assets/Materials/Bolum6";
    private const float YolUzunlugu = 650f;

    // ------------------------------------------------------------------
    // YERLEŞİM: her satır "Z  Sol  Orta  Sag"   ("-" = boş)
    //  Zar / ZarSol / ZarSag : YENİLİK. Zıplayan zar: oyuncuya doğru seker. ZarSol/ZarSag her sekişte bir şerit kayar → zıpla ya da kaç
    //  Pul       : tavla pulları yığını → zıpla           Istaka : okey ıstakası → zıpla
    //  Kutu      : açık tavla kutusu, uzun ve alçak → zıpla (zamanlama)
    //  TasYigini : okey taşı kuleleri, şeridi kapatır → kaç
    //  Tepsi     : çırağın askılı tepsisi, yolun üstünde sallanır → kay
    //  Okeyci    : "Okey!" diye kolunu masaya uzatan oyuncu (Sol ya da Sag sütununa) → kay ya da kaç
    //  Telve     : dökülmüş kahve telvesi → yavaşlatır
    //  Fis / FisHava / FisAlt : ödül (çay fişi). 24 tane, en fazla 20'si toplanabilir.
    // ------------------------------------------------------------------
    private const string Yerlesim = @"
// --- A: Tanışma ---
30   -          Fis        -
55   Pul        Fis        Pul
80   -          Zar        Fis
120  Okeyci     Fis        -
120  FisAlt     -          -
145  Istaka     -          Istaka
145  -          FisHava    -
170  -          ZarSag     Fis
195  TasYigini  Fis        -
// --- B: Karışık ---
220  -          Tepsi      Fis
220  -          FisAlt     -
245  Telve      -          Kutu
245  -          Fis        -
270  ZarSag     -          Fis
295  -          Kutu       -
295  -          FisHava    -
320  Okeyci     -          Okeyci
320  -          Fis        -
345  Pul        TasYigini  Pul
345  FisHava    -          -
370  -          Tepsi      -
370  -          FisAlt     -
// --- C: Sıklaşıyor, çay ocağı görünüyor ---
400  Kutu       -          TasYigini
400  FisHava    -          -
425  -          ZarSol     -
425  Fis        -          -
450  Istaka     Telve      Istaka
450  FisHava    -          -
475  Tepsi      Fis        Tepsi
500  -          Zar        -
500  Fis        -          -
525  TasYigini  -          Kutu
525  -          Fis        -
550  Okeyci     -          Okeyci
550  -          FisAlt     -
575  ZarSag     Pul        -
600  Pul        Istaka     Pul
600  -          FisHava    -
";

    private static readonly Dictionary<string, (string prefab, float y)> Turler = new Dictionary<string, (string, float)>
    {
        { "Zar",       ("Zar",       0.4f) },
        { "ZarSol",    ("Zar",       0.4f) },
        { "ZarSag",    ("Zar",       0.4f) },
        { "Pul",       ("Pul",       0.25f) },
        { "Istaka",    ("Istaka",    0.3f) },
        { "Kutu",      ("Kutu",      0.18f) },
        { "TasYigini", ("TasYigini", 0.9f) },
        { "Tepsi",     ("Tepsi",     4.6f) },
        { "Okeyci",    ("Okeyci",    2.0f) },
        { "Telve",     ("Telve",     0.02f) },
        { "Fis",       ("Fis",       1.0f) },
        { "FisHava",   ("Fis",       2.3f) },
        { "FisAlt",    ("Fis",       0.5f) },
    };

    // ================== 1. Bölümü hazırla ==================

    [MenuItem("Caydirma/Bolum 6/1 Bolumu Hazirla")]
    private static void Hazirla()
    {
        GameObject player = GameObject.Find("Player");
        GameObject yonetici = GameObject.Find("BolumYoneticisi");
        if (player == null || yonetici == null)
        {
            EditorUtility.DisplayDialog("Bolum 6", "Player ve BolumYoneticisi bulunamadı. level7'nin kopyası olan level6 sahnesini aç (Play kapalıyken).", "Tamam");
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

        Ayarla(player.GetComponent<PlayerController>(), "ileriHiz", 19.4f);
        BolumYoneticisi by = yonetici.GetComponent<BolumYoneticisi>();
        Ayarla(by, "bolumNumarasi", 6);
        Ayarla(by, "bolumSuresi", 50f);
        Ayarla(by, "ikiYildizIcinOdul", 11);
        Ayarla(by, "ucYildizIcinOdul", 18);

        // Karakter: kahvehane bardağı (kırmızı oval desenli tabak, kırmızı çizgi, kalın taban)
        Transform gorsel = player.transform.Find("Gorsel");
        Transform bardak = gorsel != null ? gorsel.Find("Bardak") : null;
        KarakterBicimi kb = player.GetComponent<KarakterBicimi>();
        if (gorsel == null || bardak == null || kb == null)
        {
            Debug.LogWarning("Bolum6Kurucu: Player > Gorsel > Bardak bulunamadı. Sahne level7'nin kopyası mı?");
        }
        else
        {
            Undo.RegisterFullObjectHierarchyUndo(bardak.gameObject, "Kahvehane bardagi");
            if (bardak.Find("KahvehaneTabagi") == null) DonusumKurucu.KahvehaneSusle(bardak);
            bardak.gameObject.SetActive(true);

            SerializedObject so = new SerializedObject(kb);
            SerializedProperty liste = so.FindProperty("modeller");
            int hedef = (int)Bicim.KahvehaneBardagi, indeks = -1;
            for (int i = 0; i < liste.arraySize; i++)
                if (liste.GetArrayElementAtIndex(i).FindPropertyRelative("bicim").enumValueIndex == hedef) indeks = i;
            if (indeks < 0) { liste.arraySize++; indeks = liste.arraySize - 1; }
            SerializedProperty k = liste.GetArrayElementAtIndex(indeks);
            k.FindPropertyRelative("bicim").enumValueIndex = hedef;
            k.FindPropertyRelative("model").objectReferenceValue = bardak.gameObject;
            k.FindPropertyRelative("carpmaYazisi").stringValue = "Devrildin!";
            so.FindProperty("baslangicBicimi").enumValueIndex = hedef;
            so.ApplyModifiedProperties();
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("Bolum6Kurucu: 6. bölüm hazır (yol 650, hız 19.4, süre 50). Şimdi 3 numaralı menü.");
    }

    // ================== 2. Prefablar ==================

    [MenuItem("Caydirma/Bolum 6/2 Prefablari Olustur")]
    private static void Prefablar()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs")) AssetDatabase.CreateFolder("Assets", "Prefabs");
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs/Bolum6")) AssetDatabase.CreateFolder("Assets/Prefabs", "Bolum6");
        Random.InitState(6);

        Material zarBeyaz = Malzeme("Zar", "#fffdf6", 0f, 0.6f);
        Material zarNokta = Malzeme("ZarNokta", "#1a1a1a");
        Material zarKirmizi = Malzeme("ZarNoktaKirmizi", "#d32f2f");
        Material pulBeyaz = Malzeme("PulBeyaz", "#f4ead2", 0f, 0.5f);
        Material pulKoyu = Malzeme("PulKoyu", "#3a2a1a", 0f, 0.5f);
        Material tavlaAhsap = Malzeme("TavlaAhsap", "#8c5a32", 0f, 0.35f);
        Material tavlaIc = Malzeme("TavlaIc", "#d9b27a", 0f, 0.3f);
        Material ucgenKirmizi = Malzeme("TavlaUcgen1", "#7a2e14");
        Material ucgenYesil = Malzeme("TavlaUcgen2", "#2b4a33");
        Material cukur = Malzeme("TavlaCukur", "#1c0f06");
        Material istaka = Malzeme("Istaka", "#b07a48", 0f, 0.35f);
        Material tas = Malzeme("OkeyTasi", "#fffaf0", 0f, 0.55f);
        Material[] tasRenk = { Malzeme("TasKirmizi", "#d32f2f"), Malzeme("TasMavi", "#1565c0"), Malzeme("TasSiyah", "#222222"), Malzeme("TasSari", "#f2a900") };
        Material gumus = Malzeme("Gumus6", "#c9ccd1", 1f, 0.85f);
        Material cay = Malzeme("TepsiCay", "#9a2208", 0f, 0.9f);
        Material cam = FinalKurucu.Saydam("TepsiCam", "#e6f2fa", 0.4f);
        Material ten = Malzeme("Ten6", "#e2b48c");
        Material gomlek = Malzeme("OkeyciGomlek", "#455a64");
        Material telve = Malzeme("Telve", "#2a1608", 0f, 0.7f);
        Material fisKirmizi = Malzeme("FisKirmizi", "#d32f2f", 0f, 0.7f);
        Material fisBeyaz = Isikli("FisBeyaz", "#ffffff", 0.3f);
        Material golge = FinalKurucu.Saydam("OkeyciGolgesi", "#000000", 0.35f);

        // YENİLİK: zıplayan zar (0.8 m). ZiplayanZar seker, isterse şerit değiştirir.
        {
            GameObject z = new GameObject("Zar");
            z.tag = "Engel";
            BoxCollider bc = z.AddComponent<BoxCollider>();
            bc.size = Vector3.one * 0.8f; bc.isTrigger = true;
            Rigidbody rb = z.AddComponent<Rigidbody>(); rb.isKinematic = true; rb.useGravity = false;
            Transform g = FinalKurucu.Grup("Gorunum", z.transform);
            P(PrimitiveType.Cube, "Kup", g, Vector3.zero, Vector3.one * 0.8f, zarBeyaz);
            // Noktalar: 1 (ön, kırmızı), 6 (arka), 2 (üst), 5 (alt), 3 (sağ), 4 (sol)
            void Nokta(Vector3 yer, Material m) => P(PrimitiveType.Sphere, "Nokta", g, yer, Vector3.one * 0.13f, m);
            const float d = 0.4f, o = 0.2f;
            Nokta(new Vector3(0, 0, -d), zarKirmizi);
            foreach (var (x, y) in new[] { (-o, -o), (-o, 0f), (-o, o), (o, -o), (o, 0f), (o, o) }) Nokta(new Vector3(x, y, d), zarNokta);
            foreach (var (x, zz) in new[] { (-o, -o), (o, o) }) Nokta(new Vector3(x, d, zz), zarNokta);
            foreach (var (x, zz) in new[] { (-o, -o), (o, -o), (0f, 0f), (-o, o), (o, o) }) Nokta(new Vector3(x, -d, zz), zarNokta);
            foreach (var (y, zz) in new[] { (-o, -o), (0f, 0f), (o, o) }) Nokta(new Vector3(d, y, zz), zarNokta);
            foreach (var (y, zz) in new[] { (-o, -o), (-o, o), (o, -o), (o, o) }) Nokta(new Vector3(-d, y, zz), zarNokta);
            ZiplayanZar zr = z.AddComponent<ZiplayanZar>();
            SerializedObject so = new SerializedObject(zr);
            so.FindProperty("gorunum").objectReferenceValue = g;
            so.ApplyModifiedPropertiesWithoutUndo();
            Kaydet(z);
        }

        // Tavla pulları: iki yığın, zıpla
        Engel("Pul", new Vector3(1.4f, 0.5f, 1.0f), g =>
        {
            for (int i = 0; i < 4; i++)
                P(PrimitiveType.Cylinder, "Pul", g, new Vector3(-0.35f, -0.2f + i * 0.12f, 0f), new Vector3(0.6f, 0.05f, 0.6f), pulBeyaz);
            for (int i = 0; i < 3; i++)
                P(PrimitiveType.Cylinder, "Pul", g, new Vector3(0.35f, -0.2f + i * 0.12f, 0.1f), new Vector3(0.6f, 0.05f, 0.6f), pulKoyu);
        });

        // Okey ıstakası: uzun, alçak tahta ve üstünde taşlar, zıpla
        Engel("Istaka", new Vector3(1.8f, 0.6f, 0.5f), g =>
        {
            P(PrimitiveType.Cube, "Tahta", g, new Vector3(0, -0.15f, 0), new Vector3(1.8f, 0.3f, 0.35f), istaka);
            P(PrimitiveType.Cube, "Basamak", g, new Vector3(0, -0.02f, 0.12f), new Vector3(1.8f, 0.06f, 0.12f), istaka);
            for (int i = 0; i < 8; i++)
            {
                float x = -0.77f + i * 0.22f;
                P(PrimitiveType.Cube, "Tas", g, new Vector3(x, 0.15f, 0.05f), new Vector3(0.19f, 0.27f, 0.06f), tas, new Vector3(-12f, 0, 0));
                P(PrimitiveType.Sphere, "Rakam", g, new Vector3(x, 0.18f, 0.015f), new Vector3(0.07f, 0.09f, 0.01f), tasRenk[i % 4]);
            }
        });

        // Açık tavla kutusu: iki parça, ortası çukur. Uzun ve alçak, zıpla (zamanlama)
        Engel("Kutu", new Vector3(1.7f, 0.35f, 2.4f), g =>
        {
            foreach (float pz in new[] { -0.65f, 0.65f })
            {
                P(PrimitiveType.Cube, "Yarim", g, new Vector3(0, -0.06f, pz), new Vector3(1.7f, 0.2f, 1.0f), tavlaAhsap);
                P(PrimitiveType.Cube, "Ic", g, new Vector3(0, 0.045f, pz), new Vector3(1.55f, 0.02f, 0.88f), tavlaIc);
                for (int i = 0; i < 6; i++)
                    P(PrimitiveType.Cube, "Ucgen", g, new Vector3(-0.65f + i * 0.26f, 0.06f, pz), new Vector3(0.12f, 0.01f, 0.8f), i % 2 == 0 ? ucgenKirmizi : ucgenYesil);
                P(PrimitiveType.Cube, "Kenar", g, new Vector3(0, 0.1f, pz + Mathf.Sign(pz) * 0.47f), new Vector3(1.7f, 0.1f, 0.06f), tavlaAhsap);
            }
            P(PrimitiveType.Cube, "Cukur", g, new Vector3(0, -0.15f, 0), new Vector3(1.6f, 0.02f, 0.3f), cukur);
            for (int i = 0; i < 5; i++)
                P(PrimitiveType.Cylinder, "Pul", g, new Vector3(-0.6f + i * 0.3f, 0.08f, (i % 2 == 0 ? -0.65f : 0.65f)), new Vector3(0.22f, 0.025f, 0.22f), i % 2 == 0 ? pulBeyaz : pulKoyu);
        });

        // Okey taşı kuleleri: şeridi kapatır, kaç
        Engel("TasYigini", new Vector3(1.7f, 1.8f, 1.2f), g =>
        {
            P(PrimitiveType.Cylinder, "Altlik", g, new Vector3(0, -0.88f, 0), new Vector3(1.7f, 0.03f, 1.3f), Malzeme("OkeyCuha", "#2e6b3a"));
            int sayac = 0;
            for (int sx = 0; sx < 3; sx++)
                for (int sz = 0; sz < 2; sz++)
                {
                    int kat = 5 + Random.Range(0, 5);
                    for (int k = 0; k < kat; k++)
                    {
                        Vector3 yer = new Vector3(-0.5f + sx * 0.5f + Random.Range(-0.03f, 0.03f), -0.82f + k * 0.15f, -0.25f + sz * 0.5f);
                        P(PrimitiveType.Cube, "Tas", g, yer, new Vector3(0.42f, 0.14f, 0.3f), tas, new Vector3(0, Random.Range(-6f, 6f), 0));
                        if (sz == 0) P(PrimitiveType.Sphere, "Rakam", g, yer + new Vector3(0, 0, -0.151f), new Vector3(0.09f, 0.07f, 0.01f), tasRenk[(sayac++) % 4]);
                    }
                }
        });

        // Çırağın askılı tepsisi: kök askının tutulduğu yerde (yüksekte), tepsi 2.6 m aşağıda → yer üstü ~2.0. Kay
        {
            GameObject kok = new GameObject("Tepsi");
            Rigidbody rb = kok.AddComponent<Rigidbody>(); rb.isKinematic = true; rb.useGravity = false;
            P(PrimitiveType.Sphere, "Halka", kok.transform, Vector3.zero, Vector3.one * 0.25f, gumus);
            foreach (float ax in new[] { -0.55f, 0.55f })
                P(PrimitiveType.Cylinder, "Aski", kok.transform, new Vector3(ax * 0.5f, -1.3f, 0), new Vector3(0.04f, 1.3f, 0.04f), gumus, new Vector3(0, 0, -ax * 24f));
            Transform tepsi = FinalKurucu.Grup("TepsiGovde", kok.transform);
            tepsi.localPosition = new Vector3(0, -2.6f, 0);
            tepsi.gameObject.tag = "Engel";
            BoxCollider bc = tepsi.gameObject.AddComponent<BoxCollider>();
            bc.isTrigger = true; bc.size = new Vector3(1.4f, 0.5f, 0.9f); bc.center = new Vector3(0, 0.15f, 0);
            P(PrimitiveType.Cylinder, "Tabla", tepsi, Vector3.zero, new Vector3(1.3f, 0.03f, 0.9f), gumus);
            for (int i = -1; i <= 1; i++)
            {
                P(PrimitiveType.Cylinder, "Tabak", tepsi, new Vector3(i * 0.4f, 0.04f, 0), new Vector3(0.3f, 0.01f, 0.3f), Malzeme("TabakBeyaz6", "#fbfaf6", 0f, 0.7f));
                P(PrimitiveType.Cylinder, "Cay", tepsi, new Vector3(i * 0.4f, 0.2f, 0), new Vector3(0.14f, 0.15f, 0.14f), cay);
                P(PrimitiveType.Cylinder, "Cam", tepsi, new Vector3(i * 0.4f, 0.22f, 0), new Vector3(0.16f, 0.17f, 0.16f), cam);
            }
            kok.AddComponent<AskiliTepsi>();
            Kaydet(kok);
        }

        // Heyecanlı okeyci: "Okey!" deyip elindeki taşla kolunu masaya uzatır. UzananEl ile çalışır
        {
            GameObject kok = new GameObject("Okeyci");
            Transform el = FinalKurucu.Grup("El", kok.transform);
            el.localPosition = new Vector3(3.2f, 0f, 0f);
            P(PrimitiveType.Cylinder, "Kol", el, new Vector3(-1.1f, 0, 0), new Vector3(0.45f, 1.1f, 0.45f), gomlek, new Vector3(0, 0, 90));
            P(PrimitiveType.Sphere, "El", el, new Vector3(-2.35f, 0, 0), new Vector3(0.45f, 0.32f, 0.5f), ten);
            P(PrimitiveType.Cube, "Tas", el, new Vector3(-2.65f, 0.12f, 0), new Vector3(0.3f, 0.42f, 0.08f), tas, new Vector3(0, 0, 70));
            P(PrimitiveType.Sphere, "Rakam", el, new Vector3(-2.66f, 0.12f, -0.05f), new Vector3(0.1f, 0.12f, 0.01f), tasRenk[0]);
            el.gameObject.tag = "Engel";
            BoxCollider bc = el.gameObject.AddComponent<BoxCollider>();
            bc.isTrigger = true; bc.center = new Vector3(-1.45f, 0, 0); bc.size = new Vector3(2.9f, 0.55f, 0.6f);
            Rigidbody rb = el.gameObject.AddComponent<Rigidbody>(); rb.isKinematic = true; rb.useGravity = false;

            // "Okey!" balonu (kolun üstünde)
            GameObject yazi = new GameObject("OkeyYazisi");
            yazi.transform.SetParent(el, false);
            yazi.transform.localPosition = new Vector3(-1.6f, 1.0f, 0f);
            TextMeshPro tmp = yazi.AddComponent<TextMeshPro>();
            tmp.text = "Okey!";
            tmp.fontSize = 6f;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = TextAlignmentOptions.Center;
            ColorUtility.TryParseHtmlString("#1565c0", out Color mavi);
            tmp.color = mavi;
            tmp.rectTransform.sizeDelta = new Vector2(2.5f, 0.8f);
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            tmp.outlineWidth = 0.25f; tmp.outlineColor = Color.white;

            const float hedefX = 1.2f; // yalnız kenardaki şeridin üstüne uzanır
            float uc = hedefX - 2.8f, kenar = -0.1f;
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

        // Dökülmüş kahve telvesi: yavaşlatır (BalLekesi ile çalışır)
        {
            GameObject s = new GameObject("Telve");
            Transform g = FinalKurucu.Grup("Gorunum", s.transform);
            P(PrimitiveType.Cylinder, "Leke", g, Vector3.zero, new Vector3(1.6f, 0.01f, 4.5f), telve);
            P(PrimitiveType.Cylinder, "Leke2", g, new Vector3(0.4f, 0.005f, 1.6f), new Vector3(0.9f, 0.01f, 1.3f), telve);
            for (int i = 0; i < 6; i++)
                P(PrimitiveType.Sphere, "Tanecik", g, new Vector3(Random.Range(-0.6f, 0.6f), 0.02f, Random.Range(-2f, 2f)), new Vector3(0.2f, 0.02f, 0.12f), Malzeme("TelveAcik", "#6b4123"));
            // devrik kahve fincanı
            P(PrimitiveType.Cylinder, "Fincan", g, new Vector3(0.75f, 0.15f, -2.2f), new Vector3(0.35f, 0.2f, 0.35f), Malzeme("Fincan", "#fbfaf6", 0f, 0.7f), new Vector3(0, 0, 90));
            s.AddComponent<BalLekesi>();
            Kaydet(s);
        }

        // Ödül: çay fişi (kahvehane jetonu): kırmızı plastik, üstünde "ÇAY"
        {
            GameObject a = new GameObject("Fis");
            BoxCollider bc = a.AddComponent<BoxCollider>();
            bc.size = new Vector3(0.8f, 0.8f, 0.3f); bc.isTrigger = true;
            a.AddComponent<Odul>();
            Transform g = FinalKurucu.Grup("Gorunum", a.transform);
            P(PrimitiveType.Cylinder, "Jeton", g, Vector3.zero, new Vector3(0.65f, 0.05f, 0.65f), fisKirmizi, new Vector3(90, 0, 0));
            P(PrimitiveType.Cylinder, "Halka", g, Vector3.zero, new Vector3(0.5f, 0.055f, 0.5f), fisBeyaz, new Vector3(90, 0, 0));
            P(PrimitiveType.Cylinder, "Ic", g, Vector3.zero, new Vector3(0.44f, 0.06f, 0.44f), fisKirmizi, new Vector3(90, 0, 0));
            foreach (float yz in new[] { -0.065f, 0.065f })
            {
                GameObject yazi = new GameObject("Yazi");
                yazi.transform.SetParent(g, false);
                yazi.transform.localPosition = new Vector3(0, 0, yz);
                if (yz > 0) yazi.transform.localRotation = Quaternion.Euler(0, 180, 0);
                TextMeshPro tmp = yazi.AddComponent<TextMeshPro>();
                tmp.text = "ÇAY";
                tmp.fontSize = 2.2f;
                tmp.fontStyle = FontStyles.Bold;
                tmp.alignment = TextAlignmentOptions.Center;
                tmp.color = Color.white;
                tmp.rectTransform.sizeDelta = new Vector2(0.5f, 0.3f);
                tmp.textWrappingMode = TextWrappingModes.NoWrap;
            }
            Kaydet(a);
        }

        AssetDatabase.SaveAssets();
        Debug.Log("Bolum6Kurucu: prefablar " + PrefabKlasoru + " içinde.");
    }

    // ================== 3. Dekor ve yerleşim ==================

    [MenuItem("Caydirma/Bolum 6/3 Dekoru ve Yerlesimi Kur")]
    private static void DekorVeYerlesim()
    {
        Prefablar();

        foreach (string ad in new[] { "Dekor", "Engeller", "Oduller" })
        {
            GameObject eski;
            while ((eski = GameObject.Find(ad)) != null) Undo.DestroyObjectImmediate(eski);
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
                if (!Turler.TryGetValue(tur, out var bilgi)) { Debug.LogWarning("Bolum6Kurucu: bilinmeyen ad " + tur); continue; }
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabKlasoru + bilgi.prefab + ".prefab");
                if (prefab == null) { Debug.LogWarning("Bolum6Kurucu: prefab yok: " + bilgi.prefab); continue; }

                bool odulMu = bilgi.prefab == "Fis";
                GameObject o = (GameObject)PrefabUtility.InstantiatePrefab(prefab, odulMu ? oduller : engeller);
                o.name = tur + "_Z" + z;
                Vector3 yer = new Vector3(seritX[s], bilgi.y, z);

                if (tur == "Okeyci")
                {
                    bool sol = s == 0;
                    yer.x = sol ? -3.2f : 3.2f;
                    o.transform.rotation = Quaternion.Euler(0f, sol ? 180f : 0f, 0f);
                    Transform yazi = o.transform.Find("El/OkeyYazisi");
                    if (sol && yazi != null) yazi.localRotation = Quaternion.Euler(0f, 180f, 0f); // yazı ters görünmesin
                }
                if (tur == "ZarSol" || tur == "ZarSag")
                {
                    SerializedObject so = new SerializedObject(o.GetComponent<ZiplayanZar>());
                    so.FindProperty("seritDegistir").intValue = tur == "ZarSol" ? -1 : 1;
                    so.ApplyModifiedProperties();
                }
                o.transform.position = yer;
                if (odulMu) odul++; else engel++;
            }
        }

        Kahvehane(YeniGrup("Dekor"));

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
        Debug.Log($"Bolum6Kurucu: {engel} engel, {odul} çay fişi ve kahvehane dekoru kuruldu.");
    }

    private static void Kahvehane(Transform kok)
    {
        Random.InitState(66);
        float L = YolUzunlugu + 20f, zm = YolUzunlugu / 2f;

        // Yol = tek uzun tahta masa
        Material masa = Malzeme("UzunMasa", "#a06a3c", 0f, 0.3f);
        Material masaCizgi = Malzeme("MasaCizgi", "#7a4b28");
        GameObject yol = GameObject.Find("Yol");
        if (yol != null)
        {
            MeshRenderer r = yol.GetComponent<MeshRenderer>();
            Undo.RecordObject(r, "Yol malzemesi");
            r.sharedMaterial = masa;
        }
        for (int i = 1; i < 8; i++)
            FinalKurucu.Parca(PrimitiveType.Cube, "TahtaCizgisi", kok, new Vector3(-3f + i * 0.75f, 0.005f, zm), new Vector3(0.04f, 0.01f, L), masaCizgi);

        Material masaKoyu = Malzeme("MasaKenar", "#6b4123", 0f, 0.3f);
        Material zemin = Malzeme("KahvehaneZemin", "#3b2516", 0f, 0.2f);
        Material zeminCizgi = Malzeme("ZeminCizgi", "#2c1a0e");
        Material duvar = Malzeme("KahvehaneDuvar", "#d9c49a", 0f, 0.1f);
        Material lambri = Malzeme("KahvehaneLambri", "#4f2f1a", 0f, 0.3f);
        Material pencere = Isikli("KahvehanePencere", "#ffe9b8", 1.1f);
        Material kasa = Malzeme("KahvehaneKasa", "#5a3b24");
        Material yanMasa = Malzeme("YanMasa", "#9a6a3e", 0f, 0.3f);
        Material sandalye = Malzeme("KahvehaneSandalye", "#6b4123", 0f, 0.3f);
        Material hasir = Malzeme("Hasir", "#d8b56a", 0f, 0.2f);
        Material tavlaIc = Malzeme("TavlaIc", "#d9b27a", 0f, 0.3f);
        Material tavlaAhsap = Malzeme("TavlaAhsap", "#8c5a32", 0f, 0.35f);
        Material ucgen1 = Malzeme("TavlaUcgen1", "#7a2e14");
        Material ucgen2 = Malzeme("TavlaUcgen2", "#2b4a33");
        Material cuha = Malzeme("OkeyCuha", "#2e6b3a");
        Material tas = Malzeme("OkeyTasi", "#fffaf0", 0f, 0.55f);
        Material istaka = Malzeme("Istaka", "#b07a48", 0f, 0.35f);
        Material cay = Malzeme("TepsiCay", "#9a2208", 0f, 0.9f);
        Material porselen = Malzeme("TabakBeyaz6", "#fbfaf6", 0f, 0.7f);
        Material kablo = Malzeme("Kablo", "#222222");
        Material abajur = Malzeme("Abajur", "#2f4f3a", 0.3f, 0.5f);
        Material ampul = Isikli("Ampul6", "#fff2b8", 2.5f);
        Material saatKasa = Malzeme("SaatKasa6", "#6b3f22");
        Material saatYuz = Malzeme("SaatYuz6", "#f4ead2");
        Material ibre = Malzeme("SaatIbre6", "#222222");
        Material[] bayrak = { Malzeme("Bayrak6a", "#d32f2f"), Malzeme("Bayrak6b", "#1565c0"), Malzeme("Bayrak6c", "#2e7d32"), Malzeme("Bayrak6d", "#6a1b9a"), Malzeme("Bayrak6e", "#f2a900") };
        Material gumus = Malzeme("Gumus6", "#c9ccd1", 1f, 0.85f);
        Material cini = Malzeme("Cini", "#2f6f9f", 0f, 0.7f);
        Material ocak = Malzeme("OcakTezgah", "#7a4a28", 0f, 0.3f);
        Material tabelaM = Malzeme("Tabela", "#2b4a33");
        Material karaTahta = Malzeme("KaraTahta", "#1f2a24");

        // Uzun masanın kenar kuşağı ve bacakları
        foreach (int yon in new[] { -1, 1 })
            FinalKurucu.Parca(PrimitiveType.Cube, "MasaKusak", kok, new Vector3(yon * 3.05f, -0.75f, zm), new Vector3(0.1f, 0.5f, L), masaKoyu);
        for (float z = 0f; z < L; z += 12f)
            foreach (int yon in new[] { -1, 1 })
                FinalKurucu.Parca(PrimitiveType.Cube, "MasaAyak", kok, new Vector3(yon * 2.7f, -2f, z), new Vector3(0.3f, 2f, 0.3f), masaKoyu);

        // Zemin (koyu tahta), duvarlar (alt lambri, üst eski sıva)
        FinalKurucu.Parca(PrimitiveType.Cube, "Zemin", kok, new Vector3(0, -3.1f, zm), new Vector3(30f, 0.2f, L + 40f), zemin);
        for (int i = -7; i <= 7; i++)
            FinalKurucu.Parca(PrimitiveType.Cube, "ZeminCizgi", kok, new Vector3(i * 2f, -2.99f, zm), new Vector3(0.05f, 0.02f, L + 40f), zeminCizgi);
        foreach (int yon in new[] { -1, 1 })
        {
            FinalKurucu.Parca(PrimitiveType.Cube, "Duvar", kok, new Vector3(yon * 14f, 3f, zm), new Vector3(0.5f, 14f, L + 40f), duvar);
            FinalKurucu.Parca(PrimitiveType.Cube, "Lambri", kok, new Vector3(yon * 13.7f, -1f, zm), new Vector3(0.2f, 4f, L + 40f), lambri);

            for (float z = 20f; z < L; z += 40f)
            {
                // pencere (dışarıdan loş ışık)
                FinalKurucu.Parca(PrimitiveType.Cube, "Pencere", kok, new Vector3(yon * 13.7f, 4.5f, z), new Vector3(0.1f, 4f, 6f), pencere);
                FinalKurucu.Parca(PrimitiveType.Cube, "KasaDikey", kok, new Vector3(yon * 13.6f, 4.5f, z), new Vector3(0.15f, 4f, 0.2f), kasa);
                FinalKurucu.Parca(PrimitiveType.Cube, "KasaYatay", kok, new Vector3(yon * 13.6f, 4.5f, z), new Vector3(0.15f, 0.2f, 6f), kasa);
                FinalKurucu.Parca(PrimitiveType.Cube, "KasaCevre", kok, new Vector3(yon * 13.65f, 4.5f, z), new Vector3(0.12f, 4.4f, 6.4f), kasa);

                float az = z + 20f;
                if (((int)(az / 40f)) % 2 == 0)
                {
                    // eski duvar saati
                    FinalKurucu.Parca(PrimitiveType.Cylinder, "Saat", kok, new Vector3(yon * 13.65f, 5f, az), new Vector3(2.2f, 0.1f, 2.2f), saatKasa, new Vector3(0, 0, 90));
                    FinalKurucu.Parca(PrimitiveType.Cylinder, "SaatYuz", kok, new Vector3(yon * 13.58f, 5f, az), new Vector3(1.8f, 0.05f, 1.8f), saatYuz, new Vector3(0, 0, 90));
                    FinalKurucu.Parca(PrimitiveType.Cube, "Akrep", kok, new Vector3(yon * 13.53f, 5.3f, az), new Vector3(0.03f, 0.6f, 0.07f), ibre);
                    FinalKurucu.Parca(PrimitiveType.Cube, "Yelkovan", kok, new Vector3(yon * 13.53f, 5f, az + 0.35f), new Vector3(0.03f, 0.07f, 0.7f), ibre);
                }
                else
                {
                    // takım bayrakları (hayali renkler) bir ip üstünde
                    FinalKurucu.Parca(PrimitiveType.Cylinder, "BayrakIp", kok, new Vector3(yon * 13.5f, 6.2f, az), new Vector3(0.04f, 3.2f, 0.04f), kablo, new Vector3(90, 0, 0));
                    for (int b = 0; b < 5; b++)
                        FinalKurucu.Parca(PrimitiveType.Cube, "Flama", kok, new Vector3(yon * 13.5f, 5.7f, az - 2.4f + b * 1.2f), new Vector3(0.03f, 0.75f, 0.75f), bayrak[b], new Vector3(45, 0, 0));
                }
            }

            // Yan masalar: tavla ya da okey takımı, boş hasır sandalyeler, çay bardakları
            for (float z = 8f; z < L - 15f; z += 14f)
            {
                Transform m = FinalKurucu.Grup("YanMasa", kok);
                m.position = new Vector3(yon * 8.5f, -3f, z);
                FinalKurucu.Parca(PrimitiveType.Cube, "Tabla", m, new Vector3(0, 2.4f, 0), new Vector3(3.2f, 0.15f, 3.2f), yanMasa);
                FinalKurucu.Parca(PrimitiveType.Cube, "Ayak", m, new Vector3(0, 1.2f, 0), new Vector3(0.3f, 2.4f, 0.3f), yanMasa);
                if (Random.value < 0.5f)
                {
                    FinalKurucu.Parca(PrimitiveType.Cube, "Tavla", m, new Vector3(0, 2.52f, 0), new Vector3(1.8f, 0.1f, 1.3f), tavlaAhsap);
                    FinalKurucu.Parca(PrimitiveType.Cube, "TavlaIc", m, new Vector3(0, 2.575f, 0), new Vector3(1.65f, 0.01f, 1.15f), tavlaIc);
                    for (int i = 0; i < 6; i++)
                        FinalKurucu.Parca(PrimitiveType.Cube, "Ucgen", m, new Vector3(-0.68f + i * 0.27f, 2.585f, 0), new Vector3(0.12f, 0.01f, 1.0f), i % 2 == 0 ? ucgen1 : ucgen2);
                }
                else
                {
                    FinalKurucu.Parca(PrimitiveType.Cube, "Cuha", m, new Vector3(0, 2.49f, 0), new Vector3(2.6f, 0.02f, 2.6f), cuha);
                    for (int i = 0; i < 4; i++)
                    {
                        float a = i * 90f;
                        Vector3 yonV = Quaternion.Euler(0, a, 0) * Vector3.forward;
                        FinalKurucu.Parca(PrimitiveType.Cube, "Istaka", m, yonV * 1.05f + Vector3.up * 2.6f, new Vector3(1.4f, 0.2f, 0.25f), istaka, new Vector3(0, a, 0));
                    }
                    for (int i = 0; i < 6; i++)
                        FinalKurucu.Parca(PrimitiveType.Cube, "OrtaTas", m, new Vector3(-0.3f + (i % 3) * 0.3f, 2.55f + (i / 3) * 0.12f, 0), new Vector3(0.25f, 0.1f, 0.2f), tas);
                }
                for (int i = 0; i < 2; i++)
                {
                    FinalKurucu.Parca(PrimitiveType.Cylinder, "Cay", m, new Vector3(-1.1f + i * 2.2f, 2.75f, 1.0f), new Vector3(0.22f, 0.2f, 0.22f), cay);
                    FinalKurucu.Parca(PrimitiveType.Cylinder, "Tabak", m, new Vector3(-1.1f + i * 2.2f, 2.49f, 1.0f), new Vector3(0.45f, 0.02f, 0.45f), porselen);
                }
                // iki boş hasır sandalye (masanın ön ve arka tarafında)
                foreach (int sz in new[] { -1, 1 })
                {
                    Transform s = FinalKurucu.Grup("Sandalye", m);
                    s.localPosition = new Vector3(0, 0, sz * 2.3f);
                    s.localRotation = Quaternion.Euler(0, sz > 0 ? 180f : 0f, 0);
                    FinalKurucu.Parca(PrimitiveType.Cube, "Oturak", s, new Vector3(0, 1.5f, 0), new Vector3(1.2f, 0.12f, 1.1f), hasir);
                    foreach (float lx in new[] { -0.5f, 0.5f })
                        foreach (float lz in new[] { -0.45f, 0.45f })
                            FinalKurucu.Parca(PrimitiveType.Cube, "Ayak", s, new Vector3(lx, 0.75f, lz), new Vector3(0.1f, 1.5f, 0.1f), sandalye);
                    foreach (float lx in new[] { -0.5f, 0.5f })
                        FinalKurucu.Parca(PrimitiveType.Cube, "Sirt", s, new Vector3(lx, 2.4f, -0.5f), new Vector3(0.1f, 1.8f, 0.1f), sandalye);
                    for (int c = 0; c < 2; c++)
                        FinalKurucu.Parca(PrimitiveType.Cube, "SirtCubuk", s, new Vector3(0, 2.3f + c * 0.6f, -0.5f), new Vector3(1.0f, 0.1f, 0.08f), sandalye);
                }
            }
        }

        // Tavandan sarkan ampuller (yeşil abajur)
        for (float z = 10f; z < L; z += 20f)
            foreach (float x in new[] { -6f, 0f, 6f })
            {
                if (x != 0f && ((int)(z / 20f)) % 2 == 1) continue;
                FinalKurucu.Parca(PrimitiveType.Cylinder, "Kablo", kok, new Vector3(x, 8.5f, z), new Vector3(0.04f, 1.5f, 0.04f), kablo);
                FinalKurucu.Parca(PrimitiveType.Cylinder, "Abajur", kok, new Vector3(x, 6.9f, z), new Vector3(1.2f, 0.25f, 1.2f), abajur);
                FinalKurucu.Parca(PrimitiveType.Sphere, "Ampul", kok, new Vector3(x, 6.6f, z), Vector3.one * 0.4f, ampul);
            }

        // Bitiş: ÇAY OCAĞI (tezgah, çini, çaydanlıklar, bardak tepsisi, tabela, kara tahta)
        Transform o = FinalKurucu.Grup("CayOcagi", kok);
        o.position = new Vector3(0, -3f, YolUzunlugu + 6f);
        FinalKurucu.Parca(PrimitiveType.Cube, "Tezgah", o, new Vector3(0, 2f, 0), new Vector3(11f, 4f, 2f), ocak);
        FinalKurucu.Parca(PrimitiveType.Cube, "TezgahUst", o, new Vector3(0, 4.05f, 0), new Vector3(11.4f, 0.12f, 2.3f), masaKoyu);
        for (int i = 0; i < 10; i++)
            FinalKurucu.Parca(PrimitiveType.Cube, "Cini", o, new Vector3(-4.95f + i * 1.1f, 2.6f, -1.01f), new Vector3(0.9f, 0.9f, 0.02f), cini);
        for (int i = -1; i <= 1; i++)
        {
            Vector3 c = new Vector3(i * 2.6f, 4.1f, 0.2f);
            FinalKurucu.Parca(PrimitiveType.Sphere, "CaydanlikAlt", o, c + new Vector3(0, 0.55f, 0), new Vector3(1.3f, 1.1f, 1.3f), gumus);
            FinalKurucu.Parca(PrimitiveType.Sphere, "Demlik", o, c + new Vector3(0, 1.4f, 0), new Vector3(0.85f, 0.7f, 0.85f), gumus);
            FinalKurucu.Parca(PrimitiveType.Sphere, "Topuz", o, c + new Vector3(0, 1.8f, 0), Vector3.one * 0.18f, ibre);
            FinalKurucu.Parca(PrimitiveType.Cylinder, "Emzik", o, c + new Vector3(0.7f, 0.65f, 0), new Vector3(0.14f, 0.35f, 0.14f), gumus, new Vector3(0, 0, -50));
        }
        FinalKurucu.Parca(PrimitiveType.Cylinder, "BardakTepsisi", o, new Vector3(4.2f, 4.15f, -0.3f), new Vector3(1.8f, 0.03f, 1.2f), gumus);
        for (int i = 0; i < 6; i++)
            FinalKurucu.Parca(PrimitiveType.Cylinder, "Bardak", o, new Vector3(3.6f + (i % 3) * 0.55f, 4.4f, -0.6f + (i / 3) * 0.6f), new Vector3(0.22f, 0.22f, 0.22f), cay);
        // tabela
        FinalKurucu.Parca(PrimitiveType.Cube, "Tabela", o, new Vector3(0, 8.4f, 0.8f), new Vector3(7f, 1.6f, 0.15f), tabelaM);
        Yazi(o, new Vector3(0, 8.4f, 0.7f), "ÇAY OCAĞI", 10f, new Vector2(6.6f, 1.4f), "#f4ead2");
        // kara tahta (skor buraya yazılır)
        FinalKurucu.Parca(PrimitiveType.Cube, "KaraTahta", o, new Vector3(7.8f, 6.2f, 0.8f), new Vector3(3f, 2.2f, 0.1f), karaTahta);
        FinalKurucu.Parca(PrimitiveType.Cube, "TahtaCerceve", o, new Vector3(7.8f, 6.2f, 0.86f), new Vector3(3.2f, 2.4f, 0.08f), kasa);
        Yazi(o, new Vector3(7.8f, 6.2f, 0.73f), "Hoş geldin!", 5f, new Vector2(2.8f, 1.2f), "#ffffff");
        FinalKurucu.Parca(PrimitiveType.Cube, "ArkaDuvar", kok, new Vector3(0, 3f, YolUzunlugu + 14f), new Vector3(30f, 14f, 0.5f), duvar);

        Isik();
    }

    private static void Yazi(Transform ebeveyn, Vector3 konum, string metin, float boyut, Vector2 kutu, string renk)
    {
        GameObject go = new GameObject("Yazi");
        go.transform.SetParent(ebeveyn, false);
        go.transform.localPosition = konum;
        TextMeshPro tmp = go.AddComponent<TextMeshPro>();
        tmp.text = metin;
        tmp.fontSize = boyut;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        ColorUtility.TryParseHtmlString(renk, out Color c);
        tmp.color = c;
        tmp.rectTransform.sizeDelta = kutu;
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        tmp.enableAutoSizing = true;
        tmp.fontSizeMin = 0.5f;
        tmp.fontSizeMax = boyut;
    }

    /// <summary>Loş, sıcak kahvehane ışığı.</summary>
    private static void Isik()
    {
        foreach (Light l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            if (l.type == LightType.Directional)
            {
                Undo.RecordObject(l, "Isik"); Undo.RecordObject(l.transform, "Isik");
                ColorUtility.TryParseHtmlString("#ffd9a0", out Color c);
                l.color = c; l.intensity = 1.0f;
                l.transform.rotation = Quaternion.Euler(60f, -25f, 0f);
            }
        ColorUtility.TryParseHtmlString("#5a3d27", out Color arka);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = arka;
        RenderSettings.fogStartDistance = 60f;
        RenderSettings.fogEndDistance = 240f;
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
        if (p == null) { Debug.LogWarning("Bolum6Kurucu: alan yok: " + alan); return; }
        if (p.propertyType == SerializedPropertyType.Integer) p.intValue = Mathf.RoundToInt(deger);
        else p.floatValue = deger;
        so.ApplyModifiedProperties();
    }

    private static void Klasor()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Materials")) AssetDatabase.CreateFolder("Assets", "Materials");
        if (!AssetDatabase.IsValidFolder(MalzemeKlasoru)) AssetDatabase.CreateFolder("Assets/Materials", "Bolum6");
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
}
