using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Oyuncu karakterinin hareketini yönetir:
/// kendiliğinden ileri gitme, 3 şerit arasında geçiş (A/D, ok tuşları),
/// zıplama (Boşluk), eğilme/kayma (S) ve engele çarpma.
/// Karakterde can yoktur. Çarpınca sadece durur ve haber verir;
/// bölümü baştan başlatmak BolumYoneticisi'nin işidir.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("İleri Hareket")]
    [Tooltip("Karakterin saniyedeki ileri hızı (her bölümde biraz artırılabilir).")]
    [SerializeField] private float ileriHiz = 8f;

    [Header("Şeritler")]
    [Tooltip("İki şeridin ortası arasındaki mesafe.")]
    [SerializeField] private float seritGenisligi = 2f;
    [Tooltip("Şerit değiştirirken yana kayma hızı.")]
    [SerializeField] private float yanaGecisHizi = 15f;

    [Header("Zıplama")]
    [SerializeField] private float ziplamaYuksekligi = 1.6f;
    [SerializeField] private float yercekimi = -30f;

    [Header("Eğilme (S)")]
    [Tooltip("Eğilmenin kaç saniye süreceği.")]
    [SerializeField] private float egilmeSuresi = 0.8f;
    [Tooltip("Karakterin görünen modeli (çocuk obje). Eğilirken basıklaşır.")]
    [SerializeField] private Transform gorsel;

    [Header("Çarpma")]
    [Tooltip("Engellerin taşıması gereken etiket (Tag).")]
    [SerializeField] private string engelEtiketi = "Engel";

    /// <summary>Engele çarpınca tetiklenir. BolumYoneticisi bunu dinleyip bölümü bitirir.</summary>
    public event Action EngeleCarpti;

    /// <summary>Koruma Kalkanı gibi güçlendirmeler açıkken true yapılır; çarpma oyunu bitirmez.</summary>
    public bool KalkanAcik { get; set; }

    /// <summary>Zemin etkileri (yapışkan, kaygan) ve bantlar hızı bu çarpanla değiştirebilir. 1 = normal.</summary>
    public float HizCarpani { get; set; } = 1f;

    // Şerit numarası: -1 = sol, 0 = orta, 1 = sağ. Oyun orta şeritte başlar.
    private int mevcutSerit = 0;
    private float dikeyHiz;
    private float egilmeZamanlayici;
    private bool durdu;

    private CharacterController kontrolcu;
    private float normalBoy;
    private Vector3 normalMerkez;
    private Vector3 gorselNormalOlcek;
    private Vector3 gorselNormalKonum;

    private bool Egiliyor => egilmeZamanlayici > 0f;

    private void Awake()
    {
        kontrolcu = GetComponent<CharacterController>();
        normalBoy = kontrolcu.height;
        normalMerkez = kontrolcu.center;

        if (gorsel != null)
        {
            gorselNormalOlcek = gorsel.localScale;
            gorselNormalKonum = gorsel.localPosition;
        }
    }

    private void Update()
    {
        if (durdu) return;

        GirdileriOku();
        EgilmeyiGuncelle();
        Hareket();
    }

    /// <summary>Klavyeden tuşları okur (yeni Input System).</summary>
    private void GirdileriOku()
    {
        Keyboard klavye = Keyboard.current;
        if (klavye == null) return;

        if (klavye.aKey.wasPressedThisFrame || klavye.leftArrowKey.wasPressedThisFrame)
            SeritDegistir(-1);

        if (klavye.dKey.wasPressedThisFrame || klavye.rightArrowKey.wasPressedThisFrame)
            SeritDegistir(1);

        if (klavye.spaceKey.wasPressedThisFrame)
            Zipla();

        if (klavye.sKey.wasPressedThisFrame)
            Egil();
    }

    /// <summary>Bir şerit sola (-1) ya da sağa (+1) geçer. Kenardaysa bir şey yapmaz.</summary>
    private void SeritDegistir(int yon)
    {
        mevcutSerit = Mathf.Clamp(mevcutSerit + yon, -1, 1);
    }

    private void Zipla()
    {
        if (!kontrolcu.isGrounded) return;

        // Eğilirken zıplanırsa eğilme biter.
        if (Egiliyor) EgilmeyiBitir();

        // v = karekök(2 * h * g) formülüyle istenen yüksekliğe çıkacak hız bulunur.
        dikeyHiz = Mathf.Sqrt(2f * ziplamaYuksekligi * -yercekimi);
    }

    private void Egil()
    {
        // Havadayken S'ye basılırsa karakter hızla yere iner.
        if (!kontrolcu.isGrounded)
            dikeyHiz = yercekimi * 0.5f;

        egilmeZamanlayici = egilmeSuresi;

        // Çarpışma kutusunu yarıya indir, ayaklar yerde kalsın.
        kontrolcu.height = normalBoy * 0.5f;
        kontrolcu.center = new Vector3(normalMerkez.x, normalMerkez.y * 0.5f, normalMerkez.z);

        if (gorsel != null)
        {
            gorsel.localScale = new Vector3(gorselNormalOlcek.x, gorselNormalOlcek.y * 0.5f, gorselNormalOlcek.z);
            gorsel.localPosition = new Vector3(gorselNormalKonum.x, gorselNormalKonum.y * 0.5f, gorselNormalKonum.z);
        }
    }

    private void EgilmeyiGuncelle()
    {
        if (!Egiliyor) return;

        egilmeZamanlayici -= Time.deltaTime;
        if (egilmeZamanlayici <= 0f) EgilmeyiBitir();
    }

    private void EgilmeyiBitir()
    {
        egilmeZamanlayici = 0f;
        kontrolcu.height = normalBoy;
        kontrolcu.center = normalMerkez;

        if (gorsel != null)
        {
            gorsel.localScale = gorselNormalOlcek;
            gorsel.localPosition = gorselNormalKonum;
        }
    }

    /// <summary>İleri, yana ve yukarı/aşağı hareketi tek seferde uygular.</summary>
    private void Hareket()
    {
        // Yana: hedef şeridin X konumuna doğru yumuşakça kay.
        float hedefX = mevcutSerit * seritGenisligi;
        float yeniX = Mathf.MoveTowards(transform.position.x, hedefX, yanaGecisHizi * Time.deltaTime);
        float yanaAdim = yeniX - transform.position.x;

        // Dikey: yerdeyken karakteri hafifçe yere bastır, havadayken yerçekimi uygula.
        if (kontrolcu.isGrounded && dikeyHiz < 0f)
            dikeyHiz = -2f;
        dikeyHiz += yercekimi * Time.deltaTime;

        Vector3 adim = new Vector3(
            yanaAdim,
            dikeyHiz * Time.deltaTime,
            ileriHiz * HizCarpani * Time.deltaTime);

        kontrolcu.Move(adim);
    }

    // Engel "Is Trigger" işaretli bir collider ise burası çalışır.
    private void OnTriggerEnter(Collider diger)
    {
        if (diger.CompareTag(engelEtiketi)) Carp();
    }

    // Engel katı (trigger olmayan) bir collider ise burası çalışır.
    private void OnControllerColliderHit(ControllerColliderHit carpisma)
    {
        if (carpisma.collider.CompareTag(engelEtiketi)) Carp();
    }

    /// <summary>Engele çarpınca karakteri durdurur ve haber verir.</summary>
    private void Carp()
    {
        if (durdu || KalkanAcik) return;

        Durdur();
        EngeleCarpti?.Invoke();
    }

    /// <summary>Karakteri durdurur (kaybedince ya da varış noktasına gelince).</summary>
    public void Durdur()
    {
        durdu = true;
    }
}
