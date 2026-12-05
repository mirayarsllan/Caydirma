using UnityEngine;

/// <summary>
/// Bölümün bitiş çizgisi. Karakter içinden geçince bölüm tamamlanır.
/// Objenin collider'ında "Is Trigger" işaretli olmalı.
/// </summary>
[RequireComponent(typeof(Collider))]
public class VarisNoktasi : MonoBehaviour
{
    private void Reset()
    {
        // Script eklenince collider'ı kendiliğinden trigger yap.
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider diger)
    {
        if (diger.GetComponent<PlayerController>() == null) return;

        if (BolumYoneticisi.Ornek != null)
            BolumYoneticisi.Ornek.BolumuTamamla();
    }
}
