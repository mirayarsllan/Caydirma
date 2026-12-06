using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Oyuncu karakterinin hareketini yönetir:
/// kendiliğinden ileri gitme, 3 şerit arasında geçiş (A/D, ok tuşları),
/// zıplama (Boşluk), eğilme/kayma (S) ve engele çarpma.
/// Çarpınca sadece haber verir; hak düşürmek ve bölümü baştan başlatmak
/// BolumYoneticisi'nin işidir (SOLID: Tek Sorumluluk).
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("İleri Hareket")]
    [Tooltip("Karakterin saniyedeki ileri hızı (her bölümde biraz artırılabilir).")]
    [SerializeField] private float ileriHiz = 12f;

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

    /// <summary>Zıplayınca tetiklenir (ses için).</summary>
    public event Action Zipladi;

    /// <summary>Eğilip kaymaya başlayınca tetiklenir (ses için).</summary>
    public event Action Egildi;

    /// <summary>Koruma Kalkanı gibi güçlendirmeler açıkken true yapılır; çarpma oyunu bitirmez.</summary>
    public bool KalkanAcik { get; set; }

    /// <summary>Hak kaybından sonraki kısa korunma süresinde true (karakter yanıp söner).</summary>
    public bool Korunuyor => korunmaZamanlayici > 0f;

    /// <summary>Zemin etkileri (yapışkan, kaygan) ve bantlar hızı bu çarpanla değiştirebilir. 1 = normal.</summary>
    public float HizCarpani { get; set; } = 1f;

    /// <summary>Karakter yerde mi (havada değil mi)? Kahkaha sarsıntısı gibi engeller kullanır.</summary>
    public bool YerdeMi => kontrolcu != null && kontrolcu.isGrounded;

    /// <summary>Dışarıdan bir şerit kaydırma (ör. sarsıntıda havadaki bardak yana kayar). -1 sol, +1 sağ.</summary>
    public void SeriteKaydir(int yon) => SeritDegistir(yon);

    /// <summary>Şu anki şerit: -1 sol, 0 orta, 1 sağ.</summary>
    public int MevcutSerit => mevcutSerit;

    // Şerit numarası: -1 = sol, 0 = orta, 1 = sağ. Oyun orta şeritte başlar.
    private int mevcutSerit = 0;
    private float dikeyHiz;
    private float egilmeZamanlayici;
    private bool durdu;
    private float korunmaZamanlayici;
    private float yanipSonmeZamanlayici;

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
        if (Time.timeScale == 0f) return; // duraklatıldıysa (tanıtım kartı, duraklat menüsü) tuşlar işlemesin

        KorunmayiGuncelle();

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
        else if (klavye.sKey.isPressed && Egiliyor)
            egilmeZamanlayici = Mathf.Max(egilmeZamanlayici, 0.1f); // S basılı tutulursa eğik kal.
    }

    /// <summary>Bir şerit sola (-1) ya da sağa (+1) geçer. Kenardaysa bir şey yapmaz.</summary>
    private void SeritDegistir(int yon)
    {
        mevcutSerit = Mathf.Clamp(mevcutSerit + yon, -1, 1);
    }

    private void Zipla()
    {
        if (!kontrolcu.isGrounded) return;

        // Bir engelin altındayken zıplanamaz (kafayı çarpardı).
        if (Egiliyor && UstuKapali()) return;

        // Eğilirken zıplanırsa eğilme biter.
        if (Egiliyor) EgilmeyiBitir();

        // v = karekök(2 * h * g) formülüyle istenen yüksekliğe çıkacak hız bulunur.
        dikeyHiz = Mathf.Sqrt(2f * ziplamaYuksekligi * -yercekimi);
        Zipladi?.Invoke();
    }

    private void Egil()
    {
        // Havadayken S'ye basılırsa karakter hızla yere iner.
        if (!kontrolcu.isGrounded)
            dikeyHiz = yercekimi * 0.5f;

        if (!Egiliyor) Egildi?.Invoke();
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
        if (egilmeZamanlayici > 0f) return;

        // Süre bitti ama hâlâ makasın/kuşun altındaysak kalkma, biraz daha eğik kal.
        if (UstuKapali())
            egilmeZamanlayici = 0.05f;
        else
            EgilmeyiBitir();
    }

    /// <summary>Karakterin tepesinde (ayağa kalkınca kafasının geleceği yerde) engel var mı?</summary>
    private bool UstuKapali()
    {
        // Işın karakterin içinden başlar, kendi collider'ına çarpmaz; trigger'ları (ödülleri) yok sayar.
        Vector3 baslangic = transform.position + Vector3.up * (normalBoy * 0.5f - 0.05f);
        return Physics.Raycast(baslangic, Vector3.up, normalBoy * 0.5f + 0.1f, ~0, QueryTriggerInteraction.Ignore);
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
        if (diger.CompareTag(engelEtiketi)) Carp(diger);
    }

    // Engel katı (trigger olmayan) bir collider ise burası çalışır.
    private void OnControllerColliderHit(ControllerColliderHit carpisma)
    {
        if (carpisma.collider.CompareTag(engelEtiketi)) Carp(carpisma.collider);
    }

    /// <summary>
    /// Engele çarpınca: engel devre dışı kalır (karakter içinden geçip takılmasın)
    /// ve kalkan ya da korunma yoksa BolumYoneticisi'ne haber verilir.
    /// Hak düşürmek, bölümü bitirmek gibi kararları BolumYoneticisi verir.
    /// </summary>
    private void Carp(Collider engel)
    {
        if (durdu) return;

        engel.enabled = false;

        if (KalkanAcik || Korunuyor) return;

        EngeleCarpti?.Invoke();
    }

    /// <summary>Hak kaybından sonra birkaç saniye çarpmalara karşı korur, karakter yanıp söner.</summary>
    public void GeciciKorumaBaslat(float sure)
    {
        korunmaZamanlayici = sure;
        yanipSonmeZamanlayici = 0f;
    }

    private void KorunmayiGuncelle()
    {
        if (!Korunuyor) return;

        korunmaZamanlayici -= Time.deltaTime;

        // Saniyede ~8 kez görün/kaybol.
        yanipSonmeZamanlayici += Time.deltaTime;
        bool gorunur = Mathf.FloorToInt(yanipSonmeZamanlayici * 16f) % 2 == 0;

        if (!Korunuyor) gorunur = true; // Süre bitti: mutlaka görünür kalsın.
        if (gorsel != null) gorsel.gameObject.SetActive(gorunur);
    }

    /// <summary>Karakteri durdurur (kaybedince ya da varış noktasına gelince).</summary>
    public void Durdur()
    {
        durdu = true;
        korunmaZamanlayici = 0f;
        if (gorsel != null) gorsel.gameObject.SetActive(true);
    }
}
