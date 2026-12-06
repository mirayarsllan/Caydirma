using UnityEngine;

/// <summary>
/// Bölümün müziğini ve genel efekt seslerini çalar.
/// Her bölüm sahnesine bir kere konur (Assets/Prefabs/SesYoneticisi prefabı).
/// Ses dosyalarını Inspector'daki kutulara sürüklemek yeterli; boş kutu = ses yok.
/// Engellere özel sesler (kahkaha, zar sekmesi) kendi prefablarındaki kutulara konur.
/// </summary>
public class SesYoneticisi : MonoBehaviour
{
    [Header("Müzik (her bölümde farklı olabilir)")]
    [SerializeField] private AudioClip muzik;
    [Range(0f, 1f)] [SerializeField] private float muzikSesi = 0.4f;

    [Header("Oyuncu sesleri")]
    [SerializeField] private AudioClip ziplamaSesi;
    [SerializeField] private AudioClip kaymaSesi;
    [SerializeField] private AudioClip carpmaSesi;

    [Header("Bölüm sesleri")]
    [Tooltip("Ödül (damla, aroma, şeker, altın, fiş, simit...) toplanınca.")]
    [SerializeField] private AudioClip odulSesi;
    [SerializeField] private AudioClip kazanmaSesi;
    [SerializeField] private AudioClip kaybetmeSesi;

    [Range(0f, 1f)] [SerializeField] private float efektSesi = 0.8f;

    private AudioSource muzikKaynagi;
    private AudioSource efektKaynagi;
    private PlayerController oyuncu;
    private BolumYoneticisi yonetici;
    private int sonOdul;

    private void Awake()
    {
        muzikKaynagi = gameObject.AddComponent<AudioSource>();
        muzikKaynagi.loop = true;
        muzikKaynagi.playOnAwake = false;
        muzikKaynagi.volume = muzikSesi;

        efektKaynagi = gameObject.AddComponent<AudioSource>();
        efektKaynagi.playOnAwake = false;
    }

    private void Start()
    {
        if (muzik != null)
        {
            muzikKaynagi.clip = muzik;
            muzikKaynagi.Play();
        }

        oyuncu = FindFirstObjectByType<PlayerController>();
        if (oyuncu != null)
        {
            oyuncu.Zipladi += Zipladi;
            oyuncu.Egildi += Egildi;
            oyuncu.EngeleCarpti += Carpti;
        }

        yonetici = BolumYoneticisi.Ornek;
        if (yonetici != null)
        {
            sonOdul = yonetici.ToplananOdul;
            yonetici.OdulDegisti += OdulDegisti;
            yonetici.BolumTamamlandi += Kazandi;
            yonetici.BolumKaybedildi += Kaybetti;
        }
    }

    private void OnDestroy()
    {
        if (oyuncu != null)
        {
            oyuncu.Zipladi -= Zipladi;
            oyuncu.Egildi -= Egildi;
            oyuncu.EngeleCarpti -= Carpti;
        }
        if (yonetici != null)
        {
            yonetici.OdulDegisti -= OdulDegisti;
            yonetici.BolumTamamlandi -= Kazandi;
            yonetici.BolumKaybedildi -= Kaybetti;
        }
    }

    /// <summary>Başka scriptler de bir efekt çaldırabilir: SesYoneticisi.Cal(ses).</summary>
    public void Cal(AudioClip ses)
    {
        if (ses != null) efektKaynagi.PlayOneShot(ses, efektSesi);
    }

    private void Zipladi() => Cal(ziplamaSesi);
    private void Egildi() => Cal(kaymaSesi);
    private void Carpti() => Cal(carpmaSesi);

    private void OdulDegisti(int toplanan, int toplam)
    {
        if (toplanan > sonOdul) Cal(odulSesi);
        sonOdul = toplanan;
    }

    private void Kazandi(int yildiz)
    {
        muzikKaynagi.Stop();
        Cal(kazanmaSesi);
    }

    private void Kaybetti(string sebep)
    {
        muzikKaynagi.Stop();
        Cal(kaybetmeSesi);
    }
}
