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
    /// <summary>Her karede kalan süre (saniye).</summary>
    public event Action<float> SureDegisti;
    /// <summary>Varış noktasına ulaşınca: kazanılan yıldız (1-3).</summary>
    public event Action<int> BolumTamamlandi;
    /// <summary>Kaybedince: ekranda gösterilecek yazı ("Ezildin!", "Devrildin!", "Süre doldu!").</summary>
    public event Action<string> BolumKaybedildi;

    public int BolumNumarasi => bolumNumarasi;
    public int ToplananOdul { get; private set; }
    public int ToplamOdul { get; private set; }
    public float KalanSure { get; private set; }
    public bool BolumBitti { get; private set; }
    public bool Duraklatildi { get; private set; }

    /// <summary>Ekranda gösterilecek puan: her ödül 10 puan.</summary>
    public int Puan => ToplananOdul * OdulPuani;

    private void Awake()
    {
        Ornek = this;
        KalanSure = bolumSuresi;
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

        int yildiz = YildizHesapla(ToplananOdul, ToplamOdul);
        KayitSistemi.BolumSonucunuKaydet(bolumNumarasi, yildiz);
        Debug.Log($"Bölüm {bolumNumarasi} tamamlandı! Ödül: {ToplananOdul}/{ToplamOdul}, Puan: {Puan}, Yıldız: {yildiz}");

        BolumTamamlandi?.Invoke(yildiz);

        if (otomatikGecis)
            Invoke(nameof(SonrakiBolumeGec), sonrakiBolumGecikmesi);
    }

    /// <summary>Bölüm sonu ekranındaki "Devam" butonu da bunu çağırabilir.</summary>
    public void SonrakiBolumeGec() => OyunAkisi.BolumKazanildi(bolumNumarasi);

    /// <summary>Duraklatma butonu ve Esc için: oyunu durdurur ya da devam ettirir.</summary>
    public void Duraklat(bool durdur)
    {
        if (BolumBitti) return;

        Duraklatildi = durdur;
        Time.timeScale = durdur ? 0f : 1f;
    }

    /// <summary>Dönüşüm sistemi biçim değişince çarpma yazısını günceller.</summary>
    public void CarpmaYazisiniAyarla(string yazi) => carpmaYazisi = yazi;

    private void EngeleCarpinca() => Kaybet(carpmaYazisi);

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
    /// Yıldız kuralı: varışa ulaşmak 1, ödüllerin en az yarısı 2, en az %90'ı 3 yıldız.
    /// </summary>
    public static int YildizHesapla(int toplanan, int toplam)
    {
        if (toplam <= 0) return 3; // Bölümde ödül yoksa sadece bitirmek yeter.

        float oran = (float)toplanan / toplam;
        if (oran >= 0.9f) return 3;
        if (oran >= 0.5f) return 2;
        return 1;
    }
}
