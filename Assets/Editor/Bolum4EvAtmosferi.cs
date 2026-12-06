
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System;
using Object = UnityEngine.Object;

public static class Bolum4EvAtmosferi
{
    private const string GrupAdi = "Bolum4_EvAtmosferi";
    private const float YolUzunlugu = 260f;

    [MenuItem("Caydirma/Bolum 4/4 Ev Atmosferini Guzellestir")]
    private static void EvAtmosferiniKur()
    {
        GameObject dekor = GameObject.Find("Dekor");

        if (dekor == null)
        {
            EditorUtility.DisplayDialog(
                "Bolum 4",
                "Once Bolum 4 > 3 Dekoru ve Yerlesimi Kur menusunu calistirmalisin.",
                "Tamam"
            );
            return;
        }

        Transform eski = dekor.transform.Find(GrupAdi);
        if (eski != null)
            Undo.DestroyObjectImmediate(eski.gameObject);

        GameObject kok = new GameObject(GrupAdi);
        Undo.RegisterCreatedObjectUndo(kok, "Ev atmosferi");
        kok.transform.SetParent(dekor.transform, false);

        Material ahsap = Mat("EvAtmosfer_Ahsap", "#98643d", 0.05f, 0.3f);
        Material acikAhsap = Mat("EvAtmosfer_AcikAhsap", "#c99b68", 0f, 0.25f);
        Material krem = Mat("EvAtmosfer_Krem", "#f4e5ce");
        Material cam = Mat("EvAtmosfer_Cam", "#b9d9e9", 0f, 0.7f);
        Material perde = Mat("EvAtmosfer_Perde", "#e8c9a9");
        Material yesil = Mat("EvAtmosfer_Yaprak", "#628b4c");
        Material saksilik = Mat("EvAtmosfer_Saksi", "#b86b4b");
        Material cerceve = Mat("EvAtmosfer_Cerceve", "#754629");
        Material tablo1 = Mat("EvAtmosfer_Tablo1", "#d9a77a");
        Material tablo2 = Mat("EvAtmosfer_Tablo2", "#829b76");
        Material lamba = Emisyon("EvAtmosfer_Lamba", "#ffe1a5", 1.5f);

        Pencereler(kok.transform, ahsap, acikAhsap, cam, perde, yesil, saksilik);
        Tablolar(kok.transform, cerceve, krem, tablo1, tablo2);
        DuvarRaflari(kok.transform, ahsap, acikAhsap, krem);
        Bitkiler(kok.transform, saksilik, yesil, ahsap);
        Aplikler(kok.transform, ahsap, lamba);
        SabahIsigi(kok.transform);

        EditorSceneManager.MarkSceneDirty(
            EditorSceneManager.GetActiveScene()
        );

        Debug.Log("Bolum 4: Ev atmosferi ve dekorasyon tamamlandi.");
        EditorUtility.DisplayDialog(
            "Bolum 4",
            "Pencereler, perdeler, bitkiler, tablolar ve sicak isiklar eklendi.",
            "Tamam"
        );
    }

    private static void Pencereler(
        Transform kok,
        Material ahsap,
        Material acikAhsap,
        Material cam,
        Material perde,
        Material yesil,
        Material saksilik)
    {
        for (int yon = -1; yon <= 1; yon += 2)
        {
            for (float z = 28f; z < YolUzunlugu - 10f; z += 48f)
            {
                float x = yon * 17.18f;
                Transform pencere = Grup(kok, "EvPenceresi");

                // Cam yuzeyi
                Kutu(pencere, "PencereCami",
                    new Vector3(x, 2.8f, z),
                    new Vector3(0.12f, 3.1f, 5.4f), cam);

                // Ahşap pencere çerçevesi
                Kutu(pencere, "PencereSol",
                    new Vector3(x - yon * 0.12f, 2.8f, z - 2.85f),
                    new Vector3(0.24f, 3.45f, 0.18f), ahsap);

                Kutu(pencere, "PencereSag",
                    new Vector3(x - yon * 0.12f, 2.8f, z + 2.85f),
                    new Vector3(0.24f, 3.45f, 0.18f), ahsap);

                Kutu(pencere, "PencereUst",
                    new Vector3(x - yon * 0.12f, 4.52f, z),
                    new Vector3(0.24f, 0.18f, 5.85f), ahsap);

                Kutu(pencere, "PencereAlt",
                    new Vector3(x - yon * 0.12f, 1.08f, z),
                    new Vector3(0.24f, 0.18f, 5.85f), ahsap);

                // Pencere ortasındaki ahşap kayıt
                Kutu(pencere, "PencereOrta",
                    new Vector3(x - yon * 0.2f, 2.8f, z),
                    new Vector3(0.25f, 3.2f, 0.12f), acikAhsap);

                // İki yanda kumaş perde
                Kutu(pencere, "PerdeSol",
                    new Vector3(x - yon * 0.4f, 2.75f, z - 3.15f),
                    new Vector3(0.18f, 3.8f, 0.8f), perde);

                Kutu(pencere, "PerdeSag",
                    new Vector3(x - yon * 0.4f, 2.75f, z + 3.15f),
                    new Vector3(0.18f, 3.8f, 0.8f), perde);

                // Perde kornişi
                Kutu(pencere, "Korniş",
                    new Vector3(x - yon * 0.45f, 4.85f, z),
                    new Vector3(0.18f, 0.12f, 6.8f), ahsap);

                // Pencere önü küçük çiçeklik
                Kutu(pencere, "PencereOnu",
                    new Vector3(x - yon * 0.75f, 0.85f, z),
                    new Vector3(0.8f, 0.18f, 5.9f), acikAhsap);

                BitkiOlustur(
                    pencere,
                    new Vector3(x - yon * 1.0f, 1.05f, z - 1.5f),
                    saksilik, yesil
                );

                BitkiOlustur(
                    pencere,
                    new Vector3(x - yon * 1.0f, 1.05f, z + 1.5f),
                    saksilik, yesil
                );
            }
        }
    }

    private static void Tablolar(
        Transform kok,
        Material cerceve,
        Material arka,
        Material tablo1,
        Material tablo2)
    {
        for (int yon = -1; yon <= 1; yon += 2)
        {
            for (float z = 48f; z < YolUzunlugu - 15f; z += 64f)
            {
                float x = yon * 17.05f;

                Transform t = Grup(kok, "DuvarTablosu");

                Kutu(t, "TabloCercevesi",
                    new Vector3(x, 4.8f, z),
                    new Vector3(0.18f, 2.0f, 2.8f), cerceve);

                Kutu(t, "TabloIci",
                    new Vector3(x - yon * 0.12f, 4.8f, z),
                    new Vector3(0.08f, 1.7f, 2.5f), arka);

                Kutu(t, "TabloDeseni1",
                    new Vector3(x - yon * 0.18f, 4.95f, z - 0.35f),
                    new Vector3(0.04f, 0.85f, 0.65f), tablo1);

                Kutu(t, "TabloDeseni2",
                    new Vector3(x - yon * 0.18f, 4.65f, z + 0.4f),
                    new Vector3(0.04f, 0.55f, 0.85f), tablo2);
            }
        }
    }

    private static void DuvarRaflari(
        Transform kok,
        Material ahsap,
        Material acikAhsap,
        Material krem)
    {
        for (int yon = -1; yon <= 1; yon += 2)
        {
            for (float z = 18f; z < YolUzunlugu - 10f; z += 70f)
            {
                float x = yon * 16.95f;
                Transform raf = Grup(kok, "EvDuvarRafi");

                Kutu(raf, "Raf",
                    new Vector3(x, 4.0f, z),
                    new Vector3(0.55f, 0.16f, 3.2f), ahsap);

                Kutu(raf, "RafDestek1",
                    new Vector3(x, 3.75f, z - 1.1f),
                    new Vector3(0.4f, 0.5f, 0.12f), acikAhsap);

                Kutu(raf, "RafDestek2",
                    new Vector3(x, 3.75f, z + 1.1f),
                    new Vector3(0.4f, 0.5f, 0.12f), acikAhsap);

                Kutu(raf, "DekorKitap1",
                    new Vector3(x - yon * 0.2f, 4.35f, z - 0.75f),
                    new Vector3(0.18f, 0.55f, 0.35f), krem);

                Kutu(raf, "DekorKitap2",
                    new Vector3(x - yon * 0.2f, 4.35f, z - 0.3f),
                    new Vector3(0.18f, 0.55f, 0.35f), acikAhsap);

                Kutu(raf, "DekorKutu",
                    new Vector3(x - yon * 0.2f, 4.3f, z + 0.7f),
                    new Vector3(0.45f, 0.45f, 0.55f), ahsap);
            }
        }
    }

    private static void Bitkiler(
        Transform kok,
        Material saksilik,
        Material yesil,
        Material ahsap)
    {
        foreach (int yon in new[] { -1, 1 })
        {
            for (float z = 14f; z < YolUzunlugu; z += 38f)
            {
                BitkiOlustur(
                    kok,
                    new Vector3(yon * 15.4f, -2.0f, z),
                    saksilik, yesil
                );

                Kutu(kok, "BitkiAltligi",
                    new Vector3(yon * 15.4f, -2.35f, z),
                    new Vector3(1.0f, 0.12f, 1.0f), ahsap);
            }
        }
    }

    private static void BitkiOlustur(
        Transform kok,
        Vector3 konum,
        Material saksilik,
        Material yesil)
    {
        Transform bitki = Grup(kok, "EvBitkisi");

        Silindir(bitki, "Saksi", konum,
            new Vector3(0.65f, 0.65f, 0.65f), saksilik);

        Kure(bitki, "YaprakOrta",
            konum + new Vector3(0, 0.85f, 0),
            new Vector3(0.75f, 1.2f, 0.75f), yesil);

        Kure(bitki, "YaprakSol",
            konum + new Vector3(-0.45f, 0.75f, 0.1f),
            new Vector3(0.75f, 0.85f, 0.7f), yesil);

        Kure(bitki, "YaprakSag",
            konum + new Vector3(0.45f, 0.8f, -0.1f),
            new Vector3(0.75f, 0.9f, 0.75f), yesil);
    }

    private static void Aplikler(
        Transform kok,
        Material ahsap,
        Material lamba)
    {
        for (int yon = -1; yon <= 1; yon += 2)
        {
            for (float z = 38f; z < YolUzunlugu; z += 55f)
            {
                Transform a = Grup(kok, "DuvarApligi");

                Kure(a, "LambaGovde",
                    new Vector3(yon * 17.05f, 5.3f, z),
                    new Vector3(0.4f, 0.55f, 0.4f), lamba);

                Kutu(a, "LambaTaban",
                    new Vector3(yon * 16.95f, 5.3f, z),
                    new Vector3(0.18f, 0.8f, 0.7f), ahsap);

                GameObject isikObjesi = new GameObject("AplikIsigi");
                isikObjesi.transform.SetParent(a, false);
                isikObjesi.transform.position =
                    new Vector3(yon * 16.5f, 5.1f, z);

                Light isik = isikObjesi.AddComponent<Light>();
                isik.type = LightType.Point;
                isik.color = new Color(1f, 0.79f, 0.53f);
                isik.intensity = 2f;
                isik.range = 9f;
                isik.shadows = LightShadows.None;
            }
        }
    }

    private static void SabahIsigi(Transform kok)
    {
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor =
            new Color(0.83f, 0.88f, 0.96f);
        RenderSettings.ambientEquatorColor =
            new Color(0.91f, 0.82f, 0.70f);
        RenderSettings.ambientGroundColor =
            new Color(0.42f, 0.35f, 0.29f);
        RenderSettings.ambientIntensity = 1.1f;

        Color fog = new Color(0.97f, 0.91f, 0.81f);
        RenderSettings.fogColor = fog;

        GameObject eski = GameObject.Find("Bolum4_SabahGunesi");
        if (eski != null)
            Object.DestroyImmediate(eski);

        GameObject gunes = new GameObject("Bolum4_SabahGunesi");
        Undo.RegisterCreatedObjectUndo(gunes, "Sabah gunesi");
        gunes.transform.SetParent(kok, false);
        gunes.transform.rotation = Quaternion.Euler(38f, -28f, 0f);

        Light dl = gunes.AddComponent<Light>();
        dl.type = LightType.Directional;
        dl.color = new Color(1f, 0.84f, 0.65f);
        dl.intensity = 0.65f;
        dl.shadows = LightShadows.Soft;
        dl.shadowStrength = 0.65f;
    }

    private static Transform Grup(Transform parent, string ad)
    {
        GameObject g = new GameObject(ad);
        g.transform.SetParent(parent, false);
        return g.transform;
    }

    private static void Kutu(
        Transform parent,
        string ad,
        Vector3 konum,
        Vector3 boyut,
        Material mat)
    {
        GameObject g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.name = ad;
        g.transform.SetParent(parent, true);
        g.transform.position = konum;
        g.transform.localScale = boyut;
        g.GetComponent<MeshRenderer>().sharedMaterial = mat;
        Object.DestroyImmediate(g.GetComponent<Collider>());
    }

    private static void Silindir(
        Transform parent,
        string ad,
        Vector3 konum,
        Vector3 boyut,
        Material mat)
    {
        GameObject g = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        g.name = ad;
        g.transform.SetParent(parent, true);
        g.transform.position = konum;
        g.transform.localScale = boyut;
        g.GetComponent<MeshRenderer>().sharedMaterial = mat;
        Object.DestroyImmediate(g.GetComponent<Collider>());
    }

    private static void Kure(
        Transform parent,
        string ad,
        Vector3 konum,
        Vector3 boyut,
        Material mat)
    {
        GameObject g = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        g.name = ad;
        g.transform.SetParent(parent, true);
        g.transform.position = konum;
        g.transform.localScale = boyut;
        g.GetComponent<MeshRenderer>().sharedMaterial = mat;
        Object.DestroyImmediate(g.GetComponent<Collider>());
    }

    private static Material Mat(
        string ad,
        string hex,
        float metal = 0f,
        float smooth = 0.2f)
    {
        string klasor = "Assets/Materials/Bolum4";

        if (!AssetDatabase.IsValidFolder("Assets/Materials"))
            AssetDatabase.CreateFolder("Assets", "Materials");

        if (!AssetDatabase.IsValidFolder(klasor))
            AssetDatabase.CreateFolder("Assets/Materials", "Bolum4");

        string yol = klasor + "/" + ad + ".mat";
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
        else
            m.color = renk;

        if (m.HasProperty("_Metallic"))
            m.SetFloat("_Metallic", metal);

        if (m.HasProperty("_Smoothness"))
            m.SetFloat("_Smoothness", smooth);

        EditorUtility.SetDirty(m);
        return m;
    }

    private static Material Emisyon(string ad, string hex, float guc)
    {
        Material m = Mat(ad, hex);
        ColorUtility.TryParseHtmlString(hex, out Color renk);
        m.EnableKeyword("_EMISSION");
        m.SetColor("_EmissionColor", renk * guc);
        m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
        EditorUtility.SetDirty(m);
        return m;
    }
}
