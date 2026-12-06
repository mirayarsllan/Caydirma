using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
 
/// <summary>
/// Bölüm sahnelerindeki oyun ekranı (gorseller/arayuz/hud.png ve duraklat.png):
///  - HUD: ödül simgesi + sayısı + yıldız çubuğu (2★ / 3★ çizgileri), süre, bölüm adı, duraklat butonu
///  - Güç çubuğu (Nisa'nın güçleri için): OyunEkrani.GucGoster("kalkan", 5f)
///  - Bildirim şeridi: OyunEkrani.Bildir("Filizlendin!")
///  - Esc: duraklatma menüsü (Devam Et, Baştan Başla, Yol Haritası, Ana Menü, Ses)
///  - Çarpınca: "KESİLDİN!" kartı ve geri sayım; bitişte: "BÖLÜM TAMAMLANDI" + yıldızlar
/// Sahneye eklemek GEREKMEZ: içinde BolumYoneticisi olan her sahnede oyun başlayınca kendiliğinden kurulur.
/// Resimler Assets/Resources/UI içinden yüklenir.
/// </summary>
public class OyunEkrani : MonoBehaviour
{
    /// <summary>Sahnedeki oyun ekranı (yoksa null).</summary>
    public static OyunEkrani Ornek { get; private set; }
 
    /// <summary>false yapılırsa oyun ekranı kendiliğinden kurulmaz (başka bir HUD kullanılacaksa).</summary>
    public static bool OtomatikKur = true;
 
    private BolumYoneticisi yonetici;
    private Sprite panel;
    private Transform kok;
 
    // HUD
    private TMP_Text odulSayisi, sure, gucAdi, gucSure, bildirimYazisi;
    private RectTransform cubukDolgu, gucDolgu, sureKutusu;
    private Image birYildiz, ikiYildiz, ucYildiz, gucIkon;
    private GameObject gucKutusu, bildirim;
    private float cubukEnFazla;
    private float gucBitis, gucToplam;
    private Coroutine bildirimRutini;
    private CanvasGroup hudGrubu;
 
    // Duraklatma / kaybetme / kazanma
    private GameObject duraklatPaneli, kayipPaneli, kazanmaPaneli;
    private TMP_Text duraklatBilgi, sesYazisi, kayipBaslik, geriSayimYazisi, kazanmaPuani;
    private Image geriSayimHalkasi;
    private Image[] kazanmaYildizlari;
    private bool biz_duraklattik;
 
    // ---------------- Kendiliğinden kurulum ----------------
 
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void OyunBasladi()
    {
        SceneManager.sceneLoaded -= SahneYuklendi;
        SceneManager.sceneLoaded += SahneYuklendi;
        Kontrol();
    }
 
    private static void SahneYuklendi(Scene s, LoadSceneMode m) => Kontrol();
 
    private static void Kontrol()
    {
        Arayuz.SesiUygula(); // ses ayarı her sahnede geçerli olsun
        AudioListener.pause = false;
        if (!OtomatikKur) return;
        if (FindFirstObjectByType<BolumYoneticisi>() == null) return;
        if (FindFirstObjectByType<OyunEkrani>() != null) return;
        new GameObject("OyunEkrani").AddComponent<OyunEkrani>();
    }
 
    // ---------------- Dışarıdan kullanım (Nisa) ----------------
 
    /// <summary>Ekranın ortasında kısa bir bildirim gösterir (örnek: "Filizlendin!", "Yeni engel: Zar!").</summary>
    public static void Bildir(string yazi, float sureSn = 2.2f)
    {
        if (Ornek != null) Ornek.BildirimGoster(yazi, sureSn);
    }
 
    /// <summary>Güç çubuğunu gösterir. tur: "kalkan", "miknatis" ya da "cifte". Süre bitince kendiliğinden kaybolur.</summary>
    public static void GucGoster(string tur, float sureSn)
    {
        if (Ornek != null) Ornek.GucBaslat(tur, sureSn);
    }
 
    public static void GucGizle()
    {
        if (Ornek != null && Ornek.gucKutusu != null) Ornek.gucKutusu.SetActive(false);
    }
 
    // ---------------- Yaşam döngüsü ----------------
 
    private void Awake()
    {
        Ornek = this;
        yonetici = FindFirstObjectByType<BolumYoneticisi>();
        panel = Arayuz.Resim("panel");
        if (FindFirstObjectByType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        Kur();
    }
 
    private void Start()
    {
        if (yonetici == null) return;
        yonetici.OdulDegisti += OdulDegisti;
        yonetici.BolumKaybedildi += Kaybedildi;
        yonetici.BolumTamamlandi += Tamamlandi;
        OdulDegisti(yonetici.ToplananOdul, yonetici.ToplamOdul);
    }
 
    private void OnDestroy()
    {
        if (Ornek == this) Ornek = null;
        AudioListener.pause = false;
        if (yonetici == null) return;
        yonetici.OdulDegisti -= OdulDegisti;
        yonetici.BolumKaybedildi -= Kaybedildi;
        yonetici.BolumTamamlandi -= Tamamlandi;
    }
 
    private void Update()
    {
        if (yonetici == null) return;
 
        // Tanıtım kartı açıkken (oyun durmuş ama duraklatma menüsü değil) HUD görünmesin
        bool tanitimAcik = Time.timeScale == 0f && !biz_duraklattik && !yonetici.BolumBitti;
        hudGrubu.alpha = tanitimAcik ? 0f : 1f;
        hudGrubu.blocksRaycasts = !tanitimAcik;
 
        // Süre
        float s = Mathf.Max(0f, yonetici.KalanSure);
        sure.text = $"{(int)s / 60}:{(int)s % 60:00}";
        bool az = s <= 10f && !yonetici.BolumBitti;
        sure.color = az ? Arayuz.Renk("#ff8a80") : Color.white;
        sureKutusu.localScale = Vector3.one * (az ? 1f + 0.05f * Mathf.Sin(Time.unscaledTime * 10f) : 1f);
 
        // Güç çubuğu
        if (gucKutusu.activeSelf)
        {
            float kalan = gucBitis - Time.time;
            if (kalan <= 0f) gucKutusu.SetActive(false);
            else
            {
                cubukAyarla(gucDolgu, kalan / gucToplam);
                gucSure.text = Mathf.CeilToInt(kalan) + " sn";
            }
        }
 
        Tuslar();
    }
 
    private void Tuslar()
    {
        Keyboard k = Keyboard.current;
        if (k == null) return;
        // BolumYoneticisi otomatik geçişi olaydan SONRA kuruyor; burada her karede iptal et.
        if (kazanildi && yonetici != null && yonetici.IsInvoking(nameof(BolumYoneticisi.SonrakiBolumeGec)))
            yonetici.CancelInvoke(nameof(BolumYoneticisi.SonrakiBolumeGec));
        if (kazanildi)
        {
            if (k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame || k.spaceKey.wasPressedThisFrame) SonrakiBolum();
            else if (k.rKey.wasPressedThisFrame) BastanBasla();
            else if (k.escapeKey.wasPressedThisFrame) YolHaritasi();
            return;
        }
        if (yonetici.BolumBitti) return;
 
        if (biz_duraklattik)
        {
            if (k.escapeKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame) DevamEt();
            else if (k.rKey.wasPressedThisFrame) BastanBasla();
            else if (k.mKey.wasPressedThisFrame) SesDegistir();
        }
        else if (k.escapeKey.wasPressedThisFrame || k.pKey.wasPressedThisFrame)
        {
            // Tanıtım kartı açıkken (oyun zaten durmuş) Esc bir şey yapmasın.
            if (Time.timeScale > 0f) Duraklat();
        }
        else if (k.mKey.wasPressedThisFrame) SesDegistir();
    }
 
    // ---------------- Olaylar ----------------
 
    private void OdulDegisti(int toplanan, int toplam)
    {
        odulSayisi.text = toplanan.ToString();
        cubukAyarla(cubukDolgu, toplanan / cubukEnFazla);
        ikiYildiz.sprite = Arayuz.Resim(toplanan >= yonetici.IkiYildizIcinOdul ? "yildiz" : "yildiz_bos");
        ucYildiz.sprite = Arayuz.Resim(toplanan >= yonetici.UcYildizIcinOdul ? "yildiz" : "yildiz_bos");
    }
 
    private void Kaybedildi(string sebep)
    {
        duraklatPaneli.SetActive(false);
        kayipBaslik.text = Arayuz.BuyukHarf(sebep);
        kayipPaneli.SetActive(true);
        StartCoroutine(GeriSay(yonetici.YenidenBaslamaGecikmesi));
    }
 
    private IEnumerator GeriSay(float toplam)
    {
        float t = 0f;
        toplam = Mathf.Max(0.3f, toplam);
        while (t < toplam)
        {
            t += Time.unscaledDeltaTime;
            geriSayimHalkasi.fillAmount = 1f - t / toplam;
            geriSayimYazisi.text = Mathf.Max(1, Mathf.CeilToInt(toplam - t)).ToString();
            yield return null;
        }
    }
 
    private void Tamamlandi(int yildiz)
    {
        duraklatPaneli.SetActive(false);
        kazanmaPuani.text = "Puan: " + yonetici.Puan + "   ·   " + BolumBilgileri.OdulAdi(yonetici.BolumNumarasi) + ": " + yonetici.ToplananOdul;
        for (int i = 0; i < 3; i++)
            kazanmaYildizlari[i].sprite = Arayuz.Resim(i < yildiz ? "yildiz" : "yildiz_bos");
        kazanmaPaneli.SetActive(true);
        StartCoroutine(Buyut(kazanmaPaneli.transform.GetChild(0)));
        // Kendiliğinden geçmesin: oyuncu Devam / Tekrar / Yol Haritası seçsin (3 yıldız için tekrar oynamak isteyebilir).
        yonetici.CancelInvoke(nameof(BolumYoneticisi.SonrakiBolumeGec));
        kazanildi = true;
    }
 
    private bool kazanildi;
 
    public void SonrakiBolum()
    {
        if (!kazanildi) return;
        kazanildi = false;
        yonetici.SonrakiBolumeGec();
    }
 
    private static IEnumerator Buyut(Transform t)
    {
        for (float z = 0f; z < 0.35f; z += Time.unscaledDeltaTime)
        {
            float o = z / 0.35f;
            t.localScale = Vector3.one * (o < 0.7f ? Mathf.Lerp(0.3f, 1.12f, o / 0.7f) : Mathf.Lerp(1.12f, 1f, (o - 0.7f) / 0.3f));
            yield return null;
        }
        t.localScale = Vector3.one;
    }
 
    // ---------------- Duraklatma menüsü ----------------
 
    public void Duraklat()
    {
        if (yonetici.BolumBitti) return;
        yonetici.Duraklat(true);
        biz_duraklattik = true;
        AudioListener.pause = true;
        duraklatBilgi.text = $"{yonetici.BolumNumarasi}. {OyunAkisi.BolumAdi(yonetici.BolumNumarasi)}  ·  " +
                             $"{BolumBilgileri.OdulAdi(yonetici.BolumNumarasi)} {yonetici.ToplananOdul}  ·  {sure.text}";
        sesYazisi.text = Arayuz.SesYazisi;
        duraklatPaneli.SetActive(true);
    }
 
    public void DevamEt()
    {
        duraklatPaneli.SetActive(false);
        biz_duraklattik = false;
        AudioListener.pause = false;
        yonetici.Duraklat(false);
    }
 
    public void BastanBasla() { Sifirla(); OyunAkisi.YenidenBaslat(); }
 
    public void YolHaritasi()
    {
        Sifirla();
        if (Application.CanStreamedLevelBeLoaded(OyunAkisi.YolHaritasiSahnesi)) SceneManager.LoadScene(OyunAkisi.YolHaritasiSahnesi);
        else OyunAkisi.AnaMenuyeDon();
    }
 
    public void AnaMenu() { Sifirla(); OyunAkisi.AnaMenuyeDon(); }
 
    public void SesDegistir()
    {
        Arayuz.SesDegistir();
        if (sesYazisi != null) sesYazisi.text = Arayuz.SesYazisi;
    }
 
    private void Sifirla()
    {
        biz_duraklattik = false;
        AudioListener.pause = false;
        Time.timeScale = 1f;
    }
 
    // ---------------- Güç ve bildirim ----------------
 
    private void GucBaslat(string tur, float sureSn)
    {
        string ad = tur == "miknatis" ? "Mıknatıs" : tur == "cifte" ? "Çifte Ödül" : "Kalkan";
        gucIkon.sprite = Arayuz.Resim("guc_" + tur);
        gucAdi.text = ad;
        gucToplam = Mathf.Max(0.1f, sureSn);
        gucBitis = Time.time + gucToplam;
        gucKutusu.SetActive(true);
    }
 
    private void BildirimGoster(string yazi, float sureSn)
    {
        if (bildirimRutini != null) StopCoroutine(bildirimRutini);
        bildirimRutini = StartCoroutine(BildirimRutini(yazi, sureSn));
    }
 
    private IEnumerator BildirimRutini(string yazi, float sureSn)
    {
        bildirimYazisi.text = yazi;
        bildirim.SetActive(true);
        CanvasGroup g = bildirim.GetComponent<CanvasGroup>();
        g.alpha = 1f;
        StartCoroutine(Buyut(bildirim.transform));
        yield return new WaitForSecondsRealtime(sureSn);
        for (float t = 0f; t < 0.4f; t += Time.unscaledDeltaTime) { g.alpha = 1f - t / 0.4f; yield return null; }
        bildirim.SetActive(false);
    }
 
    private static void cubukAyarla(RectTransform dolgu, float oran) => dolgu.anchorMax = new Vector2(Mathf.Clamp01(oran), 1f);
 
    // ---------------- Ekranı kur ----------------
 
    private void Kur()
    {
        GameObject c = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        c.transform.SetParent(transform, false);
        Canvas canvas = c.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10; // tanıtım kartı (50) bunun üstünde kalır
        CanvasScaler cs = c.GetComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1920, 1080);
        cs.matchWidthOrHeight = 0.5f;
        kok = c.transform;
 
        int no = yonetici != null ? yonetici.BolumNumarasi : 1;
        Color bolumRengi = BolumBilgileri.Renk(no);
 
        // HUD ayrı bir grupta: tanıtım kartı açıkken gizlenir
        Transform canvasKoku = kok;
        RectTransform hud = Arayuz.Kapla(canvasKoku, "Hud", Color.clear);
        hudGrubu = hud.gameObject.AddComponent<CanvasGroup>();
        kok = hud;
        OdulKutusu(no);
        SureVeGuc();
        SagUst(no, bolumRengi);
        Bildirim();
        kok = canvasKoku;
        DuraklatPaneli();
        KayipPaneli();
        KazanmaPaneli(bolumRengi);
    }
 
    private void OdulKutusu(int no)
    {
        Vector2 sol = new Vector2(0, 1);
        RectTransform k = Arayuz.Kutu(kok, "OdulKutusu", sol, new Vector2(290, -85), new Vector2(530, 120), Arayuz.Gri, panel, true);
        Arayuz.Kutu(k, "Ikon", new Vector2(0, 0.5f), new Vector2(75, 0), new Vector2(104, 104), Color.white, Arayuz.Resim("odul" + no));
        TMP_Text ad = Arayuz.Yazi(k, "Ad", new Vector2(-15, 38), new Vector2(240, 36), BolumBilgileri.OdulAdi(no), 28, Color.white, false);
        ad.alignment = TextAlignmentOptions.Left;
        odulSayisi = Arayuz.Yazi(k, "Sayi", new Vector2(-75, -12), new Vector2(120, 70), "0", 64, Color.white);
        odulSayisi.alignment = TextAlignmentOptions.Left;
 
        // Yıldız çubuğu: 2★ ve 3★ çizgileri
        int iki = yonetici != null ? yonetici.IkiYildizIcinOdul : 11;
        int uc = yonetici != null ? yonetici.UcYildizIcinOdul : 18;
        cubukEnFazla = uc * 1.15f;
        RectTransform cubuk = Arayuz.Kutu(k, "YildizCubugu", new Vector2(0.5f, 0.5f), new Vector2(115, -22), new Vector2(250, 22), new Color(1, 1, 1, 0.3f), panel, true);
        cubukDolgu = Arayuz.Kutu(cubuk, "Dolgu", Vector2.zero, Vector2.zero, Vector2.zero, Arayuz.Renk("#f2c14e"), panel, true);
        cubukDolgu.anchorMin = Vector2.zero; cubukDolgu.anchorMax = new Vector2(0, 1);
        cubukDolgu.pivot = new Vector2(0, 0.5f); cubukDolgu.offsetMin = cubukDolgu.offsetMax = Vector2.zero;
        birYildiz = Isaret(cubuk, 0f, false); // 1. yıldız: bitişe varınca (hep kazanılır)
        birYildiz.sprite = Arayuz.Resim("yildiz");
        ikiYildiz = Isaret(cubuk, iki / cubukEnFazla);
        ucYildiz = Isaret(cubuk, uc / cubukEnFazla);
    }
 
    private Image Isaret(RectTransform cubuk, float oran, bool cizgi = true)
    {
        if (cizgi) Arayuz.Kutu(cubuk, "Cizgi", new Vector2(oran, 0.5f), Vector2.zero, new Vector2(4, 38), Color.white);
        RectTransform y = Arayuz.Kutu(cubuk, "Yildiz", new Vector2(oran, 0.5f), new Vector2(0, 38), new Vector2(38, 38), Color.white, Arayuz.Resim("yildiz_bos"));
        return y.GetComponent<Image>();
    }
 
    private void SureVeGuc()
    {
        Vector2 ust = new Vector2(0.5f, 1);
        sureKutusu = Arayuz.Kutu(kok, "SureKutusu", ust, new Vector2(0, -70), new Vector2(240, 95), Arayuz.Gri, panel, true);
        sure = Arayuz.Yazi(sureKutusu, "Sure", Vector2.zero, new Vector2(200, 80), "0:00", 60, Color.white);
 
        RectTransform g = Arayuz.Kutu(kok, "GucKutusu", ust, new Vector2(0, -165), new Vector2(430, 66), Arayuz.Gri, panel, true);
        gucKutusu = g.gameObject;
        gucIkon = Arayuz.Kutu(g, "Ikon", new Vector2(0, 0.5f), new Vector2(42, 0), new Vector2(52, 52), Color.white, Arayuz.Resim("guc_kalkan")).GetComponent<Image>();
        gucAdi = Arayuz.Yazi(g, "Ad", new Vector2(-80, 0), new Vector2(140, 44), "Kalkan", 28, Color.white);
        RectTransform cubuk = Arayuz.Kutu(g, "Cubuk", new Vector2(0.5f, 0.5f), new Vector2(65, 0), new Vector2(150, 20), new Color(1, 1, 1, 0.3f), panel, true);
        gucDolgu = Arayuz.Kutu(cubuk, "Dolgu", Vector2.zero, Vector2.zero, Vector2.zero, Arayuz.Renk("#7fd4ff"), panel, true);
        gucDolgu.anchorMin = Vector2.zero; gucDolgu.anchorMax = Vector2.one;
        gucDolgu.pivot = new Vector2(0, 0.5f); gucDolgu.offsetMin = gucDolgu.offsetMax = Vector2.zero;
        gucSure = Arayuz.Yazi(g, "Sure", new Vector2(178, 0), new Vector2(70, 40), "5 sn", 24, Color.white);
        gucKutusu.SetActive(false);
    }
 
    private void SagUst(int no, Color bolumRengi)
    {
        Vector2 sag = new Vector2(1, 1);
        RectTransform ad = Arayuz.Kutu(kok, "BolumAdi", sag, new Vector2(-345, -70), new Vector2(430, 95), Arayuz.Gri, panel, true);
        Arayuz.Kutu(ad, "Serit", new Vector2(0, 0.5f), new Vector2(30, 0), new Vector2(18, 60), bolumRengi, panel, true);
        Arayuz.Yazi(ad, "Yazi", new Vector2(12, 0), new Vector2(360, 70), no + ". " + OyunAkisi.BolumAdi(no), 40, Color.white);
 
        Button b = Arayuz.Buton(kok, "DuraklatButonu", sag, new Vector2(-75, -70), new Vector2(95, 95), "II", true, Arayuz.Resim("daire"), Duraklat);
        b.GetComponent<Image>().type = Image.Type.Simple;
        b.transform.GetChild(0).GetComponent<Image>().type = Image.Type.Simple;
    }
 
    private void Bildirim()
    {
        RectTransform r = Arayuz.Kutu(kok, "Bildirim", new Vector2(0.5f, 1), new Vector2(0, -215), new Vector2(520, 70), Color.white, panel, true);
        Arayuz.Kutu(r, "Ic", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(508, 58), Arayuz.Renk("#5fa83d"), panel, true);
        bildirimYazisi = Arayuz.Yazi(r, "Yazi", Vector2.zero, new Vector2(480, 52), "", 32, Color.white);
        bildirim = r.gameObject;
        bildirim.AddComponent<CanvasGroup>().blocksRaycasts = false;
        bildirim.SetActive(false);
    }
 
    private void DuraklatPaneli()
    {
        RectTransform kar = Arayuz.Kapla(kok, "DuraklatPaneli", new Color(0.08f, 0.05f, 0.03f, 0.6f));
        kar.GetComponent<Image>().raycastTarget = true;
        duraklatPaneli = kar.gameObject;
        Vector2 orta = new Vector2(0.5f, 0.5f);
 
        RectTransform cer = Arayuz.Kutu(kar, "Kart", orta, Vector2.zero, new Vector2(720, 800), Arayuz.Cay, panel, true);
        Arayuz.Kutu(cer, "Ic", orta, new Vector2(0, -50), new Vector2(704, 684), Arayuz.Krem, panel, true);
        Arayuz.Yazi(cer, "Baslik", new Vector2(0, 340), new Vector2(640, 80), "DURAKLATILDI", 54, Color.white);
        duraklatBilgi = Arayuz.Yazi(cer, "Bilgi", new Vector2(0, 245), new Vector2(640, 40), "", 26, Arayuz.Renk("#6b4a30"));
 
        Arayuz.Buton(cer, "Devam", orta, new Vector2(0, 150), new Vector2(560, 100), "Devam Et", true, panel, DevamEt, "Esc");
        Arayuz.Buton(cer, "BastanBasla", orta, new Vector2(0, 35), new Vector2(560, 86), "Baştan Başla", false, panel, BastanBasla, "R");
        Arayuz.Buton(cer, "YolHaritasi", orta, new Vector2(0, -70), new Vector2(560, 86), "Yol Haritası", false, panel, YolHaritasi);
        Arayuz.Buton(cer, "AnaMenu", orta, new Vector2(0, -175), new Vector2(560, 86), "Ana Menü", false, panel, AnaMenu);
 
        // Ses: tıklanabilir yazı
        sesYazisi = Arayuz.Yazi(cer, "Ses", new Vector2(0, -290), new Vector2(400, 50), Arayuz.SesYazisi, 30, Arayuz.Renk("#7a5a40"));
        sesYazisi.raycastTarget = true;
        Button sb = sesYazisi.gameObject.AddComponent<Button>();
        sb.targetGraphic = sesYazisi;
        sb.onClick.AddListener(SesDegistir);
 
        duraklatPaneli.SetActive(false);
    }
 
    private void KayipPaneli()
    {
        RectTransform kar = Arayuz.Kapla(kok, "KayipPaneli", new Color(0.08f, 0.05f, 0.03f, 0.45f));
        kayipPaneli = kar.gameObject;
        Vector2 orta = new Vector2(0.5f, 0.5f);
 
        RectTransform kart = Arayuz.Kutu(kar, "Kart", orta, new Vector2(0, 170), new Vector2(760, 200), Color.white, panel, true);
        kart.localEulerAngles = new Vector3(0, 0, 3f);
        Arayuz.Kutu(kart, "Ic", orta, Vector2.zero, new Vector2(740, 180), Arayuz.Cay, panel, true);
        kayipBaslik = Arayuz.Yazi(kart, "Baslik", Vector2.zero, new Vector2(680, 150), "KESİLDİN!", 110, Color.white);
 
        RectTransform halka = Arayuz.Kutu(kar, "Halka", orta, new Vector2(0, -90), new Vector2(190, 190), Arayuz.Altin, Arayuz.Resim("halka_dolu"));
        geriSayimHalkasi = halka.GetComponent<Image>();
        geriSayimHalkasi.type = Image.Type.Filled;
        geriSayimHalkasi.fillMethod = Image.FillMethod.Radial360;
        geriSayimHalkasi.fillOrigin = (int)Image.Origin360.Top;
        geriSayimHalkasi.fillClockwise = false;
        geriSayimYazisi = Arayuz.Yazi(halka, "Sayi", Vector2.zero, new Vector2(140, 120), "1", 90, Color.white);
        Arayuz.Yazi(kar, "Alt", new Vector2(0, -230), new Vector2(700, 50), "Bölüm baştan başlıyor...", 36, Color.white, false);
        kayipPaneli.SetActive(false);
    }
 
    private void KazanmaPaneli(Color bolumRengi)
    {
        RectTransform kar = Arayuz.Kapla(kok, "KazanmaPaneli", new Color(0.08f, 0.05f, 0.03f, 0.35f));
        kazanmaPaneli = kar.gameObject;
        Vector2 orta = new Vector2(0.5f, 0.5f);
 
        RectTransform kart = Arayuz.Kutu(kar, "Kart", orta, new Vector2(0, 30), new Vector2(880, 560), Arayuz.Altin, panel, true);
        Arayuz.Kutu(kart, "Ic", orta, Vector2.zero, new Vector2(864, 544), Arayuz.Krem, panel, true);
        RectTransform ust = Arayuz.Kutu(kart, "Ust", new Vector2(0.5f, 1), new Vector2(0, -60), new Vector2(864, 112), bolumRengi, panel, true);
        Arayuz.Yazi(ust, "Baslik", Vector2.zero, new Vector2(740, 90), "BÖLÜM TAMAMLANDI!", 60, Color.white);
 
        kazanmaYildizlari = new Image[3];
        for (int i = 0; i < 3; i++)
        {
            float x = (i - 1) * 150f;
            float boy = i == 1 ? 140f : 115f;
            kazanmaYildizlari[i] = Arayuz.Kutu(kart, "Yildiz" + (i + 1), orta, new Vector2(x, i == 1 ? 70 : 55), new Vector2(boy, boy), Color.white,
                                               Arayuz.Resim("yildiz_bos")).GetComponent<Image>();
        }
        kazanmaPuani = Arayuz.Yazi(kart, "Puan", new Vector2(0, -55), new Vector2(780, 56), "", 38, Arayuz.Kahve);
 
        // Butonlar: tekrar oyna (3 yıldız için), yol haritası, devam
        Arayuz.Buton(kart, "Tekrar", orta, new Vector2(-280, -180), new Vector2(260, 84), "Tekrar Oyna", false, panel, BastanBasla);
        Arayuz.Buton(kart, "YolHaritasi", orta, new Vector2(0, -180), new Vector2(260, 84), "Yol Haritası", false, panel, YolHaritasi);
        Arayuz.Buton(kart, "Devam", orta, new Vector2(280, -180), new Vector2(260, 84), "Devam", true, panel, SonrakiBolum);
        Arayuz.Yazi(kart, "TusR", new Vector2(-280, -245), new Vector2(240, 30), "R tuşu", 24, Arayuz.Kahve, false);
        Arayuz.Yazi(kart, "TusEsc", new Vector2(0, -245), new Vector2(240, 30), "Esc tuşu", 24, Arayuz.Kahve, false);
        Arayuz.Yazi(kart, "TusEnter", new Vector2(280, -245), new Vector2(240, 30), "Enter tuşu", 24, Arayuz.Kahve, false);
        kar.GetComponent<Image>().raycastTarget = true;
        kazanmaPaneli.SetActive(false);
    }
}
 