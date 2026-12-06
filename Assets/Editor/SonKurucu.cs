using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Menü: Caydirma > Son Sahnesini Kur
/// Boş "Son" sahnesini oyunun kapanışına çevirir:
///  - Gün batımında deniz kenarı çay bahçesi: kilim örtülü masa, altın tepsi, tepside karakter bardak
///  - Sahilde bank: kahvehane bardağı denize karşı oturuyor, karşıda Kız Kulesi ve cami siluetleri
///  - Masada yolculuğun biçimleri: Tohum, Yaprak, Paket (sonra "Modelleri Guzellestir" ile güzelleşir)
///  - Ekran yazıları (Canvas + TextMeshPro) ve SonSahnesi bileşeni, alanları bağlı
///  - Sahneyi Build Profiles listesine ekler
/// Tekrar çalıştırılabilir: eskisini silip yeniden kurar.
/// </summary>
public static class SonKurucu
{
    private static readonly string[] EskiObjeler = { "SonDekor", "Tohum", "Yaprak", "Paket", "SonEkrani", "SonYonetici" };

    [MenuItem("Caydirma/Son Sahnesini Kur")]
    private static void Kur()
    {
        var sahne = EditorSceneManager.GetActiveScene();
        if (string.IsNullOrEmpty(sahne.path))
        {
            EditorUtility.DisplayDialog("Son Sahnesi", "Önce sahneyi \"Son\" adıyla kaydet (File > Save As), sonra menüyü tekrar çalıştır.", "Tamam");
            return;
        }
        if (sahne.name != OyunAkisi.SonSahnesi &&
            !EditorUtility.DisplayDialog("Son Sahnesi", "Açık sahnenin adı \"" + sahne.name + "\". Son sahnesi \"Son\" adında olmalı. Yine de kurulsun mu?", "Kur", "Vazgeç"))
            return;

        foreach (GameObject kok in sahne.GetRootGameObjects())
            if (System.Array.IndexOf(EskiObjeler, kok.name) >= 0) Undo.DestroyObjectImmediate(kok);

        KameraVeIsik();
        FinalKurucu.Gunduz();
        Aksam();

        Transform dekor = new GameObject("SonDekor").transform;
        Undo.RegisterCreatedObjectUndo(dekor.gameObject, "Son dekor");
        Manzara(dekor);
        Transform bardak = MasaVeTepsi(dekor);
        GameObject[] bicimler = Bicimler();
        Transform bankKamerasi = Bank(dekor);
        KizKulesi(dekor);
        KarsiKiyi(dekor);
        SonEkrani(out TMP_Text mesaj, out TMP_Text istatistik, out TMP_Text rozet, out TMP_Text ipucu);

        GameObject yonetici = new GameObject("SonYonetici");
        Undo.RegisterCreatedObjectUndo(yonetici, "Son yonetici");
        SonSahnesi son = yonetici.AddComponent<SonSahnesi>();
        SerializedObject so = new SerializedObject(son);
        so.FindProperty("bardak").objectReferenceValue = bardak;
        so.FindProperty("bankKamerasi").objectReferenceValue = bankKamerasi;
        SerializedProperty liste = so.FindProperty("bicimler");
        liste.arraySize = bicimler.Length;
        for (int i = 0; i < bicimler.Length; i++) liste.GetArrayElementAtIndex(i).objectReferenceValue = bicimler[i];
        so.FindProperty("mesajYazisi").objectReferenceValue = mesaj;
        so.FindProperty("istatistikYazisi").objectReferenceValue = istatistik;
        so.FindProperty("rozetYazisi").objectReferenceValue = rozet;
        so.FindProperty("ipucuYazisi").objectReferenceValue = ipucu;
        so.ApplyModifiedProperties();

        BuildListesineEkle(sahne.path);
        EditorSceneManager.MarkSceneDirty(sahne);
        Debug.Log("SonKurucu: Son sahnesi kuruldu. Şimdi Caydirma > Modelleri Guzellestir, sonra Ctrl+S.");
    }

    // ---------------- Kamera ve ışık ----------------

    private static void KameraVeIsik()
    {
        Camera kamera = Camera.main;
        if (kamera == null)
        {
            GameObject k = new GameObject("Main Camera");
            Undo.RegisterCreatedObjectUndo(k, "Kamera");
            k.tag = "MainCamera";
            kamera = k.AddComponent<Camera>();
            k.AddComponent<AudioListener>();
        }
        Undo.RecordObject(kamera.transform, "Kamera");
        Undo.RecordObject(kamera, "Kamera");
        kamera.transform.position = new Vector3(0f, 2.9f, -6.5f);
        kamera.transform.LookAt(new Vector3(0f, 1.6f, 0f));
        kamera.fieldOfView = 50f;

        bool gunesVar = false;
        foreach (Light l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            if (l.type == LightType.Directional) gunesVar = true;
        if (!gunesVar)
        {
            GameObject g = new GameObject("Directional Light");
            Undo.RegisterCreatedObjectUndo(g, "Gunes");
            g.AddComponent<Light>().type = LightType.Directional;
        }
    }

    // ---------------- Arka plan: taş zemin, deniz duvarı, deniz, vapurlar, ağaçlar ----------------

    internal static void Manzara(Transform dekor)
    {
        Material tas = FinalKurucu.Malzeme("ArnavutKaldirimi", "#cfc6b5");
        Material duvar = FinalKurucu.Malzeme("DenizDuvari", "#9c968a");
        Material duvarUst = FinalKurucu.Malzeme("DenizDuvariUst", "#b8b2a6");
        Material deniz = FinalKurucu.Malzeme("SonDeniz", "#2f7fb0", 0f, 0.9f);
        Material kiyi = FinalKurucu.Malzeme("SonUzakKiyi", "#6d5a7e"); // gün batımında mor siluet
        Material vapurBeyaz = FinalKurucu.Malzeme("VapurBeyaz", "#f4f4f0");
        Material vapurKoyu = FinalKurucu.Malzeme("VapurKoyu", "#2d3540");
        Material govde = FinalKurucu.Malzeme("AgacGovde", "#6b4a2e");
        Material yaprak = FinalKurucu.Yesil();
        Material ampul = FinalKurucu.Isikli("SonAmpul", "#ffd27a", 1.5f);
        Material kablo = FinalKurucu.Malzeme("SonKablo", "#333333");

        Transform m = FinalKurucu.Grup("Manzara", dekor);
        FinalKurucu.Parca(PrimitiveType.Cube, "Zemin", m, new Vector3(10, -0.05f, 0), new Vector3(140, 0.1f, 16), tas);
        FinalKurucu.Parca(PrimitiveType.Cube, "DenizDuvari", m, new Vector3(10, 0.45f, 8.2f), new Vector3(140, 0.9f, 0.6f), duvar);
        FinalKurucu.Parca(PrimitiveType.Cube, "DuvarUstu", m, new Vector3(10, 0.95f, 8.2f), new Vector3(140, 0.1f, 0.8f), duvarUst);
        FinalKurucu.Parca(PrimitiveType.Cube, "Deniz", m, new Vector3(0, -0.2f, 140f), new Vector3(600, 0.1f, 260f), deniz);
        FinalKurucu.Parca(PrimitiveType.Cube, "UzakKiyi", m, new Vector3(0, 3f, 250f), new Vector3(600, 8f, 10f), kiyi);

        // Vapurlar
        Vector3[] vapurlar = { new Vector3(-28, 0, 70), new Vector3(8, 0, 95) };
        foreach (Vector3 v in vapurlar)
        {
            Transform t = FinalKurucu.Grup("Vapur", m);
            t.localPosition = v;
            FinalKurucu.Parca(PrimitiveType.Cube, "Govde", t, new Vector3(0, 0.6f, 0), new Vector3(14, 1.6f, 3.5f), vapurBeyaz);
            FinalKurucu.Parca(PrimitiveType.Cube, "Alt", t, new Vector3(0, -0.1f, 0), new Vector3(14.2f, 0.4f, 3.6f), vapurKoyu);
            FinalKurucu.Parca(PrimitiveType.Cube, "Kat", t, new Vector3(0, 1.9f, 0), new Vector3(9, 1.1f, 3f), vapurBeyaz);
            FinalKurucu.Parca(PrimitiveType.Cylinder, "Baca", t, new Vector3(0, 3.1f, 0), new Vector3(0.9f, 0.7f, 0.9f), vapurKoyu);
        }

        // İki yanda ağaçlar ve aralarında ampul zinciri
        float[] xler = { -6.5f, 6.5f };
        foreach (float x in xler)
        {
            Transform a = FinalKurucu.Grup("Agac", m);
            a.localPosition = new Vector3(x, 0, 4f);
            FinalKurucu.Parca(PrimitiveType.Cylinder, "Govde", a, new Vector3(0, 1.6f, 0), new Vector3(0.35f, 1.6f, 0.35f), govde);
            FinalKurucu.Parca(PrimitiveType.Sphere, "Tepe", a, new Vector3(0, 4f, 0), new Vector3(3.2f, 2.6f, 3.2f), yaprak);
            FinalKurucu.Parca(PrimitiveType.Sphere, "Tepe2", a, new Vector3(x > 0 ? -0.8f : 0.8f, 3.4f, 0.3f), new Vector3(2.2f, 1.8f, 2.2f), yaprak);
        }
        Transform zincir = FinalKurucu.Grup("AmpulZinciri", m);
        for (int i = 0; i <= 16; i++)
        {
            float t = i / 16f;
            float x = Mathf.Lerp(-6.2f, 6.2f, t);
            float y = 3.6f - Mathf.Sin(t * Mathf.PI) * 0.8f;
            FinalKurucu.Parca(PrimitiveType.Sphere, "Ampul", zincir, new Vector3(x, y - 0.12f, 4f), Vector3.one * 0.16f, ampul);
            if (i < 16)
            {
                float t2 = (i + 1) / 16f;
                Vector3 a = new Vector3(x, y, 4f);
                Vector3 b = new Vector3(Mathf.Lerp(-6.2f, 6.2f, t2), 3.6f - Mathf.Sin(t2 * Mathf.PI) * 0.8f, 4f);
                Vector3 orta = (a + b) / 2f;
                float aci = Mathf.Atan2(b.y - a.y, b.x - a.x) * Mathf.Rad2Deg;
                FinalKurucu.Parca(PrimitiveType.Cube, "Kablo", zincir, orta, new Vector3(Vector3.Distance(a, b), 0.02f, 0.02f), kablo, new Vector3(0, 0, aci));
            }
        }

        // Yan masalar (semaverli)
        FinalKurucu.MasaModeli(m, new Vector3(-5.2f, 0, 1.5f), true);
        FinalKurucu.SemaverModeli(m, new Vector3(-5.5f, 0.96f, 1.6f));
        FinalKurucu.SandalyeModeli(m, new Vector3(-5.2f, 0, 0.3f), 180f);
        FinalKurucu.MasaModeli(m, new Vector3(5.2f, 0, 1.5f), true);
        FinalKurucu.SaksiModeli(m, new Vector3(3.6f, 0, 3f), 1f);
        FinalKurucu.SaksiModeli(m, new Vector3(-3.6f, 0, 3f), 1f);
    }

    // ---------------- Gün batımı ----------------

    internal static void Aksam()
    {
        foreach (Light l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            if (l.type == LightType.Directional)
            {
                Undo.RecordObject(l, "Aksam"); Undo.RecordObject(l.transform, "Aksam");
                ColorUtility.TryParseHtmlString("#ffb27a", out Color c);
                l.color = c; l.intensity = 1.15f;
                l.transform.rotation = Quaternion.Euler(9f, 165f, 0f); // denizin üstünde alçak güneş, bize doğru
                RenderSettings.sun = l;
            }
        Shader gok = Shader.Find("Skybox/Procedural");
        if (gok != null)
        {
            const string yol = "Assets/Materials/Final/GunBatimi.mat";
            Material m = AssetDatabase.LoadAssetAtPath<Material>(yol);
            if (m == null) { m = new Material(gok); AssetDatabase.CreateAsset(m, yol); }
            ColorUtility.TryParseHtmlString("#b9708f", out Color tint);
            ColorUtility.TryParseHtmlString("#5d7fae", out Color zemin);
            m.SetColor("_SkyTint", tint);
            m.SetColor("_GroundColor", zemin);
            m.SetFloat("_AtmosphereThickness", 2.2f);
            m.SetFloat("_SunSize", 0.09f);
            m.SetFloat("_Exposure", 1.25f);
            EditorUtility.SetDirty(m);
            RenderSettings.skybox = m;
        }
        ColorUtility.TryParseHtmlString("#e9a07e", out Color sis);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = sis;
        RenderSettings.fogStartDistance = 90f;
        RenderSettings.fogEndDistance = 520f;
        DynamicGI.UpdateEnvironment();
    }

    // ---------------- Sahil bankı: bardak denize karşı oturuyor ----------------

    private static readonly Vector3 BankYeri = new Vector3(30f, 0f, 6.4f);

    private static Transform Bank(Transform dekor)
    {
        Transform bank = FinalKurucu.Grup("SahilBanki", dekor);
        bank.position = BankYeri;
        Material tahta = FinalKurucu.Malzeme("BankTahta", "#a5672f", 0f, 0.35f);
        Material demir = FinalKurucu.Malzeme("BankDemir", "#2b2f33", 0.6f, 0.4f);

        // Sırtsız ahşap bank: 4 çıta, döküm ayaklar
        for (int i = 0; i < 4; i++)
            FinalKurucu.Parca(PrimitiveType.Cube, "Cita", bank, new Vector3(0, 0.52f, -0.27f + i * 0.18f), new Vector3(3.6f, 0.06f, 0.15f), tahta);
        foreach (float x in new[] { -1.5f, 1.5f })
        {
            FinalKurucu.Parca(PrimitiveType.Cube, "Ayak", bank, new Vector3(x, 0.25f, 0), new Vector3(0.1f, 0.5f, 0.6f), demir);
            FinalKurucu.Parca(PrimitiveType.Cube, "Taban", bank, new Vector3(x, 0.03f, 0), new Vector3(0.14f, 0.06f, 0.75f), demir);
        }

        // Kahvehane bardağı, tabağıyla bankta oturuyor; yüzü denize dönük (arkası bize)
        GameObject bardak = FinalKurucu.BardakOlustur(bank);
        bardak.name = "BanktakiBardak";
        DonusumKurucu.KahvehaneSusle(bardak.transform);
        bardak.transform.localScale = Vector3.one * 0.5f;
        bardak.transform.localPosition = new Vector3(-0.2f, 0.55f + 1.05f * 0.5f, 0f);
        bardak.transform.localEulerAngles = Vector3.zero;
        BardakAnimasyonu anim = bardak.GetComponent<BardakAnimasyonu>();
        if (anim != null)
        {
            SerializedObject ao = new SerializedObject(anim);
            ao.FindProperty("kosuyor").boolValue = false;
            ao.ApplyModifiedProperties();
        }

        // Yanında tabakta simit
        Material porselen = FinalKurucu.Malzeme("TabakPorselen", "#fbfaf6", 0f, 0.8f);
        Material kirmizi = FinalKurucu.Malzeme("TabakKirmizi", "#e2452b", 0f, 0.8f);
        Material hamur = FinalKurucu.Malzeme("SimitHamur", "#b8732e", 0f, 0.5f);
        Material susam = FinalKurucu.Malzeme("Susam", "#f3e2b8");
        Transform simit = FinalKurucu.Grup("Simit", bank);
        simit.localPosition = new Vector3(0.75f, 0.56f, 0f);
        FinalKurucu.Parca(PrimitiveType.Cylinder, "Tabak", simit, Vector3.zero, new Vector3(0.55f, 0.01f, 0.55f), porselen);
        for (int i = 0; i < 8; i++)
        {
            float a = i / 8f * Mathf.PI * 2f;
            FinalKurucu.Parca(PrimitiveType.Sphere, "Desen", simit, new Vector3(Mathf.Cos(a) * 0.22f, 0.011f, Mathf.Sin(a) * 0.22f), new Vector3(0.07f, 0.005f, 0.035f), kirmizi, new Vector3(0, -a * Mathf.Rad2Deg, 0));
        }
        for (int i = 0; i < 14; i++)
        {
            float a = i / 14f * Mathf.PI * 2f;
            Vector3 k = new Vector3(Mathf.Cos(a) * 0.13f, 0.05f, Mathf.Sin(a) * 0.13f);
            FinalKurucu.Parca(PrimitiveType.Sphere, "Halka", simit, k, Vector3.one * 0.08f, hamur);
            FinalKurucu.Parca(PrimitiveType.Sphere, "Susam", simit, k * 1.05f + Vector3.up * 0.035f, new Vector3(0.018f, 0.01f, 0.01f), susam, new Vector3(0, a * Mathf.Rad2Deg, 0));
        }

        // Bankın ucunda kıvrılıp uyuyan tekir kedi (artık dost)
        Material tekir = FinalKurucu.Malzeme("SonKedi", "#8d7b68");
        Material cizgi = FinalKurucu.Malzeme("SonKediCizgi", "#5e4f40");
        Transform kedi = FinalKurucu.Grup("UyuyanKedi", bank);
        kedi.localPosition = new Vector3(-1.25f, 0.55f, 0f);
        FinalKurucu.Parca(PrimitiveType.Sphere, "Govde", kedi, new Vector3(0, 0.14f, 0), new Vector3(0.6f, 0.28f, 0.42f), tekir);
        for (int i = 0; i < 3; i++)
            FinalKurucu.Parca(PrimitiveType.Cube, "Cizgi", kedi, new Vector3(-0.15f + i * 0.13f, 0.27f, 0), new Vector3(0.04f, 0.02f, 0.36f), cizgi);
        FinalKurucu.Parca(PrimitiveType.Sphere, "Bas", kedi, new Vector3(0.3f, 0.17f, -0.08f), Vector3.one * 0.22f, tekir);
        FinalKurucu.Parca(PrimitiveType.Cube, "Kulak", kedi, new Vector3(0.27f, 0.3f, -0.13f), new Vector3(0.06f, 0.09f, 0.06f), tekir, new Vector3(0, 0, 20));
        FinalKurucu.Parca(PrimitiveType.Cube, "Kulak", kedi, new Vector3(0.37f, 0.28f, -0.03f), new Vector3(0.06f, 0.09f, 0.06f), tekir, new Vector3(0, 0, -20));
        FinalKurucu.Parca(PrimitiveType.Capsule, "Kuyruk", kedi, new Vector3(0.05f, 0.06f, -0.22f), new Vector3(0.08f, 0.28f, 0.08f), tekir, new Vector3(0, 0, 90));

        // Demir korkuluk (bankın önünde, deniz duvarının üstünde) ve sokak lambası
        Material siyah = FinalKurucu.Malzeme("Korkuluk", "#2e3338", 0.5f, 0.4f);
        Transform korkuluk = FinalKurucu.Grup("Korkuluk", dekor);
        for (float x = -6f; x <= 60f; x += 1.2f)
            FinalKurucu.Parca(PrimitiveType.Cylinder, "Dikme", korkuluk, new Vector3(x, 1.45f, 8.2f), new Vector3(0.05f, 0.45f, 0.05f), siyah);
        foreach (float y in new[] { 1.85f, 1.35f })
            FinalKurucu.Parca(PrimitiveType.Cube, "Tirabzan", korkuluk, new Vector3(27f, y, 8.2f), new Vector3(66f, 0.06f, 0.06f), siyah);
        Transform lamba = FinalKurucu.Grup("SokakLambasi", dekor);
        lamba.position = BankYeri + new Vector3(3.2f, 0f, 0.6f);
        FinalKurucu.Parca(PrimitiveType.Cylinder, "Direk", lamba, new Vector3(0, 1.6f, 0), new Vector3(0.12f, 1.6f, 0.12f), siyah);
        FinalKurucu.Parca(PrimitiveType.Cube, "Fener", lamba, new Vector3(0, 3.35f, 0), new Vector3(0.35f, 0.4f, 0.35f), FinalKurucu.Isikli("LambaIsigi", "#ffe9a0", 2.5f));
        FinalKurucu.Parca(PrimitiveType.Cube, "Sapka", lamba, new Vector3(0, 3.6f, 0), new Vector3(0.5f, 0.08f, 0.5f), siyah);

        // Kameranın kayacağı yer: bankın arkası, bardağın omzunun üstünden denize ve Kız Kulesi'ne bakış
        GameObject kk = new GameObject("BankKamerasi");
        kk.transform.SetParent(dekor, false);
        kk.transform.position = BankYeri + new Vector3(-0.4f, 2.3f, -4.2f);
        kk.transform.LookAt(BankYeri + new Vector3(4f, 1.2f, 30f));
        return kk.transform;
    }

    // ---------------- Kız Kulesi (denizde, adacıkta) ----------------

    internal static void KizKulesi(Transform dekor)
    {
        Material kaya = FinalKurucu.Malzeme("KuleKaya", "#5b5350");
        Material sur = FinalKurucu.Malzeme("KuleSur", "#e9dfca");
        Material beyaz = FinalKurucu.Malzeme("KuleBeyaz", "#f6f0e2");
        Material kursun = FinalKurucu.Malzeme("KuleKursun", "#7f868e", 0.6f, 0.5f);
        Material pencere = FinalKurucu.Malzeme("KulePencere", "#4d4a52");
        Material isik = FinalKurucu.Isikli("KuleFeneri", "#fff2b0", 3f);
        Material bayrak = FinalKurucu.Malzeme("KuleBayrak", "#d32f2f");

        Transform k = FinalKurucu.Grup("KizKulesi", dekor);
        k.position = new Vector3(44f, 0f, 120f);
        FinalKurucu.Parca(PrimitiveType.Cylinder, "Adacik", k, new Vector3(0, -0.2f, 0), new Vector3(34f, 1.2f, 20f), kaya);
        // Sur duvarı ve mazgallar
        FinalKurucu.Parca(PrimitiveType.Cube, "Sur", k, new Vector3(0, 2f, 0), new Vector3(28f, 3f, 14f), sur);
        for (int i = 0; i < 13; i++)
            FinalKurucu.Parca(PrimitiveType.Cube, "Mazgal", k, new Vector3(-13f + i * 2.17f, 3.9f, -7f), new Vector3(1f, 0.9f, 0.6f), sur);
        // Ana bina ve kurşun çatı
        FinalKurucu.Parca(PrimitiveType.Cube, "Bina", k, new Vector3(-3f, 6f, 1f), new Vector3(15f, 6f, 9f), beyaz);
        FinalKurucu.Parca(PrimitiveType.Cube, "Cati", k, new Vector3(-3f, 9.3f, 1f), new Vector3(16f, 0.8f, 10f), kursun);
        for (int i = 0; i < 4; i++)
            FinalKurucu.Parca(PrimitiveType.Capsule, "Pencere", k, new Vector3(-8.4f + i * 3.4f, 6f, -3.55f), new Vector3(0.9f, 1.1f, 0.2f), pencere);
        // Kule: ince uzun gövde, fener katı, kurşun külah, bayrak
        Vector3 t = new Vector3(7f, 0f, 1f);
        FinalKurucu.Parca(PrimitiveType.Cylinder, "Kule", k, t + new Vector3(0, 10f, 0), new Vector3(4.6f, 7f, 4.6f), beyaz);
        FinalKurucu.Parca(PrimitiveType.Cylinder, "Kusak", k, t + new Vector3(0, 17.2f, 0), new Vector3(5.4f, 0.35f, 5.4f), sur);
        FinalKurucu.Parca(PrimitiveType.Cylinder, "FenerKati", k, t + new Vector3(0, 18.8f, 0), new Vector3(3.2f, 1.3f, 3.2f), beyaz);
        FinalKurucu.Parca(PrimitiveType.Cylinder, "Fener", k, t + new Vector3(0, 18.9f, 0), new Vector3(3.25f, 0.6f, 3.25f), isik);
        FinalKurucu.Parca(PrimitiveType.Sphere, "Kulah", k, t + new Vector3(0, 21.2f, 0), new Vector3(3.4f, 4.2f, 3.4f), kursun);
        FinalKurucu.Parca(PrimitiveType.Cylinder, "Alem", k, t + new Vector3(0, 23.8f, 0), new Vector3(0.15f, 1.2f, 0.15f), kursun);
        FinalKurucu.Parca(PrimitiveType.Cube, "Bayrak", k, t + new Vector3(0.9f, 24.6f, 0), new Vector3(1.6f, 1f, 0.05f), bayrak);
        for (int i = 0; i < 3; i++)
            FinalKurucu.Parca(PrimitiveType.Capsule, "KulePenceresi", k, t + new Vector3(0, 6.5f + i * 3.5f, -2.3f), new Vector3(0.8f, 1f, 0.2f), pencere);
    }

    // ---------------- Karşı kıyı: cami ve minare siluetleri ----------------

    internal static void KarsiKiyi(Transform dekor)
    {
        Material siluet = FinalKurucu.Malzeme("CamiSiluet", "#5e4c70");
        Transform kk = FinalKurucu.Grup("KarsiKiyi", dekor);
        float[] xler = { -60f, 15f, 95f };
        foreach (float x in xler)
        {
            Transform c = FinalKurucu.Grup("Cami", kk);
            c.position = new Vector3(x, 6f, 244f);
            FinalKurucu.Parca(PrimitiveType.Cube, "Govde", c, new Vector3(0, 4f, 0), new Vector3(30f, 8f, 20f), siluet);
            FinalKurucu.Parca(PrimitiveType.Sphere, "Kubbe", c, new Vector3(0, 8f, 0), new Vector3(20f, 16f, 20f), siluet);
            foreach (float dx in new[] { -11f, 11f })
                FinalKurucu.Parca(PrimitiveType.Sphere, "YarimKubbe", c, new Vector3(dx, 7f, 0), new Vector3(8f, 7f, 8f), siluet);
            foreach (float dx in new[] { -19f, 19f })
            {
                FinalKurucu.Parca(PrimitiveType.Cylinder, "Minare", c, new Vector3(dx, 12f, 0), new Vector3(1.4f, 12f, 1.4f), siluet);
                FinalKurucu.Parca(PrimitiveType.Sphere, "Kulah", c, new Vector3(dx, 25f, 0), new Vector3(1.6f, 4f, 1.6f), siluet);
            }
        }
    }

    // ---------------- Kilim masa, altın tepsi, bardak ----------------

    private static Transform MasaVeTepsi(Transform dekor)
    {
        Transform masa = FinalKurucu.Grup("BuyukMasa", dekor);
        Material kilim = FinalKurucu.Kilim();
        Material kenar = FinalKurucu.KilimKenar();
        Material desen = FinalKurucu.KilimDesen();
        Material tahta = FinalKurucu.Tahta();
        Material altin = FinalKurucu.Altin();

        foreach (int x in new[] { -1, 1 })
            foreach (int z in new[] { -1, 1 })
                FinalKurucu.Parca(PrimitiveType.Cube, "Ayak", masa, new Vector3(x * 3.2f, 0.47f, z * 1.3f), new Vector3(0.15f, 0.94f, 0.15f), tahta);
        FinalKurucu.Parca(PrimitiveType.Cube, "Ortu", masa, new Vector3(0, 0.97f, 0), new Vector3(7.2f, 0.06f, 3.2f), kilim);
        FinalKurucu.Parca(PrimitiveType.Cube, "OnSarkinti", masa, new Vector3(0, 0.78f, -1.61f), new Vector3(7.2f, 0.4f, 0.02f), kilim);
        FinalKurucu.Parca(PrimitiveType.Cube, "OnKenar", masa, new Vector3(0, 0.6f, -1.62f), new Vector3(7.2f, 0.06f, 0.02f), kenar);
        for (int i = -3; i <= 3; i++) // önde kilim deseni
            FinalKurucu.Parca(PrimitiveType.Cube, "Desen", masa, new Vector3(i * 1f, 0.8f, -1.625f), new Vector3(0.22f, 0.22f, 0.01f), desen, new Vector3(0, 0, 45));

        // Altın tepsi
        Transform tepsi = FinalKurucu.Grup("AltinTepsi", masa);
        tepsi.localPosition = new Vector3(1.6f, 1f, 0f);
        FinalKurucu.Parca(PrimitiveType.Cylinder, "Tepsi", tepsi, new Vector3(0, 0.03f, 0), new Vector3(2.2f, 0.03f, 2.2f), altin);
        FinalKurucu.Parca(PrimitiveType.Cylinder, "TepsiKenar", tepsi, new Vector3(0, 0.07f, 0), new Vector3(2.3f, 0.02f, 2.3f), altin);

        // Karakter bardak tepside, yüzü kameraya dönük, koşmadan durur
        GameObject bardak = FinalKurucu.BardakOlustur(tepsi);
        bardak.transform.localScale = Vector3.one * 0.85f;
        bardak.transform.localPosition = new Vector3(0, 0.08f + 0.85f, 0); // ayaklar tepsinin üstünde
        bardak.transform.localEulerAngles = new Vector3(0, 180f, 0);
        BardakAnimasyonu anim = bardak.GetComponent<BardakAnimasyonu>();
        if (anim != null)
        {
            SerializedObject ao = new SerializedObject(anim);
            ao.FindProperty("kosuyor").boolValue = false;
            ao.ApplyModifiedProperties();
        }
        return bardak.transform;
    }

    // ---------------- Yolculuğun biçimleri (masanın sol yanında) ----------------

    private static GameObject[] Bicimler()
    {
        var liste = new List<GameObject>
        {
            Bicim("Tohum", PrimitiveType.Sphere, new Vector3(-2.6f, 1.25f, 0f), Vector3.one * 0.5f, "#7a4a26"),
            Bicim("Yaprak", PrimitiveType.Capsule, new Vector3(-1.6f, 1.5f, 0f), new Vector3(0.5f, 0.5f, 0.15f), "#4f9a35"),
            Bicim("Paket", PrimitiveType.Cube, new Vector3(-0.5f, 1.32f, 0f), new Vector3(0.45f, 0.63f, 0.27f), "#1f6b3a"),
        };
        return liste.ToArray();
    }

    private static GameObject Bicim(string ad, PrimitiveType tip, Vector3 konum, Vector3 olcek, string renk)
    {
        GameObject go = GameObject.CreatePrimitive(tip);
        Undo.RegisterCreatedObjectUndo(go, ad);
        go.name = ad;
        go.transform.position = konum;
        go.transform.localScale = olcek;
        Object.DestroyImmediate(go.GetComponent<Collider>());
        go.GetComponent<MeshRenderer>().sharedMaterial = FinalKurucu.Malzeme("Son" + ad, renk);
        return go;
    }

    // ---------------- Ekran yazıları ----------------

    private static void SonEkrani(out TMP_Text mesaj, out TMP_Text istatistik, out TMP_Text rozet, out TMP_Text ipucu)
    {
        GameObject c = new GameObject("SonEkrani", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        Undo.RegisterCreatedObjectUndo(c, "Son ekrani");
        c.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler cs = c.GetComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1920, 1080);
        cs.matchWidthOrHeight = 0.5f;
        Transform t = c.transform;

        Serit(t, "UstSerit", true, 175f);
        Serit(t, "AltSerit", false, 200f);

        mesaj = Yazi(t, "Mesaj", new Vector2(0.5f, 1f), new Vector2(0, -85), new Vector2(1700, 150), 64, "#ffffff");
        rozet = Yazi(t, "Rozet", new Vector2(0.5f, 1f), new Vector2(0, -250), new Vector2(1400, 160), 56, "#ffd34d");
        istatistik = Yazi(t, "Istatistik", new Vector2(0.5f, 0f), new Vector2(0, 125), new Vector2(1700, 80), 46, "#ffffff");
        ipucu = Yazi(t, "Ipucu", new Vector2(0.5f, 0f), new Vector2(0, 50), new Vector2(1400, 60), 32, "#f1e4c8");
        rozet.textWrappingMode = TextWrappingModes.Normal; // iki satır
    }

    private static void Serit(Transform ebeveyn, string ad, bool ust, float boy)
    {
        GameObject s = new GameObject(ad, typeof(RectTransform), typeof(Image));
        s.transform.SetParent(ebeveyn, false);
        RectTransform r = s.GetComponent<RectTransform>();
        r.anchorMin = new Vector2(0, ust ? 1 : 0);
        r.anchorMax = new Vector2(1, ust ? 1 : 0);
        r.pivot = new Vector2(0.5f, ust ? 1 : 0);
        r.sizeDelta = new Vector2(0, boy);
        r.anchoredPosition = Vector2.zero;
        s.GetComponent<Image>().color = new Color(0.23f, 0.12f, 0.05f, 0.55f);
        s.GetComponent<Image>().raycastTarget = false;
    }

    private static TMP_Text Yazi(Transform ebeveyn, string ad, Vector2 capa, Vector2 konum, Vector2 boyut, float punto, string renk)
    {
        GameObject y = new GameObject(ad, typeof(RectTransform));
        y.transform.SetParent(ebeveyn, false);
        RectTransform r = y.GetComponent<RectTransform>();
        r.anchorMin = r.anchorMax = capa;
        r.pivot = new Vector2(0.5f, 0.5f);
        r.anchoredPosition = konum;
        r.sizeDelta = boyut;
        TextMeshProUGUI tmp = y.AddComponent<TextMeshProUGUI>();
        tmp.text = ad;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.fontStyle = FontStyles.Bold;
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        tmp.enableAutoSizing = true;
        tmp.fontSizeMin = 18;
        tmp.fontSizeMax = punto;
        tmp.fontSize = punto;
        ColorUtility.TryParseHtmlString(renk, out Color c);
        tmp.color = c;
        tmp.raycastTarget = false;
        return tmp;
    }

    // ---------------- Build Profiles ----------------

    private static void BuildListesineEkle(string yol)
    {
        var sahneler = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        foreach (var s in sahneler) if (s.path == yol) return;
        sahneler.Add(new EditorBuildSettingsScene(yol, true));
        EditorBuildSettings.scenes = sahneler.ToArray();
        Debug.Log("SonKurucu: " + yol + " Build Profiles listesine eklendi.");
    }
}
