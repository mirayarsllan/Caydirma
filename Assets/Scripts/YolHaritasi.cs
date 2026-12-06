using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Yol haritası (gorseller/arayuz/yolharitasi.png): 7 durak, kilitli/açık, her durağın en iyi yıldızları,
/// seçili durağın bilgi kartı ve OYNA butonu.
/// Kurulumu Caydirma > Yol Haritasini Kur yapar (YolHaritasiKurucu).
/// Klavye: A / D (ya da oklar) durak seç, Enter oyna, Esc ana menü.
/// </summary>
public class YolHaritasi : MonoBehaviour
{
    [Tooltip("TEST İÇİN: işaretliyse bütün duraklar açık görünür (kayıt değişmez).")]
    [SerializeField] private bool hepsiAcik;

    [Header("Duraklar (kurucu doldurur, 7'şer eleman)")]
    [SerializeField] private Image[] durakResimleri;
    [SerializeField] private Sprite[] acikResimler;
    [SerializeField] private Sprite[] kilitliResimler;
    [Tooltip("Her durak için 3 yıldız: 1. durağın yıldızları 0-2, 2. durağın 3-5 ...")]
    [SerializeField] private Image[] yildizlar;
    [SerializeField] private Sprite yildizDolu;
    [SerializeField] private Sprite yildizBos;

    [Header("Seçim ve kart")]
    [SerializeField] private RectTransform secimHalkasi;
    [SerializeField] private TMP_Text kartBaslik;
    [SerializeField] private Image kartResim;
    [SerializeField] private TMP_Text kartMetin;
    [SerializeField] private Button oynaButonu;
    [SerializeField] private TMP_Text oynaYazisi;
    [SerializeField] private TMP_Text toplamYildiz;
    [SerializeField] private AudioClip butonSesi;

    private int secili = 1;
    private AudioSource kaynak;

    private int DurakSayisi => durakResimleri != null ? durakResimleri.Length : 0;

    private bool Acik(int bolum) => hepsiAcik || KayitSistemi.BolumAcikMi(bolum);
    private static bool Hazir(int bolum) => OyunAkisi.BolumVarMi(bolum);

    private void Start()
    {
        Time.timeScale = 1f;
        Arayuz.SesiUygula();
        kaynak = GetComponent<AudioSource>();

        for (int i = 1; i <= DurakSayisi; i++)
        {
            bool acik = Acik(i);
            durakResimleri[i - 1].sprite = acik ? acikResimler[i - 1] : kilitliResimler[i - 1];
            int y = KayitSistemi.YildizAl(i);
            for (int j = 0; j < 3; j++)
            {
                Image yi = yildizlar[(i - 1) * 3 + j];
                yi.gameObject.SetActive(acik);
                yi.sprite = j < y ? yildizDolu : yildizBos;
            }
        }
        if (toplamYildiz != null)
            toplamYildiz.text = KayitSistemi.ToplamYildiz(OyunAkisi.BolumSayisi) + " / " + OyunAkisi.BolumSayisi * 3;

        // Başlangıçta açık olan en son (ve hazır olan) durak seçili
        int s = Mathf.Clamp(hepsiAcik ? 1 : KayitSistemi.AcikBolum, 1, Mathf.Max(1, DurakSayisi));
        while (s > 1 && !Hazir(s)) s--;
        Sec(s, false);
    }

    private void Update()
    {
        // Seçim halkası yavaşça döner ve nabız gibi atar
        if (secimHalkasi != null)
        {
            secimHalkasi.localEulerAngles = new Vector3(0, 0, -Time.unscaledTime * 25f);
            secimHalkasi.localScale = Vector3.one * (1f + 0.04f * Mathf.Sin(Time.unscaledTime * 4f));
        }

        Keyboard k = Keyboard.current;
        if (k == null) return;
        if (k.aKey.wasPressedThisFrame || k.leftArrowKey.wasPressedThisFrame) Sec(Mathf.Max(1, secili - 1));
        if (k.dKey.wasPressedThisFrame || k.rightArrowKey.wasPressedThisFrame) Sec(Mathf.Min(DurakSayisi, secili + 1));
        if (k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame || k.spaceKey.wasPressedThisFrame) Oyna();
        if (k.escapeKey.wasPressedThisFrame) AnaMenuyeDon();
        if (k.mKey.wasPressedThisFrame) Arayuz.SesDegistir();
    }

    /// <summary>Durak madalyonlarına tıklanınca (1-7).</summary>
    public void Sec(int bolum) => Sec(bolum, true);

    private void Sec(int bolum, bool sesli)
    {
        if (bolum < 1 || bolum > DurakSayisi) return;
        if (sesli && bolum != secili) Tik();
        secili = bolum;

        if (secimHalkasi != null)
        {
            RectTransform d = (RectTransform)durakResimleri[bolum - 1].transform;
            secimHalkasi.anchoredPosition = d.anchoredPosition;
        }

        bool acik = Acik(bolum), hazir = Hazir(bolum);
        kartBaslik.text = bolum + ". DURAK: " + Arayuz.BuyukHarf(OyunAkisi.BolumAdi(bolum));
        kartResim.sprite = acik ? acikResimler[bolum - 1] : kilitliResimler[bolum - 1];

        int puan = KayitSistemi.PuanAl(bolum), yildiz = KayitSistemi.YildizAl(bolum);
        string enIyi = yildiz > 0 ? $"{puan} puan, {yildiz} yıldız" : "henüz oynanmadı";
        kartMetin.text = $"Biçim: {BolumBilgileri.Bicim(bolum)}\nYenilik: {BolumBilgileri.Yenilik(bolum)}\n" +
                         $"Ödül: {BolumBilgileri.OdulAdi(bolum)}\nEn iyi: {enIyi}";

        oynaButonu.interactable = acik && hazir;
        oynaYazisi.text = !acik ? "KİLİTLİ" : !hazir ? "YAKINDA" : "OYNA";
    }

    public void Oyna()
    {
        if (!Acik(secili) || !Hazir(secili)) return;
        Tik();
        OyunAkisi.BolumYukle(secili);
    }

    public void AnaMenuyeDon()
    {
        Tik();
        OyunAkisi.AnaMenuyeDon();
    }

    private void Tik()
    {
        if (kaynak != null && butonSesi != null) kaynak.PlayOneShot(butonSesi);
    }
}
