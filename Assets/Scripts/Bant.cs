using UnityEngine;

/// <summary>
/// Bölüm 2'nin yeniliği: konveyör bant. Her şerit ayrı bir banttır.
/// Karakter bandın üstündeyken ileri hızı bandın çarpanıyla çarpılır:
/// Hızlı bant (1.35) zaman kazandırır ama engeller çabuk gelir, Yavaş bant (0.7) geri akar, Duran bant (1) etkisizdir.
/// Bandın üstündeki oklar bandın yönünü ve hızını gösterir.
/// </summary>
public class Bant : MonoBehaviour
{
    public enum Tur { Hizli, Yavas, Dur }

    [SerializeField] private Tur tur = Tur.Hizli;
    [Tooltip("Karakterin ileri hızı bu sayıyla çarpılır.")]
    [SerializeField] private float hizCarpani = 1.35f;
    [Tooltip("Okların kayma hızı (görsel). Eksi değer geri akar.")]
    [SerializeField] private float okHizi = 6f;
    [SerializeField] private float baslangicZ;
    [SerializeField] private float bitisZ = 100f;
    [SerializeField] private Transform oklar; // Okların bulunduğu grup

    private static Bant aktif; // Karakterin şu an üstünde olduğu bant
    private PlayerController oyuncu;

    public void Ayarla(Tur yeniTur, float carpan, float hiz, float z0, float z1, Transform okGrubu)
    {
        tur = yeniTur; hizCarpani = carpan; okHizi = hiz; baslangicZ = z0; bitisZ = z1; oklar = okGrubu;
    }

    private void Start()
    {
        oyuncu = FindFirstObjectByType<PlayerController>();
    }

    private void Update()
    {
        OklariKaydir();
        if (oyuncu == null) return;

        Vector3 p = oyuncu.transform.position;
        bool ustunde = Mathf.Abs(p.x - transform.position.x) < 1f && p.z >= baslangicZ && p.z < bitisZ;

        if (ustunde && aktif != this)
        {
            aktif = this;
            oyuncu.HizCarpani = hizCarpani;
        }
        else if (!ustunde && aktif == this)
        {
            aktif = null;
            oyuncu.HizCarpani = 1f;
        }
    }

    private void OklariKaydir()
    {
        if (oklar == null || okHizi == 0f) return;
        float uzunluk = bitisZ - baslangicZ;

        foreach (Transform ok in oklar)
        {
            Vector3 k = ok.position;
            k.z += okHizi * Time.deltaTime;
            if (k.z > bitisZ) k.z -= uzunluk;      // sona gelen ok başa döner
            else if (k.z < baslangicZ) k.z += uzunluk;
            ok.position = k;
        }
    }
}
