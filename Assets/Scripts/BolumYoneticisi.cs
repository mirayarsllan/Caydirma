using System;
using UnityEngine;

/// <summary>
/// Bir bölümün kurallarını yönetir: süre, toplanan ödüller, yıldızlar,
/// kazanma (varış noktası) ve kaybetme (engel / süre doldu).
/// Her bölüm sahnesinde bir tane bulunur.
/// HUD ve bölüm sonu ekranı (Nisa) buradaki olayları (event) dinler;
/// bu sınıf ekranda ne gösterildiğini bilmez.
/// </summary>
public class BolumYoneticisi : MonoBehaviour
{
    /// <summary>Sahnedeki bölüm yöneticisi. Ödül ve varış noktası buna ulaşır.</summary>
    public static BolumYoneticisi Ornek { get; private set; }

    [Header("Bölüm")]
    [Tooltip("Bu sahnenin bölüm numarası (level1 sahnesi için 1).")]
    [SerializeField] private int bolumNumarasi = 1;
    [Tooltip("Bölümü bitirmek için verilen süre (saniye).")]
    [SerializeField] private float bolumSuresi = 60f;
    [Tooltip("Engele çarpınca çıkan yazı. Biçime göre değişir: " +
             "Tohum \"Ezildin!\", Yaprak \"Yırtıldın!\", Paket \"Patladın!\", Bardak \"Devrildin!\"")]
    [SerializeField] private string carpmaYazisi = "Ezildin!";

    /// <summary>Her ödül kaç puan eder (proposal: 10).</summary>
    public const int OdulPuani = 10;

    [Header("Haklar")]
    [Tooltip("Bölüm başında kaç hak var. 1 = çarpınca bölüm hemen baştan başlar (proposal'daki gibi).")]
    [SerializeField] private int baslangicHakki = 1;
    [Tooltip("Hak kaybından sonra kaç saniye çarpmalardan korunsun (karakter yanıp söner).")]
    [SerializeField] private float korunmaSuresi = 1.5f;

    [Header("Yıldızlar")]
    [Tooltip("2 yıldız için en az kaç ödül toplanmalı. Altı 1 yıldız.")]
    [SerializeField] private int ikiYildizIcinOdul = 11;
    [Tooltip("3 yıldız için en az kaç ödül toplanmalı.")]
    [SerializeField] private int ucYildizIcinOdul = 18;

    [Header("Bağlantılar")]
    [SerializeField] private PlayerController oyuncu;

    [Header("Geçişler")]
    [Tooltip("Kaybettikten kaç saniye sonra bölüm baştan başlasın.")]
    [SerializeField] private float yenidenBaslamaGecikmesi = 1f;
    [Tooltip("Açıksa bölüm bitince birkaç saniye sonra sıradaki bölüme kendiliğinden geçer. " +
             "Bölüm sonu ekranı butonla geçiş yapacaksa kapat.")]
    [SerializeField] private bool otomatikGecis = true;
    [SerializeField] private float sonrakiBolumGecikmesi = 2f;

    /// <summary>Ödül sayısı değişince: (toplanan, toplam).</summary>
    public event Action<int, int> OdulDegisti;
    /// <summary>Hak sayısı değişince: kalan hak (HUD'daki kalpler için).</summary>
    public event Action<int> HakDegisti;
    /// <summary>Her karede kalan süre (saniye).</summary>
    public event Action<float> SureDegisti;
    /// <summary>Varış noktasına ulaşınca: kazanılan yıldız (1-3).</summary>
    public event Action<int> BolumTamamlandi;
    /// <summary>Kaybedince: ekranda gösterilecek yazı ("Ezildin!", "Devrildin!", "Süre doldu!").</summary>
    public event Action<string> BolumKaybedildi;

    public int BolumNumarasi => bolumNumarasi;
    /// <summary>Oyun ekranındaki yıldız çubuğu için: 2 ve 3 yıldız sınırları.</summary>
    public int IkiYildizIcinOdul => ikiYildizIcinOdul;
    public int UcYildizIcinOdul => ucYildizIcinOdul;
    /// <summary>Kaybettikten sonra bölümün baştan başlamasına kalan süre (geri sayım için).</summary>
    public float YenidenBaslamaGecikmesi => yenidenBaslamaGecikmesi;
    public int ToplananOdul { get; private set; }
    public int ToplamOdul { get; private set; }
    public float KalanSure { get; private set; }
    public bool BolumBitti { get; private set; }
    public bool Duraklatildi { get; private set; }
    public int KalanHak { get; private set; }
    /// <summary>Bölüm bitince alınan yıldız (bitmeden 0).</summary>
    public int KazanilanYildiz { get; private set; }

    /// <summary>Ekranda gösterilecek puan: her ödül 10 puan.</summary>
    public int Puan => ToplananOdul * OdulPuani;

    private void Awake()
    {
        Ornek = this;
        KalanSure = bolumSuresi;
        KalanHak = baslangicHakki;
    }

    private void Start()
    {
        // Sahnedeki bütün ödülleri say: yıldızlar bu sayıya göre hesaplanır.
        ToplamOdul = FindObjectsByType<Odul>(FindObjectsSortMode.None).Length;

        if (oyuncu != null)
            oyuncu.EngeleCarpti += EngeleCarpinca;
        else
            Debug.LogWarning("BolumYoneticisi: Oyuncu kutusu boş! Player'ı sürükle.");

        OdulDegisti?.Invoke(ToplananOdul, ToplamOdul);
        HakDegisti?.Invoke(KalanHak);
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f; // Duraklatılmış haldeyken sahne değişirse oyun donuk kalmasın.

        if (oyuncu != null) oyuncu.EngeleCarpti -= EngeleCarpinca;
        if (Ornek == this) Ornek = null;
    }

    private void Update()
    {
        if (BolumBitti) return;

        KalanSure = Mathf.Max(0f, KalanSure - Time.deltaTime);
        SureDegisti?.Invoke(KalanSure);

        if (KalanSure <= 0f)
            Kaybet("Süre doldu!");
    }

    /// <summary>Ödül toplanınca çağrılır. Çifte Ödül gücü açıksa miktar 2 verilebilir.</summary>
    public void OdulTopla(int miktar = 1)
    {
        if (BolumBitti) return;

        ToplananOdul += miktar;
        OdulDegisti?.Invoke(ToplananOdul, ToplamOdul);
    }

    /// <summary>Varış noktası çağırır: bölüm kazanılır.</summary>
    public void BolumuTamamla()
    {
        if (BolumBitti) return;
        BolumBitti = true;

        if (oyuncu != null) oyuncu.Durdur();

        int yildiz = YildizHesapla(ToplananOdul, ikiYildizIcinOdul, ucYildizIcinOdul);
        KazanilanYildiz = yildiz;
        KayitSistemi.BolumSonucunuKaydet(bolumNumarasi, yildiz, Puan);
        Debug.Log($"Bölüm {bolumNumarasi} tamamlandı! Ödül: {ToplananOdul}/{ToplamOdul}, Puan: {Puan}, Yıldız: {yildiz}");

        BolumTamamlandi?.Invoke(yildiz);

        if (otomatikGecis)
            Invoke(nameof(SonrakiBolumeGec), sonrakiBolumGecikmesi);
    }

    /// <summary>Bölüm sonu ekranındaki "Devam" butonu da bunu çağırabilir.</summary>
    public void SonrakiBolumeGec() => OyunAkisi.BolumKazanildi(bolumNumarasi, Puan, KazanilanYildiz);

    /// <summary>Duraklatma butonu ve Esc için: oyunu durdurur ya da devam ettirir.</summary>
    public void Duraklat(bool durdur)
    {
        if (BolumBitti) return;

        Duraklatildi = durdur;
        Time.timeScale = durdur ? 0f : 1f;
    }

    /// <summary>Dönüşüm sistemi biçim değişince çarpma yazısını günceller.</summary>
    public void CarpmaYazisiniAyarla(string yazi) => carpmaYazisi = yazi;

    /// <summary>Engele çarpınca bir hak gider. Hak kalmadıysa bölüm kaybedilir.</summary>
    private void EngeleCarpinca()
    {
        if (BolumBitti) return;

        KalanHak = Mathf.Max(0, KalanHak - 1);
        HakDegisti?.Invoke(KalanHak);

        if (KalanHak == 0)
        {
            Kaybet(carpmaYazisi);
        }
        else
        {
            Debug.Log($"{carpmaYazisi} Kalan hak: {KalanHak}");
            if (oyuncu != null) oyuncu.GeciciKorumaBaslat(korunmaSuresi);
        }
    }

    /// <summary>Engel dışı bir sebeple kaybetme (örneğin finalde kedinin yakalaması). Hak sistemine bakmaz.</summary>
    public void DisSebepleKaybet(string sebep) => Kaybet(sebep);

    private void Kaybet(string sebep)
    {
        if (BolumBitti) return;
        BolumBitti = true;

        if (oyuncu != null) oyuncu.Durdur();
        Debug.Log("Kaybettin: " + sebep);

        BolumKaybedildi?.Invoke(sebep);
        Invoke(nameof(BastanBasla), yenidenBaslamaGecikmesi);
    }

    private void BastanBasla() => OyunAkisi.YenidenBaslat();

    /// <summary>
    /// Yıldız kuralı: varışa ulaşmak 1 yıldız, ikiYildiz kadar ödül 2, ucYildiz kadar ödül 3 yıldız.
    /// Yolda bunlardan fazla ödül vardır; oyuncu hepsini alamaz, hangi şeridi seçeceğini düşünür.
    /// Bölüm 1: 0-10 → 1, 11-17 → 2, 18+ → 3 yıldız.
    /// </summary>
    public static int YildizHesapla(int toplanan, int ikiYildiz, int ucYildiz)
    {
        if (toplanan >= ucYildiz) return 3;
        if (toplanan >= ikiYildiz) return 2;
        return 1;
    }
}
