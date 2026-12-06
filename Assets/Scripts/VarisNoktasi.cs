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
 
    private void Awake()
    {
        // Bitiş bütün yolu kaplasın: karakter hangi şeritte olursa olsun içinden geçsin
        // (küp 1 m genişlikteyse yan şeritlerden geçen karakter bitişi kaçırıyordu).
        if (GetComponent<Collider>() is BoxCollider kutu)
        {
            kutu.isTrigger = true;
            Vector3 olcek = transform.lossyScale;
            Vector3 boy = kutu.size;
            boy.x = Mathf.Max(boy.x, 10f / Mathf.Max(0.01f, Mathf.Abs(olcek.x)));
            boy.y = Mathf.Max(boy.y, 6f / Mathf.Max(0.01f, Mathf.Abs(olcek.y)));
            boy.z = Mathf.Max(boy.z, 2f / Mathf.Max(0.01f, Mathf.Abs(olcek.z)));
            kutu.size = boy;
        }
    }
 
    private void OnTriggerEnter(Collider diger)
    {
        if (diger.GetComponent<PlayerController>() == null) return;
 
        if (BolumYoneticisi.Ornek != null)
            BolumYoneticisi.Ornek.BolumuTamamla();
    }
}
 