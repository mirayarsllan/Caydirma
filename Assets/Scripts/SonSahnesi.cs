using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
 
/// <summary>
/// Oyunun kapanışı (Son sahnesi):
/// 1) Altın tepsideki bardaktan biri ilk yudumu alır: "Oh, mükemmel bir çay."
/// 2) Yolculuğun biçimleri sırayla belirir: tohum, yaprak, paket, bardak.
/// 3) Kamera sahildeki banka kayar: bardak bankta oturmuş, denize ve Kız Kulesi'ne bakıyor.
/// 4) "Tohumdan bardağa. Afiyet olsun!" ve toplam puan / yıldız. 21 yıldızın hepsi alındıysa "Usta Çaycı" rozeti.
/// 5) Enter: ana menüye dön.
/// Ekran tasarımı (butonlar, rozet görseli) Nisa'nın arayüzüyle güzelleştirilebilir.
/// </summary>
public class SonSahnesi : MonoBehaviour
{
    [Header("Sahne")]
    [SerializeField] private Transform bardak;          // tepsideki bardak
    [SerializeField] private GameObject[] bicimler;     // sırayla belirecek biçimler (tohum, yaprak, paket, bardak)
 
    [Header("Bank (kapanış)")]
    [SerializeField] private Transform bankKamerasi;    // kameranın kayacağı yer ve bakış (bankın arkası)
    [SerializeField] private float kameraGecisSuresi = 3f;
 
    [Header("Yazılar")]
    [SerializeField] private TMP_Text mesajYazisi;
    [SerializeField] private TMP_Text istatistikYazisi;
    [SerializeField] private TMP_Text rozetYazisi;
    [SerializeField] private TMP_Text ipucuYazisi;
 
    [Header("Zamanlama")]
    [SerializeField] private float yudumSuresi = 2.5f;
    [SerializeField] private float bicimAraligi = 0.7f;
 
    private bool bitti;
 
    private void Start()
    {
        foreach (GameObject b in bicimler) if (b != null) b.SetActive(false);
        Yaz(mesajYazisi, ""); Yaz(istatistikYazisi, ""); Yaz(rozetYazisi, ""); Yaz(ipucuYazisi, "");
        StartCoroutine(Akis());
    }
 
    private void Update()
    {
        if (bitti && Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame)
            OyunAkisi.AnaMenuyeDon();
    }
 
    private IEnumerator Akis()
    {
        // 1) İlk yudum: bardak hafifçe kalkar ve eğilir
        yield return new WaitForSeconds(0.8f);
        Yaz(mesajYazisi, "\"Oh, mükemmel bir çay.\"");
        if (bardak != null)
        {
            Vector3 ilkKonum = bardak.localPosition;
            Quaternion ilkAci = bardak.localRotation;
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.8f)
            {
                bardak.localPosition = ilkKonum + Vector3.up * Mathf.SmoothStep(0f, 0.6f, t);
                bardak.localRotation = ilkAci * Quaternion.Euler(0f, 0f, Mathf.SmoothStep(0f, -25f, t));
                yield return null;
            }
            yield return new WaitForSeconds(0.6f);
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.6f)
            {
                bardak.localPosition = ilkKonum + Vector3.up * Mathf.SmoothStep(0.6f, 0f, t);
                bardak.localRotation = ilkAci * Quaternion.Euler(0f, 0f, Mathf.SmoothStep(-25f, 0f, t));
                yield return null;
            }
        }
        yield return new WaitForSeconds(yudumSuresi - 2f);
 
        // 2) Yolculuğun biçimleri sırayla
        Yaz(mesajYazisi, "");
        foreach (GameObject b in bicimler)
        {
            if (b == null) continue;
            Vector3 olcek = b.transform.localScale;
            b.SetActive(true);
            StartCoroutine(BuyumeAnimasyonu.Oynat(b.transform, olcek, 0.4f));
            yield return new WaitForSeconds(bicimAraligi);
        }
 
        yield return new WaitForSeconds(1f);
 
        // 3) Kamera sahildeki banka kayar: bardak denize karşı oturmuş, karşıda Kız Kulesi
        Camera kamera = Camera.main;
        if (kamera != null && bankKamerasi != null)
        {
            Vector3 p0 = kamera.transform.position;
            Quaternion r0 = kamera.transform.rotation;
            for (float t = 0f; t < 1f; t += Time.deltaTime / kameraGecisSuresi)
            {
                float k = Mathf.SmoothStep(0f, 1f, t);
                kamera.transform.position = Vector3.Lerp(p0, bankKamerasi.position, k) + Vector3.up * Mathf.Sin(k * Mathf.PI) * 2f;
                kamera.transform.rotation = Quaternion.Slerp(r0, bankKamerasi.rotation, k);
                yield return null;
            }
            kamera.transform.SetPositionAndRotation(bankKamerasi.position, bankKamerasi.rotation);
            yield return new WaitForSeconds(0.8f);
        }
 
        // 4) Kapanış yazısı ve toplamlar
        Yaz(mesajYazisi, "<size=60%>Tohum  »  Yaprak  »  Paket  »  Bardak</size>\nTohumdan bardağa. Afiyet olsun!");
        yield return new WaitForSeconds(1f);
 
        int bolumSayisi = OyunAkisi.BolumSayisi;
        int yildiz = KayitSistemi.ToplamYildiz(bolumSayisi);
        int puan = KayitSistemi.ToplamPuan(bolumSayisi);
        Yaz(istatistikYazisi, $"Toplam puan: {puan}     Toplam yıldız: {yildiz} / {bolumSayisi * 3}");
        if (yildiz >= bolumSayisi * 3)
            Yaz(rozetYazisi, "USTA ÇAYCI\nBütün bölümlerde 3 yıldız!");
 
        yield return new WaitForSeconds(1f);
        Yaz(ipucuYazisi, "Ana menüye dönmek için Enter'a bas");
        bitti = true;
    }
 
    private static void Yaz(TMP_Text yazi, string metin)
    {
        if (yazi != null) yazi.text = metin;
    }
}
 