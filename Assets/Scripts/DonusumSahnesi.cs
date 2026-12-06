using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Bir bölümden sonraki dönüşüm: eski biçim kaybolur, yenisi belirir, mesaj yazılır.</summary>
[Serializable]
public class DonusumAdimi
{
    [Tooltip("Başta görünen biçim (boş bırakılabilir).")]
    public GameObject eskiModel;
    [Tooltip("İsteğe bağlı ara biçimler (örnek: yaprak → KURU YAPRAK → paket).")]
    public GameObject[] araModeller;
    [Tooltip("Dönüşümden sonra beliren biçim.")]
    public GameObject yeniModel;
    [Tooltip("Eski biçim ve ara biçimler görünürken yazılacak cümleler (sırayla).")]
    [TextArea] public string[] araYazilar;
    [Tooltip("Dönüşüm mesajı. Örnek: Artık bir çay yaprağısın!")]
    [TextArea] public string mesaj;
    [Tooltip("Bölüm sonu panelinde sıradaki bölümün altına yazılan kısa cümle.")]
    [TextArea] public string siradakiAciklama;
}

/// <summary>
/// "Donusum" sahnesini yönetir:
/// 1) Hangi bölüm bittiyse onun dönüşümünü oynatır (eski biçim → yeni biçim + mesaj).
/// 2) Bölüm sonu panelini açar: bölüm adı, puan, yıldızlar, sıradaki bölüm ve "Geç" butonu.
/// Panel bağlanmamışsa birkaç saniye sonra kendiliğinden sıradaki bölüme geçer.
/// Liste sırası: 1. eleman = 1. bölümden sonra, 2. eleman = 2. bölümden sonra...
/// </summary>
public class DonusumSahnesi : MonoBehaviour
{
    [SerializeField] private DonusumAdimi[] adimlar;
    [SerializeField] private TMP_Text mesajYazisi;
    [Tooltip("İsteğe bağlı: dönüşüm anında parlayan beyaz ekran (Image).")]
    [SerializeField] private Image flas;

    [Header("Bölüm Sonu Paneli")]
    [Tooltip("Panelin kendisi (başta gizlenir). Boşsa panel gösterilmez.")]
    [SerializeField] private GameObject bitisPaneli;
    [SerializeField] private TMP_Text altBaslikYazisi;   // "Çay Tarlası bölümünü başarıyla bitirdin!"
    [SerializeField] private TMP_Text puanYazisi;        // "50"
    [SerializeField] private TMP_Text yildizYazisi;      // "Yıldız: 2 / 3"
    [Tooltip("İsteğe bağlı: 3 yıldız görseli. Kazanılan kadarı görünür, gerisi gizlenir.")]
    [SerializeField] private GameObject[] yildizGorselleri;
    [SerializeField] private TMP_Text siradakiYazisi;    // "Sıradaki Durak: Çay Fabrikası!"
    [SerializeField] private TMP_Text aciklamaYazisi;    // "Yaprakları kurutma zamanı."
    [SerializeField] private TMP_Text butonYazisi;       // "2. BÖLÜME GEÇ"
    [SerializeField] private Button devamButonu;

    [Header("Süreler (saniye)")]
    [SerializeField] private float donusumOncesiBekleme = 1f;
    [SerializeField] private float buyumeSuresi = 0.6f;
    [Tooltip("Her ara aşamanın ekranda kalma süresi.")]
    [SerializeField] private float asamaSuresi = 1.6f;
    [SerializeField] private float kuculmeSuresi = 0.5f;
    [Tooltip("Mesaj yazıldıktan sonra panel açılmadan önce beklenecek süre.")]
    [SerializeField] private float panelOncesiBekleme = 1.5f;
    [Tooltip("Panel yoksa kaç saniye sonra kendiliğinden geçilsin.")]
    [SerializeField] private float otomatikGecisSuresi = 3f;

    [Header("Deneme")]
    [Tooltip("Sahneyi doğrudan Play ile açınca hangi bölüm bitmiş gibi davransın.")]
    [SerializeField] private int denemeBolumu = 1;
    [SerializeField] private int denemePuani = 50;
    [SerializeField] private int denemeYildizi = 2;

    private int bitenBolum;
    private readonly Dictionary<GameObject, Vector3> asilOlcekler = new Dictionary<GameObject, Vector3>();
    private readonly Dictionary<GameObject, Quaternion> asilAcilar = new Dictionary<GameObject, Quaternion>();

    private IEnumerator Start()
    {
        bool gercekOyun = OyunAkisi.SonBitenBolum > 0;
        bitenBolum = gercekOyun ? OyunAkisi.SonBitenBolum : denemeBolumu;
        int puan = gercekOyun ? OyunAkisi.SonPuan : denemePuani;
        int yildiz = gercekOyun ? OyunAkisi.SonYildiz : denemeYildizi;
        ArkaPlanKur(bitenBolum);
        YaziyiOkunurYap();

        // Önce her şeyi gizle, sadece bu dönüşümünkiler görünsün.
        foreach (DonusumAdimi a in adimlar)
            foreach (GameObject m in Modeller(a))
            {
                if (!asilOlcekler.ContainsKey(m))
                {
                    asilOlcekler[m] = m.transform.localScale;
                    asilAcilar[m] = m.transform.localRotation;
                }
                m.SetActive(false);
            }
        Yaz("");
        if (flas != null) flas.color = new Color(1f, 1f, 1f, 0f);
        if (bitisPaneli != null) bitisPaneli.SetActive(false);
        if (devamButonu != null) devamButonu.onClick.AddListener(DevamEt);

        int sira = bitenBolum - 1;
        DonusumAdimi adim = sira >= 0 && sira < adimlar.Length ? adimlar[sira] : null;

        if (adim != null)
            yield return DonusumuOynat(adim);

        if (bitisPaneli != null)
        {
            yield return new WaitForSeconds(panelOncesiBekleme);
            PaneliGoster(puan, yildiz, adim);
            // Buradan sonrası butona bağlı: oyuncu "Geç"e basınca DevamEt çalışır.
        }
        else
        {
            yield return new WaitForSeconds(otomatikGecisSuresi);
            DevamEt();
        }
    }

    /// <summary>
    /// Biten bölümün bulanık manzarasını (Assets/Resources/UI/donusumN.png) modellerin arkasına koyar:
    /// dönüşüm, karakterin o an bulunduğu yerde (tarla, fabrika, market...) oluyormuş gibi görünür.
    /// </summary>
    private static void ArkaPlanKur(int bolum)
    {
        Camera kamera = Camera.main;
        Sprite resim = Resources.Load<Sprite>("UI/donusum" + bolum);
        if (resim == null)
        {
            Texture2D t = Resources.Load<Texture2D>("UI/donusum" + bolum);
            if (t != null) resim = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f));
        }
        if (kamera == null || resim == null) return;

        GameObject c = new GameObject("DonusumArkaPlani", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        Canvas canvas = c.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = kamera;
        canvas.planeDistance = Mathf.Min(80f, kamera.farClipPlane * 0.9f); // modellerin çok arkasında
        canvas.sortingOrder = -100;
        CanvasScaler cs = c.GetComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1920, 1080);
        cs.screenMatchMode = CanvasScaler.ScreenMatchMode.Shrink; // ekranı her zaman tamamen kaplasın

        GameObject g = new GameObject("Resim", typeof(RectTransform), typeof(Image));
        g.transform.SetParent(c.transform, false);
        RectTransform r = (RectTransform)g.transform;
        r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f);
        r.sizeDelta = new Vector2(1920, 1080);
        Image im = g.GetComponent<Image>();
        im.sprite = resim;
        im.raycastTarget = false;
    }

    /// <summary>Bir adımdaki biçimler sırayla: eski, ara biçimler, yeni.</summary>
    private static List<GameObject> Modeller(DonusumAdimi adim)
    {
        var liste = new List<GameObject>();
        if (adim.eskiModel != null) liste.Add(adim.eskiModel);
        if (adim.araModeller != null)
            foreach (GameObject m in adim.araModeller) if (m != null) liste.Add(m);
        if (adim.yeniModel != null) liste.Add(adim.yeniModel);
        return liste;
    }

    /// <summary>
    /// Dönüşümü oynatır: her biçim biraz sallanır, sonra dönerek küçülür, ekran parlar ve
    /// sıradaki biçim "pıt" diye büyür. Her aşamada kendi cümlesi yazılır, en sonda mesaj.
    /// </summary>
    private IEnumerator DonusumuOynat(DonusumAdimi adim)
    {
        List<GameObject> sira = Modeller(adim);
        if (sira.Count == 0) { Yaz(adim.mesaj); yield break; }

        for (int i = 0; i < sira.Count; i++)
        {
            GameObject m = sira[i];
            bool son = i == sira.Count - 1;
            string yazi = son ? adim.mesaj
                : adim.araYazilar != null && i < adim.araYazilar.Length ? adim.araYazilar[i] : "";

            if (i == 0 && !son)
            {
                m.SetActive(true);
                Yaz(yazi);
                yield return Salla(m.transform, donusumOncesiBekleme + asamaSuresi * 0.5f);
                continue;
            }

            if (i > 0)
            {
                GameObject onceki = sira[i - 1];
                yield return KuculerekKaybol(onceki.transform);
                onceki.SetActive(false);
                if (flas != null) StartCoroutine(Parla());
            }
            else
                yield return new WaitForSeconds(donusumOncesiBekleme);

            m.transform.localRotation = asilAcilar[m];
            m.SetActive(true);
            yield return BuyumeAnimasyonu.Oynat(m.transform, asilOlcekler[m], buyumeSuresi);
            Yaz(yazi);

            if (son)
                StartCoroutine(Salla(m.transform, 999f)); // son biçim panel açıkken de hafifçe sallanır
            else
                yield return Salla(m.transform, asamaSuresi);
        }
    }

    /// <summary>Biçim sağa sola hafifçe döner (canlı dursun).</summary>
    private IEnumerator Salla(Transform t, float sure)
    {
        Quaternion asil = asilAcilar.TryGetValue(t.gameObject, out Quaternion q) ? q : t.localRotation;
        for (float z = 0f; z < sure && t != null && t.gameObject.activeInHierarchy; z += Time.deltaTime)
        {
            t.localRotation = asil * Quaternion.Euler(0f, Mathf.Sin(z * 2.2f) * 20f, 0f);
            yield return null;
        }
    }

    /// <summary>Biçim hızla dönerek küçülür.</summary>
    private IEnumerator KuculerekKaybol(Transform t)
    {
        Vector3 olcek = t.localScale;
        Quaternion aci = t.localRotation;
        for (float z = 0f; z < 1f; z += Time.deltaTime / kuculmeSuresi)
        {
            float k = 1f - z * z;
            t.localScale = olcek * k;
            t.localRotation = aci * Quaternion.Euler(0f, z * 540f, 0f);
            yield return null;
        }
        t.localScale = Vector3.zero;
    }

    /// <summary>Dönüşüm anında ekran bir an beyaz parlar.</summary>
    private IEnumerator Parla()
    {
        for (float z = 0f; z < 1f; z += Time.deltaTime / 0.4f)
        {
            flas.color = new Color(1f, 1f, 1f, 0.85f * (1f - z));
            yield return null;
        }
        flas.color = new Color(1f, 1f, 1f, 0f);
    }

    private void Yaz(string metin)
    {
        if (mesajYazisi != null) mesajYazisi.text = metin;
        if (yaziArkasi != null) yaziArkasi.SetActive(!string.IsNullOrEmpty(metin));
    }

    private GameObject yaziArkasi;

    /// <summary>
    /// Mesaj her arka planda okunsun (açık renkli market/kahvaltı manzarasında beyaz yazı kayboluyordu):
    /// beyaz yazı + koyu kenar çizgisi + arkasında yarı saydam koyu şerit.
    /// </summary>
    private void YaziyiOkunurYap()
    {
        if (mesajYazisi == null) return;
        mesajYazisi.color = Color.white;
        mesajYazisi.fontStyle |= FontStyles.Bold;
        mesajYazisi.outlineWidth = 0.2f;
        mesajYazisi.outlineColor = new Color32(45, 22, 8, 255);

        RectTransform t = mesajYazisi.rectTransform;
        GameObject g = new GameObject("YaziArkasi", typeof(RectTransform), typeof(Image));
        g.transform.SetParent(t.parent, false);
        g.transform.SetSiblingIndex(t.GetSiblingIndex()); // yazının hemen arkasında
        RectTransform r = (RectTransform)g.transform;
        r.anchorMin = t.anchorMin; r.anchorMax = t.anchorMax; r.pivot = t.pivot;
        r.anchoredPosition = t.anchoredPosition;
        r.sizeDelta = t.sizeDelta + new Vector2(0f, 20f);
        Image im = g.GetComponent<Image>();
        im.color = new Color(0.12f, 0.07f, 0.03f, 0.6f);
        im.raycastTarget = false;
        Sprite panel = Arayuz.Resim("panel");
        if (panel != null) { im.sprite = panel; im.type = Image.Type.Sliced; im.pixelsPerUnitMultiplier = 0.8f; }
        yaziArkasi = g;
        g.SetActive(false);
    }

    private void PaneliGoster(int puan, int yildiz, DonusumAdimi adim)
    {
        int siradaki = OyunAkisi.IlkHazirBolum(bitenBolum + 1);
        if (siradaki == 0) siradaki = bitenBolum + 1;

        YaziyaYaz(altBaslikYazisi, OyunAkisi.BolumAdi(bitenBolum) + " bölümünü başarıyla bitirdin!");
        YaziyaYaz(puanYazisi, puan.ToString());
        YaziyaYaz(yildizYazisi, "Yıldız: " + yildiz + " / 3");
        for (int i = 0; i < yildizGorselleri.Length; i++)
            if (yildizGorselleri[i] != null) yildizGorselleri[i].SetActive(i < yildiz);
        YaziyaYaz(siradakiYazisi, "Sıradaki Durak: " + OyunAkisi.BolumAdi(siradaki) + "!");
        YaziyaYaz(aciklamaYazisi, adim != null ? adim.siradakiAciklama : "");
        YaziyaYaz(butonYazisi, siradaki + ". BÖLÜME GEÇ");

        bitisPaneli.SetActive(true);
        StartCoroutine(BuyumeAnimasyonu.Oynat(bitisPaneli.transform, Vector3.one, 0.3f));
    }

    /// <summary>"Geç" butonu: sıradaki bölüme gider.</summary>
    public void DevamEt()
    {
        if (devamButonu != null) devamButonu.interactable = false; // İki kez basılmasın.
        OyunAkisi.SonrakiBolum(bitenBolum);
    }

    private static void YaziyaYaz(TMP_Text yazi, string metin)
    {
        if (yazi != null) yazi.text = metin;
    }
}
