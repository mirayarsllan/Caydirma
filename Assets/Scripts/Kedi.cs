using System.Collections;
using UnityEngine;

/// <summary>
/// Final (Çay Bahçesi): bahçenin tekir kedisi bardağın arkasından kovalar.
///  - Bardak yavaşlarsa (yapışkan zemin vb., HizCarpani &lt; 1) kedi yaklaşır; normal hızda yavaşça geride kalır.
///  - Kedi yetişirse bardağı devirir: bölüm biter.
///  - Ara ara patisini bir şeride savurur: önce o şerit parlar (uyarı), sonra pati iner. O şeritteysen yakalanırsın.
/// Kalkan açıkken pati ve yakalama işlemez.
/// </summary>
public class Kedi : MonoBehaviour
{
    [SerializeField] private PlayerController oyuncu;

    [Header("Kovalama")]
    [Tooltip("Kedi başta bardağın kaç metre arkasında.")]
    [SerializeField] private float baslangicMesafesi = 4.5f;
    [Tooltip("Kedi en fazla bu kadar geride kalır (ekranda görünür kalsın).")]
    [SerializeField] private float enFazlaMesafe = 5.5f;
    [Tooltip("Bu mesafeye inince kedi bardağı yakalar.")]
    [SerializeField] private float yakalamaMesafesi = 1.5f;
    [Tooltip("Bardak yavaşlayınca kedinin yaklaşma hızı (metre/saniye, tam durmuşken).")]
    [SerializeField] private float yaklasmaHizi = 8f;
    [Tooltip("Bardak normal hızdayken kedinin geride kalma hızı (metre/saniye).")]
    [SerializeField] private float toparlanmaHizi = 0.3f;

    [Header("Pati")]
    [SerializeField] private Transform pati;
    [SerializeField] private Renderer uyari;
    [SerializeField] private float patiAraligiEnAz = 3f;
    [SerializeField] private float patiAraligiEnCok = 5f;
    [Tooltip("Şerit parladıktan kaç saniye sonra pati iner.")]
    [SerializeField] private float uyariSuresi = 0.9f;
    [Tooltip("Patinin oyuncunun kendi şeridine gelme olasılığı (0-1).")]
    [Range(0f, 1f)] [SerializeField] private float oyuncuSeridiOlasiligi = 0.7f;

    [Header("Görünüş")]
    [SerializeField] private Transform govde; // koşarken hafifçe zıplar
    [SerializeField] private string yakalamaYazisi = "Kedi seni devirdi!";

    private float mesafe;
    private bool durdu;

    public float Mesafe => mesafe; // Nisa'nın arayüzü "Kedi yaklaşıyor!" göstermek için kullanabilir.

    private void Start()
    {
        if (oyuncu == null) oyuncu = FindFirstObjectByType<PlayerController>();
        mesafe = baslangicMesafesi;
        if (uyari != null) uyari.enabled = false;
        if (pati != null) pati.gameObject.SetActive(false);
        StartCoroutine(PatiDongusu());
    }

    private void Update()
    {
        if (oyuncu == null) return;

        BolumYoneticisi y = BolumYoneticisi.Ornek;
        if (y != null && y.BolumBitti)
        {
            durdu = true; // bardak tepsiye ulaştı ya da devrildi: kedi oturur
            return;
        }

        // Mesafe: yavaşlayınca azalır, normalde yavaşça artar.
        if (oyuncu.HizCarpani < 0.99f)
            mesafe -= (1f - oyuncu.HizCarpani) * yaklasmaHizi * Time.deltaTime;
        else
            mesafe += toparlanmaHizi * Time.deltaTime;
        mesafe = Mathf.Min(mesafe, enFazlaMesafe);

        Vector3 o = oyuncu.transform.position;
        float x = Mathf.Lerp(transform.position.x, o.x, 6f * Time.deltaTime);
        transform.position = new Vector3(x, 0f, o.z - mesafe);

        if (govde != null) // koşma zıplaması
            govde.localPosition = new Vector3(0f, Mathf.Abs(Mathf.Sin(Time.time * 12f)) * 0.15f, 0f);

        if (mesafe <= yakalamaMesafesi && !oyuncu.KalkanAcik)
            Yakala();
    }

    private IEnumerator PatiDongusu()
    {
        yield return new WaitForSeconds(2f); // başta oyuncuya alışma süresi

        while (!durdu)
        {
            yield return new WaitForSeconds(Random.Range(patiAraligiEnAz, patiAraligiEnCok));
            if (durdu || oyuncu == null) yield break;

            // Hangi şerit? Çoğunlukla oyuncunun şeridi, bazen rastgele.
            float seritX = Random.value < oyuncuSeridiOlasiligi
                ? Mathf.Round(oyuncu.transform.position.x / 2f) * 2f
                : (Random.Range(0, 3) - 1) * 2f;

            // 1) Uyarı: şerit yanıp söner, oyuncuyla birlikte ilerler.
            float t = 0f;
            while (t < uyariSuresi)
            {
                if (durdu) { if (uyari != null) uyari.enabled = false; yield break; }
                if (uyari != null)
                {
                    uyari.enabled = Mathf.Repeat(t, 0.2f) < 0.12f;
                    uyari.transform.position = new Vector3(seritX, 0.03f, oyuncu.transform.position.z + 1f);
                }
                t += Time.deltaTime;
                yield return null;
            }
            if (uyari != null) uyari.enabled = false;

            // 2) Pati iner.
            if (pati != null) pati.gameObject.SetActive(true);
            for (float s = 0f; s < 1f; s += Time.deltaTime / 0.12f)
            {
                PatiKonumu(seritX, Mathf.Lerp(3f, 0.25f, s));
                yield return null;
            }
            PatiKonumu(seritX, 0.25f);

            // 3) Vuruş anı: oyuncu o şeritteyse yakalanır.
            if (!durdu && Mathf.Abs(oyuncu.transform.position.x - seritX) < 1f && !oyuncu.KalkanAcik)
                Yakala();

            yield return new WaitForSeconds(0.25f);

            // 4) Pati kalkar.
            for (float s = 0f; s < 1f; s += Time.deltaTime / 0.2f)
            {
                PatiKonumu(seritX, Mathf.Lerp(0.25f, 3f, s));
                yield return null;
            }
            if (pati != null) pati.gameObject.SetActive(false);
        }
    }

    private void PatiKonumu(float x, float yukseklik)
    {
        if (pati == null || oyuncu == null) return;
        pati.position = new Vector3(x, yukseklik, oyuncu.transform.position.z + 0.5f);
    }

    private void Yakala()
    {
        if (durdu) return;
        durdu = true;
        if (BolumYoneticisi.Ornek != null)
            BolumYoneticisi.Ornek.DisSebepleKaybet(yakalamaYazisi);
    }
}
