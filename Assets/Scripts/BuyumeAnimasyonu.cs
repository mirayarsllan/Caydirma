using System.Collections;
using UnityEngine;

/// <summary>
/// Bir objeyi sıfırdan "pıt" diye büyüterek ortaya çıkarır (biraz taşıp yerine oturur).
/// Hem karakter biçim değiştirirken hem de dönüşüm sahnesinde kullanılır.
/// </summary>
public static class BuyumeAnimasyonu
{
    /// <param name="obje">Büyüyecek obje.</param>
    /// <param name="sonOlcek">Animasyon bitince objenin alacağı boyut.</param>
    /// <param name="sure">Saniye.</param>
    public static IEnumerator Oynat(Transform obje, Vector3 sonOlcek, float sure)
    {
        float gecen = 0f;
        while (gecen < sure)
        {
            gecen += Time.deltaTime;
            float k = Mathf.Clamp01(gecen / sure);

            // 0'dan 1'e yumuşak büyüme + ortada %25 taşma: canlı bir "pıt" hissi verir.
            float carpan = Mathf.SmoothStep(0f, 1f, k) + 0.25f * Mathf.Sin(k * Mathf.PI);
            obje.localScale = sonOlcek * carpan;
            yield return null;
        }
        obje.localScale = sonOlcek;
    }
}
