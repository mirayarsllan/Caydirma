using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
 
/// <summary>
/// Menü: Caydirma > Donusum Sahnesini Kur   (Donusum sahnesi açıkken)
/// Her bölüm sonunun dönüşümünü hazırlar:
///  1 Tohum → Yaprak               2 Yaprak → Kuru yaprak → Paket     3 Paket → Bardak
///  4 Bardak → Çiçekli bardak      5 Çiçekli → Kahvehane bardağı    6 Kahvehane → Kahvehane (deniz kenarına)
///  7 Paket → Büyük çay paketi (5 altın sonrası market dönüşümü için sahne modeli + adım)
/// Eksik modelleri kurar, DonusumSahnesi'nin Adimlar listesini doldurur,
/// dönüşüm anında parlayan beyaz "Flas" görselini ekler. Var olan "Sıradaki" açıklamalarına dokunmaz.
/// Tekrar çalıştırılabilir.
/// </summary>
public static class DonusumKurucu
{
    private static readonly Vector3 Merkez = new Vector3(0f, 1f, 0f);
 
    [MenuItem("Caydirma/Donusum Sahnesini Kur")]
    private static void Kur()
    {
        DonusumSahnesi ds = Object.FindFirstObjectByType<DonusumSahnesi>(FindObjectsInactive.Include);
        if (ds == null)
        {
            EditorUtility.DisplayDialog("Donusum", "Bu sahnede DonusumSahnesi yok. Önce Donusum sahnesini aç.", "Tamam");
            return;
        }
 
        GameObject tohum = KoktekiModel("Tohum", PrimitiveType.Sphere, Vector3.one * 0.6f);
        GameObject yaprak = KoktekiModel("Yaprak", PrimitiveType.Capsule, new Vector3(1f, 1f, 0.3f));
        GameObject paket = KoktekiModel("Paket", PrimitiveType.Cube, new Vector3(1f, 1.4f, 0.6f));
        // Taslak şekiller yerine son modeller: tohum, yaprak ve paketi güzelleştir (kuru yaprak bundan kopyalanır).
        foreach (GameObject m in new[] { tohum, yaprak, paket }) m.SetActive(true);
        EditorApplication.ExecuteMenuItem("Caydirma/Modelleri Guzellestir");
        GameObject kuru = KuruYaprak(yaprak);
        GameObject bardak = BardakModeli("Bardak", 0);
        GameObject cicekli = BardakModeli("CicekliBardak", 1);
        GameObject eskiAltin = KokteBul("AltinBardak"); // artık kullanılmıyor (altın yaldız kaldırıldı)
        if (eskiAltin != null) Undo.DestroyObjectImmediate(eskiAltin);
        GameObject kahvehane = BardakModeli("KahvehaneBardagi", 3);

        // Market dönüşümü için çay poşeti ve büyük çay paketi modelleri
        GameObject cayPoseti = CayPosetiModeli();
        GameObject buyukCayPaketi = BuyukCayPaketiModeli();
 
        SerializedObject so = new SerializedObject(ds);
        SerializedProperty adimlar = so.FindProperty("adimlar");
        if (adimlar.arraySize < 7) adimlar.arraySize = 7;
 
        Adim(adimlar, 0, tohum, null, yaprak,
            new[] { "Tohum su içti, filizlendi, fidan oldu..." },
            "Artık bir çay yaprağısın!", "Yaprakları kurutma zamanı.");
        Adim(adimlar, 1, yaprak, new[] { kuru }, paket,
            new[] { "Soldurma, kıvırma...", "Kurutma fırınından çıktı: kupkuru çay!" },
            "Artık bir çay paketisin!", "Rafların arasında kaybolma!");
        Adim(adimlar, 2, paket, null, bardak,
            new[] { "Paket açıldı, çay demliğe döküldü, çaydanlık kaynadı..." },
            "Artık bir bardak çaysın!", "Kahvaltı sofrası seni bekliyor.");
        Adim(adimlar, 3, bardak, null, cicekli,
            new[] { "Bardak tabağına oturdu..." },
            "Çiçekli bardak açıldı!", "Altın gününe davetlisin.");
        Adim(adimlar, 4, cicekli, null, kahvehane,
            new[] { "Teyzeler alkışlıyor, çay tazeleniyor..." },
            "Tavşan kanı bir kahvehane çayı oldun!", "Kahvehanede zarlar atılıyor.");
        Adim(adimlar, 5, kahvehane, null, kahvehane,
            new[] { "Çaycı bardağı askılı tepsiye koydu..." },
            "Tavşan kanı çay, deniz kenarına yola çıktı!", "Son durak: deniz kenarında çay bahçesi.");
        Adim(adimlar, 6, paket, null, buyukCayPaketi,
            new[] { "5 altın toplandı, çay poşeti doldu..." },
            "Artık büyük bir çay paketisin!", "Reyonlardan devam et.");
 
        MesajYazisiniDuzelt(ds);
        Image flas = FlasKur(ds);
        if (flas != null) so.FindProperty("flas").objectReferenceValue = flas;
        so.ApplyModifiedProperties();
 
        // Düzenlerken üst üste görünmesinler; oyunda DonusumSahnesi sırayla açar.
        foreach (GameObject m in new[] { tohum, yaprak, kuru, paket, bardak, cicekli, kahvehane, cayPoseti, buyukCayPaketi })
        {
            Undo.RecordObject(m, "Gizle");
            m.SetActive(false);
        }
 
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("DonusumKurucu: dönüşüm adımları ve çay poşeti / büyük paket modelleri hazır.");
    }
 
    // ---------------- Adımlar ----------------
 
    private static void Adim(SerializedProperty liste, int i, GameObject eski, GameObject[] ara, GameObject yeni,
                             string[] araYazilar, string mesaj, string siradaki)
    {
        SerializedProperty a = liste.GetArrayElementAtIndex(i);
        a.FindPropertyRelative("eskiModel").objectReferenceValue = eski;
        a.FindPropertyRelative("yeniModel").objectReferenceValue = yeni;
 
        SerializedProperty araP = a.FindPropertyRelative("araModeller");
        araP.arraySize = ara == null ? 0 : ara.Length;
        for (int k = 0; ara != null && k < ara.Length; k++) araP.GetArrayElementAtIndex(k).objectReferenceValue = ara[k];
 
        SerializedProperty yazP = a.FindPropertyRelative("araYazilar");
        yazP.arraySize = araYazilar.Length;
        for (int k = 0; k < araYazilar.Length; k++) yazP.GetArrayElementAtIndex(k).stringValue = araYazilar[k];
 
        a.FindPropertyRelative("mesaj").stringValue = mesaj;
        SerializedProperty sir = a.FindPropertyRelative("siradakiAciklama");
        if (string.IsNullOrEmpty(sir.stringValue)) sir.stringValue = siradaki;
    }
 
    // ---------------- Modeller ----------------
 
    private static GameObject KokteBul(string ad)
    {
        foreach (GameObject g in EditorSceneManager.GetActiveScene().GetRootGameObjects())
            if (g.name == ad) return g;
        return null;
    }
 
    private static GameObject KoktekiModel(string ad, PrimitiveType tip, Vector3 olcek)
    {
        GameObject g = KokteBul(ad);
        if (g != null) return g;
        g = GameObject.CreatePrimitive(tip);
        Undo.RegisterCreatedObjectUndo(g, ad);
        g.name = ad;
        g.transform.position = Merkez;
        g.transform.localScale = olcek;
        Object.DestroyImmediate(g.GetComponent<Collider>());
        Debug.LogWarning("DonusumKurucu: " + ad + " yoktu, basit şekliyle eklendi. Caydirma > Modelleri Guzellestir ile güzelleştir.");
        return g;
    }

    private static GameObject CayPosetiModeli()
    {
        GameObject eski = KokteBul("CayPoseti");
        if (eski != null) Undo.DestroyObjectImmediate(eski);

        GameObject kok = new GameObject("CayPoseti");
        Undo.RegisterCreatedObjectUndo(kok, "CayPoseti");
        kok.transform.position = Merkez;

        Material kagit = FinalKurucu.Malzeme("CayPosetiKagit", "#f5efe0");
        Material etiket = FinalKurucu.Malzeme("CayEtiketKirmizi", "#c93b2b");
        Material ip = FinalKurucu.Malzeme("CayPosetIpi", "#d8d2c5");

        FinalKurucu.Parca(PrimitiveType.Cube, "PosetGovde", kok.transform, new Vector3(0f, -0.1f, 0f), new Vector3(0.75f, 0.9f, 0.14f), kagit);
        FinalKurucu.Parca(PrimitiveType.Cube, "Etiket", kok.transform, new Vector3(0f, 0.02f, -0.08f), new Vector3(0.45f, 0.3f, 0.02f), etiket);
        FinalKurucu.Parca(PrimitiveType.Cylinder, "Ip", kok.transform, new Vector3(0f, 0.55f, 0f), new Vector3(0.03f, 0.4f, 0.03f), ip);
        return kok;
    }

    private static GameObject BuyukCayPaketiModeli()
    {
        GameObject eski = KokteBul("BuyukCayPaketi");
        if (eski != null) Undo.DestroyObjectImmediate(eski);

        GameObject kok = new GameObject("BuyukCayPaketi");
        Undo.RegisterCreatedObjectUndo(kok, "BuyukCayPaketi");
        kok.transform.position = Merkez;

        Material yesil = FinalKurucu.Malzeme("BuyukCayPaketYesil", "#2f7d4a", 0.05f, 0.45f);
        Material altin = FinalKurucu.Malzeme("BuyukCayPaketAltin", "#f2b705", 0.25f, 0.65f);
        Material kirmizi = FinalKurucu.Malzeme("BuyukCayPaketKirmizi", "#c93b2b");

        FinalKurucu.Parca(PrimitiveType.Cube, "BuyukKutu", kok.transform, new Vector3(0f, 0f, 0f), new Vector3(1.3f, 1.8f, 0.85f), yesil);
        FinalKurucu.Parca(PrimitiveType.Cube, "AltinKusagi", kok.transform, new Vector3(0f, 0.1f, -0.44f), new Vector3(1.05f, 0.52f, 0.03f), altin);
        FinalKurucu.Parca(PrimitiveType.Cube, "UstSerit", kok.transform, new Vector3(0f, 0.72f, -0.44f), new Vector3(1.18f, 0.2f, 0.03f), kirmizi);
        return kok;
    }
 
    /// <summary>Yaprağın kopyası: kahverengi, biraz büzüşmüş.</summary>
    private static GameObject KuruYaprak(GameObject yaprak)
    {
        GameObject eski = KokteBul("KuruYaprak");
        if (eski != null) Undo.DestroyObjectImmediate(eski);
 
        GameObject k = Object.Instantiate(yaprak);
        Undo.RegisterCreatedObjectUndo(k, "KuruYaprak");
        k.name = "KuruYaprak";
        k.SetActive(true);
        k.transform.position = yaprak.transform.position;
        k.transform.localScale = Vector3.Scale(yaprak.transform.localScale, new Vector3(0.8f, 0.92f, 1f));
        k.transform.localRotation = yaprak.transform.localRotation * Quaternion.Euler(0f, 0f, 8f);
 
        Material kahve = FinalKurucu.Malzeme("KuruYaprak", "#8a5a2b");
        Material koyu = FinalKurucu.Malzeme("KuruYaprakDamar", "#5a3519");
        foreach (Renderer r in k.GetComponentsInChildren<Renderer>(true))
            r.sharedMaterial = r.name.Contains("Damar") || r.name.Contains("Sap") ? koyu : kahve;
        return k;
    }
 
    /// <summary>tur: 0 sade, 1 çiçekli, 2 çiçekli + altın yaldız, 3 kahvehane (kırmızı çizgi, kalın taban).</summary>
    private static GameObject BardakModeli(string ad, int tur)
    {
        GameObject eski = KokteBul(ad);
        if (eski != null) Undo.DestroyObjectImmediate(eski);
 
        GameObject kok = new GameObject(ad);
        Undo.RegisterCreatedObjectUndo(kok, ad);
        kok.transform.position = Merkez;
        kok.transform.rotation = Quaternion.Euler(0f, 180f, 0f); // yüzü kameraya baksın
        kok.transform.localScale = Vector3.one * 0.9f;
 
        GameObject b = FinalKurucu.BardakOlustur(kok.transform);
        BardakAnimasyonu anim = b.GetComponent<BardakAnimasyonu>();
        if (anim != null)
        {
            SerializedObject ao = new SerializedObject(anim);
            ao.FindProperty("kosuyor").boolValue = false;
            ao.ApplyModifiedProperties();
        }
 
        if (tur == 1 || tur == 2) CicekliTabak(b.transform, tur == 2);
        if (tur == 2) Halka(b.transform, "AltinYaldiz", 0.79f, FinalKurucu.Malzeme("Altin", "#d4a017", 1f, 0.8f), 0.035f);
        if (tur == 3)
        {
            KahvehaneTabagi(b.transform);
            Halka(b.transform, "KirmiziCizgi", 0.68f, FinalKurucu.Malzeme("KahvehaneKirmizi", "#c62828"), 0.04f);
            Material cam = FinalKurucu.Saydam("KalinTaban", "#e6f2fa", 0.45f);
            float r = FinalKurucu.Yaricap(-0.6f) * 2.15f;
            FinalKurucu.Parca(PrimitiveType.Cylinder, "KalinTaban", b.transform, new Vector3(0f, -0.6f, 0f), new Vector3(r, 0.05f, r), cam);
        }
        return kok;
    }
 
    /// <summary>Bardağın altına çiçekli çay tabağı: beyaz porselen, kenarında pembe-beyaz çiçekler.</summary>
    internal static void CicekliTabak(Transform bardak, bool altinKenar)
    {
        Material porselen = FinalKurucu.Malzeme("TabakPorselen", "#fbfaf6", 0f, 0.7f);
        Material pembe = FinalKurucu.Malzeme("CicekPembe", "#f48fb1", 0f, 0.6f);
        Material beyaz = FinalKurucu.Malzeme("CicekBeyaz", "#ffffff", 0f, 0.6f);
        Material sari = FinalKurucu.Malzeme("CicekOrta", "#f2c230", 0f, 0.6f);
        Material yesil = FinalKurucu.Malzeme("CicekYaprak", "#5aa845", 0f, 0.5f);
 
        Transform t = FinalKurucu.Grup("CayTabagi", bardak);
        t.localPosition = new Vector3(0f, -1.03f, 0f); // ayakkabıların altında
        FinalKurucu.Parca(PrimitiveType.Cylinder, "Tabak", t, Vector3.zero, new Vector3(1.5f, 0.03f, 1.5f), porselen);
        FinalKurucu.Parca(PrimitiveType.Cylinder, "TabakKenar", t, new Vector3(0f, 0.035f, 0f), new Vector3(1.6f, 0.015f, 1.6f), porselen);
        if (altinKenar)
            FinalKurucu.Parca(PrimitiveType.Cylinder, "AltinKenar", t, new Vector3(0f, 0.045f, 0f), new Vector3(1.64f, 0.008f, 1.64f), FinalKurucu.Malzeme("Altin", "#d4a017", 1f, 0.8f));
 
        const int adet = 8;
        for (int i = 0; i < adet; i++)
        {
            float a = i * 360f / adet * Mathf.Deg2Rad;
            Transform c = FinalKurucu.Grup("Cicek", t);
            c.localPosition = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * 0.6f + Vector3.up * 0.05f;
            Material tac = i % 2 == 0 ? pembe : beyaz;
            for (int k = 0; k < 5; k++)
            {
                float pa = k * 72f * Mathf.Deg2Rad;
                FinalKurucu.Parca(PrimitiveType.Sphere, "Tac", c, new Vector3(Mathf.Cos(pa), 0f, Mathf.Sin(pa)) * 0.05f, new Vector3(0.065f, 0.015f, 0.065f), tac);
            }
            FinalKurucu.Parca(PrimitiveType.Sphere, "Orta", c, new Vector3(0f, 0.008f, 0f), new Vector3(0.04f, 0.015f, 0.04f), sari);
            FinalKurucu.Parca(PrimitiveType.Sphere, "Yaprak", c, new Vector3(Mathf.Sin(a + 0.4f), 0f, Mathf.Cos(a + 0.4f)) * 0.1f, new Vector3(0.08f, 0.01f, 0.035f), yesil, new Vector3(0f, (a + 0.4f) * Mathf.Rad2Deg + 90f, 0f));
        }
    }
 
    /// <summary>Klasik kahvehane çay tabağı: beyaz, dalgalı kenar, kırmızı oval desenler, aralarında altın süsler, ortada altın çiçek.</summary>
    private static void KahvehaneTabagi(Transform bardak)
    {
        Material porselen = FinalKurucu.Malzeme("TabakPorselen", "#fbfaf6", 0f, 0.8f);
        Material kirmizi = FinalKurucu.Malzeme("TabakKirmizi", "#e2452b", 0f, 0.8f);
        Material altin = FinalKurucu.Malzeme("TabakAltin", "#a8913a", 0.6f, 0.6f);
 
        Transform t = FinalKurucu.Grup("KahvehaneTabagi", bardak);
        t.localPosition = new Vector3(0f, -1.03f, 0f); // ayakkabıların altında
        FinalKurucu.Parca(PrimitiveType.Cylinder, "Tabak", t, Vector3.zero, new Vector3(1.5f, 0.03f, 1.5f), porselen);
        // Dalgalı kenar: kenar boyunca dizilmiş yuvarlak dilimler
        const int dalga = 14;
        for (int i = 0; i < dalga; i++)
        {
            float a = i * 360f / dalga * Mathf.Deg2Rad;
            FinalKurucu.Parca(PrimitiveType.Cylinder, "Dalga", t, new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * 0.72f + Vector3.up * 0.02f,
                              new Vector3(0.3f, 0.025f, 0.3f), porselen);
        }
        // Kırmızı ovaller (kenara doğru, ışın gibi) ve aralarında altın süsler
        const int desen = 8;
        for (int i = 0; i < desen; i++)
        {
            float a = i * 360f / desen;
            float r = a * Mathf.Deg2Rad;
            Vector3 yon = new Vector3(Mathf.Sin(r), 0f, Mathf.Cos(r));
            FinalKurucu.Parca(PrimitiveType.Sphere, "KirmiziOval", t, yon * 0.58f + Vector3.up * 0.03f, new Vector3(0.2f, 0.012f, 0.32f), kirmizi, new Vector3(0f, a, 0f));
 
            float r2 = (a + 360f / desen / 2f) * Mathf.Deg2Rad;
            Vector3 yon2 = new Vector3(Mathf.Sin(r2), 0f, Mathf.Cos(r2));
            Vector3 merkez = yon2 * 0.6f + Vector3.up * 0.032f;
            FinalKurucu.Parca(PrimitiveType.Sphere, "Sus", t, merkez, new Vector3(0.045f, 0.008f, 0.045f), altin);
            Vector3 yan = Vector3.Cross(Vector3.up, yon2);
            FinalKurucu.Parca(PrimitiveType.Sphere, "Sus", t, merkez + yan * 0.05f + yon2 * 0.03f, new Vector3(0.03f, 0.008f, 0.03f), altin);
            FinalKurucu.Parca(PrimitiveType.Sphere, "Sus", t, merkez - yan * 0.05f + yon2 * 0.03f, new Vector3(0.03f, 0.008f, 0.03f), altin);
            FinalKurucu.Parca(PrimitiveType.Sphere, "Sus", t, merkez - yon2 * 0.06f, new Vector3(0.03f, 0.008f, 0.03f), altin);
        }
        // Ortada altın çiçek (bardağın altında kalır ama tabak dönerken görünür)
        for (int i = 0; i < 8; i++)
            FinalKurucu.Parca(PrimitiveType.Cube, "OrtaCicek", t, Vector3.up * 0.032f, new Vector3(0.025f, 0.006f, 0.5f), altin, new Vector3(0f, i * 22.5f, 0f));
    }
 
    /// <summary>Bardağın etrafını saran ince halka (altın yaldız ya da kırmızı çizgi).</summary>
    private static void Halka(Transform bardak, string ad, float y, Material m, float kalinlik)
    {
        Transform h = FinalKurucu.Grup(ad, bardak);
        float r = FinalKurucu.Yaricap(y) * 1.02f;
        const int parca = 32;
        float boy = 2f * Mathf.PI * r / parca * 1.15f;
        for (int i = 0; i < parca; i++)
        {
            float a = i * 360f / parca;
            Vector3 yon = Quaternion.Euler(0f, a, 0f) * Vector3.forward;
            FinalKurucu.Parca(PrimitiveType.Cube, "Parca", h, yon * r + Vector3.up * y, new Vector3(boy, kalinlik, 0.012f), m, new Vector3(0f, a, 0f));
        }
    }
 
    /// <summary>Uzun cümleler kesilmesin: geniş kutu, ortalı, gerekirse küçülen yazı.</summary>
    private static void MesajYazisiniDuzelt(DonusumSahnesi ds)
    {
        SerializedObject so = new SerializedObject(ds);
        TMPro.TMP_Text t = so.FindProperty("mesajYazisi").objectReferenceValue as TMPro.TMP_Text;
        if (t == null) return;
        Undo.RecordObject(t, "Mesaj yazisi");
        Undo.RecordObject(t.rectTransform, "Mesaj yazisi");
        t.alignment = TMPro.TextAlignmentOptions.Center;
        t.textWrappingMode = TMPro.TextWrappingModes.Normal;
        t.enableAutoSizing = true;
        t.fontSizeMin = 20;
        t.fontSizeMax = Mathf.Max(40f, t.fontSize);
        RectTransform r = t.rectTransform;
        r.anchorMin = new Vector2(0.05f, 0.5f);   // ekranın eni boyunca, kenarlardan %5 içeride
        r.anchorMax = new Vector2(0.95f, 0.5f);
        r.sizeDelta = new Vector2(0f, 130f);
        r.anchoredPosition = new Vector2(0f, Mathf.Min(r.anchoredPosition.y, -150f));
    }
 
    // ---------------- Flaş ----------------
 
    private static Image FlasKur(DonusumSahnesi ds)
    {
        SerializedObject so = new SerializedObject(ds);
        Object yazi = so.FindProperty("mesajYazisi").objectReferenceValue;
        Canvas canvas = yazi is Component c ? c.GetComponentInParent<Canvas>() : Object.FindFirstObjectByType<Canvas>();
        if (canvas == null) { Debug.LogWarning("DonusumKurucu: Canvas bulunamadı, flaş eklenmedi."); return null; }
 
        Transform eski = canvas.transform.Find("Flas");
        if (eski != null) Undo.DestroyObjectImmediate(eski.gameObject);
 
        GameObject f = new GameObject("Flas", typeof(RectTransform), typeof(Image));
        Undo.RegisterCreatedObjectUndo(f, "Flas");
        f.transform.SetParent(canvas.transform, false);
        f.transform.SetAsLastSibling();
        RectTransform rt = f.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        Image img = f.GetComponent<Image>();
        img.color = new Color(1f, 1f, 1f, 0f);
        img.raycastTarget = false;
        return img;
    }
}
 
/// <summary>
/// Menü: Caydirma > Bardaklari Onar
/// Açık sahnedeki bütün karakter bardaklarının çayını ve camını yeniden bağlar (içi boş görünen bardaklar düzelir)
/// ve çayı ağzına kadar doldurur. level7 ve Son sahnelerinde birer kez çalıştır.
/// </summary>
public static class BardakOnarici
{
    [MenuItem("Caydirma/Bardaklari Onar")]
    private static void Onar()
    {
        var parcalar = new Dictionary<string, Mesh>
        {
            { "Cay", FinalKurucu.CayMeshi() },
            { "CayYuzeyi", FinalKurucu.CayYuzeyMeshi() },
            { "Cam", FinalKurucu.CamMeshi() },
            { "CamKenar", FinalKurucu.KenarMeshi() },
        };
        int sayi = 0;
        foreach (MeshFilter mf in Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            Transform ebeveyn = mf.transform.parent;
            if (ebeveyn == null || ebeveyn.name != "Bardak") continue;
            if (!parcalar.TryGetValue(mf.name, out Mesh mesh)) continue;
            Undo.RecordObject(mf, "Bardak onar");
            mf.sharedMesh = mesh;
            sayi++;
        }
        // Buhar çayın yeni yüzeyinden çıksın.
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == "Buhar" && t.parent != null && t.parent.name == "Bardak")
            {
                Undo.RecordObject(t, "Buhar");
                t.localPosition = new Vector3(0f, 0.72f, 0f);
            }
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("BardakOnarici: " + sayi + " bardak parçası onarıldı.");
    }
}