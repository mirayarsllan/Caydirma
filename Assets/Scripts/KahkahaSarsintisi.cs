using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Bölüm 5 yeniliği: kahkaha sarsıntısı. Oyuncu bu noktaya gelince ekranın üstünde "Ha-ha-ha!" balonu çıkar
/// (bilezik sesi çalar), 1 saniye sonra biri sehpaya vurur ve masa sarsılır.
///  - O anda bardak yerdeyse devrilir (bölüm kaybedilir; kalkan ya da korunma varsa bir şey olmaz).
///  - Havadaysa (zıplamışsa) bir şerit yana kayar: indiği yere dikkat!
/// Yerleşimde "Kahkaha" adıyla konur; görünmez bir işarettir.
/// </summary>
public class KahkahaSarsintisi : MonoBehaviour
{
    [SerializeField] private float uyariSuresi = 1f;
    [SerializeField] private float sarsintiSuresi = 0.45f;
    [SerializeField] private float sarsintiGucu = 0.35f;
    [Tooltip("İsteğe bağlı: bilezik şıngırtısı / kahkaha sesi (Nisa ekler).")]
    [SerializeField] private AudioClip kahkahaSesi;
    [SerializeField] private AudioClip vurmaSesi;

    private PlayerController oyuncu;
    private bool oldu;
    private static GameObject balon; // sahnede tek balon yeter

    private void Start() => oyuncu = FindFirstObjectByType<PlayerController>();

    private void Update()
    {
        if (oldu || oyuncu == null) return;
        if (oyuncu.transform.position.z >= transform.position.z)
        {
            oldu = true;
            StartCoroutine(Kahkaha());
        }
    }

    private IEnumerator Kahkaha()
    {
        BalonGoster(true);
        if (kahkahaSesi != null) AudioSource.PlayClipAtPoint(kahkahaSesi, Camera.main.transform.position);
        yield return new WaitForSeconds(uyariSuresi);
        BalonGoster(false);

        if (vurmaSesi != null) AudioSource.PlayClipAtPoint(vurmaSesi, Camera.main.transform.position);
        if (BolumYoneticisi.Ornek != null && BolumYoneticisi.Ornek.BolumBitti) yield break;

        if (oyuncu.YerdeMi)
        {
            if (!oyuncu.KalkanAcik && !oyuncu.Korunuyor && BolumYoneticisi.Ornek != null)
                BolumYoneticisi.Ornek.DisSebepleKaybet("Sarsıntıda devrildin!");
        }
        else
        {
            int serit = oyuncu.MevcutSerit;
            int yon = serit == -1 ? 1 : serit == 1 ? -1 : (Random.value < 0.5f ? -1 : 1);
            oyuncu.SeriteKaydir(yon);
        }

        // Kamera sarsıntısı (kamera takip scripti her karede yerini düzeltir, biz üstüne titreşim ekleriz)
        Transform kamera = Camera.main != null ? Camera.main.transform : null;
        for (float t = 0f; t < sarsintiSuresi && kamera != null; t += Time.deltaTime)
        {
            yield return new WaitForEndOfFrame();
            float g = sarsintiGucu * (1f - t / sarsintiSuresi);
            kamera.position += new Vector3(Random.Range(-g, g), Random.Range(-g, g), 0f);
        }
    }

    /// <summary>Ekranın üstünde "Ha-ha-ha!" konuşma balonu.</summary>
    private static void BalonGoster(bool acik)
    {
        if (balon == null)
        {
            balon = new GameObject("KahkahaBalonu", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            Canvas c = balon.GetComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = 40;
            CanvasScaler cs = balon.GetComponent<CanvasScaler>();
            cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            cs.referenceResolution = new Vector2(1920, 1080);
            cs.matchWidthOrHeight = 0.5f;

            GameObject kutu = new GameObject("Balon", typeof(RectTransform), typeof(Image));
            kutu.transform.SetParent(balon.transform, false);
            RectTransform r = kutu.GetComponent<RectTransform>();
            r.anchorMin = r.anchorMax = new Vector2(0.62f, 0.86f);
            r.sizeDelta = new Vector2(520, 150);
            kutu.GetComponent<Image>().color = Color.white;

            GameObject yazi = new GameObject("Yazi", typeof(RectTransform));
            yazi.transform.SetParent(kutu.transform, false);
            RectTransform yr = yazi.GetComponent<RectTransform>();
            yr.anchorMin = Vector2.zero; yr.anchorMax = Vector2.one; yr.offsetMin = yr.offsetMax = Vector2.zero;
            TextMeshProUGUI t = yazi.AddComponent<TextMeshProUGUI>();
            t.text = "Ha-ha-ha!";
            t.fontSize = 80;
            t.fontStyle = FontStyles.Bold;
            t.alignment = TextAlignmentOptions.Center;
            t.color = new Color(0.76f, 0.09f, 0.36f);
        }
        balon.SetActive(acik);
    }
}
