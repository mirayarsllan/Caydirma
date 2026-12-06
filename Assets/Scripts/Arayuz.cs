using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
 
/// <summary>
/// Arayüz (UI) için ortak yardımcılar: resim yükleme (Assets/Resources/UI), renkler,
/// ses açık/kapalı ayarı ve kutu/yazı/buton oluşturma.
/// Yol haritası, oyun ekranı (HUD) ve duraklatma menüsü bunu kullanır.
/// </summary>
public static class Arayuz
{
    // ---------------- Renkler ----------------
    public static readonly Color Krem = Renk("#f7ecd9"), Cay = Renk("#9a2208"), CayAcik = Renk("#b02a10"),
                                 Altin = Renk("#e0a81a"), Kahve = Renk("#3a2414"), Ten = Renk("#b89466"),
                                 Yesil = Renk("#5fa83d"), Gri = new Color(0.17f, 0.25f, 0.30f, 0.72f);
 
    public static Color Renk(string hex)
    {
        ColorUtility.TryParseHtmlString(hex, out Color c);
        return c;
    }
 
    /// <summary>Türkçe büyük harf: "Çay Tarlası" → "ÇAY TARLASI" (i → İ, ı → I).</summary>
    public static string BuyukHarf(string s) => s.Replace('i', 'İ').Replace('ı', 'I').ToUpperInvariant();
 
    // ---------------- Resimler ----------------
    private static readonly Dictionary<string, Sprite> onbellek = new Dictionary<string, Sprite>();
 
    /// <summary>
    /// Assets/Resources/UI içindeki resmi Sprite olarak verir (örnek: "odul1", "yildiz", "panel").
    /// Resim Sprite olarak içe aktarılmamış olsa da çalışır. Bulunamazsa null.
    /// </summary>
    public static Sprite Resim(string ad)
    {
        if (onbellek.TryGetValue(ad, out Sprite s) && s != null) return s;
 
        s = Resources.Load<Sprite>("UI/" + ad);
        if (s == null)
        {
            Texture2D t = Resources.Load<Texture2D>("UI/" + ad);
            if (t != null)
            {
                Vector4 kenar = ad == "panel" ? new Vector4(34, 34, 34, 34) : Vector4.zero;
                s = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, kenar);
            }
        }
        if (s == null) Debug.LogWarning("Arayuz: Assets/Resources/UI/" + ad + ".png bulunamadı.");
        onbellek[ad] = s;
        return s;
    }
 
    // ---------------- Ses ayarı (bütün sahnelerde aynı) ----------------
    private const string SesAnahtari = "SesAcik";
 
    public static bool SesAcik => PlayerPrefs.GetInt(SesAnahtari, 1) == 1;
 
    public static void SesDegistir()
    {
        PlayerPrefs.SetInt(SesAnahtari, SesAcik ? 0 : 1);
        PlayerPrefs.Save();
        SesiUygula();
    }
 
    public static void SesiUygula() => AudioListener.volume = SesAcik ? 1f : 0f;
 
    public static string SesYazisi => SesAcik ? "Ses: Açık (M)" : "Ses: Kapalı (M)";
 
    // ---------------- Kutu / yazı / buton ----------------
 
    /// <summary>Renkli kutu. sprite "panel" ise köşeler yuvarlak (9-slice).</summary>
    public static RectTransform Kutu(Transform ebeveyn, string ad, Vector2 capa, Vector2 konum, Vector2 boyut, Color renk, Sprite resim = null, bool dilimli = false)
    {
        GameObject g = new GameObject(ad, typeof(RectTransform), typeof(Image));
        g.transform.SetParent(ebeveyn, false);
        RectTransform r = (RectTransform)g.transform;
        r.anchorMin = r.anchorMax = capa;
        r.pivot = new Vector2(0.5f, 0.5f);
        r.anchoredPosition = konum;
        r.sizeDelta = boyut;
        Image im = g.GetComponent<Image>();
        im.color = renk;
        im.raycastTarget = false;
        if (resim != null)
        {
            im.sprite = resim;
            if (dilimli) { im.type = Image.Type.Sliced; im.pixelsPerUnitMultiplier = 1.4f; }
            else im.preserveAspect = true;
        }
        return r;
    }
 
    /// <summary>Ebeveyni tamamen kaplayan kutu (arka plan, karartma).</summary>
    public static RectTransform Kapla(Transform ebeveyn, string ad, Color renk, Sprite resim = null)
    {
        RectTransform r = Kutu(ebeveyn, ad, Vector2.zero, Vector2.zero, Vector2.zero, renk, resim);
        r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one;
        r.offsetMin = r.offsetMax = Vector2.zero;
        Image im = r.GetComponent<Image>();
        im.preserveAspect = false;
        return r;
    }
 
    public static TMP_Text Yazi(Transform ebeveyn, string ad, Vector2 konum, Vector2 boyut, string metin, float punto, Color renk, bool kalin = true)
    {
        GameObject y = new GameObject(ad, typeof(RectTransform));
        y.transform.SetParent(ebeveyn, false);
        RectTransform r = (RectTransform)y.transform;
        r.anchorMin = r.anchorMax = r.pivot = new Vector2(0.5f, 0.5f);
        r.anchoredPosition = konum;
        r.sizeDelta = boyut;
        TextMeshProUGUI tmp = y.AddComponent<TextMeshProUGUI>();
        tmp.text = metin;
        tmp.alignment = TextAlignmentOptions.Center;
        if (kalin) tmp.fontStyle = FontStyles.Bold;
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        tmp.enableAutoSizing = true;
        tmp.fontSizeMin = 12;
        tmp.fontSizeMax = punto;
        tmp.fontSize = punto;
        tmp.color = renk;
        tmp.raycastTarget = false;
        return tmp;
    }
 
    /// <summary>
    /// Yuvarlak köşeli buton: altın/kahve çerçeve + iç renk + yazı (+ sağda tuş etiketi).
    /// tik: oyun sırasında (runtime) bağlanacak fonksiyon. Editörde kalıcı bağlantı için null ver.
    /// </summary>
    public static Button Buton(Transform ebeveyn, string ad, Vector2 capa, Vector2 konum, Vector2 boyut, string metin, bool ana,
                               Sprite panel, UnityAction tik = null, string tus = null)
    {
        RectTransform r = Kutu(ebeveyn, ad, capa, konum, boyut, ana ? Altin : Ten, panel, true);
        RectTransform ic = Kutu(r, "Ic", new Vector2(0.5f, 0.5f), Vector2.zero, boyut - new Vector2(8, 8), ana ? CayAcik : Renk("#fbf2e2"), panel, true);
        Image icResim = ic.GetComponent<Image>();
        icResim.raycastTarget = true;
        Button b = r.gameObject.AddComponent<Button>();
        b.targetGraphic = icResim;
        ColorBlock cb = b.colors;
        cb.highlightedColor = new Color(1f, 0.93f, 0.75f);
        cb.pressedColor = new Color(0.85f, 0.75f, 0.6f);
        cb.selectedColor = Color.white;
        b.colors = cb;
        if (tik != null) b.onClick.AddListener(tik);
        Yazi(ic, "Yazi", new Vector2(tus != null ? -30 : 0, 0), boyut - new Vector2(tus != null ? 160 : 40, 12), metin,
             ana ? boyut.y * 0.5f : boyut.y * 0.45f, ana ? Color.white : Kahve);
        if (tus != null)
        {
            RectTransform tk = Kutu(ic, "Tus", new Vector2(1, 0.5f), new Vector2(-60, 0), new Vector2(86, 42), new Color(0, 0, 0, 0.25f), panel, true);
            Yazi(tk, "Yazi", Vector2.zero, new Vector2(80, 36), tus, 22, Color.white);
        }
        return b;
    }
}
 
/// <summary>
/// Bölümlerin arayüzde gösterilen bilgileri (yol haritası kartı, HUD).
/// 0. eleman = 1. bölüm. Bölüm adları OyunAkisi.BolumAdlari'nda.
/// </summary>
public static class BolumBilgileri
{
    public static readonly string[] Renkler = { "#5f9a3a", "#4f5a66", "#e53935", "#e9a09a", "#d4609a", "#6d4428", "#2a6f9f" };
    public static readonly string[] OdulAdlari = { "Su damlası", "Aroma", "Fiyat etiketi", "Şeker", "Çeyrek altın", "Çay fişi", "Simit" };
    public static readonly string[] Bicimler = { "Tohum → Yaprak", "Yaprak → Paket", "Paket", "Bardak", "Çiçekli tabak", "Kahvehane bardağı", "Final" };
    public static readonly string[] Yenilikler =
    {
        "Makas ve kuşlar", "Hızlı / yavaş bantlar", "Kaygan yağ, yavaş bant", "Eller ve zeytinler",
        "Kahkaha sarsıntısı", "Zıplayan zar", "Kedi ve martılar"
    };
 
    private static T Al<T>(T[] dizi, int bolum, T varsayilan) => bolum >= 1 && bolum <= dizi.Length ? dizi[bolum - 1] : varsayilan;
 
    public static Color Renk(int bolum) => Arayuz.Renk(Al(Renkler, bolum, "#6d4428"));
    public static string OdulAdi(int bolum) => Al(OdulAdlari, bolum, "Ödül");
    public static string Bicim(int bolum) => Al(Bicimler, bolum, "");
    public static string Yenilik(int bolum) => Al(Yenilikler, bolum, "");
}
 