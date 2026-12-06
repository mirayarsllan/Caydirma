using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Sahneler arası geçişleri tek yerde toplar.
/// Sahne sırası (proposal): AnaMenu → YolHaritasi → level1 → Donusum → level2 → Donusum ... → level7 → Son.
/// Menü butonları (Nisa) ve bölüm yöneticisi sahne değiştirmek için bunu çağırır.
/// </summary>
public static class OyunAkisi
{
    public const string AnaMenuSahnesi = "AnaMenu";
    public const string YolHaritasiSahnesi = "YolHaritasi";
    public const string SonSahnesi = "Son";
    public const string DonusumSahnesiAdi = "Donusum";
    /// <summary>6 durak + 1 final (Çay Bahçesi, kedi kovalamacası).</summary>
    public const int BolumSayisi = 7;
    private const string BolumOneki = "level";

    private static string BolumSahnesi(int bolum) => BolumOneki + bolum;

    /// <summary>Sahne Build Profiles listesinde var mı?</summary>
    public static bool BolumVarMi(int bolum) => SahneVarMi(BolumSahnesi(bolum));

    private static bool SahneVarMi(string ad) => Application.CanStreamedLevelBeLoaded(ad);

    /// <summary>
    /// Bölümü yükler. O bölüm henüz Build Profiles listesinde yoksa (örneğin 3-4 daha eklenmediyse)
    /// sıradaki VAR OLAN bölüme atlar. Hiç kalmadıysa oyun biter (Son sahnesi).
    /// </summary>
    public static void BolumYukle(int bolum)
    {
        int b = IlkHazirBolum(bolum);
        if (b > 0)
            SceneManager.LoadScene(BolumSahnesi(b));
        else
            OyunuBitir();
    }

    /// <summary>bolum'den başlayarak build listesinde olan ilk bölüm; yoksa 0.</summary>
    public static int IlkHazirBolum(int bolum)
    {
        for (int b = Mathf.Max(1, bolum); b <= BolumSayisi; b++)
            if (BolumVarMi(b)) return b;
        return 0;
    }

    /// <summary>Ana menüdeki "Oyuna Başla": yol haritasına, o yoksa kalınan bölüme gider.</summary>
    public static void OyunaBasla()
    {
        if (SahneVarMi(YolHaritasiSahnesi))
            SceneManager.LoadScene(YolHaritasiSahnesi);
        else
            BolumYukle(Mathf.Min(KayitSistemi.AcikBolum, BolumSayisi));
    }

    /// <summary>Son sahnesi (toplam yıldız, "Usta Çaycı" rozeti); henüz yoksa ana menü.</summary>
    public static void OyunuBitir()
    {
        if (SahneVarMi(SonSahnesi))
            SceneManager.LoadScene(SonSahnesi);
        else
            AnaMenuyeDon();
    }

    /// <summary>Bölümlerin adları (bölüm sonu ekranında yazılır). 0. eleman = Bölüm 1.</summary>
    public static readonly string[] BolumAdlari =
    {
        "Çay Tarlası", "Çay Fabrikası", "Market", "Kahvaltı Masası", "Gün Tabağı", "Kahvehane", "Çay Bahçesi"
    };

    public static string BolumAdi(int bolum) =>
        bolum >= 1 && bolum <= BolumAdlari.Length ? BolumAdlari[bolum - 1] : "Bölüm " + bolum;

    /// <summary>En son bitirilen bölüm. Dönüşüm sahnesi hangi dönüşümü oynatacağını buradan bilir.</summary>
    public static int SonBitenBolum { get; private set; }
    /// <summary>En son bitirilen bölümde alınan puan ve yıldız (bölüm sonu ekranı için).</summary>
    public static int SonPuan { get; private set; }
    public static int SonYildiz { get; private set; }

    /// <summary>
    /// Bölüm kazanılınca çağrılır: önce dönüşüm sahnesi, sonra sıradaki bölüm.
    /// Final bölümünden sonra Son sahnesine gider.
    /// </summary>
    public static void BolumKazanildi(int bolum, int puan, int yildiz)
    {
        SonBitenBolum = bolum;
        SonPuan = puan;
        SonYildiz = yildiz;

        if (bolum >= BolumSayisi)
            OyunuBitir();
        else if (SahneVarMi(DonusumSahnesiAdi))
            SceneManager.LoadScene(DonusumSahnesiAdi);
        else
            SonrakiBolum(bolum); // Dönüşüm sahnesi henüz yoksa doğrudan sıradaki bölüme.
    }

    public static void SonrakiBolum(int simdikiBolum) => BolumYukle(simdikiBolum + 1);

    public static void YenidenBaslat() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

    public static void AnaMenuyeDon()
    {
        // Ana menü henüz yapılmadıysa hata vermesin, 1. bölüme dönsün.
        if (SahneVarMi(AnaMenuSahnesi))
            SceneManager.LoadScene(AnaMenuSahnesi);
        else
            SceneManager.LoadScene(BolumSahnesi(1));
    }
}
