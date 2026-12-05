using UnityEngine;

/// <summary>
/// Toplanabilir ödül (su damlası, aroma, etiket, şeker...).
/// Kendi etrafında döner; karakter değince bölüm yöneticisine haber verip kaybolur.
/// Temel sürüm: ses, parçacık ve Çifte Ödül gibi eklemeleri Nisa yapabilir.
/// Objenin collider'ında "Is Trigger" işaretli olmalı.
/// </summary>
[RequireComponent(typeof(Collider))]
public class Odul : MonoBehaviour
{
    [Tooltip("Toplanınca kaç ödül sayılacağı.")]
    [SerializeField] private int deger = 1;
    [Tooltip("Saniyede kaç derece dönsün (basit animasyon).")]
    [SerializeField] private float donmeHizi = 90f;

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void Update()
    {
        transform.Rotate(0f, donmeHizi * Time.deltaTime, 0f, Space.World);
    }

    private void OnTriggerEnter(Collider diger)
    {
        if (diger.GetComponent<PlayerController>() == null) return;

        if (BolumYoneticisi.Ornek != null)
            BolumYoneticisi.Ornek.OdulTopla(deger);

        Destroy(gameObject);
    }
}
