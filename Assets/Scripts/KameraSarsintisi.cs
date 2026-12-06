using UnityEngine;

/// <summary>
/// Kamerayı kısa süre titretir (kahkaha sarsıntısı). KameraTakip'ten sonra çalışır ki titreşim görünsün.
/// Kameraya kendiliğinden eklenir; elle eklemek gerekmez.
/// </summary>
[DefaultExecutionOrder(1000)]
public class KameraSarsintisi : MonoBehaviour
{
    private float kalan, toplam, guc;
    private Vector3 sonOfset;

    public void Sars(float sure, float siddet)
    {
        toplam = kalan = Mathf.Max(0.05f, sure);
        guc = siddet;
    }

    // Karenin başında önceki titreşimi geri al: KameraTakip temiz konumla çalışsın.
    private void Update()
    {
        transform.position -= sonOfset;
        sonOfset = Vector3.zero;
    }

    private void LateUpdate()
    {
        if (kalan <= 0f) return;
        kalan -= Time.deltaTime;
        float g = guc * Mathf.Clamp01(kalan / toplam);
        sonOfset = new Vector3(Random.Range(-g, g), Random.Range(-g, g), 0f);
        transform.position += sonOfset;
    }
}
