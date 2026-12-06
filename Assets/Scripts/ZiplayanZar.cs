using UnityEngine;

/// <summary>
/// Bölüm 6 YENİLİĞİ: tavladan fırlayan zar. Oyuncu yaklaşınca ona doğru seke seke gelir.
/// Her sekişte istenirse bir şerit yana geçer (seritDegistir = -1 sola, +1 sağa, 0 aynı şeritte).
/// Kenara gelince yön değiştirir. Oyuncu sekişine bakıp zıplar ya da yana kaçar.
/// </summary>
public class ZiplayanZar : MonoBehaviour
{
    [SerializeField] private Transform gorunum;          // dönen zar görseli
    [SerializeField] private float hiz = 7f;             // oyuncuya doğru (eksi Z) hız
    [SerializeField] private float tetikMesafesi = 40f;
    [SerializeField] private float sekmeYuksekligi = 0.9f;
    [SerializeField] private float sekmeSuresi = 0.55f;
    [Tooltip("Her sekişte kaç şerit kayar: -1 sola, +1 sağa, 0 kaymaz.")]
    [SerializeField] private int seritDegistir;
    [SerializeField] private float seritGenisligi = 2f;
    [SerializeField] private AudioClip sekmeSesi;

    private Transform oyuncu;
    private bool basladi;
    private float taban, sure, baslangicX, hedefX;
    private int yon;
    private AudioSource ses;

    private void Start()
    {
        PlayerController p = FindFirstObjectByType<PlayerController>();
        if (p != null) oyuncu = p.transform;
        taban = transform.position.y;
        baslangicX = hedefX = transform.position.x;
        yon = seritDegistir;
        if (sekmeSesi != null)
        {
            ses = gameObject.AddComponent<AudioSource>();
            ses.playOnAwake = false;
            ses.spatialBlend = 0.5f;
        }
    }

    private void Update()
    {
        if (oyuncu == null) return;
        if (!basladi)
        {
            if (transform.position.z - oyuncu.position.z < tetikMesafesi) { basladi = true; YeniSekme(); }
            return;
        }

        sure += Time.deltaTime;
        if (sure >= sekmeSuresi) { sure -= sekmeSuresi; YeniSekme(); }
        float t = sure / sekmeSuresi;

        Vector3 p = transform.position;
        p.z -= hiz * Time.deltaTime;
        p.y = taban + 4f * sekmeYuksekligi * t * (1f - t);      // parabol: yerden kalk, yere in
        p.x = Mathf.Lerp(baslangicX, hedefX, Mathf.SmoothStep(0f, 1f, t));
        transform.position = p;
        if (gorunum != null) gorunum.Rotate(-360f / sekmeSuresi * Time.deltaTime, 90f * Time.deltaTime, 0f, Space.Self);

        if (p.z < oyuncu.position.z - 15f) Destroy(gameObject); // geride kaldı
    }

    private void YeniSekme()
    {
        baslangicX = hedefX;
        if (yon != 0)
        {
            float x = hedefX + yon * seritGenisligi;
            if (x > seritGenisligi + 0.01f || x < -seritGenisligi - 0.01f) { yon = -yon; x = hedefX + yon * seritGenisligi; }
            hedefX = x;
        }
        if (ses != null) ses.PlayOneShot(sekmeSesi);
    }
}
