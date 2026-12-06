using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// Ana menü: Oyna, Yol Haritası, Nasıl Oynanır?, Ses, Ekip.
/// Kurulumu Caydirma > Ana Menuyu Kur yapar (AnaMenuKurucu). Butonlar buradaki fonksiyonları çağırır.
/// Klavye: Enter = Oyna, Esc = açık paneli kapat, M = ses aç/kapa.
/// </summary>
public class AnaMenu : MonoBehaviour
{
    [SerializeField] private GameObject nasilPaneli;
    [SerializeField] private GameObject ekipPaneli;
    [SerializeField] private TMP_Text sesYazisi;
    [SerializeField] private TMP_Text yildizYazisi;
    [SerializeField] private AudioClip butonSesi;

    private const string SesAnahtari = "SesAcik";
    private AudioSource kaynak;

    private void Start()
    {
        Time.timeScale = 1f;
        kaynak = GetComponent<AudioSource>();
        SesiUygula();
        if (nasilPaneli != null) nasilPaneli.SetActive(false);
        if (ekipPaneli != null) ekipPaneli.SetActive(false);
        if (yildizYazisi != null)
            yildizYazisi.text = KayitSistemi.ToplamYildiz(OyunAkisi.BolumSayisi) + " / " + OyunAkisi.BolumSayisi * 3;
    }

    private void Update()
    {
        Keyboard k = Keyboard.current;
        if (k == null) return;
        bool panelAcik = (nasilPaneli != null && nasilPaneli.activeSelf) || (ekipPaneli != null && ekipPaneli.activeSelf);
        if (k.escapeKey.wasPressedThisFrame && panelAcik) PanelleriKapat();
        else if ((k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame) && !panelAcik) Oyna();
        if (k.mKey.wasPressedThisFrame) SesDegistir();
    }

    public void Oyna() { Tik(); OyunAkisi.OyunaBasla(); }

    public void YolHaritasi()
    {
        Tik();
        if (Application.CanStreamedLevelBeLoaded(OyunAkisi.YolHaritasiSahnesi))
            SceneManager.LoadScene(OyunAkisi.YolHaritasiSahnesi);
        else
            OyunAkisi.OyunaBasla(); // yol haritası henüz yoksa kalınan bölüme
    }

    public void NasilOynanir() { Tik(); PanelleriKapat(); if (nasilPaneli != null) nasilPaneli.SetActive(true); }
    public void Ekip() { Tik(); PanelleriKapat(); if (ekipPaneli != null) ekipPaneli.SetActive(true); }

    public void PanelleriKapat()
    {
        if (nasilPaneli != null) nasilPaneli.SetActive(false);
        if (ekipPaneli != null) ekipPaneli.SetActive(false);
    }

    public void SesDegistir()
    {
        PlayerPrefs.SetInt(SesAnahtari, PlayerPrefs.GetInt(SesAnahtari, 1) == 1 ? 0 : 1);
        SesiUygula();
        Tik();
    }

    private void SesiUygula()
    {
        bool acik = PlayerPrefs.GetInt(SesAnahtari, 1) == 1;
        AudioListener.volume = acik ? 1f : 0f; // bütün sahnelerde geçerli
        if (sesYazisi != null) sesYazisi.text = acik ? "Ses: Açık" : "Ses: Kapalı";
    }

    private void Tik()
    {
        if (kaynak != null && butonSesi != null) kaynak.PlayOneShot(butonSesi);
    }
}
