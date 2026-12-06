using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
 
/// <summary>
/// Menü: Caydirma > Yol Haritasini Kur
/// "YolHaritasi" adlı sahneyi tasarımdaki (gorseller/arayuz/yolharitasi.png) yol haritasına çevirir:
///  - Kâğıt arka plan + kıvrımlı yol (Assets/Resources/UI/harita_arkaplan.png)
///  - 7 durak madalyonu (bölüm renkleri ve karakterleri), numara rozeti, ödül rozeti, 3 yıldız, ad etiketi
///  - Üst bar (Menü butonu, başlık, toplam yıldız), seçili durağın bilgi kartı + OYNA butonu
///  - Sahneyi Build Profiles listesinde AnaMenu'nün hemen arkasına koyar
/// Tekrar çalıştırılabilir. Sonra Ctrl+S.
/// </summary>
public static class YolHaritasiKurucu
{
    private static readonly string[] EskiObjeler = { "HaritaEkrani", "HaritaYonetici", "EventSystem" };
 
    // Durak merkezleri (1920x1080, sol üst köşeden) — harita_arkaplan.png'deki yolla aynı
    private static readonly Vector2[] Konumlar =
    {
        new Vector2(216, 840), new Vector2(480, 624), new Vector2(744, 840), new Vector2(1008, 624),
        new Vector2(1260, 840), new Vector2(1500, 600), new Vector2(1728, 828)
    };
 
    private static Sprite panel;
 
    [MenuItem("Caydirma/Yol Haritasini Kur")]
    private static void Kur()
    {
        var sahne = EditorSceneManager.GetActiveScene();
        if (string.IsNullOrEmpty(sahne.path))
        {
            EditorUtility.DisplayDialog("Yol Haritası", "Önce sahneyi \"YolHaritasi\" adıyla Assets/Scenes içine kaydet (File > Save As), sonra menüyü tekrar çalıştır.", "Tamam");
            return;
        }
        if (sahne.name != OyunAkisi.YolHaritasiSahnesi &&
            !EditorUtility.DisplayDialog("Yol Haritası", "Açık sahnenin adı \"" + sahne.name + "\". Yol haritası \"YolHaritasi\" adında olmalı. Yine de kurulsun mu?", "Kur", "Vazgeç"))
            return;
 
        ArayuzResimAyari.Hazirla();
        panel = ArayuzResimAyari.Al("panel");
        if (panel == null || ArayuzResimAyari.Al("durak1") == null)
        {
            EditorUtility.DisplayDialog("Yol Haritası", "Resimler bulunamadı. UI klasörünü Assets/Resources içine kopyala (Assets/Resources/UI/durak1.png ...).", "Tamam");
            return;
        }
 
        foreach (GameObject kok in sahne.GetRootGameObjects())
            if (System.Array.IndexOf(EskiObjeler, kok.name) >= 0) Undo.DestroyObjectImmediate(kok);
 
        Kamera();
 
        GameObject yon = new GameObject("HaritaYonetici");
        Undo.RegisterCreatedObjectUndo(yon, "Harita yonetici");
        YolHaritasi harita = yon.AddComponent<YolHaritasi>();
        AudioSource muzik = yon.AddComponent<AudioSource>();
        muzik.loop = true; muzik.playOnAwake = true; muzik.volume = 0.4f;
        muzik.clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sounds/MenuMuzigi.wav");
 
        Ekran(harita);
 
        GameObject es = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        Undo.RegisterCreatedObjectUndo(es, "EventSystem");
 
        BuildListesineKoy(sahne.path);
        EditorSceneManager.MarkSceneDirty(sahne);
        Debug.Log("YolHaritasiKurucu: yol haritası kuruldu. Ctrl+S ile kaydet.");
    }
 
    private static void Kamera()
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
        Undo.RecordObject(kamera, "Kamera");
        kamera.clearFlags = CameraClearFlags.SolidColor;
        kamera.backgroundColor = Arayuz.Renk("#f3e3bf");
    }
 
    private static void Ekran(YolHaritasi harita)
    {
        GameObject c = new GameObject("HaritaEkrani", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Undo.RegisterCreatedObjectUndo(c, "Harita ekrani");
        c.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler cs = c.GetComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1920, 1080);
        cs.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand; // 1920x1080 her ekranda tamamen görünür
        Transform ekran = c.transform;
 
        // Harita: sabit 1920x1080 alan, ortada (16:10 ekranda da duraklar kesilmez)
        RectTransform alan = Arayuz.Kutu(ekran, "Harita", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1920, 1080), Color.white, ArayuzResimAyari.Al("harita_arkaplan"));
        alan.GetComponent<Image>().preserveAspect = false;
        Transform t = alan;
 
        // Seçim halkası (madalyonların arkasında)
        RectTransform halka = Arayuz.Kutu(t, "SecimHalkasi", new Vector2(0, 1), new Vector2(Konumlar[0].x, -Konumlar[0].y), new Vector2(262, 262), Color.white, ArayuzResimAyari.Al("halka"));
 
        // Duraklar
        var resimler = new Image[7];
        var acik = new Sprite[7];
        var kilitli = new Sprite[7];
        var yildizlar = new Image[21];
        Sprite yBos = ArayuzResimAyari.Al("yildiz_bos");
        for (int i = 0; i < 7; i++)
        {
            int no = i + 1;
            Color renk = BolumBilgileri.Renk(no);
            Vector2 merkez = new Vector2(Konumlar[i].x, -Konumlar[i].y);
            acik[i] = ArayuzResimAyari.Al("durak" + no);
            kilitli[i] = ArayuzResimAyari.Al("durak" + no + "_kilit");
 
            RectTransform d = Arayuz.Kutu(t, "Durak" + no, new Vector2(0, 1), merkez, new Vector2(196, 196), Color.white, acik[i]);
            Image im = d.GetComponent<Image>();
            im.raycastTarget = true;
            resimler[i] = im;
            Button b = d.gameObject.AddComponent<Button>();
            b.targetGraphic = im;
            ColorBlock cb = b.colors; cb.highlightedColor = new Color(1f, 0.95f, 0.85f); cb.selectedColor = Color.white; b.colors = cb;
            UnityEventTools.AddIntPersistentListener(b.onClick, harita.Sec, no);
 
            // Numara rozeti (sol üst) ve ödül rozeti (sağ alt)
            RectTransform nr = Arayuz.Kutu(d, "Numara", new Vector2(0.5f, 0.5f), new Vector2(-74, 72), new Vector2(64, 64), Color.white, ArayuzResimAyari.Al("daire"));
            Arayuz.Kutu(nr, "Ic", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(54, 54), renk, ArayuzResimAyari.Al("daire"));
            Arayuz.Yazi(nr, "Yazi", Vector2.zero, new Vector2(50, 50), no.ToString(), 36, Color.white);
            RectTransform od = Arayuz.Kutu(d, "OdulRozeti", new Vector2(0.5f, 0.5f), new Vector2(74, -72), new Vector2(66, 66), renk, ArayuzResimAyari.Al("daire"));
            Arayuz.Kutu(od, "Ic", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(58, 58), Color.white, ArayuzResimAyari.Al("daire"));
            Arayuz.Kutu(od, "Ikon", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(48, 48), Color.white, ArayuzResimAyari.Al("odul" + no));
 
            // 3 yıldız (üstte)
            for (int j = 0; j < 3; j++)
            {
                RectTransform y = Arayuz.Kutu(d, "Yildiz" + (j + 1), new Vector2(0.5f, 0.5f), new Vector2((j - 1) * 48, 128), new Vector2(46, 46), Color.white, yBos);
                yildizlar[i * 3 + j] = y.GetComponent<Image>();
            }
 
            // Ad etiketi (altta)
            RectTransform et = Arayuz.Kutu(t, "Etiket" + no, new Vector2(0, 1), merkez + new Vector2(0, -150), new Vector2(230, 74), renk, panel, true);
            Arayuz.Yazi(et, "Ad", new Vector2(0, 12), new Vector2(210, 40), OyunAkisi.BolumAdi(no), 32, Color.white);
            Arayuz.Yazi(et, "Alt", new Vector2(0, -20), new Vector2(210, 26), BolumBilgileri.Bicim(no), 20, new Color(1, 1, 1, 0.88f), false);
        }
 
        // Üst bar
        RectTransform bar = Arayuz.Kutu(ekran, "UstBar", new Vector2(0.5f, 1), new Vector2(0, -55), new Vector2(1920, 110), Arayuz.Kahve);
        bar.anchorMin = new Vector2(0, 1); bar.anchorMax = new Vector2(1, 1); bar.sizeDelta = new Vector2(0, 110);
        RectTransform cizgi = Arayuz.Kutu(bar, "AltinCizgi", new Vector2(0.5f, 0), new Vector2(0, -3), new Vector2(0, 6), Arayuz.Altin);
        cizgi.anchorMin = new Vector2(0, 0); cizgi.anchorMax = new Vector2(1, 0); cizgi.sizeDelta = new Vector2(0, 6);
        Arayuz.Yazi(bar, "Baslik", new Vector2(0, 8), new Vector2(800, 80), "YOL HARİTASI", 64, Arayuz.Krem);
        Arayuz.Yazi(bar, "AltBaslik", new Vector2(0, -40), new Vector2(400, 28), "Tohumdan bardağa", 24, Arayuz.Altin, false);
        Button menu = Arayuz.Buton(bar, "MenuButonu", new Vector2(0, 0.5f), new Vector2(150, 0), new Vector2(230, 76), "‹ Menü", false, panel);
        UnityEventTools.AddPersistentListener(menu.onClick, harita.AnaMenuyeDon);
        RectTransform rozet = Arayuz.Kutu(bar, "ToplamYildiz", new Vector2(1, 0.5f), new Vector2(-160, 0), new Vector2(250, 76), new Color(0, 0, 0, 0.35f), panel, true);
        Arayuz.Kutu(rozet, "Yildiz", new Vector2(0, 0.5f), new Vector2(50, 0), new Vector2(56, 56), Color.white, ArayuzResimAyari.Al("yildiz"));
        TMP_Text toplam = Arayuz.Yazi(rozet, "Sayi", new Vector2(28, 0), new Vector2(160, 60), "0 / 21", 44, Color.white);
 
        // Bilgi kartı
        Vector2 orta = new Vector2(0.5f, 0.5f);
        RectTransform kart = Arayuz.Kutu(t, "BilgiKarti", new Vector2(0.5f, 1), new Vector2(120, -292), new Vector2(880, 250), Renk("#6d4428"), panel, true);
        Arayuz.Kutu(kart, "Ic", orta, new Vector2(0, -26), new Vector2(868, 186), Arayuz.Krem, panel, true);
        TMP_Text baslik = Arayuz.Yazi(kart, "Baslik", new Vector2(0, 94), new Vector2(740, 50), "1. DURAK", 36, Color.white);
        Image resim = Arayuz.Kutu(kart, "Resim", orta, new Vector2(-340, -26), new Vector2(150, 150), Color.white, acik[0]).GetComponent<Image>();
        TMP_Text metin = Arayuz.Yazi(kart, "Metin", new Vector2(-30, -26), new Vector2(420, 170), "", 30, Arayuz.Kahve, false);
        metin.alignment = TextAlignmentOptions.Left;
        metin.enableAutoSizing = false;
        metin.fontSize = 28;
        metin.lineSpacing = 10f;
        metin.overflowMode = TextOverflowModes.Overflow;
        Button oyna = Arayuz.Buton(kart, "OynaButonu", orta, new Vector2(310, -26), new Vector2(210, 96), "OYNA", true, panel);
        UnityEventTools.AddPersistentListener(oyna.onClick, harita.Oyna);
        TMP_Text oynaYazi = oyna.transform.Find("Ic/Yazi").GetComponent<TMP_Text>();
 
        // Tuş ipucu
        RectTransform ip = Arayuz.Yazi(ekran, "Ipucu", Vector2.zero, new Vector2(1200, 44), "A / D: durak seç   ·   Enter: oyna   ·   Esc: menü", 30, Renk("#5a4030")).rectTransform;
        ip.anchorMin = ip.anchorMax = new Vector2(0.5f, 0);
        ip.anchoredPosition = new Vector2(0, 32);
 
        SerializedObject so = new SerializedObject(harita);
        Dizi(so, "durakResimleri", resimler);
        Dizi(so, "acikResimler", acik);
        Dizi(so, "kilitliResimler", kilitli);
        Dizi(so, "yildizlar", yildizlar);
        so.FindProperty("yildizDolu").objectReferenceValue = ArayuzResimAyari.Al("yildiz");
        so.FindProperty("yildizBos").objectReferenceValue = yBos;
        so.FindProperty("secimHalkasi").objectReferenceValue = halka;
        so.FindProperty("kartBaslik").objectReferenceValue = baslik;
        so.FindProperty("kartResim").objectReferenceValue = resim;
        so.FindProperty("kartMetin").objectReferenceValue = metin;
        so.FindProperty("oynaButonu").objectReferenceValue = oyna;
        so.FindProperty("oynaYazisi").objectReferenceValue = oynaYazi;
        so.FindProperty("toplamYildiz").objectReferenceValue = toplam;
        so.FindProperty("butonSesi").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sounds/Buton.wav");
        so.ApplyModifiedProperties();
    }
 
    private static void Dizi(SerializedObject so, string ad, Object[] ogeler)
    {
        SerializedProperty p = so.FindProperty(ad);
        p.arraySize = ogeler.Length;
        for (int i = 0; i < ogeler.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = ogeler[i];
    }
 
    private static Color Renk(string hex) => Arayuz.Renk(hex);
 
    private static void BuildListesineKoy(string yol)
    {
        var sahneler = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        sahneler.RemoveAll(s => s.path == yol);
        int menu = sahneler.FindIndex(s => s.path.EndsWith("/" + OyunAkisi.AnaMenuSahnesi + ".unity"));
        sahneler.Insert(menu + 1, new EditorBuildSettingsScene(yol, true));
        EditorBuildSettings.scenes = sahneler.ToArray();
        Debug.Log("YolHaritasiKurucu: " + yol + " Build Profiles listesine kondu (AnaMenu'nün arkasına).");
    }
}
 