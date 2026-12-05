using UnityEngine;

/// <summary>
/// Bölüm 2: yaprak fabrikada yol boyunca işlenir.
/// Başta parlak yeşildir; ilerledikçe kıvrılır (incelir) ve koyu kahverengi kuru çaya döner.
/// Rengi malzemeyi bozmadan değiştirir (MaterialPropertyBlock), yani diğer bölümler etkilenmez.
/// BolumYoneticisi objesine eklenir.
/// </summary>
public class YaprakKurumasi : MonoBehaviour
{
    [SerializeField] private Transform oyuncu;
    [Tooltip("Player > Gorsel > Yaprak")]
    [SerializeField] private Transform yaprakModeli;
    [Tooltip("Kuruma bu Z'de başlar...")]
    [SerializeField] private float baslangicZ = 20f;
    [Tooltip("...ve bu Z'de biter (kurutma fırınının sonu).")]
    [SerializeField] private float bitisZ = 430f;
    [SerializeField] private Color kuruRenk = new Color(0.36f, 0.21f, 0.11f);
    [Tooltip("Sonunda yaprağın genişliği bu orana iner (kıvrılma).")]
    [Range(0.3f, 1f)] [SerializeField] private float kivrilmaOrani = 0.6f;

    private Renderer[] parcalar;
    private Color[] ilkRenkler;
    private Vector3 ilkOlcek;
    private MaterialPropertyBlock blok;

    private void Start()
    {
        if (yaprakModeli == null) return;
        blok = new MaterialPropertyBlock();
        ilkOlcek = yaprakModeli.localScale;
        parcalar = yaprakModeli.GetComponentsInChildren<Renderer>(true);
        ilkRenkler = new Color[parcalar.Length];
        for (int i = 0; i < parcalar.Length; i++)
        {
            Material m = parcalar[i].sharedMaterial;
            ilkRenkler[i] = m == null ? Color.green
                          : m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor") : m.color;
        }
    }

    private void Update()
    {
        if (oyuncu == null || yaprakModeli == null || parcalar == null) return;

        float t = Mathf.Clamp01(Mathf.InverseLerp(baslangicZ, bitisZ, oyuncu.position.z));

        for (int i = 0; i < parcalar.Length; i++)
        {
            // Açık parçalar açık kahve, koyu damarlar koyu kahve olur.
            Color hedef = kuruRenk * (0.6f + ilkRenkler[i].grayscale);
            hedef.a = 1f;
            parcalar[i].GetPropertyBlock(blok);
            blok.SetColor("_BaseColor", Color.Lerp(ilkRenkler[i], hedef, t));
            blok.SetColor("_Color", Color.Lerp(ilkRenkler[i], hedef, t));
            parcalar[i].SetPropertyBlock(blok);
        }

        yaprakModeli.localScale = new Vector3(
            ilkOlcek.x * Mathf.Lerp(1f, kivrilmaOrani, t),
            ilkOlcek.y * Mathf.Lerp(1f, 0.85f, t),
            ilkOlcek.z);
    }
}
