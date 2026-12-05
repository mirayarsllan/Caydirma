using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
 
/// <summary>
/// Menü: Caydirma > Son Sahnesini Kur
/// Boş "Son" sahnesini oyunun kapanışına çevirir:
///  - Gündüz deniz kenarı çay bahçesi: kilim örtülü masa, altın tepsi, tepside karakter bardak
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
        RenderSettings.fogStartDistance = 40f;
        RenderSettings.fogEndDistance = 260f;
 
        Transform dekor = new GameObject("SonDekor").transform;
        Undo.RegisterCreatedObjectUndo(dekor.gameObject, "Son dekor");
        Manzara(dekor);
        Transform bardak = MasaVeTepsi(dekor);
        GameObject[] bicimler = Bicimler();
        SonEkrani(out TMP_Text mesaj, out TMP_Text istatistik, out TMP_Text rozet, out TMP_Text ipucu);
 
        GameObject yonetici = new GameObject("SonYonetici");
        Undo.RegisterCreatedObjectUndo(yonetici, "Son yonetici");
        SonSahnesi son = yonetici.AddComponent<SonSahnesi>();
        SerializedObject so = new SerializedObject(son);
        so.FindProperty("bardak").objectReferenceValue = bardak;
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
 
    private static void Manzara(Transform dekor)
    {
        Material tas = FinalKurucu.Malzeme("ArnavutKaldirimi", "#cfc6b5");
        Material duvar = FinalKurucu.Malzeme("DenizDuvari", "#9c968a");
        Material duvarUst = FinalKurucu.Malzeme("DenizDuvariUst", "#b8b2a6");
        Material deniz = FinalKurucu.Malzeme("SonDeniz", "#2f7fb0", 0f, 0.9f);
        Material kiyi = FinalKurucu.Malzeme("SonUzakKiyi", "#8fa8b5");
        Material vapurBeyaz = FinalKurucu.Malzeme("VapurBeyaz", "#f4f4f0");
        Material vapurKoyu = FinalKurucu.Malzeme("VapurKoyu", "#2d3540");
        Material govde = FinalKurucu.Malzeme("AgacGovde", "#6b4a2e");
        Material yaprak = FinalKurucu.Yesil();
        Material ampul = FinalKurucu.Isikli("SonAmpul", "#ffd27a", 1.5f);
        Material kablo = FinalKurucu.Malzeme("SonKablo", "#333333");
 
        Transform m = FinalKurucu.Grup("Manzara", dekor);
        FinalKurucu.Parca(PrimitiveType.Cube, "Zemin", m, new Vector3(0, -0.05f, 0), new Vector3(60, 0.1f, 16), tas);
        FinalKurucu.Parca(PrimitiveType.Cube, "DenizDuvari", m, new Vector3(0, 0.45f, 8.2f), new Vector3(60, 0.9f, 0.6f), duvar);
        FinalKurucu.Parca(PrimitiveType.Cube, "DuvarUstu", m, new Vector3(0, 0.95f, 8.2f), new Vector3(60, 0.1f, 0.8f), duvarUst);
        FinalKurucu.Parca(PrimitiveType.Cube, "Deniz", m, new Vector3(0, -0.2f, 140f), new Vector3(600, 0.1f, 260f), deniz);
        FinalKurucu.Parca(PrimitiveType.Cube, "UzakKiyi", m, new Vector3(0, 3f, 250f), new Vector3(600, 8f, 10f), kiyi);
 
        // Vapurlar
        Vector3[] vapurlar = { new Vector3(-28, 0, 70), new Vector3(22, 0, 110) };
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
 
        Serit(t, "UstSerit", true, 150f);
        Serit(t, "AltSerit", false, 200f);
 
        mesaj = Yazi(t, "Mesaj", new Vector2(0.5f, 1f), new Vector2(0, -75), new Vector2(1700, 120), 64, "#ffffff");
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
 