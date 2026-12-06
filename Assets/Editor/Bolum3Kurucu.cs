using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

/// <summary>
/// Market bolumu kurucusu.
/// Menu: Caydirma > Bolum 3
/// </summary>
public static class Bolum3Kurucu
{
    private const string PrefabKlasoru = "Assets/Prefabs/Bolum3/";
    private const string MalzemeKlasoru = "Assets/Materials/Bolum3";
    private const float YolUzunlugu = 320f;
    private const float CayHizi = 11.5f;

    // Her satirda Z konumu ve uc serit bulunur.
    // Ticket dagilimi ayri olarak 20 adet olacak sekilde yapilir.
    private static readonly string[,] EngelPlani =
    {
        { "22", "IslakZemin", "-", "-" },
        { "38", "-", "IndirimKazasi", "-" },
        { "55", "SutDokulmesi", "-", "-" },
        { "72", "-", "YagDokulmesi", "-" },
        { "89", "-", "-", "DusenKoliler" },
        { "106", "MeyveKulesi", "-", "-" },
        { "123", "-", "DevrilenAraba", "-" },
        { "140", "-", "-", "KoliYigini" },
        { "157", "MeyveKulesi", "-", "-" },
        { "174", "-", "IslakZemin", "-" },
        { "191", "SepetKazasi", "-", "-" },
        { "208", "-", "-", "DusenKoliler" },
        { "225", "-", "SutDokulmesi", "-" },
        { "242", "MeyveKulesi", "-", "-" },
        { "259", "-", "YagDokulmesi", "-" },
        { "276", "-", "DevrilenAraba", "-" },
        { "293", "KoliYigini", "-", "-" }
    };

    [MenuItem("Caydirma/Bolum 3/1 Bolumu Hazirla")]
    private static void Hazirla()
    {
        GameObject player = GameObject.Find("Player");
        GameObject yonetici = GameObject.Find("BolumYoneticisi");
        if (player == null || yonetici == null)
        {
            EditorUtility.DisplayDialog("Bolum 3", "Player ve BolumYoneticisi sahnede bulunamadi.", "Tamam");
            return;
        }

        foreach (string ad in new[] { "Dekor", "Engeller", "Oduller" })
        {
            GameObject eski = GameObject.Find(ad);
            if (eski != null) Undo.DestroyObjectImmediate(eski);
        }

        GameObject yol = GameObject.Find("Yol");
        if (yol != null)
        {
            Undo.RecordObject(yol.transform, "Market yolu");
            yol.transform.position = new Vector3(0f, -0.5f, YolUzunlugu / 2f);
            yol.transform.localScale = new Vector3(6.8f, 1f, YolUzunlugu + 16f);
        }

        GameObject varis = GameObject.Find("Varis");
        if (varis != null)
        {
            Undo.RecordObject(varis.transform, "Market varis");
            varis.transform.position = new Vector3(0f, 1f, YolUzunlugu - 4f);
        }

        Ayarla(player.GetComponent<PlayerController>(), "ileriHiz", CayHizi);
        BolumYoneticisi by = yonetici.GetComponent<BolumYoneticisi>();
        Ayarla(by, "bolumNumarasi", 3);
        Ayarla(by, "bolumSuresi", 45f);
        Ayarla(by, "ikiYildizIcinOdul", 5);
        Ayarla(by, "ucYildizIcinOdul", 10);

        DonusumBileseniniBagla(player);
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("Bolum 3 ayarlari yapildi.");
    }

    [MenuItem("Caydirma/Bolum 3/2 Prefablari Olustur")]
    private static void Prefablar()
    {
        KlasorleriHazirla();
        Debug.Log("Market engelleri artik sahneye dogrudan gercekci modeller olarak kuruluyor.");
    }

    [MenuItem("Caydirma/Bolum 3/3 Dekoru ve Yerlesimi Kur")]
    private static void DekorVeYerlesim()
    {
        KlasorleriHazirla();
        foreach (string ad in new[] { "Dekor", "Engeller", "Oduller" })
        {
            GameObject eski = GameObject.Find(ad);
            if (eski != null) Undo.DestroyObjectImmediate(eski);
        }

        Random.InitState(303);
        Transform dekor = YeniGrup("Dekor");
        Transform engeller = YeniGrup("Engeller");
        Transform oduller = YeniGrup("Oduller");

        MarketiKur(dekor);
        EngelPlaniniKur(engeller);
        AltinlariKur(oduller); // Tam 20 ticket
        TemizlikLevhalariniKur(dekor);

        GameObject player = GameObject.Find("Player");
        if (player != null) DonusumBileseniniBagla(player);

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
        Debug.Log("Market kuruldu. Oduller grubunda tam 20 ticket var.");
    }

    private static void EngelPlaniniKur(Transform kok)
    {
        float[] serit = { -2f, 0f, 2f };
        for (int i = 0; i < EngelPlani.GetLength(0); i++)
        {
            float z = float.Parse(EngelPlani[i, 0], System.Globalization.CultureInfo.InvariantCulture);
            for (int s = 0; s < 3; s++)
            {
                string tur = EngelPlani[i, s + 1];
                if (tur == "-") continue;
                Vector3 p = new Vector3(serit[s], 0f, z);

                switch (tur)
                {
                    case "IslakZemin": IslakZeminKur(kok, p); break;
                    case "IndirimKazasi": IndirimKazasiKur(kok, p); break;
                    case "SutDokulmesi": DokulenSiviKur(kok, p, true); break;
                    case "YagDokulmesi": DokulenSiviKur(kok, p, false); break;
                    case "DusenKoliler": DusenKolilerKur(kok, p); break;
                    case "MeyveKulesi": MeyveKulesiKur(kok, p); break;
                    case "DevrilenAraba": AlisverisArabasiKur(kok, p); break;
                    case "KoliYigini": KoliYiginiKur(kok, p); break;
                    case "SepetKazasi": SepetKazasiKur(kok, p); break;
                }
            }
        }
    }

    private static void IslakZeminKur(Transform kok, Vector3 p)
    {
        Material sari = Mat("UyariSari", "#f5cf27");
        Material siyah = Mat("UyariSiyah", "#202020");
        Material su = Mat("IslakZeminParlak", "#9acbd8", 0.1f, 0.92f);

        Transform g = Grup("IslakZemin_gercekci", kok);
        g.position = p;
        Parca(PrimitiveType.Cube, "IslakParlakAlan", g, new Vector3(0, 0.025f, 0), new Vector3(1.85f, 0.035f, 3.2f), su);
        Parca(PrimitiveType.Cube, "SuBirintisiSol", g, new Vector3(-0.48f, 0.045f, 0.4f), new Vector3(0.62f, 0.025f, 1.1f), su);
        Parca(PrimitiveType.Cube, "SuBirintisiSag", g, new Vector3(0.5f, 0.045f, -0.55f), new Vector3(0.75f, 0.025f, 0.8f), su);
        UyariLevhasiniEkle(g, new Vector3(0.72f, 0f, -1.15f), sari, siyah);

        BoxCollider bc = g.gameObject.AddComponent<BoxCollider>();
        bc.isTrigger = true;
        bc.size = new Vector3(1.8f, 0.5f, 3.2f);
        MarketZeminEtki etki = g.gameObject.AddComponent<MarketZeminEtki>();
        etki.EtkiyiAyarla(MarketZeminEtki.EtkiTipi.Kaygan, 0.78f, 2.4f);
    }

    private static void UyariLevhasiniEkle(Transform g, Vector3 p, Material sari, Material siyah)
    {
        Transform l = Grup("KatlanirKayganZeminLevhasÄ±", g);
        l.localPosition = p;
        l.localRotation = Quaternion.Euler(0f, -12f, 0f);
        Parca(PrimitiveType.Cube, "SariLevha", l, new Vector3(0, 0.58f, 0), new Vector3(0.72f, 1.05f, 0.09f), sari);
        Parca(PrimitiveType.Cube, "UyariSeridi", l, new Vector3(0, 0.82f, -0.052f), new Vector3(0.56f, 0.08f, 0.025f), siyah);
        Parca(PrimitiveType.Cube, "SolAyak", l, new Vector3(-0.27f, 0.12f, 0), new Vector3(0.09f, 0.24f, 0.42f), siyah);
        Parca(PrimitiveType.Cube, "SagAyak", l, new Vector3(0.27f, 0.12f, 0), new Vector3(0.09f, 0.24f, 0.42f), siyah);
        TextMesh t = new GameObject("DikkatYazisi").AddComponent<TextMesh>();
        t.transform.SetParent(l, false);
        t.transform.localPosition = new Vector3(0, 0.48f, -0.06f);
        t.text = "DIKKAT\nKAYGAN";
        t.fontSize = 28;
        t.characterSize = 0.07f;
        t.anchor = TextAnchor.MiddleCenter;
        t.alignment = TextAlignment.Center;
        t.color = Color.black;
    }

    private static void IndirimKazasiKur(Transform kok, Vector3 p)
    {
        Material kirmizi = Mat("IndirimKirmizi", "#d92727");
        Material beyaz = Mat("IndirimBeyaz", "#fff3df");
        Material karton = Mat("Karton", "#b9824d");
        Transform g = Grup("DevrilmisIndirimStandÄ±", kok);
        g.position = p;
        Parca(PrimitiveType.Cube, "DevrilmisPano", g, new Vector3(0, 0.12f, 0), new Vector3(1.9f, 0.16f, 1.35f), kirmizi, new Vector3(8, 0, 12));
        Parca(PrimitiveType.Cube, "PanoBeyazYaziAlani", g, new Vector3(0, 0.22f, 0), new Vector3(1.5f, 0.025f, 0.9f), beyaz);
        TextMesh t = new GameObject("IndirimYazisi").AddComponent<TextMesh>();
        t.transform.SetParent(g, false);
        t.transform.localPosition = new Vector3(0, 0.25f, 0);
        t.transform.localRotation = Quaternion.Euler(90, 0, 0);
        t.text = "%50 INDIRIM";
        t.fontSize = 42;
        t.characterSize = 0.09f;
        t.anchor = TextAnchor.MiddleCenter;
        t.color = Color.red;

        for (int i = 0; i < 9; i++)
        {
            float x = Random.Range(-0.9f, 0.9f);
            float z = Random.Range(-1.5f, 1.5f);
            Transform urun = Grup("DagilmisIndirimUrunu", g);
            urun.localPosition = new Vector3(x, 0.18f, z);
            urun.localRotation = Quaternion.Euler(Random.Range(-25, 25), Random.Range(0, 360), Random.Range(-35, 35));
            Parca(PrimitiveType.Cube, "Paket", urun, Vector3.zero, new Vector3(0.28f, 0.38f, 0.2f), i % 2 == 0 ? karton : beyaz);
            Parca(PrimitiveType.Cube, "RenkliEtiket", urun, new Vector3(0, 0, -0.105f), new Vector3(0.2f, 0.18f, 0.015f), i % 2 == 0 ? beyaz : kirmizi);
        }
        EngelCollider(g, new Vector3(1.9f, 0.65f, 2.8f));
    }

    private static void DokulenSiviKur(Transform kok, Vector3 p, bool sut)
    {
        Material ambalaj = Mat(sut ? "SutKutusuBeyaz" : "YagTenekesi", sut ? "#f4f0e5" : "#e6ad22");
        Material sivi = Mat(sut ? "DokulenSut" : "DokulenYag", sut ? "#fffdf0" : "#d69a18", 0.05f, 0.92f);
        Material etiket = Mat(sut ? "SutEtiketi" : "YagEtiketi", sut ? "#2874b8" : "#c83a24");
        Transform g = Grup(sut ? "YereDokulmusSut" : "YereDokulmusYag", kok);
        g.position = p;

        // Yere yayilan, kenarlari farkli boyutlarda sivi parcalari.
        Parca(PrimitiveType.Cylinder, "AnaSiviBirintisi", g, new Vector3(0.12f, 0.035f, 0.15f), new Vector3(1.25f, 0.035f, 1.45f), sivi);
        Parca(PrimitiveType.Cylinder, "SiviUzantisi1", g, new Vector3(-0.55f, 0.04f, 0.72f), new Vector3(0.62f, 0.035f, 0.72f), sivi);
        Parca(PrimitiveType.Cylinder, "SiviUzantisi2", g, new Vector3(0.58f, 0.04f, -0.62f), new Vector3(0.7f, 0.035f, 0.55f), sivi);
        for (int i = 0; i < 7; i++)
            Parca(PrimitiveType.Sphere, "SiviDamla", g, new Vector3(Random.Range(-0.9f, 0.9f), 0.07f, Random.Range(-1.25f, 1.25f)), Vector3.one * Random.Range(0.08f, 0.16f), sivi);

        Transform kutu = Grup(sut ? "YanikSutKutusu" : "DevrilmisYagTenekesi", g);
        kutu.localPosition = new Vector3(-0.62f, 0.25f, -0.78f);
        kutu.localRotation = Quaternion.Euler(0, 0, sut ? 72 : 83);
        Parca(PrimitiveType.Cube, "AmbalajGovdesi", kutu, Vector3.zero, new Vector3(0.48f, 0.85f, 0.42f), ambalaj);
        Parca(PrimitiveType.Cube, "AmbalajEtiketi", kutu, new Vector3(0, 0, -0.215f), new Vector3(0.34f, 0.43f, 0.025f), etiket);
        Parca(PrimitiveType.Cylinder, "Kapak", kutu, new Vector3(0, 0.44f, 0), new Vector3(0.12f, 0.07f, 0.12f), ambalaj);
        EngelCollider(g, new Vector3(1.8f, 0.5f, 2.8f));
    }

    private static void DusenKolilerKur(Transform kok, Vector3 p)
    {
        Material karton = Mat("DusmeKolisi", "#a87542");
        Material bant = Mat("KoliBant", "#dfc38e");
        Transform g = Grup("UyariliKoliDusmesi", kok);
        g.position = p;
        UyariLevhasiniEkle(g, new Vector3(-0.68f, 0f, -1.1f), Mat("KoliUyariSari", "#f6cf28"), Mat("KoliUyariSiyah", "#222222"));

        // Kutular yukarida baslar; Rigidbody oyun baslayinca asagi dusurur.
        for (int i = 0; i < 3; i++)
        {
            GameObject koli = GameObject.CreatePrimitive(PrimitiveType.Cube);
            koli.name = "YukardanDusenKoli_" + i;
            koli.transform.SetParent(g, false);
            koli.transform.localPosition = new Vector3((i - 1) * 0.52f, 3.8f + i * 0.45f, 0.2f + i * 0.18f);
            koli.transform.localRotation = Quaternion.Euler(0, 0, Random.Range(-12f, 12f));
            koli.transform.localScale = new Vector3(0.78f, 0.72f, 0.72f);
            koli.GetComponent<Renderer>().sharedMaterial = karton;
            Rigidbody rb = koli.AddComponent<Rigidbody>();
            rb.mass = 2.5f;
            rb.isKinematic = true;
            rb.useGravity = false;
            rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
            BoxCollider bc = koli.GetComponent<BoxCollider>();
            bc.isTrigger = false;
            Parca(PrimitiveType.Cube, "KoliBandi", koli.transform, new Vector3(0, 0, -0.365f), new Vector3(0.12f, 0.72f, 0.02f), bant);
        }
        BoxCollider uyariAlani = g.gameObject.AddComponent<BoxCollider>();
        uyariAlani.isTrigger = true;
        uyariAlani.center = new Vector3(0f, 0.7f, -1.2f);
        uyariAlani.size = new Vector3(2.4f, 1.8f, 1.1f);
        g.gameObject.tag = "Engel";
        g.gameObject.AddComponent<MarketKoliDusur>();
    }

    private static void MeyveKulesiKur(Transform kok, Vector3 p)
    {
        Material[] renk =
        {
            Mat("ElmaKirmizi", "#c9272c"),
            Mat("PortakalTuruncu", "#f18a24"),
            Mat("ElmaYesil", "#75a943")
        };
        Transform g = Grup("UcgenMeyveKulesi", kok);
        g.position = p;
        // Alt sirada 3, orta sirada 2, ustte 1 meyve: belirgin ucgen piramit.
        for (int i = -1; i <= 1; i++)
            Meyve(g, new Vector3(i * 0.48f, 0.34f, 0), 0.48f, renk[(i + 1) % renk.Length]);
        Meyve(g, new Vector3(-0.24f, 0.78f, 0), 0.48f, renk[1]);
        Meyve(g, new Vector3(0.24f, 0.78f, 0), 0.48f, renk[0]);
        Meyve(g, new Vector3(0, 1.2f, 0), 0.48f, renk[2]);
        EngelCollider(g, new Vector3(1.65f, 1.55f, 1.2f));
    }

    private static void Meyve(Transform g, Vector3 p, float boyut, Material m)
    {
        Parca(PrimitiveType.Sphere, "Meyve", g, p, new Vector3(boyut, boyut * 0.9f, boyut), m);
        Parca(PrimitiveType.Cylinder, "MeyveSapÄ±", g, p + new Vector3(0, boyut * 0.47f, 0), new Vector3(0.045f, 0.08f, 0.045f), Mat("MeyveSapi", "#5d4328"));
    }

    private static void AlisverisArabasiKur(Transform kok, Vector3 p)
    {
        Material metal = Mat("ArabaMetal", "#9da9b2", 0.8f, 0.65f);
        Material plastik = Mat("ArabaTutacak", "#303942");
        Transform g = Grup("DevrilmisAlisverisArabasi", kok);
        g.position = p;
        g.rotation = Quaternion.Euler(0, 0, 72);
        Parca(PrimitiveType.Cube, "ArabaSepetTabani", g, new Vector3(0, 0.5f, 0), new Vector3(1.15f, 0.12f, 1.3f), metal);
        for (float x = -0.55f; x <= 0.56f; x += 1.1f)
        {
            Parca(PrimitiveType.Cube, "SepetYanDuvari", g, new Vector3(x, 0.92f, 0), new Vector3(0.08f, 0.78f, 1.3f), metal);
        }
        for (float z = -0.62f; z <= 0.63f; z += 1.25f)
            Parca(PrimitiveType.Cube, "SepetOnArka", g, new Vector3(0, 0.92f, z), new Vector3(1.15f, 0.78f, 0.07f), metal);
        Parca(PrimitiveType.Cylinder, "ArabaSap", g, new Vector3(0, 1.2f, -1.1f), new Vector3(0.07f, 0.65f, 0.07f), plastik, new Vector3(90, 0, 0));
        for (int x = -1; x <= 1; x += 2)
        for (int z = -1; z <= 1; z += 2)
            Parca(PrimitiveType.Cylinder, "Tekerlek", g, new Vector3(x * 0.58f, 0.28f, z * 0.55f), new Vector3(0.22f, 0.12f, 0.22f), plastik, new Vector3(90, 0, 0));

        // Arabadan dusmus alisveris urunleri.
        for (int i = 0; i < 5; i++)
        {
            Transform urun = Grup("ArabadanDusmusUrun", g);
            urun.localPosition = new Vector3(Random.Range(-0.9f, 0.9f), 0.18f, Random.Range(-1.3f, 1.3f));
            urun.localRotation = Random.rotation;
            Parca(PrimitiveType.Cube, "Paket", urun, Vector3.zero, new Vector3(0.28f, 0.36f, 0.25f), Mat("ArabaUrun" + i, i % 2 == 0 ? "#e5b53b" : "#3c8d70"));
        }
        EngelCollider(g, new Vector3(2.4f, 1.5f, 2.7f));
    }

    private static void KoliYiginiKur(Transform kok, Vector3 p)
    {
        Material karton = Mat("MarketKolisi", "#ad7948");
        Material bant = Mat("MarketKolisiBant", "#e3c99b");
        Transform g = Grup("DagilmisKoliYigini", kok);
        g.position = p;
        Vector3[] konumlar =
        {
            new Vector3(-0.45f, 0.35f, 0), new Vector3(0.42f, 0.35f, 0.25f),
            new Vector3(0.05f, 0.98f, -0.08f), new Vector3(-0.55f, 0.32f, 0.85f)
        };
        for (int i = 0; i < konumlar.Length; i++)
        {
            Transform k = Grup("Koli", g);
            k.localPosition = konumlar[i];
            k.localRotation = Quaternion.Euler(0, i * 17, i % 2 == 0 ? -8 : 9);
            Parca(PrimitiveType.Cube, "KoliGovde", k, Vector3.zero, new Vector3(0.85f, 0.65f, 0.8f), karton);
            Parca(PrimitiveType.Cube, "KoliBandi", k, new Vector3(0, 0, -0.405f), new Vector3(0.12f, 0.65f, 0.02f), bant);
        }
        EngelCollider(g, new Vector3(2.1f, 1.8f, 2.1f));
    }

    private static void SepetKazasiKur(Transform kok, Vector3 p)
    {
        AlisverisArabasiKur(kok, p);
    }

    private static void EngelCollider(Transform g, Vector3 boyut)
    {
        BoxCollider bc = g.gameObject.AddComponent<BoxCollider>();
        bc.size = boyut;
        g.gameObject.tag = "Engel";
    }

  private static void AltinlariKur(Transform kok)
    {
        Material ticketGovde = Mat("MarketTicketGovde", "#ffdf6b", 0.25f, 0.7f);
        Material ticketSerit = Mat("MarketTicketSerit", "#e04f2b", 0.15f, 0.6f);
        Material ticketIc = Mat("MarketTicketIc", "#fff9e0", 0f, 0.85f);

        float[] zler = { 30, 46, 63, 80, 97, 114, 131, 148, 165, 182, 199, 216, 233, 250, 267, 284, 301, 310, 318, 322 };
        float[] xler = { -2, 0, 2, -2, 0, 2, -2, 0, 2, -2, 0, 2, -2, 0, 2, -2, 0, 2, 0, -2 };

        for (int i = 0; i < 20; i++)
        {
            GameObject a = new GameObject("MarketTicket_" + (i + 1).ToString("00"));
            a.transform.SetParent(kok, false);
            a.transform.position = new Vector3(xler[i], 1.05f, zler[i]);
            a.transform.localScale = Vector3.one * 0.75f;

            BoxCollider bc = a.AddComponent<BoxCollider>();
            bc.isTrigger = true;
            bc.size = new Vector3(0.95f, 0.62f, 0.22f);

            a.AddComponent<Odul>();
            Parca(PrimitiveType.Cube, "TicketGovde", a.transform, Vector3.zero, new Vector3(0.88f, 0.54f, 0.08f), ticketGovde);
            Parca(PrimitiveType.Cube, "TicketSerit", a.transform, new Vector3(-0.28f, 0f, -0.045f), new Vector3(0.18f, 0.52f, 0.02f), ticketSerit);
            Parca(PrimitiveType.Cube, "TicketIc", a.transform, new Vector3(0.12f, 0f, -0.045f), new Vector3(0.46f, 0.34f, 0.02f), ticketIc);
        }
    }

    private static void MarketiKur(Transform kok)
    {
        float uzunluk = YolUzunlugu + 20f;
        Material zemin = Mat("MarketZeminYeni", "#e8e5df", 0.05f, 0.45f);
        Material duvar = Mat("MarketDuvarYeni", "#eeeae2");
        Material metal = Mat("MarketRafMetalYeni", "#89939b", 0.65f, 0.55f);
        Material raf = Mat("MarketRafTahta", "#b78a5c");
        Material[] renkler =
        {
            Mat("UrunKirmiziYeni", "#bd3e35"),
            Mat("UrunMaviYeni", "#397db2"),
            Mat("UrunYesilYeni", "#548b51"),
            Mat("UrunSariYeni", "#e4b747")
        };

        Parca(PrimitiveType.Cube, "MarketZemini", kok, new Vector3(0, -0.14f, 160), new Vector3(25, 0.25f, uzunluk), zemin);
        Parca(PrimitiveType.Cube, "SolDuvar", kok, new Vector3(-11.5f, 3.8f, 160), new Vector3(0.35f, 7.6f, uzunluk), duvar);
        Parca(PrimitiveType.Cube, "SagDuvar", kok, new Vector3(11.5f, 3.8f, 160), new Vector3(0.35f, 7.6f, uzunluk), duvar);
        Parca(PrimitiveType.Cube, "Tavan", kok, new Vector3(0, 7.6f, 160), new Vector3(23, 0.2f, uzunluk), duvar);

        string[] reyonlar = { "BAKLIYAT", "CIPS", "ICECEK", "TEMEL GIDA", "MEYVE" };
        for (int yon = -1; yon <= 1; yon += 2)
        {
            for (int r = 0; r < 15; r++)
            {
                float z = 12 + r * 20;
                Transform g = Grup("MarketRafi_" + yon + "_" + r, kok);
                g.position = new Vector3(yon * 6.3f, 0, z);
                for (int x = -1; x <= 1; x += 2)
                    Parca(PrimitiveType.Cube, "RafDikmesi", g, new Vector3(x * 1.05f, 2.0f, 0), new Vector3(0.13f, 4f, 12f), metal);
                for (int k = 0; k < 4; k++)
                {
                    float y = 0.45f + k * 1.0f;
                    Parca(PrimitiveType.Cube, "RafKatÄ±", g, new Vector3(0, y, 0), new Vector3(2.2f, 0.12f, 12f), raf);
                    for (int u = 0; u < 9; u++)
                    {
                        float uz = -5.1f + u * 1.25f;
                        if (reyonlar[r % reyonlar.Length] == "MEYVE")
                        {
                            Material meyve = renkler[u % renkler.Length];
                            Parca(PrimitiveType.Sphere, "RafMeyvesi", g, new Vector3(Random.Range(-0.45f, 0.45f), y + 0.32f, uz), Vector3.one * 0.48f, meyve);
                        }
                        else
                        {
                            Material urun = renkler[Random.Range(0, renkler.Length)];
                            Parca(PrimitiveType.Cube, "MarketUrunu", g, new Vector3(Random.Range(-0.45f, 0.45f), y + 0.32f, uz), new Vector3(0.48f, 0.55f, 0.62f), urun);
                        }
                    }
                }
                Parca(PrimitiveType.Cube, "ReyonBaslik", g, new Vector3(0, 4.45f, 0), new Vector3(2.2f, 0.65f, 12f), renkler[r % renkler.Length]);
                TextMesh t = new GameObject("ReyonYazisi").AddComponent<TextMesh>();
                t.transform.SetParent(g, false);
                t.transform.localPosition = new Vector3(0, 4.45f, -6.08f);
                t.transform.localRotation = Quaternion.Euler(0, yon < 0 ? 90 : -90, 0);
                t.text = reyonlar[r % reyonlar.Length];
                t.fontSize = 38;
                t.characterSize = 0.12f;
                t.anchor = TextAnchor.MiddleCenter;
                t.alignment = TextAlignment.Center;
                t.color = Color.white;
            }
        }

        Material lamba = Mat("MarketLambaGÃ¶vde", "#fff4d8", 0.1f, 0.7f);
        for (int z = 20; z < 320; z += 32)
        {
            Parca(PrimitiveType.Cube, "TavanLambasi", kok, new Vector3(0, 7.42f, z), new Vector3(2.6f, 0.08f, 0.6f), lamba);
            GameObject lo = new GameObject("MarketIsigi");
            lo.transform.SetParent(kok, false);
            lo.transform.position = new Vector3(0, 7.0f, z);
            Light li = lo.AddComponent<Light>();
            li.type = LightType.Point;
            li.intensity = 2.2f;
            li.range = 18f;
            li.color = new Color(1f, 0.94f, 0.8f);
        }
    }

    private static void TemizlikLevhalariniKur(Transform kok)
    {
        Material sari = Mat("TemizlikLevhaSari", "#ffd52a");
        Material siyah = Mat("TemizlikLevhaSiyah", "#242424");
        Material metal = Mat("TemizlikLevhaAyak", "#777f87", 0.7f, 0.5f);

        float[] konumlar = { 48f, 116f, 188f, 252f };

        for (int i = 0; i < konumlar.Length; i++)
        {
            int yon = i % 2 == 0 ? -1 : 1;

            Transform levha = Grup("KayganZeminLevha", kok);
            levha.position = new Vector3(yon * 2.65f, 0f, konumlar[i]);
            levha.rotation = Quaternion.Euler(0f, yon < 0 ? 15f : -15f, 0f);

            Parca(PrimitiveType.Cube, "SariLevha", levha,
                new Vector3(0f, 1.05f, 0f),
                new Vector3(0.95f, 1.05f, 0.12f), sari);

            Parca(PrimitiveType.Cube, "UyariUcgenUst", levha,
                new Vector3(0f, 1.25f, -0.075f),
                new Vector3(0.58f, 0.07f, 0.035f), siyah);

            Parca(PrimitiveType.Cube, "UyariUcgenSol", levha,
                new Vector3(-0.25f, 1.05f, -0.075f),
                new Vector3(0.07f, 0.42f, 0.035f), siyah,
                new Vector3(0f, 0f, -30f));

            Parca(PrimitiveType.Cube, "UyariUcgenSag", levha,
                new Vector3(0.25f, 1.05f, -0.075f),
                new Vector3(0.07f, 0.42f, 0.035f), siyah,
                new Vector3(0f, 0f, 30f));

            TextMesh yazi = new GameObject("LevhaYazisi").AddComponent<TextMesh>();
            yazi.transform.SetParent(levha, false);
            yazi.transform.localPosition = new Vector3(0f, 0.65f, -0.085f);
            yazi.transform.localRotation = Quaternion.identity;
            yazi.text = "DIKKAT!\nKAYGAN\nZEMIN";
            yazi.fontSize = 30;
            yazi.characterSize = 0.085f;
            yazi.anchor = TextAnchor.MiddleCenter;
            yazi.alignment = TextAlignment.Center;
            yazi.color = Color.black;

            Parca(PrimitiveType.Cube, "SolAyak", levha,
                new Vector3(-0.3f, 0.08f, 0f),
                new Vector3(0.12f, 0.16f, 0.65f), metal);

            Parca(PrimitiveType.Cube, "SagAyak", levha,
                new Vector3(0.3f, 0.08f, 0f),
                new Vector3(0.12f, 0.16f, 0.65f), metal);

            Parca(PrimitiveType.Cube, "AltDestek", levha,
                new Vector3(0f, 0.12f, 0f),
                new Vector3(0.75f, 0.12f, 0.12f), metal);
        }
    }

    private static void DonusumBileseniniBagla(GameObject player)
    {
        CayPosetPaketDonusumu d = player.GetComponent<CayPosetPaketDonusumu>();
        if (d == null) d = Undo.AddComponent<CayPosetPaketDonusumu>(player);
        Transform gorsel = player.transform.Find("Gorsel");
        if (gorsel == null) return;

        Transform poset = gorsel.Find("CayPoseti");
        Transform paket = gorsel.Find("BuyukCayPaketi");
        if (poset == null) poset = CayPosetiOlustur(gorsel).transform;
        if (paket == null) paket = CayPaketiOlustur(gorsel).transform;

        SerializedObject so = new SerializedObject(d);
        so.FindProperty("donusumSuresi").floatValue = 12f;
        so.FindProperty("donusumZKonumu").floatValue = 140f;
        so.FindProperty("cayPosetiModel").objectReferenceValue = poset.gameObject;
        so.FindProperty("buyukCayPaketiModel").objectReferenceValue = paket.gameObject;
        so.ApplyModifiedProperties();
        d.PosetModunaBasla();
    }

    private static GameObject CayPosetiOlustur(Transform parent)
    {
        GameObject g = new GameObject("CayPoseti");
        g.transform.SetParent(parent, false);
        Parca(PrimitiveType.Cube, "PosetGovde", g.transform, new Vector3(0, 0.35f, 0), new Vector3(0.62f, 0.72f, 0.12f), Mat("CayPosetiKagit", "#f5efe0"));
        Parca(PrimitiveType.Cube, "Etiket", g.transform, new Vector3(0, 0.45f, -0.07f), new Vector3(0.38f, 0.26f, 0.02f), Mat("CayPosetiEtiket", "#c93b2b"));
        return g;
    }

    private static GameObject CayPaketiOlustur(Transform parent)
    {
        GameObject g = new GameObject("BuyukCayPaketi");
        g.transform.SetParent(parent, false);
        Parca(PrimitiveType.Cube, "PaketGovde", g.transform, new Vector3(0, 0.85f, 0), new Vector3(1.35f, 1.75f, 0.85f), Mat("CayPaketiYesil", "#1f6e3c"));
        Parca(PrimitiveType.Cube, "AltinSerit", g.transform, new Vector3(0, 0.92f, -0.44f), new Vector3(1.12f, 0.56f, 0.03f), Mat("CayPaketiAltin", "#f2b705"));
        return g;
    }

    private static void Parca(PrimitiveType tip, string ad, Transform parent, Vector3 pos, Vector3 scale, Material mat, Vector3 rot = default)
    {
        GameObject o = GameObject.CreatePrimitive(tip);
        o.name = ad;
        o.transform.SetParent(parent, false);
        o.transform.localPosition = pos;
        o.transform.localScale = scale;
        o.transform.localRotation = Quaternion.Euler(rot);
        Collider c = o.GetComponent<Collider>();
        if (c != null) Object.DestroyImmediate(c);
        Renderer r = o.GetComponent<Renderer>();
        if (r != null) r.sharedMaterial = mat;
    }

    private static Transform Grup(string ad, Transform parent)
    {
        GameObject g = new GameObject(ad);
        g.transform.SetParent(parent, false);
        return g.transform;
    }

    private static Transform YeniGrup(string ad)
    {
        GameObject g = new GameObject(ad);
        Undo.RegisterCreatedObjectUndo(g, ad);
        return g.transform;
    }

    private static Material Mat(string ad, string hex, float metal = 0f, float smooth = 0.25f)
    {
        KlasorleriHazirla();
        string path = MalzemeKlasoru + "/" + ad + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            Shader s = Shader.Find("Universal Render Pipeline/Lit");
            if (s == null) s = Shader.Find("Standard");
            m = new Material(s);
            AssetDatabase.CreateAsset(m, path);
        }
        ColorUtility.TryParseHtmlString(hex, out Color c);
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
        else if (m.HasProperty("_Color")) m.SetColor("_Color", c);
        if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", metal);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smooth);
        EditorUtility.SetDirty(m);
        return m;
    }

    private static void KlasorleriHazirla()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs")) AssetDatabase.CreateFolder("Assets", "Prefabs");
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs/Bolum3")) AssetDatabase.CreateFolder("Assets/Prefabs", "Bolum3");
        if (!AssetDatabase.IsValidFolder("Assets/Materials")) AssetDatabase.CreateFolder("Assets", "Materials");
        if (!AssetDatabase.IsValidFolder(MalzemeKlasoru)) AssetDatabase.CreateFolder("Assets/Materials", "Bolum3");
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
}

public class MarketZeminEtki : MonoBehaviour
{
    public enum EtkiTipi { Hizlandir, Yavaslat, Kaygan }
    [SerializeField] private EtkiTipi etkiTipi = EtkiTipi.Yavaslat;
    [SerializeField] private float hizCarpani = 0.72f;
    [SerializeField] private float etkiSuresi = 2f;

    public void EtkiyiAyarla(EtkiTipi tip, float carpan, float sure)
    {
        etkiTipi = tip;
        hizCarpani = carpan;
        etkiSuresi = sure;
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerController pc = other.GetComponentInParent<PlayerController>();
        if (pc == null) return;
        FieldInfo f = pc.GetType().GetField("ileriHiz", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        if (f == null || f.FieldType != typeof(float)) return;

        float eski = (float)f.GetValue(pc);
        float carpan = hizCarpani;
        if (etkiTipi == EtkiTipi.Hizlandir) carpan = Mathf.Max(1f, hizCarpani);
        if (etkiTipi == EtkiTipi.Yavaslat) carpan = Mathf.Min(1f, hizCarpani);
        f.SetValue(pc, eski * carpan);
        if (etkiTipi == EtkiTipi.Kaygan)
        {
            float yon = Random.value < 0.5f ? -0.4f : 0.4f;
            pc.transform.position += new Vector3(yon, 0, 0);
        }
        StopAllCoroutines();
        StartCoroutine(HiziGeriAl(pc, f, eski));
    }

    private IEnumerator HiziGeriAl(PlayerController pc, FieldInfo f, float eski)
    {
        yield return new WaitForSeconds(etkiSuresi);
        if (pc != null && f != null) f.SetValue(pc, eski);
    }
}

public class CayPosetPaketDonusumu : MonoBehaviour
{
    [SerializeField] private float donusumSuresi = 12f;
    [SerializeField] private float donusumZKonumu = 140f;
    [SerializeField] private float paketBuyumeCarpani = 1.3f;
    [SerializeField] private GameObject cayPosetiModel;
    [SerializeField] private GameObject buyukCayPaketiModel;
    private readonly List<GameObject> eskiModeller = new List<GameObject>();
    private Vector3 ilkPaketOlcegi = Vector3.one;
    private float gecenSure;
    private bool paketeGecti;

    private void Awake()
    {
        if (buyukCayPaketiModel != null) ilkPaketOlcegi = buyukCayPaketiModel.transform.localScale;
        EskiModelleriKapat();
    }

    private void Start() { PosetModunaBasla(); }

    private void Update()
    {
        if (paketeGecti) return;
        foreach (GameObject o in eskiModeller) if (o != null) o.SetActive(false);
        gecenSure += Time.deltaTime;
        if ((donusumSuresi > 0 && gecenSure >= donusumSuresi) ||
            (donusumZKonumu > 0 && transform.position.z >= donusumZKonumu))
            PaketeDonus();
    }

    public void PosetModunaBasla()
    {
        gecenSure = 0;
        paketeGecti = false;
        EskiModelleriKapat();
        if (cayPosetiModel != null) cayPosetiModel.SetActive(true);
        if (buyukCayPaketiModel != null)
        {
            buyukCayPaketiModel.transform.localScale = ilkPaketOlcegi;
            buyukCayPaketiModel.SetActive(false);
        }
    }

    public void PaketeDonus()
    {
        if (paketeGecti) return;
        paketeGecti = true;
        EskiModelleriKapat();
        if (cayPosetiModel != null) cayPosetiModel.SetActive(false);
        if (buyukCayPaketiModel != null)
        {
            buyukCayPaketiModel.SetActive(true);
            buyukCayPaketiModel.transform.localScale = ilkPaketOlcegi * paketBuyumeCarpani;
        }
    }

    private void EskiModelleriKapat()
    {
        eskiModeller.Clear();
        Transform[] cocuklar = GetComponentsInChildren<Transform>(true);
        foreach (Transform t in cocuklar)
        {
            if (t == null || t == transform || t.name == "Gorsel") continue;
            if (cayPosetiModel != null && (t == cayPosetiModel.transform || t.IsChildOf(cayPosetiModel.transform))) continue;
            if (buyukCayPaketiModel != null && (t == buyukCayPaketiModel.transform || t.IsChildOf(buyukCayPaketiModel.transform))) continue;
            if (t.parent != null && t.parent.name == "Gorsel")
            {
                eskiModeller.Add(t.gameObject);
                t.gameObject.SetActive(false);
            }
        }
    }
}

/// <summary>Oyuncu uyari alanina girince yukaridaki kolileri dusurur.</summary>
public class MarketKoliDusur : MonoBehaviour
{
    private bool dusuruldu;

    private void OnTriggerEnter(Collider other)
    {
        if (dusuruldu || other.GetComponentInParent<PlayerController>() == null) return;
        dusuruldu = true;
        Rigidbody[] koliler = GetComponentsInChildren<Rigidbody>();
        foreach (Rigidbody rb in koliler)
        {
            if (rb == null) continue;
            rb.isKinematic = false;
            rb.useGravity = true;
        }
    }
}