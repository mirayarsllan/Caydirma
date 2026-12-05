using System;
using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>Bir bölümden sonraki dönüşüm: eski biçim kaybolur, yenisi belirir, mesaj yazılır.</summary>
[Serializable]
public class DonusumAdimi
{
    [Tooltip("Başta görünen biçim (boş bırakılabilir).")]
    public GameObject eskiModel;
    [Tooltip("Dönüşümden sonra beliren biçim.")]
    public GameObject yeniModel;
    [TextArea] public string mesaj;
}

/// <summary>
/// "Donusum" sahnesini yönetir. Hangi bölüm bittiyse onun dönüşümünü oynatır,
/// sonra sıradaki bölüme geçer. Liste sırası: 1. eleman = 1. bölümden sonra, 2. eleman = 2. bölümden sonra...
/// </summary>
public class DonusumSahnesi : MonoBehaviour
{
    [SerializeField] private DonusumAdimi[] adimlar;
    [SerializeField] private TMP_Text mesajYazisi;

    [Header("Süreler (saniye)")]
    [SerializeField] private float donusumOncesiBekleme = 1f;
    [SerializeField] private float buyumeSuresi = 0.6f;
    [SerializeField] private float sonrakiBolumeGecikme = 3f;

    [Header("Deneme")]
    [Tooltip("Sahneyi doğrudan Play ile açınca hangi bölüm bitmiş gibi davransın.")]
    [SerializeField] private int denemeBolumu = 1;

    private IEnumerator Start()
    {
        int biten = OyunAkisi.SonBitenBolum > 0 ? OyunAkisi.SonBitenBolum : denemeBolumu;

        // Önce bütün modelleri gizle, sadece bu dönüşümünkiler görünsün.
        foreach (DonusumAdimi a in adimlar)
        {
            if (a.eskiModel != null) a.eskiModel.SetActive(false);
            if (a.yeniModel != null) a.yeniModel.SetActive(false);
        }
        if (mesajYazisi != null) mesajYazisi.text = "";

        int sira = biten - 1;
        if (sira >= 0 && sira < adimlar.Length)
            yield return DonusumuOynat(adimlar[sira]);

        OyunAkisi.SonrakiBolum(biten);
    }

    private IEnumerator DonusumuOynat(DonusumAdimi adim)
    {
        if (adim.eskiModel != null) adim.eskiModel.SetActive(true);
        yield return new WaitForSeconds(donusumOncesiBekleme);
        if (adim.eskiModel != null) adim.eskiModel.SetActive(false);

        if (adim.yeniModel != null)
        {
            Transform yeni = adim.yeniModel.transform;
            Vector3 asilOlcek = yeni.localScale;
            adim.yeniModel.SetActive(true);
            yield return BuyumeAnimasyonu.Oynat(yeni, asilOlcek, buyumeSuresi);
        }

        if (mesajYazisi != null) mesajYazisi.text = adim.mesaj;
        yield return new WaitForSeconds(sonrakiBolumeGecikme);
    }
}
