using UnityEngine;

/// <summary>
/// Oyunun kaydını tutar: her bölümde alınan en iyi yıldız sayısı ve açılan son bölüm.
/// Bilgiler PlayerPrefs ile saklanır (WebGL'de tarayıcıda kalır).
/// Tek görevi kayıt olduğu için başka hiçbir sınıfı bilmez (SOLID: Tek Sorumluluk).
/// </summary>
public static class KayitSistemi
{
    private const string AcikBolumAnahtari = "AcikBolum";

    private static string YildizAnahtari(int bolum) => "Bolum" + bolum + "_Yildiz";

    /// <summary>Oynanabilen en yüksek bölüm numarası. İlk açılışta 1.</summary>
    public static int AcikBolum => PlayerPrefs.GetInt(AcikBolumAnahtari, 1);

    public static bool BolumAcikMi(int bolum) => bolum <= AcikBolum;

    /// <summary>Bölümde şimdiye kadar alınan en iyi yıldız (0-3).</summary>
    public static int YildizAl(int bolum) => PlayerPrefs.GetInt(YildizAnahtari(bolum), 0);

    /// <summary>Bitirilen bölümün sonucunu kaydeder ve sıradaki bölümü açar.</summary>
    public static void BolumSonucunuKaydet(int bolum, int yildiz)
    {
        // Eski bölüm tekrar oynanınca yıldız düşmesin: sadece daha iyiyse yaz.
        if (yildiz > YildizAl(bolum))
            PlayerPrefs.SetInt(YildizAnahtari(bolum), yildiz);

        if (bolum + 1 > AcikBolum)
            PlayerPrefs.SetInt(AcikBolumAnahtari, bolum + 1);

        PlayerPrefs.Save();
    }

    /// <summary>1'den bolumSayisi'na kadar bütün bölümlerin yıldızlarını toplar.</summary>
    public static int ToplamYildiz(int bolumSayisi)
    {
        int toplam = 0;
        for (int i = 1; i <= bolumSayisi; i++)
            toplam += YildizAl(i);
        return toplam;
    }

    /// <summary>Bütün kaydı siler (ayarlar menüsündeki "Sıfırla" için).</summary>
    public static void Sifirla()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
    }
}
