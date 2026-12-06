using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

/// <summary>
/// Menü: Caydirma > Ana Menuyu Kur
/// "AnaMenu" adlı sahneyi tasarımdaki (gorseller/arayuz/anamenu.png) ana menüye çevirir:
///  - Arka plan: gün batımında sahil, deniz, Kız Kulesi, karşı kıyı (Son sahnesiyle aynı dünya)
///  - Deniz duvarının üstünde yolculuğun biçimleri: tohum, yaprak, paket ve tabağındaki kahvehane bardağı
///  - Canvas: ÇAYDIRMA logosu, Oyna / Yol Haritası / Nasıl Oynanır? / Ses / Ekip butonları, yıldız rozeti, tuş ipuçları
///  - Nasıl Oynanır ve Ekip panelleri, menü müziği (Assets/Sounds/MenuMuzigi.wav varsa)
///  - Sahneyi Build Profiles listesinin EN BAŞINA koyar (oyun buradan açılır)
/// Tekrar çalıştırılabilir. Sonra: Caydirma > Modelleri Guzellestir, Ctrl+S.
/// </summary>
public static class AnaMenuKurucu
{
    private static readonly string[] EskiObjeler = { "MenuDekor", "Tohum", "Yaprak", "Paket", "MenuEkrani", "MenuYonetici", "EventSystem" };
    private static Sprite yuvarlak;

    private static readonly Color Krem = Renk("#f7ecd9"), Cay = Renk("#9a2208"), Altin = Renk("#e0a81a"),
                                  Kahve = Renk("#3a2414"), Yesil = Renk("#5fa83d");

    [MenuItem("Caydirma/Ana Menuyu Kur")]
    private static void Kur()
    {
        var sahne = EditorSceneManager.GetActiveScene();
        if (string.IsNullOrEmpty(sahne.path))
        {
            EditorUtility.DisplayDialog("Ana Menü", "Önce sahneyi \"AnaMenu\" adıyla Assets/Scenes içine kaydet (File > Save As), sonra menüyü tekrar çalıştır.", "Tamam");
            return;
        }
        if (sahne.name != OyunAkisi.AnaMenuSahnesi &&
            !EditorUtility.DisplayDialog("Ana Menü", "Açık sahnenin adı \"" + sahne.name + "\". Ana menü \"AnaMenu\" adında olmalı. Yine de kurulsun mu?", "Kur", "Vazgeç"))
            return;

        foreach (GameObject kok in sahne.GetRootGameObjects())
            if (System.Array.IndexOf(EskiObjeler, kok.name) >= 0) Undo.DestroyObjectImmediate(kok);

        yuvarlak = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");

        Kamera();
        FinalKurucu.Gunduz();
        SonKurucu.Aksam();
        Transform dekor = new GameObject("MenuDekor").transform;
        Undo.RegisterCreatedObjectUndo(dekor.gameObject, "Menu dekor");
        SonKurucu.Manzara(dekor);
        SonKurucu.KizKulesi(dekor);
        SonKurucu.KarsiKiyi(dekor);
        Karakterler(dekor);

        GameObject yonetici = new GameObject("MenuYonetici");
        Undo.RegisterCreatedObjectUndo(yonetici, "Menu yonetici");
        AnaMenu menu = yonetici.AddComponent<AnaMenu>();
        AudioSource muzik = yonetici.AddComponent<AudioSource>();
        muzik.loop = true; muzik.playOnAwake = true; muzik.volume = 0.45f;
        muzik.clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sounds/MenuMuzigi.wav");

        Ekran(menu, out GameObject nasil, out GameObject ekip, out TMP_Text ses, out TMP_Text yildiz);

        SerializedObject so = new SerializedObject(menu);
        so.FindProperty("nasilPaneli").objectReferenceValue = nasil;
        so.FindProperty("ekipPaneli").objectReferenceValue = ekip;
        so.FindProperty("sesYazisi").objectReferenceValue = ses;
        so.FindProperty("yildizYazisi").objectReferenceValue = yildiz;
        so.FindProperty("butonSesi").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sounds/Buton.wav");
        so.ApplyModifiedProperties();

        GameObject es = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        Undo.RegisterCreatedObjectUndo(es, "EventSystem");

        BuildListesininBasinaKoy(sahne.path);
        EditorSceneManager.MarkSceneDirty(sahne);
        Debug.Log("AnaMenuKurucu: ana menü kuruldu. Şimdi Caydirma > Modelleri Guzellestir, sonra Ctrl+S.");
    }

    // ---------------- Kamera ve karakterler ----------------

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
        Undo.RecordObject(kamera.transform, "Kamera");
        kamera.transform.position = new Vector3(22f, 2.3f, 2.6f);
        kamera.transform.LookAt(new Vector3(31f, 2.4f, 40f));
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

    private static void Karakterler(Transform dekor)
    {
        // Deniz duvarının üstü y = 1.0, z = 8.2. Soldan sağa: tohum, yaprak, paket, bardak (yolculuk sırası)
        Bicim("Tohum", PrimitiveType.Sphere, new Vector3(25.3f, 1.25f, 8.0f), Vector3.one * 0.5f, "#7a4a26");
        Bicim("Yaprak", PrimitiveType.Capsule, new Vector3(26.1f, 1.5f, 8.0f), new Vector3(0.5f, 0.5f, 0.15f), "#4f9a35");
        Bicim("Paket", PrimitiveType.Cube, new Vector3(26.9f, 1.32f, 8.0f), new Vector3(0.45f, 0.63f, 0.27f), "#c62828");

        GameObject bardak = FinalKurucu.BardakOlustur(dekor);
        bardak.name = "MenuBardagi";
        DonusumKurucu.KahvehaneSusle(bardak.transform);
        bardak.transform.localScale = Vector3.one * 0.62f;
        bardak.transform.position = new Vector3(28.2f, 1.0f + 1.05f * 0.62f, 8.0f);
        bardak.transform.rotation = Quaternion.LookRotation(new Vector3(-6.2f, 0f, -5.4f)); // yüzü kameraya
        BardakAnimasyonu anim = bardak.GetComponent<BardakAnimasyonu>();
        if (anim != null)
        {
            SerializedObject ao = new SerializedObject(anim);
            ao.FindProperty("kosuyor").boolValue = false;
            ao.ApplyModifiedProperties();
        }
    }

    private static void Bicim(string ad, PrimitiveType tip, Vector3 konum, Vector3 olcek, string renk)
    {
        GameObject go = GameObject.CreatePrimitive(tip);
        Undo.RegisterCreatedObjectUndo(go, ad);
        go.name = ad;
        go.transform.position = konum;
        go.transform.localScale = olcek;
        go.transform.rotation = Quaternion.Euler(0f, 200f, 0f);
        Object.DestroyImmediate(go.GetComponent<Collider>());
        go.GetComponent<MeshRenderer>().sharedMaterial = FinalKurucu.Malzeme("Menu" + ad, renk);
    }

    // ---------------- Ekran (Canvas) ----------------

    private static void Ekran(AnaMenu menu, out GameObject nasil, out GameObject ekip, out TMP_Text ses, out TMP_Text yildiz)
    {
        GameObject c = new GameObject("MenuEkrani", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Undo.RegisterCreatedObjectUndo(c, "Menu ekrani");
        c.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler cs = c.GetComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1920, 1080);
        cs.matchWidthOrHeight = 0.5f;
        Transform t = c.transform;

        // Logo: krem kart, kırmızı çerçeve, hafif eğik
        RectTransform logo = Kutu(t, "Logo", new Vector2(0, 1), new Vector2(520, -200), new Vector2(780, 250), Cay);
        logo.localEulerAngles = new Vector3(0, 0, 3f);
        RectTransform logoIc = Kutu(logo, "Ic", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(756, 226), Krem);
        Yazi(logoIc, "Baslik", new Vector2(0, 30), new Vector2(720, 140), "ÇAYDIRMA", 120, Cay, true);
        RectTransform alt = Kutu(logoIc, "AltBaslik", new Vector2(0.5f, 0.5f), new Vector2(0, -72), new Vector2(460, 56), Yesil);
        Yazi(alt, "Yazi", Vector2.zero, new Vector2(440, 50), "Tohumdan Bardağa", 36, Color.white, false);

        // Butonlar
        float x = 400, y = -430;
        Buton(t, "Oyna", new Vector2(x, y), new Vector2(500, 100), "OYNA", true, menu.Oyna, "Enter");
        Buton(t, "YolHaritasi", new Vector2(x, y - 125), new Vector2(500, 80), "Yol Haritası", false, menu.YolHaritasi);
        Buton(t, "NasilOynanir", new Vector2(x, y - 225), new Vector2(500, 80), "Nasıl Oynanır?", false, menu.NasilOynanir);
        ses = Buton(t, "Ses", new Vector2(x - 130, y - 325), new Vector2(240, 74), "Ses: Açık", false, menu.SesDegistir);
        Buton(t, "Ekip", new Vector2(x + 130, y - 325), new Vector2(240, 74), "Ekip", false, menu.Ekip);

        // Yıldız rozeti (sağ üst)
        RectTransform rozet = Kutu(t, "YildizRozeti", new Vector2(1, 1), new Vector2(-170, -80), new Vector2(280, 84), new Color(0, 0, 0, 0.4f));
        Yazi(rozet, "Etiket", new Vector2(-62, 0), new Vector2(130, 60), "YILDIZ", 26, Altin, true);
        yildiz = Yazi(rozet, "Sayi", new Vector2(62, 0), new Vector2(130, 60), "0 / 21", 36, Color.white, true);

        // Tuş ipuçları (alt)
        Yazi(t, "Ipucu", new Vector2(0, -505), new Vector2(1600, 50),
             "A / D: şerit değiştir   ·   Space: zıpla   ·   S: kay   ·   Esc: duraklat   ·   M: ses", 28, new Color(1, 1, 1, 0.9f), true, new Vector2(0.5f, 0.5f));

        nasil = Panel(t, "NasilPaneli", "NASIL OYNANIR?",
            "<b>Sen çayın kendisisin!</b> Tohum olarak başla, tarladan fabrikaya, marketten sofraya, gün tabağından kahvehaneye ve en sonunda çay bahçesine kadar yolculuk et.\n\n" +
            "<b>A / D</b> ya da <b>ok tuşları</b>: şerit değiştir\n<b>Space</b>: zıpla (alçak engeller)\n<b>S</b>: kay (yukarıdaki engeller)\n<b>Esc</b>: duraklat\n\n" +
            "Her bölümün ödülünü topla (her biri 10 puan). Yarısını toplarsan <b>2 yıldız</b>, neredeyse hepsini toplarsan <b>3 yıldız</b>.\n" +
            "Engele çarparsan bölüm baştan başlar. Gölgeler, yanıp sönen şeritler ve tabelalar seni uyarır.\n" +
            "Finalde kedi peşinde: yavaşlarsan yaklaşır!", menu);
        ekip = Panel(t, "EkipPaneli", "EKİP",
            "<b>Grup 06</b>\n\nMiray Arslan\nSahra Şener\nNisa Altıntaş\n\n<size=80%>Unity 6.3 LTS · C#\nÇaydırma: Tohumdan Bardağa</size>", menu);
    }

    private static TMP_Text Buton(Transform ebeveyn, string ad, Vector2 konum, Vector2 boyut, string metin, bool ana, UnityAction tik, string tus = null)
    {
        RectTransform r = Kutu(ebeveyn, ad + "Butonu", new Vector2(0, 1), konum, boyut, ana ? Altin : Renk("#b89466"));
        RectTransform ic = Kutu(r, "Ic", new Vector2(0.5f, 0.5f), Vector2.zero, boyut - new Vector2(8, 8), ana ? Renk("#b02a10") : Renk("#fbf2e2"));
        Button b = r.gameObject.AddComponent<Button>();
        b.targetGraphic = ic.GetComponent<Image>();
        ColorBlock cb = b.colors;
        cb.highlightedColor = new Color(1f, 0.93f, 0.75f);
        cb.pressedColor = new Color(0.85f, 0.75f, 0.6f);
        cb.selectedColor = Color.white;
        b.colors = cb;
        UnityEventTools.AddPersistentListener(b.onClick, tik);
        TMP_Text yazi = Yazi(ic, "Yazi", Vector2.zero, boyut - new Vector2(40, 10), metin, ana ? 52 : 36, ana ? Color.white : Kahve, true);
        if (tus != null)
        {
            RectTransform tk = Kutu(ic, "Tus", new Vector2(1, 0.5f), new Vector2(-62, 0), new Vector2(92, 40), new Color(0, 0, 0, 0.25f));
            Yazi(tk, "Yazi", Vector2.zero, new Vector2(88, 36), tus, 22, Color.white, true);
        }
        return yazi;
    }

    private static GameObject Panel(Transform ebeveyn, string ad, string baslik, string metin, AnaMenu menu)
    {
        RectTransform karartma = Kutu(ebeveyn, ad, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(4000, 3000), new Color(0.1f, 0.05f, 0.02f, 0.6f), false);
        RectTransform cer = Kutu(karartma, "Cerceve", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1100, 760), Cay);
        RectTransform ic = Kutu(cer, "Ic", new Vector2(0.5f, 0.5f), new Vector2(0, -30), new Vector2(1080, 680), Krem);
        Yazi(cer, "Baslik", new Vector2(0, 340), new Vector2(1000, 70), baslik, 48, Color.white, true);
        TMP_Text m = Yazi(ic, "Metin", new Vector2(0, 40), new Vector2(980, 520), metin, 32, Kahve, false);
        m.alignment = TextAlignmentOptions.Center;
        m.textWrappingMode = TextWrappingModes.Normal;
        m.enableAutoSizing = true; m.fontSizeMin = 18; m.fontSizeMax = 32;
        RectTransform b = Kutu(ic, "KapatButonu", new Vector2(0.5f, 0), new Vector2(0, 70), new Vector2(320, 80), Altin);
        RectTransform bi = Kutu(b, "Ic", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(312, 72), Renk("#b02a10"));
        Button btn = b.gameObject.AddComponent<Button>();
        btn.targetGraphic = bi.GetComponent<Image>();
        UnityEventTools.AddPersistentListener(btn.onClick, menu.PanelleriKapat);
        Yazi(bi, "Yazi", Vector2.zero, new Vector2(300, 60), "Kapat (Esc)", 34, Color.white, true);
        return karartma.gameObject;
    }

    private static RectTransform Kutu(Transform ebeveyn, string ad, Vector2 capa, Vector2 konum, Vector2 boyut, Color renk, bool yuvarlakKose = true)
    {
        GameObject g = new GameObject(ad, typeof(RectTransform), typeof(Image));
        g.transform.SetParent(ebeveyn, false);
        RectTransform r = g.GetComponent<RectTransform>();
        r.anchorMin = r.anchorMax = capa;
        r.pivot = new Vector2(0.5f, 0.5f);
        r.anchoredPosition = konum;
        r.sizeDelta = boyut;
        Image im = g.GetComponent<Image>();
        im.color = renk;
        if (yuvarlakKose && yuvarlak != null)
        {
            im.sprite = yuvarlak;
            im.type = Image.Type.Sliced;
            im.pixelsPerUnitMultiplier = 0.25f; // köşeler daha yuvarlak
        }
        return r;
    }

    private static TMP_Text Yazi(Transform ebeveyn, string ad, Vector2 konum, Vector2 boyut, string metin, float punto, Color renk, bool kalin, Vector2? capa = null)
    {
        GameObject y = new GameObject(ad, typeof(RectTransform));
        y.transform.SetParent(ebeveyn, false);
        RectTransform r = y.GetComponent<RectTransform>();
        r.anchorMin = r.anchorMax = capa ?? new Vector2(0.5f, 0.5f);
        r.pivot = new Vector2(0.5f, 0.5f);
        r.anchoredPosition = konum;
        r.sizeDelta = boyut;
        TextMeshProUGUI tmp = y.AddComponent<TextMeshProUGUI>();
        tmp.text = metin;
        tmp.alignment = TextAlignmentOptions.Center;
        if (kalin) tmp.fontStyle = FontStyles.Bold;
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        tmp.enableAutoSizing = true;
        tmp.fontSizeMin = 14;
        tmp.fontSizeMax = punto;
        tmp.fontSize = punto;
        tmp.color = renk;
        tmp.raycastTarget = false;
        return tmp;
    }

    private static Color Renk(string hex) { ColorUtility.TryParseHtmlString(hex, out Color c); return c; }

    // ---------------- Build Profiles: ana menü en başta ----------------

    private static void BuildListesininBasinaKoy(string yol)
    {
        var sahneler = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        sahneler.RemoveAll(s => s.path == yol);
        sahneler.Insert(0, new EditorBuildSettingsScene(yol, true));
        EditorBuildSettings.scenes = sahneler.ToArray();
        Debug.Log("AnaMenuKurucu: " + yol + " Build Profiles listesinin en başına kondu.");
    }
}
