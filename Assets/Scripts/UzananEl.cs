using UnityEngine;

/// <summary>
/// Bölüm 4 yeniliği: uzanan el. Masanın kenarından bir el, oyuncu yaklaşınca bir ya da iki şeridin üstüne uzanır.
/// Önce yolda gölgesi yanıp söner (uyarı), sonra el hızla uzanır ve orada kalır.
/// El yüksekte durur: altından kayarak (S) geçilir ya da elin uzanmadığı şeride kaçılır.
/// Objenin kendisi masanın kenarında durur; "el" çocuğu uzanır. Kurulumu Bolum4Kurucu yapar.
/// </summary>
public class UzananEl : MonoBehaviour
{
    [SerializeField] private Transform el;          // hareket eden kol+el (collider bunun üstünde)
    [SerializeField] private Renderer golge;        // yoldaki gölge (uyarı)
    [Tooltip("Elin uzanınca varacağı yerel X (kenardan içeri).")]
    [SerializeField] private float hedefX = 2.5f;
    [Tooltip("Oyuncu bu kadar metre yaklaşınca uyarı başlar.")]
    [SerializeField] private float tetikMesafesi = 30f;
    [SerializeField] private float uyariSuresi = 0.9f;
    [SerializeField] private float uzanmaSuresi = 0.25f;

    private Transform oyuncu;
    private Vector3 baslangic;
    private float zaman;
    private int durum; // 0 bekliyor, 1 uyarı, 2 uzanıyor, 3 bitti

    private void Start()
    {
        PlayerController p = FindFirstObjectByType<PlayerController>();
        if (p != null) oyuncu = p.transform;
        if (el != null) baslangic = el.localPosition;
        if (golge != null) golge.enabled = false;
    }

    private void Update()
    {
        if (oyuncu == null || el == null || durum == 3) return;

        if (durum == 0)
        {
            if (transform.position.z - oyuncu.position.z < tetikMesafesi) { durum = 1; zaman = 0f; }
            return;
        }

        zaman += Time.deltaTime;
        if (durum == 1)
        {
            if (golge != null) golge.enabled = Mathf.Repeat(zaman, 0.2f) < 0.12f; // yanıp söner
            if (zaman >= uyariSuresi) { durum = 2; zaman = 0f; if (golge != null) golge.enabled = true; }
        }
        else if (durum == 2)
        {
            float t = Mathf.Clamp01(zaman / uzanmaSuresi);
            el.localPosition = Vector3.Lerp(baslangic, new Vector3(hedefX, baslangic.y, baslangic.z), Mathf.SmoothStep(0f, 1f, t));
            if (t >= 1f) durum = 3;
        }
    }
}
