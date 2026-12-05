using System;
using System.Collections;
using UnityEngine;

/// <summary>Çayın yolculuktaki biçimleri.</summary>
public enum Bicim
{
    Tohum,
    Yaprak,
    Paket,
    Bardak,
    CicekliBardak,
    AltinBardak,
    KahvehaneBardagi
}

/// <summary>Bir biçimin görünüşü ve çarpınca çıkan yazısı.</summary>
[Serializable]
public class BicimModeli
{
    public Bicim bicim;
    [Tooltip("Bu biçimin görünen modeli (Player > Gorsel'in çocuğu).")]
    public GameObject model;
    public string carpmaYazisi = "Ezildin!";
}

/// <summary>
/// Dönüşüm sistemi: karakterin hangi biçimde olduğunu tutar ve biçim değiştirir.
/// Biçim değişince doğru model açılır, küçük bir büyüme animasyonu oynar
/// ve bölüm yöneticisine yeni çarpma yazısı bildirilir.
/// Hareketle ilgilenmez; o iş PlayerController'da (SOLID: Tek Sorumluluk).
/// </summary>
public class KarakterBicimi : MonoBehaviour
{
    [Tooltip("Bu bölüme hangi biçimde başlanacağı (Bölüm 1: Tohum, Bölüm 2: Yaprak, Bölüm 3: Paket...).")]
    [SerializeField] private Bicim baslangicBicimi = Bicim.Tohum;
    [SerializeField] private BicimModeli[] modeller;
    [Tooltip("Biçim değişirken büyüme animasyonunun süresi (saniye).")]
    [SerializeField] private float animasyonSuresi = 0.4f;

    /// <summary>Biçim değişince tetiklenir (ses efekti, yazı vb. için).</summary>
    public event Action<Bicim> BicimDegisti;

    public Bicim SimdikiBicim { get; private set; }

    private Vector3[] asilOlcekler;
    private Coroutine calisanAnimasyon;

    private void Awake()
    {
        // Modellerin asıl boyutlarını sakla: animasyon yarıda kesilse bile doğru boyuta dönülsün.
        asilOlcekler = new Vector3[modeller.Length];
        for (int i = 0; i < modeller.Length; i++)
            if (modeller[i].model != null)
                asilOlcekler[i] = modeller[i].model.transform.localScale;
    }

    private void Start()
    {
        BicimiUygula(baslangicBicimi, animasyonlu: false);
    }

    /// <summary>Karakteri yeni biçime çevirir (örneğin tohum yeterince su toplayınca yaprak olur).</summary>
    public void BicimeGec(Bicim yeniBicim)
    {
        BicimiUygula(yeniBicim, animasyonlu: true);
    }

    private void BicimiUygula(Bicim yeniBicim, bool animasyonlu)
    {
        if (calisanAnimasyon != null) StopCoroutine(calisanAnimasyon);

        int secilen = -1;
        for (int i = 0; i < modeller.Length; i++)
        {
            GameObject model = modeller[i].model;
            if (model == null) continue;

            bool buMu = modeller[i].bicim == yeniBicim;
            model.SetActive(buMu);
            model.transform.localScale = asilOlcekler[i];
            if (buMu) secilen = i;
        }

        if (secilen < 0)
        {
            Debug.LogWarning("KarakterBicimi: '" + yeniBicim + "' biçiminin modeli listede yok!");
            return;
        }

        SimdikiBicim = yeniBicim;

        if (BolumYoneticisi.Ornek != null)
            BolumYoneticisi.Ornek.CarpmaYazisiniAyarla(modeller[secilen].carpmaYazisi);

        if (animasyonlu)
        {
            Transform model = modeller[secilen].model.transform;
            calisanAnimasyon = StartCoroutine(BuyumeAnimasyonu.Oynat(model, asilOlcekler[secilen], animasyonSuresi));
        }

        BicimDegisti?.Invoke(yeniBicim);
    }
}
