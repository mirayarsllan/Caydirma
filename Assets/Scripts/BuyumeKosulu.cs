using UnityEngine;

/// <summary>
/// Bölüm 1'in yeniliği: tohum yeterince su damlası toplayınca filizlenip yaprağa dönüşür.
/// Bölüm yöneticisinin ödül olayını dinler, sayı yetince karakterin biçimini değiştirir.
/// </summary>
public class BuyumeKosulu : MonoBehaviour
{
    [SerializeField] private KarakterBicimi karakter;
    [Tooltip("Kaç su damlası toplanınca dönüşüm olsun.")]
    [SerializeField] private int gerekenDamla = 3;
    [SerializeField] private Bicim yeniBicim = Bicim.Yaprak;

    private bool donustu;

    private void Start()
    {
        if (BolumYoneticisi.Ornek != null)
            BolumYoneticisi.Ornek.OdulDegisti += OdulDegisince;
    }

    private void OnDestroy()
    {
        if (BolumYoneticisi.Ornek != null)
            BolumYoneticisi.Ornek.OdulDegisti -= OdulDegisince;
    }

    private void OdulDegisince(int toplanan, int toplam)
    {
        if (donustu || toplanan < gerekenDamla) return;

        donustu = true;
        karakter.BicimeGec(yeniBicim);
        Debug.Log("Filizlendin! Artık bir yapraksın.");
    }
}
