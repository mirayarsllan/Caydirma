using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using TMPro;
using Object = UnityEngine.Object;
 
/// <summary>
/// BÖLÜM 2: ÇAY FABRİKASI araçları.
///  - Caydirma > Bolum 2 Prefablarini Olustur : Silindir, Kasa, KasaYigini, Kanca, Aroma prefab'larını yapar (Assets/Prefabs/Bolum2).
///  - Caydirma > Bolum 2 Yerlesimini Kur      : konveyör bantları, engelleri ve aromaları tabloya göre yerleştirir.
///  - Caydirma > Bolum 2 Dekorunu Kur         : fabrika dekoru, bölge tabelaları, kurutma fırını, paketleme makinesi (bitiş).
/// Hareketli engeller (pres, buhar, vantilatör) ve çay tozu Sahra'nın engel sistemiyle eklenecek.
/// </summary>
public static class Bolum2Kurucu
{
    private const string PrefabKlasoru = "Assets/Prefabs/Bolum2/";
    private const string MalzemeKlasoru = "Assets/Materials/Bolum2";
    private static readonly float[] SeritX = { -2f, 0f, 2f };
 
    // Tablodaki ad → prefab ve yükseklik (Y)
    private static readonly Dictionary<string, (string prefab, float y)> Turler = new Dictionary<string, (string, float)>
    {
        { "Silindir",   ("Silindir",   0.3f) },  // alçak → zıpla
        { "Kasa",       ("Kasa",       0.4f) },  // alçak → zıpla
        { "KasaYigini", ("KasaYigini", 1.5f) },  // şeridi kapatır → yana kaç
        { "Kanca",      ("Kanca",      2.0f) },  // yüksek → eğil
        { "Aroma",      ("Aroma",      1.0f) },
        { "AromaHava",  ("Aroma",      2.3f) },  // zıplayarak alınır
        { "AromaAlt",   ("Aroma",      0.5f) },  // kancanın altında, eğilerek alınır
    };
 
    // ------------------------------------------------------------------
    // BANTLAR: her satır "Z başı  Z sonu  Sol  Orta  Sağ"   (H = Hızlı, Y = Yavaş, D = Duran)
    // ------------------------------------------------------------------
    private const string Bantlar = @"
0    30   D  D  D
30   140  Y  D  H
140  300  H  Y  D
300  445  D  H  Y
";
 
    // ------------------------------------------------------------------
    // ENGELLER VE AROMALAR: "Z  Sol  Orta  Sağ"  ("-" = boş)
    // 24 aroma var, en fazla 20'si toplanabilir. Yıldız: 11 → 2, 18 → 3.
    // ------------------------------------------------------------------
    private const string Yerlesim = @"
// --- A: Tanışma (bantları ve yeni engelleri tek tek gösterir) ---
30   -           Aroma       -
40   -           Aroma       -
50   -           Aroma       -
70   -           Kasa        Aroma
90   KasaYigini  KasaYigini  Aroma
110  Silindir    Silindir    Silindir
110  -           AromaHava   -
130  Kanca       Kanca       Kanca
130  -           AromaAlt    -
 
// --- B: Karışım ---
155  Aroma       KasaYigini  Aroma
175  Kasa        Aroma       Kasa
195  Kanca       Kanca       Aroma
215  Silindir    KasaYigini  Silindir
215  AromaHava   -           -
235  Aroma       Silindir    Aroma
255  KasaYigini  Aroma       KasaYigini
275  Kanca       Kanca       Kanca
275  -           -           AromaAlt
 
// --- C: Son koşu ---
300  Silindir    Aroma       Silindir
315  KasaYigini  -           Aroma
330  Kanca       Kanca       Kanca
345  Aroma       KasaYigini  Aroma
360  Kasa        Kasa        Kasa
360  -           AromaHava   -
380  Aroma       -           Aroma
400  KasaYigini  Aroma       KasaYigini
";
 
    // ======================= PREFAB'LAR =======================
 
    [MenuItem("Caydirma/Bolum 2 Prefablarini Olustur")]
    private static void PrefablariOlustur()
    {
        Klasor("Assets/Prefabs"); Klasor("Assets/Prefabs/Bolum2");
 
        Material metal = Malzeme("Metal", "#8d99a6", 0.8f, 0.6f);
        Material koyuMetal = Malzeme("KoyuMetal", "#4a525a", 0.8f, 0.5f);
        Material tahta = Malzeme("Tahta", "#b07a3f");
        Material koyuTahta = Malzeme("KoyuTahta", "#7a4f24");
        Material sari = Malzeme("UyariSari", "#f2b705");
        Material siyah = Malzeme("UyariSiyah", "#222222");
 
        // Kıvırma silindiri: alçak, zıplanır. Görünüş döner.
        Kaydet("Silindir", new Vector3(1.8f, 0.6f, 0.6f), true, (g) =>
        {
            Transform don = Grup("Donen", g);
            don.gameObject.AddComponent<Donme>().Ayarla(Vector3.right, -400f);
            Parca(PrimitiveType.Cylinder, "Silindir", don, Vector3.zero, new Vector3(0.6f, 0.9f, 0.6f), metal, new Vector3(0, 0, 90));
            for (int i = 0; i < 4; i++)
            {
                Transform cizgi = Grup("Cizgi", don);
                cizgi.localEulerAngles = new Vector3(i * 45f, 0, 0);
                Parca(PrimitiveType.Cube, "Oluk", cizgi, Vector3.zero, new Vector3(1.82f, 0.62f, 0.05f), koyuMetal);
            }
            foreach (int yon in new[] { -1, 1 })
                Parca(PrimitiveType.Cylinder, "Kapak", g, new Vector3(yon * 0.95f, 0, 0), new Vector3(0.7f, 0.06f, 0.7f), koyuMetal, new Vector3(0, 0, 90));
        });
 
        // Tek çay kasası: alçak, zıplanır.
        Kaydet("Kasa", new Vector3(1.4f, 0.8f, 1f), true, (g) => KasaModeli(g, Vector3.zero, new Vector3(1.4f, 0.8f, 1f), tahta, koyuTahta));
 
        // Kasa yığını: şeridi kapatır, yana kaçılır.
        Kaydet("KasaYigini", new Vector3(1.8f, 3f, 1.4f), true, (g) =>
        {
            Vector3 k = new Vector3(0.88f, 0.98f, 1.3f);
            for (int kat = 0; kat < 3; kat++)
                for (int s = 0; s < 2; s++)
                    KasaModeli(g, new Vector3((s - 0.5f) * 0.9f, -1f + kat * 1f, 0), k, tahta, koyuTahta);
        });
 
        // Vinç kancası: yüksekte, eğilerek geçilir. Sarı-siyah uyarı kirişi + zincir + kanca.
        Kaydet("Kanca", new Vector3(1.8f, 1f, 0.5f), true, (g) =>
        {
            for (int i = 0; i < 6; i++)
                Parca(PrimitiveType.Cube, "Serit", g, new Vector3(-0.75f + i * 0.3f, 0, 0), new Vector3(0.3f, 0.9f, 0.5f), i % 2 == 0 ? sari : siyah);
            Parca(PrimitiveType.Cylinder, "Zincir", g, new Vector3(0, 3.3f, 0), new Vector3(0.08f, 3f, 0.08f), koyuMetal);
            Parca(PrimitiveType.Cube, "Kanca", g, new Vector3(0, -0.42f, -0.1f), new Vector3(0.15f, 0.25f, 0.15f), metal);
        });
 
        // Aroma damlası: parlayan amber çay damlası, yanında taze yaprak, etrafında altın koku kıvrımları.
        string yol = PrefabKlasoru + "Aroma.prefab";
        GameObject aroma = new GameObject("Aroma");
        SphereCollider sc = aroma.AddComponent<SphereCollider>();
        sc.radius = 0.4f; sc.isTrigger = true;
        aroma.AddComponent<Odul>();
        Material amber = Isikli("AromaAmber", "#ff9a1a", 1.2f);
        amber.SetFloat("_Smoothness", 0.95f);
        Material amberAcik = Isikli("AromaParlak", "#ffd27a", 1.5f);
        Material kivrim = Isikli("AromaKivrim", "#ffd56b", 2.5f);
        Material yaprak = Malzeme("AromaYaprak", "#6cc43a", 0f, 0.6f);
        Material damar = Malzeme("AromaYaprakDamar", "#3f8a22");
 
        Transform ag = Grup("Gorunum", aroma.transform);
        // Damla gövdesi: yuvarlak alt + sivrilen üst
        Parca(PrimitiveType.Sphere, "Govde", ag, new Vector3(0, -0.08f, 0), new Vector3(0.5f, 0.5f, 0.5f), amber);
        Parca(PrimitiveType.Sphere, "Ust1", ag, new Vector3(0, 0.1f, 0), new Vector3(0.36f, 0.4f, 0.36f), amber);
        Parca(PrimitiveType.Sphere, "Ust2", ag, new Vector3(0, 0.26f, 0), new Vector3(0.2f, 0.3f, 0.2f), amber);
        Parca(PrimitiveType.Sphere, "Uc", ag, new Vector3(0, 0.38f, 0), new Vector3(0.08f, 0.16f, 0.08f), amberAcik);
        // Parlama lekesi
        Parca(PrimitiveType.Sphere, "Parlama", ag, new Vector3(-0.11f, 0f, -0.2f), new Vector3(0.08f, 0.18f, 0.04f), amberAcik, new Vector3(0, 0, -15));
        // Yandaki taze yaprak
        Parca(PrimitiveType.Sphere, "Yaprak", ag, new Vector3(0.24f, -0.16f, -0.12f), new Vector3(0.3f, 0.13f, 0.03f), yaprak, new Vector3(0, 20, 35));
        Parca(PrimitiveType.Cube, "YaprakDamar", ag, new Vector3(0.24f, -0.16f, -0.135f), new Vector3(0.26f, 0.012f, 0.01f), damar, new Vector3(0, 20, 35));
        // Etrafında yükselen koku kıvrımları (küçük parlak noktalardan spiral)
        for (int i = 0; i < 14; i++)
        {
            float a = i * 0.75f;
            float r = 0.34f + i * 0.012f;
            Vector3 nokta = new Vector3(Mathf.Cos(a) * r, -0.25f + i * 0.055f, Mathf.Sin(a) * r);
            Parca(PrimitiveType.Sphere, "Koku", ag, nokta, Vector3.one * (0.06f - i * 0.0025f), kivrim);
        }
        PrefabUtility.SaveAsPrefabAsset(aroma, yol);
        Object.DestroyImmediate(aroma);
 
        AssetDatabase.SaveAssets();
        Debug.Log("Bolum2Kurucu: prefab'lar Assets/Prefabs/Bolum2 klasörüne kaydedildi.");
    }
 
    private static void KasaModeli(Transform g, Vector3 merkez, Vector3 b, Material tahta, Material koyu)
    {
        Parca(PrimitiveType.Cube, "Kasa", g, merkez, b * 0.96f, tahta);
        // Kenar çıtaları
        foreach (int y in new[] { -1, 1 })
            Parca(PrimitiveType.Cube, "Cita", g, merkez + new Vector3(0, y * b.y * 0.42f, -b.z * 0.49f), new Vector3(b.x, b.y * 0.12f, 0.04f), koyu);
        Parca(PrimitiveType.Cube, "Capraz", g, merkez + new Vector3(0, 0, -b.z * 0.49f), new Vector3(b.x * 1.05f, b.y * 0.1f, 0.04f), koyu, new Vector3(0, 0, Mathf.Atan2(b.y, b.x) * Mathf.Rad2Deg));
    }
 
    /// <summary>Engel prefab'ı: kök objede kutu collider + Engel tag'i, görünüş "Gorunum" altında (collider'sız).</summary>
    private static void Kaydet(string ad, Vector3 boyut, bool engel, Action<Transform> gorunum)
    {
        GameObject kok = new GameObject(ad);
        BoxCollider bc = kok.AddComponent<BoxCollider>();
        bc.size = boyut;
        if (engel) kok.tag = "Engel";
        gorunum(Grup("Gorunum", kok.transform));
        PrefabUtility.SaveAsPrefabAsset(kok, PrefabKlasoru + ad + ".prefab");
        Object.DestroyImmediate(kok);
    }
 
    // ======================= YERLEŞİM =======================
 
    [MenuItem("Caydirma/Bolum 2 Yerlesimini Kur")]
    private static void YerlesimKur()
    {
        Transform engeller = GrupBul("Engeller");
        Transform aromalar = GrupBul("Aromalar");
        Transform bantlar = GrupBul("Bantlar");
        Temizle(engeller); Temizle(aromalar); Temizle(bantlar);
 
        BantlariKur(bantlar);
 
        int engelSayisi = 0, aromaSayisi = 0;
        foreach (string ham in Yerlesim.Split('\n'))
        {
            string satir = ham.Trim();
            if (satir.Length == 0 || satir.StartsWith("//")) continue;
            string[] p = satir.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
            if (p.Length != 4) { Debug.LogWarning("Bolum2Kurucu: 4 sütun olmalı: " + satir); continue; }
            float z = float.Parse(p[0], CultureInfo.InvariantCulture);
 
            for (int serit = 0; serit < 3; serit++)
            {
                string tur = p[serit + 1];
                if (tur == "-") continue;
                if (!Turler.TryGetValue(tur, out var bilgi)) { Debug.LogWarning("Bolum2Kurucu: bilinmeyen ad " + tur); continue; }
 
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabKlasoru + bilgi.prefab + ".prefab");
                if (prefab == null)
                {
                    Debug.LogError("Bolum2Kurucu: önce 'Caydirma > Bolum 2 Prefablarini Olustur' menüsüne bas.");
                    return;
                }
                bool aromaMi = bilgi.prefab == "Aroma";
                GameObject o = (GameObject)PrefabUtility.InstantiatePrefab(prefab, aromaMi ? aromalar : engeller);
                o.transform.position = new Vector3(SeritX[serit], bilgi.y, z);
                o.name = tur + "_Z" + z;
                Undo.RegisterCreatedObjectUndo(o, "Bolum 2 yerlesimi");
                if (aromaMi) aromaSayisi++; else engelSayisi++;
            }
        }
 
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log($"Bolum2Kurucu: {engelSayisi} engel, {aromaSayisi} aroma ve bantlar yerleştirildi.");
    }
 
    private static void BantlariKur(Transform grup)
    {
        Material bantMalzeme = Malzeme("Bant", "#3a3f45", 0.2f, 0.3f);
        Material korkuluk = Malzeme("Korkuluk", "#f2b705", 0.3f, 0.4f);
        Material hizliOk = Malzeme("OkHizli", "#4cd964");
        Material yavasOk = Malzeme("OkYavas", "#ff5a4f");
        Material durOk = Malzeme("OkDuran", "#9aa3ab");
 
        foreach (string ham in Bantlar.Split('\n'))
        {
            string satir = ham.Trim();
            if (satir.Length == 0) continue;
            string[] p = satir.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
            float z0 = float.Parse(p[0], CultureInfo.InvariantCulture);
            float z1 = float.Parse(p[1], CultureInfo.InvariantCulture);
 
            for (int serit = 0; serit < 3; serit++)
            {
                Bant.Tur tur = p[serit + 2] == "H" ? Bant.Tur.Hizli : p[serit + 2] == "Y" ? Bant.Tur.Yavas : Bant.Tur.Dur;
                float carpan = tur == Bant.Tur.Hizli ? 1.35f : tur == Bant.Tur.Yavas ? 0.7f : 1f;
                float okHizi = tur == Bant.Tur.Hizli ? 8f : tur == Bant.Tur.Yavas ? -4f : 0f;
                Material okMalzeme = tur == Bant.Tur.Hizli ? hizliOk : tur == Bant.Tur.Yavas ? yavasOk : durOk;
 
                GameObject bant = new GameObject($"Bant_{tur}_Z{z0}");
                bant.transform.SetParent(grup, false);
                bant.transform.position = new Vector3(SeritX[serit], 0f, z0);
                Undo.RegisterCreatedObjectUndo(bant, "Bant");
 
                float uzunluk = z1 - z0;
                Parca(PrimitiveType.Cube, "Yuzey", bant.transform, new Vector3(0, 0.01f, uzunluk / 2f), new Vector3(1.8f, 0.02f, uzunluk - 0.2f), bantMalzeme);
 
                Transform oklar = Grup("Oklar", bant.transform);
                bool ileri = tur != Bant.Tur.Yavas;
                for (float z = 2f; z < uzunluk - 1f; z += 4f)
                {
                    Transform ok = Grup("Ok", oklar);
                    ok.localPosition = new Vector3(0, 0.03f, z);
                    float aci = ileri ? 35f : -35f;
                    Parca(PrimitiveType.Cube, "Sol", ok, new Vector3(-0.25f, 0, 0), new Vector3(0.7f, 0.01f, 0.15f), okMalzeme, new Vector3(0, -aci, 0));
                    Parca(PrimitiveType.Cube, "Sag", ok, new Vector3(0.25f, 0, 0), new Vector3(0.7f, 0.01f, 0.15f), okMalzeme, new Vector3(0, aci, 0));
                }
 
                bant.AddComponent<Bant>().Ayarla(tur, carpan, okHizi, z0, z1, oklar);
            }
 
            // Bant korkulukları (yolun iki kenarı)
            foreach (float x in new[] { -3.2f, 3.2f })
                Parca(PrimitiveType.Cube, "Korkuluk", grup, new Vector3(x, 0.4f, (z0 + z1) / 2f), new Vector3(0.15f, 0.15f, z1 - z0), korkuluk);
        }
    }
 
    // ======================= DEKOR =======================
 
    [MenuItem("Caydirma/Bolum 2 Dekorunu Kur")]
    private static void DekorKur()
    {
        GameObject eski = GameObject.Find("Dekor");
        if (eski != null) Undo.DestroyObjectImmediate(eski);
        Transform kok = new GameObject("Dekor").transform;
        Undo.RegisterCreatedObjectUndo(kok.gameObject, "Bolum 2 Dekoru");
 
        Material zemin = Malzeme("Zemin", "#5c6166", 0.4f, 0.35f);
        Material duvar = Malzeme("Duvar", "#7d8288");
        Material turuncu = Malzeme("UyariTuruncu", "#e07b1a");
        Material bakir = Malzeme("Bakir", "#a0522d", 0.7f, 0.5f);
        Material boru = Malzeme("Boru", "#9aa3ab", 0.7f, 0.5f);
        Material kiris = Malzeme("Kiris", "#4a525a", 0.6f, 0.4f);
        Material makine = Malzeme("Makine", "#3d6b5a", 0.3f, 0.4f);
        Material lamba = Isikli("Lamba", "#ffb347", 2f);
        Material firinIsik = Isikli("FirinIsik", "#ff6a1a", 2.5f);
        Material firin = Malzeme("Firin", "#3b2f2a", 0.3f, 0.3f);
        Material yesilYaprak = Malzeme("YiginYesil", "#5aa83a");
        Material kuruYaprak = Malzeme("YiginKuru", "#5a3a1e");
 
        // Zemin ve duvarlar
        Parca(PrimitiveType.Cube, "Zemin", kok, new Vector3(0, -0.56f, 300f), new Vector3(60f, 1f, 800f), zemin);
        foreach (int yon in new[] { -1, 1 })
        {
            Parca(PrimitiveType.Cube, "Duvar", kok, new Vector3(yon * 14f, 6f, 230f), new Vector3(1f, 12f, 520f), duvar);
            Parca(PrimitiveType.Cube, "UyariSeridi", kok, new Vector3(yon * 13.45f, 1f, 230f), new Vector3(0.1f, 0.5f, 520f), turuncu);
            Parca(PrimitiveType.Cylinder, "Boru", kok, new Vector3(yon * 12.8f, 4f, 230f), new Vector3(0.6f, 260f, 0.6f), bakir, new Vector3(90, 0, 0));
            Parca(PrimitiveType.Cylinder, "Boru", kok, new Vector3(yon * 12.8f, 5.2f, 230f), new Vector3(0.4f, 260f, 0.4f), boru, new Vector3(90, 0, 0));
        }
        Parca(PrimitiveType.Cube, "ArkaDuvar", kok, new Vector3(0, 6f, 492f), new Vector3(30f, 12f, 1f), duvar);
 
        // Tavan kirişleri ve lambalar
        for (float z = 0f; z < 490f; z += 20f)
        {
            Parca(PrimitiveType.Cube, "Kiris", kok, new Vector3(0, 11f, z), new Vector3(28f, 0.5f, 0.6f), kiris);
            Parca(PrimitiveType.Cube, "Lamba", kok, new Vector3(0, 10.5f, z), new Vector3(1.6f, 0.2f, 0.6f), lamba);
        }
 
        // Yan makineler ve yan bantlardaki yaprak yığınları (başta yeşil, kurutmada kahverengi)
        UnityEngine.Random.InitState(2);
        for (float z = 10f; z < 440f; z += 22f)
            foreach (int yon in new[] { -1, 1 })
            {
                float x = yon * UnityEngine.Random.Range(7f, 10f);
                if (z < 300f) // kurutma bölgesinde yanlarda fırınlar var
                {
                    Parca(PrimitiveType.Cube, "Makine", kok, new Vector3(x, 1.5f, z), new Vector3(3f, 3f, 4f), makine);
                    Parca(PrimitiveType.Cube, "MakineSerit", kok, new Vector3(x, 2.6f, z - 2.01f), new Vector3(3f, 0.25f, 0.05f), turuncu);
                }
                Parca(PrimitiveType.Cube, "YanBant", kok, new Vector3(yon * 4.8f, 0.5f, z + 8f), new Vector3(1.6f, 0.3f, 10f), kiris);
                Material yigin = z < 300f ? yesilYaprak : kuruYaprak;
                Parca(PrimitiveType.Sphere, "Yigin", kok, new Vector3(yon * 4.8f, 0.75f, z + 8f), new Vector3(1.4f, 0.5f, 3f), yigin);
            }
 
        // Bölge tabelaları (yaprağın geçtiği işlemler)
        Tabela(kok, 20f, "SOLDURMA", "#2e7d32");
        Tabela(kok, 150f, "KIVIRMA", "#e07b1a");
        Tabela(kok, 300f, "KURUTMA", "#8b3a1a");
 
        // Kurutma fırını: yolun üstünde turuncu ışıklı kemerler + yanlarda dev fırınlar
        for (float z = 305f; z < 435f; z += 10f)
        {
            foreach (int yon in new[] { -1, 1 })
                Parca(PrimitiveType.Cube, "KemerAyak", kok, new Vector3(yon * 3.9f, 3f, z), new Vector3(0.4f, 6f, 0.4f), firin);
            Parca(PrimitiveType.Cube, "KemerUst", kok, new Vector3(0, 6.2f, z), new Vector3(8.2f, 0.4f, 0.4f), firinIsik);
        }
        foreach (int yon in new[] { -1, 1 })
            for (float z = 310f; z < 430f; z += 30f)
            {
                Parca(PrimitiveType.Cube, "Firin", kok, new Vector3(yon * 9f, 4f, z), new Vector3(6f, 8f, 20f), firin);
                Parca(PrimitiveType.Cube, "FirinPencere", kok, new Vector3(yon * 5.95f, 3f, z), new Vector3(0.1f, 2f, 12f), firinIsik);
            }
 
        PaketlemeMakinesi(kok, turuncu, kiris);
        IcMekanAyarlari();
 
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
        Debug.Log("Bolum2Kurucu: fabrika dekoru kuruldu.");
    }
 
    private static void Tabela(Transform kok, float z, string yazi, string renk)
    {
        Material direk = Malzeme("Kiris", "#4a525a", 0.6f, 0.4f);
        Material pano = Malzeme("Tabela_" + yazi, renk);
        Transform t = Grup("Tabela_" + yazi, kok);
        t.position = new Vector3(0, 0, z);
        foreach (int yon in new[] { -1, 1 })
            Parca(PrimitiveType.Cube, "Direk", t, new Vector3(yon * 3.9f, 3.2f, 0), new Vector3(0.3f, 6.4f, 0.3f), direk);
        Parca(PrimitiveType.Cube, "Kiris", t, new Vector3(0, 6.3f, 0), new Vector3(8.2f, 0.4f, 0.4f), direk);
        Parca(PrimitiveType.Cube, "Pano", t, new Vector3(0, 5.3f, 0), new Vector3(5.5f, 1.4f, 0.15f), pano);
        Yazi(t, new Vector3(0, 5.3f, -0.1f), yazi, 9f);
    }
 
    private static void PaketlemeMakinesi(Transform kok, Material turuncu, Material kiris)
    {
        // Bitiş: hattın sonundaki paketleme makinesi. Varis'in küpü gizlenir, trigger'ı çalışmaya devam eder.
        GameObject varis = GameObject.Find("Varis");
        float z = 445f;
        if (varis != null)
        {
            z = varis.transform.position.z;
            MeshRenderer r = varis.GetComponent<MeshRenderer>();
            if (r != null) { Undo.RecordObject(r, "Varis gizle"); r.enabled = false; }
        }
 
        Material govde = Malzeme("PaketMakinesi", "#2f6f8f", 0.4f, 0.5f);
        Material agiz = Malzeme("MakineAgzi", "#111111");
        Transform m = Grup("PaketlemeMakinesi", kok);
        m.position = new Vector3(0, 0, z + 2.5f);
 
        foreach (int yon in new[] { -1, 1 })
            Parca(PrimitiveType.Cube, "Yan", m, new Vector3(yon * 3.25f, 3f, 0), new Vector3(1.5f, 6f, 5f), govde);
        Parca(PrimitiveType.Cube, "Ust", m, new Vector3(0, 4.75f, 0), new Vector3(5f, 2.5f, 5f), govde);
        Parca(PrimitiveType.Cube, "Agiz", m, new Vector3(0, 1.75f, 0.5f), new Vector3(5f, 3.5f, 4f), agiz);
        for (int i = 0; i < 8; i++)
            Parca(PrimitiveType.Cube, "Serit", m, new Vector3(-2.2f + i * 0.63f, 3.65f, -2.52f), new Vector3(0.63f, 0.3f, 0.05f), i % 2 == 0 ? turuncu : agiz);
        Parca(PrimitiveType.Cylinder, "Huni", m, new Vector3(0, 7f, 0), new Vector3(3.5f, 1f, 3.5f), kiris);
        Parca(PrimitiveType.Cylinder, "HuniBoyun", m, new Vector3(0, 6.2f, 0), new Vector3(1.4f, 0.5f, 1.4f), kiris);
        Yazi(m, new Vector3(0, 4.9f, -2.53f), "PAKETLEME", 9f);
    }
 
    private static void IcMekanAyarlari()
    {
        Color sis;
        ColorUtility.TryParseHtmlString("#8f8a80", out sis);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = sis;
        RenderSettings.fogStartDistance = 40f;
        RenderSettings.fogEndDistance = 260f;
 
        Camera kamera = Camera.main;
        if (kamera != null)
        {
            Undo.RecordObject(kamera, "Kamera");
            kamera.clearFlags = CameraClearFlags.SolidColor;
            kamera.backgroundColor = sis;
        }
 
        foreach (Light l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            if (l.type == LightType.Directional)
            {
                Undo.RecordObject(l, "Isik");
                Undo.RecordObject(l.transform, "Isik");
                ColorUtility.TryParseHtmlString("#ffe2b8", out Color c);
                l.color = c;
                l.intensity = 1f;
                l.transform.rotation = Quaternion.Euler(60f, -20f, 0f);
                break;
            }
    }
 
    private static void Yazi(Transform ebeveyn, Vector3 konum, string metin, float boyut)
    {
        GameObject go = new GameObject("Yazi");
        go.transform.SetParent(ebeveyn, false);
        go.transform.localPosition = konum;
        TextMeshPro tmp = go.AddComponent<TextMeshPro>();
        tmp.text = metin;
        tmp.fontSize = boyut;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        tmp.rectTransform.sizeDelta = new Vector2(5.4f, 1.3f);
        // Tek satır kalsın, kutuya sığacak kadar küçülsün.
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        tmp.enableAutoSizing = true;
        tmp.fontSizeMin = 0.5f;
        tmp.fontSizeMax = tmp.fontSize;
    }
 
    private static Material Isikli(string ad, string hex, float guc)
    {
        Material m = Malzeme(ad, hex);
        ColorUtility.TryParseHtmlString(hex, out Color c);
        m.EnableKeyword("_EMISSION");
        m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        if (m.HasProperty("_EmissionColor")) m.SetColor("_EmissionColor", c * guc);
        EditorUtility.SetDirty(m);
        return m;
    }
 
    // ======================= Yardımcılar =======================
 
    private static Transform GrupBul(string ad)
    {
        GameObject g = GameObject.Find(ad);
        if (g == null) { g = new GameObject(ad); Undo.RegisterCreatedObjectUndo(g, "Bolum 2"); }
        return g.transform;
    }
 
    private static void Temizle(Transform grup)
    {
        for (int i = grup.childCount - 1; i >= 0; i--)
            Undo.DestroyObjectImmediate(grup.GetChild(i).gameObject);
    }
 
    private static Transform Grup(string ad, Transform ebeveyn)
    {
        Transform t = new GameObject(ad).transform;
        t.SetParent(ebeveyn, false);
        return t;
    }
 
    private static void Parca(PrimitiveType tip, string ad, Transform ebeveyn, Vector3 konum, Vector3 olcek, Material m, Vector3 aci = default)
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
 
    private static void Klasor(string yol)
    {
        if (AssetDatabase.IsValidFolder(yol)) return;
        int i = yol.LastIndexOf('/');
        AssetDatabase.CreateFolder(yol.Substring(0, i), yol.Substring(i + 1));
    }
 
    private static Material Malzeme(string ad, string hex, float metal = 0f, float parlaklik = 0.15f)
    {
        Klasor("Assets/Materials"); Klasor(MalzemeKlasoru);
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
 