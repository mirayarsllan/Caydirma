using UnityEngine;

/// <summary>
/// Oyuncu yaklaştığında veya periyodik olarak yerde uyarı verir,
/// ardından ürünü raf yüksekliğinden zemine düşürür.
/// </summary>
public class DusenRafUrunu : MonoBehaviour
{
    [Header("Referanslar")]
    [SerializeField] private Transform urunModeli;
    [SerializeField] private Renderer uyariZemini;

    [Header("Zamanlama ve Mesafe")]
    [SerializeField] private float tetiklemeMesafesiZ = 24f;
    [SerializeField] private float uyariSuresi = 0.85f;
    [SerializeField] private float dusmeHizi = 8.5f;
    [SerializeField] private float yerY = 0.25f;

    private Transform oyuncu;
    private float uyariSayaci;
    private bool uyariAktif;
    private bool dusuyor;
    private bool dustu;
    private Color temelUyariRengi = new Color(1f, 0.22f, 0.12f, 0.85f);

    private void Awake()
    {
        if (urunModeli == null && transform.childCount > 0)
            urunModeli = transform.GetChild(0);

        if (uyariZemini != null)
        {
            temelUyariRengi = uyariZemini.material.color;
            uyariZemini.gameObject.SetActive(false);
        }

        if (urunModeli != null)
            urunModeli.gameObject.SetActive(false);
    }

    private void Start()
    {
        GameObject p = GameObject.Find("Player");
        if (p != null) oyuncu = p.transform;
    }

    private void Update()
    {
        if (dustu) return;

        if (!uyariAktif && !dusuyor)
        {
            bool tetikle = false;
            if (oyuncu != null)
            {
                float mesafe = transform.position.z - oyuncu.position.z;
                if (mesafe > 0f && mesafe <= tetiklemeMesafesiZ)
                    tetikle = true;
            }
            else
            {
                tetikle = true;
            }

            if (tetikle)
            {
                uyariAktif = true;
                uyariSayaci = 0f;
                if (uyariZemini != null)
                    uyariZemini.gameObject.SetActive(true);
            }
            return;
        }

        if (uyariAktif)
        {
            uyariSayaci += Time.deltaTime;
            if (uyariZemini != null)
            {
                float nabiz = 0.35f + 0.65f * Mathf.Abs(Mathf.Sin(Time.time * 16f));
                Color c = temelUyariRengi;
                c.a = nabiz;
                uyariZemini.material.color = c;
            }

            if (uyariSayaci >= uyariSuresi)
            {
                uyariAktif = false;
                dusuyor = true;
                if (urunModeli != null)
                    urunModeli.gameObject.SetActive(true);
            }
            return;
        }

        if (dusuyor && urunModeli != null)
        {
            Vector3 pos = urunModeli.position;
            pos.y = Mathf.MoveTowards(pos.y, yerY, dusmeHizi * Time.deltaTime);
            urunModeli.position = pos;

            if (Mathf.Abs(pos.y - yerY) <= 0.01f)
            {
                pos.y = yerY;
                urunModeli.position = pos;
                dusuyor = false;
                dustu = true;
                if (uyariZemini != null)
                    uyariZemini.gameObject.SetActive(false);
            }
        }
    }
}