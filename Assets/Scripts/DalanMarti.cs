using UnityEngine;

/// <summary>
/// Final (Çay Bahçesi): simit kapmak için bir şeride dalan martı.
/// Oyuncu yaklaşınca önce yolda gölgesi yanıp söner ve büyür (uyarı), sonra martı gökyüzünden dalar
/// ve baş hizasında kanat çırparak bekler: altından kayarak (S) geçilir ya da yana kaçılır.
/// Oyuncu geçince martı yükselip uçar gider. Kurulumu FinalKurucu yapar.
/// </summary>
public class DalanMarti : MonoBehaviour
{
    [SerializeField] private Transform kus;          // martı (collider bunun üstünde)
    [SerializeField] private Renderer golge;         // yoldaki gölge (uyarı)
    [SerializeField] private Transform[] kanatlar;   // kanat çırpma
    [SerializeField] private float tetikMesafesi = 48f;
    [SerializeField] private float uyariSuresi = 0.9f;
    [SerializeField] private float dalisSuresi = 0.45f;
    [Tooltip("Dalıştan sonra beklediği yükseklik (yerel Y).")]
    [SerializeField] private float alcakY = 2.25f;
    [SerializeField] private AudioClip ciglikSesi;

    private Transform oyuncu;
    private Vector3 yuksek, alcak;
    private Vector3 golgeOlcek;
    private float zaman;
    private int durum; // 0 bekliyor, 1 uyarı, 2 dalış, 3 bekliyor (alçakta), 4 uçup gidiyor

    private void Start()
    {
        PlayerController p = FindFirstObjectByType<PlayerController>();
        if (p != null) oyuncu = p.transform;
        alcak = new Vector3(0f, alcakY, 0f);
        yuksek = new Vector3(0f, 11f, 10f);
        if (kus != null) { kus.localPosition = yuksek; kus.gameObject.SetActive(false); }
        if (golge != null) { golgeOlcek = golge.transform.localScale; golge.enabled = false; }
    }

    private void Update()
    {
        if (oyuncu == null || kus == null) return;
        float uzaklik = transform.position.z - oyuncu.position.z;

        if (durum == 0)
        {
            if (uzaklik < tetikMesafesi) { durum = 1; zaman = 0f; }
            return;
        }

        zaman += Time.deltaTime;
        Kanat();

        if (durum == 1)
        {
            float t = Mathf.Clamp01(zaman / uyariSuresi);
            if (golge != null)
            {
                golge.enabled = Mathf.Repeat(zaman, 0.2f) < 0.13f;      // yanıp söner
                golge.transform.localScale = golgeOlcek * Mathf.Lerp(0.4f, 1f, t); // büyür
            }
            if (t >= 1f)
            {
                durum = 2; zaman = 0f;
                kus.gameObject.SetActive(true);
                if (golge != null) golge.enabled = true;
                if (ciglikSesi != null) AudioSource.PlayClipAtPoint(ciglikSesi, Camera.main.transform.position);
            }
        }
        else if (durum == 2)
        {
            float t = Mathf.Clamp01(zaman / dalisSuresi);
            kus.localPosition = Vector3.Lerp(yuksek, alcak, 1f - (1f - t) * (1f - t));
            kus.localRotation = Quaternion.Euler(Mathf.Lerp(40f, 0f, t), 180f, 0f); // aşağı bakarak dalar, oyuncuya döner
            if (t >= 1f) { durum = 3; zaman = 0f; }
        }
        else if (durum == 3)
        {
            kus.localPosition = alcak + Vector3.up * Mathf.Sin(zaman * 6f) * 0.08f; // havada asılı durur
            if (uzaklik < -3f)
            {
                durum = 4; zaman = 0f;
                if (golge != null) golge.enabled = false;
                kus.localRotation = Quaternion.Euler(-25f, 0f, 0f); // arkasını dönüp denize uçar
            }
        }
        else if (durum == 4)
        {
            kus.localPosition += new Vector3(0f, 6f, 4f) * Time.deltaTime;
            if (zaman > 3f) Destroy(gameObject);
        }
    }

    private void Kanat()
    {
        if (kanatlar == null) return;
        float a = Mathf.Sin(Time.time * 14f) * 35f;
        for (int i = 0; i < kanatlar.Length; i++)
            if (kanatlar[i] != null)
                kanatlar[i].localRotation = Quaternion.Euler(0f, 0f, (i % 2 == 0 ? 1f : -1f) * a);
    }
}
