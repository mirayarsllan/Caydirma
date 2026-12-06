
using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

public static class Bolum4SofraYenileme
{
    private const string MalzemeYolu = "Assets/Materials/Bolum4/";

    [MenuItem("Caydirma/Bolum 4/5 Buyuk Serpme Sofra ve Oturan Insanlar")]
    private static void Kur()
    {
        GameObject dekor = GameObject.Find("Dekor");

        if (dekor == null)
        {
            EditorUtility.DisplayDialog(
                "Bolum 4",
                "Once 3 Dekoru ve Yerlesimi Kur secenegini calistir.",
                "Tamam");
            return;
        }

        Transform kok = dekor.transform;

        // Önceki çalıştırmadan kalan düzenlemeyi temizle.
        Transform eski = kok.Find("Bolum4_SofraYenileme");
        if (eski != null)
            Undo.DestroyObjectImmediate(eski.gameObject);

        Transform yeni = new GameObject("Bolum4_SofraYenileme").transform;
        yeni.SetParent(kok, false);

        // Eski küçük kahvaltı gruplarını kaldır.
        Transform[] tumu = kok.GetComponentsInChildren<Transform>(true);

        foreach (Transform t in tumu)
        {
            if (t != null &&
                t.name == "SerpmeKahvalti" &&
                t.parent != null &&
                t.parent != yeni)
            {
                Undo.DestroyObjectImmediate(t.gameObject);
            }
        }

        Material ahsap = Mat("BuyukSofraAhsap", "#75451f");
        Material koyuAhsap = Mat("SofraKoyuAhsap", "#4d2c18");
        Material krem = Mat("SofraKrem", "#fff5df");
        Material beyaz = Mat("SofraPorselen", "#ffffff");
        Material peynir = Mat("SofraPeynir", "#fff0b5");
        Material zeytin = Mat("SofraZeytin", "#28351c");
        Material yesilZeytin = Mat("SofraYesilZeytin", "#77933b");
        Material domates = Mat("SofraDomates", "#d83226");
        Material salatalik = Mat("SofraSalatalik", "#55a844");
        Material sucuk = Mat("SofraSucuk", "#9d2920");
        Material menemen = Mat("SofraMenemen", "#dc5127");
        Material sari = Mat("SofraYumurta", "#ffc928");
        Material bal = Mat("SofraBal", "#e8a12e");
        Material recel = Mat("SofraRecel", "#a91640");
        Material cay = Mat("SofraCay", "#8e250d");
        Material metal = Mat("SofraMetal", "#bfc5ca");
        Material cam = Mat("SofraCam", "#d9f1f5");
        Material ekmek = Mat("SofraEkmek", "#c98942");
        Material susam = Mat("SofraSusam", "#f5dfa9");

        // Sandalyelere minder ve oturan insan ekle.
        SandalyeleriDuzenle(kok, yeni, ahsap);

        // İki tarafta büyük serpme kahvaltı sunumları.
        float[] zKonumlari = { 30f, 68f, 106f, 144f, 182f, 220f };

        for (int i = 0; i < zKonumlari.Length; i++)
        {
            SofraKur(yeni, new Vector3(-5.4f, 0f, zKonumlari[i]),
                i, ahsap, koyuAhsap, krem, beyaz, peynir,
                zeytin, yesilZeytin, domates, salatalik,
                sucuk, menemen, sari, bal, recel,
                cay, metal, cam, ekmek, susam);

            SofraKur(yeni, new Vector3(5.4f, 0f, zKonumlari[i] + 18f),
                i + 1, ahsap, koyuAhsap, krem, beyaz, peynir,
                zeytin, yesilZeytin, domates, salatalik,
                sucuk, menemen, sari, bal, recel,
                cay, metal, cam, ekmek, susam);
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();

        Debug.Log("Bolum 4: Buyuk serpme kahvalti sofralari ve oturan insanlar eklendi.");
        EditorUtility.DisplayDialog(
            "Bolum 4",
            "Buyuk kahvalti sofrasi ve sandalyelerde oturan insanlar eklendi.",
            "Tamam");
    }

    private static void SofraKur(
        Transform kok, Vector3 konum, int cesit,
        Material ahsap, Material koyuAhsap, Material krem,
        Material beyaz, Material peynir, Material zeytin,
        Material yesilZeytin, Material domates, Material salatalik,
        Material sucuk, Material menemen, Material sari,
        Material bal, Material recel, Material cay,
        Material metal, Material cam, Material ekmek, Material susam)
    {
        Transform masa = new GameObject("BuyukSerpmeKahvalti").transform;
        masa.SetParent(kok, false);
        masa.position = konum;

        // Büyük servis altlığı.
        Parca(PrimitiveType.Cube, "BuyukServisAltligi", masa,
            new Vector3(0f, 0.08f, 0f),
            new Vector3(3.25f, 0.08f, 5.7f), krem);

        Parca(PrimitiveType.Cube, "Ah sapKenar", masa,
            new Vector3(0f, 0.13f, 0f),
            new Vector3(3.1f, 0.06f, 5.55f), ahsap);

        // Büyük sucuklu yumurta / menemen tavası.
        bool menemeniSec = cesit % 2 == 0;
        Material tavaIci = menemeniSec ? menemen : peynir;

        Parca(PrimitiveType.Cylinder, "BuyukTava", masa,
            new Vector3(0f, 0.27f, 0f),
            new Vector3(2.15f, 0.09f, 2.15f), metal);

        Parca(PrimitiveType.Cylinder, "TavaIci", masa,
            new Vector3(0f, 0.34f, 0f),
            new Vector3(1.98f, 0.045f, 1.98f), tavaIci);

        for (int i = 0; i < 5; i++)
        {
            float a = i * 72f * Mathf.Deg2Rad;
            Vector3 p = new Vector3(
                Mathf.Cos(a) * 0.58f,
                0.41f,
                Mathf.Sin(a) * 0.58f);

            Parca(PrimitiveType.Sphere, "YumurtaSarisi", masa,
                p, new Vector3(0.34f, 0.09f, 0.34f), sari);

            if (!menemeniSec)
            {
                Vector3 sp = p + new Vector3(0.25f, 0.01f, 0.16f);
                Parca(PrimitiveType.Cylinder, "SucukDilim", masa,
                    sp, new Vector3(0.3f, 0.04f, 0.3f), sucuk);
            }
        }

        Parca(PrimitiveType.Cube, "TavaSap", masa,
            new Vector3(1.45f, 0.31f, 0f),
            new Vector3(1.0f, 0.12f, 0.22f), metal);

        // Peynir tabağı.
        Tabak(masa, new Vector3(-0.95f, 0.25f, -1.9f), 1.15f, beyaz);

        for (int i = 0; i < 7; i++)
        {
            Parca(PrimitiveType.Cube, "PeynirDilimi", masa,
                new Vector3(-1.3f + (i % 3) * 0.25f,
                    0.39f + (i % 2) * 0.04f,
                    -2.15f + (i / 3) * 0.25f),
                new Vector3(0.3f, 0.2f, 0.28f), peynir);
        }

        // Zeytin kasesi.
        Kase(masa, new Vector3(0.95f, 0.3f, -1.9f), 0.9f, beyaz);

        for (int i = 0; i < 8; i++)
        {
            float a = i * 45f * Mathf.Deg2Rad;
            Parca(PrimitiveType.Sphere, "Zeytin", masa,
                new Vector3(
                    0.95f + Mathf.Cos(a) * 0.28f,
                    0.55f,
                    -1.9f + Mathf.Sin(a) * 0.28f),
                new Vector3(0.2f, 0.15f, 0.24f),
                i % 2 == 0 ? zeytin : yesilZeytin);
        }

        // Domates ve salatalık tabağı.
        Tabak(masa, new Vector3(-1.0f, 0.25f, 1.9f), 1.15f, beyaz);

        for (int i = 0; i < 5; i++)
        {
            Parca(PrimitiveType.Cylinder, "DomatesDilim", masa,
                new Vector3(-1.35f + i * 0.18f, 0.38f, 1.65f),
                new Vector3(0.28f, 0.045f, 0.28f), domates);

            Parca(PrimitiveType.Cylinder, "SalatalikDilim", masa,
                new Vector3(-1.35f + i * 0.18f, 0.39f, 2.05f),
                new Vector3(0.25f, 0.045f, 0.25f), salatalik);
        }

        // Bal, kaymak ve reçel kaseleri.
        Kase(masa, new Vector3(0.95f, 0.3f, 1.8f), 0.72f, beyaz);
        Parca(PrimitiveType.Cylinder, "Bal", masa,
            new Vector3(0.95f, 0.48f, 1.8f),
            new Vector3(0.56f, 0.08f, 0.56f), bal);

        Kase(masa, new Vector3(0.95f, 0.3f, 2.55f), 0.58f, beyaz);
        Parca(PrimitiveType.Cylinder, "Recel", masa,
            new Vector3(0.95f, 0.48f, 2.55f),
            new Vector3(0.45f, 0.08f, 0.45f), recel);

        // Ekmek ve simit sepeti.
        Parca(PrimitiveType.Cylinder, "EkmekSepeti", masa,
            new Vector3(0f, 0.28f, 2.45f),
            new Vector3(1.0f, 0.22f, 1.0f), ahsap);

        for (int i = 0; i < 5; i++)
        {
            Parca(PrimitiveType.Capsule, "Ekmek", masa,
                new Vector3(-0.32f + i * 0.16f, 0.52f, 2.4f),
                new Vector3(0.2f, 0.25f, 0.2f),
                ekmek, new Vector3(0f, 0f, 90f));
        }

        // Çay bardakları.
        CayBardagi(masa, new Vector3(-1.15f, 0.25f, 0f), cam, cay, metal);
        CayBardagi(masa, new Vector3(1.15f, 0.25f, 0f), cam, cay, metal);

        // Küçük tereyağı ve kaymak tabağı.
        Tabak(masa, new Vector3(0f, 0.25f, -2.55f), 0.85f, beyaz);
        Parca(PrimitiveType.Cube, "Tereyagi", masa,
            new Vector3(0f, 0.4f, -2.55f),
            new Vector3(0.55f, 0.18f, 0.5f), sari);
    }

    private static void SandalyeleriDuzenle(Transform dekor, Transform kok, Material ahsap)
    {
        Transform[] sandalyeler = dekor.GetComponentsInChildren<Transform>(true);
        int insanSayisi = 0;

        foreach (Transform sandalye in sandalyeler)
        {
            if (sandalye == null || sandalye.name != "Sandalye")
                continue;

            // Sandalyeye minder ekle.
            Parca(PrimitiveType.Cube, "YumusakMinder", sandalye,
                new Vector3(0f, -1.68f, 0.05f),
                new Vector3(1.48f, 0.18f, 1.48f),
                Mat("SandalyeMinder", "#c58a58"));

            // Her ikinci sandalyeye oturan insan.
            if (insanSayisi % 2 == 0)
                InsanEkle(kok, sandalye.position, sandalye.rotation, insanSayisi);

            insanSayisi++;
        }
    }

    private static void InsanEkle(Transform kok, Vector3 konum, Quaternion yon, int sira)
    {
        Transform insan = new GameObject("KahvaltiyaOturanInsan").transform;
        insan.SetParent(kok, false);
        insan.position = konum;
        insan.rotation = yon;

        Material[] kiyafetler =
        {
            Mat("InsanGomlek1", "#496f91"),
            Mat("InsanGomlek2", "#8c4e43"),
            Mat("InsanGomlek3", "#637c48"),
            Mat("InsanGomlek4", "#b28a45")
        };

        Material ten = Mat("InsanTen", "#e8b995");
        Material sac = Mat("InsanSac", "#38251c");
        Material pantolon = Mat("InsanPantolon", "#354052");

        Material gomlek = kiyafetler[sira % kiyafetler.Length];

        // Gövde.
        Parca(PrimitiveType.Capsule, "Gövde", insan,
            new Vector3(0f, -1.35f, -0.12f),
            new Vector3(0.62f, 0.55f, 0.42f), gomlek);

        // Boyun ve kafa.
        Parca(PrimitiveType.Cylinder, "Boyun", insan,
            new Vector3(0f, -0.77f, 0.02f),
            new Vector3(0.18f, 0.2f, 0.18f), ten);

        Parca(PrimitiveType.Sphere, "Kafa", insan,
            new Vector3(0f, -0.43f, 0.08f),
            new Vector3(0.65f, 0.76f, 0.6f), ten);

        Parca(PrimitiveType.Sphere, "Sac", insan,
            new Vector3(0f, -0.16f, -0.02f),
            new Vector3(0.68f, 0.36f, 0.62f), sac);

        // Gözler.
        Material goz = Mat("InsanGoz", "#30221c");

        Parca(PrimitiveType.Sphere, "SolGoz", insan,
            new Vector3(-0.15f, -0.43f, 0.36f),
            Vector3.one * 0.055f, goz);

        Parca(PrimitiveType.Sphere, "SagGoz", insan,
            new Vector3(0.15f, -0.43f, 0.36f),
            Vector3.one * 0.055f, goz);

        // Masaya uzanan kollar.
        Parca(PrimitiveType.Capsule, "SolKol", insan,
            new Vector3(-0.43f, -1.35f, 0.28f),
            new Vector3(0.19f, 0.42f, 0.2f),
            gomlek, new Vector3(-65f, 0f, -25f));

        Parca(PrimitiveType.Capsule, "SagKol", insan,
            new Vector3(0.43f, -1.35f, 0.28f),
            new Vector3(0.19f, 0.42f, 0.2f),
            gomlek, new Vector3(-65f, 0f, 25f));

        Parca(PrimitiveType.Sphere, "SolEl", insan,
            new Vector3(-0.55f, -1.72f, 0.62f),
            Vector3.one * 0.18f, ten);

        Parca(PrimitiveType.Sphere, "SagEl", insan,
            new Vector3(0.55f, -1.72f, 0.62f),
            Vector3.one * 0.18f, ten);

        // Oturur pozisyonda bacaklar.
        Parca(PrimitiveType.Capsule, "SolUyluk", insan,
            new Vector3(-0.25f, -2.0f, 0.32f),
            new Vector3(0.27f, 0.5f, 0.3f),
            pantolon, new Vector3(90f, 0f, 0f));

        Parca(PrimitiveType.Capsule, "SagUyluk", insan,
            new Vector3(0.25f, -2.0f, 0.32f),
            new Vector3(0.27f, 0.5f, 0.3f),
            pantolon, new Vector3(90f, 0f, 0f));

        Parca(PrimitiveType.Capsule, "SolBacak", insan,
            new Vector3(-0.25f, -2.45f, 0.85f),
            new Vector3(0.2f, 0.36f, 0.2f),
            pantolon, new Vector3(90f, 0f, 0f));

        Parca(PrimitiveType.Capsule, "SagBacak", insan,
            new Vector3(0.25f, -2.45f, 0.85f),
            new Vector3(0.2f, 0.36f, 0.2f),
            pantolon, new Vector3(90f, 0f, 0f));
    }

    private static void CayBardagi(
        Transform kok, Vector3 konum,
        Material cam, Material cay, Material metal)
    {
        Parca(PrimitiveType.Cylinder, "CayTabagi", kok,
            konum, new Vector3(0.55f, 0.04f, 0.55f), metal);

        Parca(PrimitiveType.Cylinder, "Cay", kok,
            konum + new Vector3(0f, 0.22f, 0f),
            new Vector3(0.28f, 0.22f, 0.28f), cay);

        Parca(PrimitiveType.Cylinder, "Bardak", kok,
            konum + new Vector3(0f, 0.2f, 0f),
            new Vector3(0.32f, 0.25f, 0.32f), cam);
    }

    private static void Tabak(
        Transform kok, Vector3 konum, float boyut, Material malzeme)
    {
        Parca(PrimitiveType.Cylinder, "BuyukTabak", kok,
            konum, new Vector3(boyut, 0.06f, boyut), malzeme);
    }

    private static void Kase(
        Transform kok, Vector3 konum, float boyut, Material malzeme)
    {
        Parca(PrimitiveType.Sphere, "KahvaltiKasesi", kok,
            konum, new Vector3(boyut, 0.35f, boyut), malzeme);
    }

    private static void Parca(
        PrimitiveType tip, string ad, Transform ebeveyn,
        Vector3 konum, Vector3 olcek, Material malzeme,
        Vector3 aci = default)
    {
        GameObject nesne = GameObject.CreatePrimitive(tip);
        nesne.name = ad;
        nesne.transform.SetParent(ebeveyn, false);
        nesne.transform.localPosition = konum;
        nesne.transform.localRotation = Quaternion.Euler(aci);
        nesne.transform.localScale = olcek;

        Collider carp = nesne.GetComponent<Collider>();
        if (carp != null)
            Object.DestroyImmediate(carp);

        MeshRenderer renderer = nesne.GetComponent<MeshRenderer>();
        if (renderer != null)
            renderer.sharedMaterial = malzeme;
    }

    private static Material Mat(string ad, string hex)
    {
        if (!AssetDatabase.IsValidFolder("Assets/Materials"))
            AssetDatabase.CreateFolder("Assets", "Materials");

        if (!AssetDatabase.IsValidFolder("Assets/Materials/Bolum4"))
            AssetDatabase.CreateFolder("Assets/Materials", "Bolum4");

        string yol = MalzemeYolu + ad + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(yol);

        if (m == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                shader = Shader.Find("Standard");

            m = new Material(shader);
            AssetDatabase.CreateAsset(m, yol);
        }

        ColorUtility.TryParseHtmlString(hex, out Color renk);

        if (m.HasProperty("_BaseColor"))
            m.SetColor("_BaseColor", renk);
        else if (m.HasProperty("_Color"))
            m.SetColor("_Color", renk);

        EditorUtility.SetDirty(m);
        return m;
    }
}
