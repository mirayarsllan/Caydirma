using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 0..2 arası TEA çay poşeti karakteri;
/// 3 ve üzerinde CAY (Türk Siyah Çayı) paket karakterine dönüştürür.
/// </summary>
public class CayFormDegistirici : MonoBehaviour
{
    [Header("Dönüşüm Eşikleri")]
    [SerializeField] private int cayPosetiMaksAltin = 2;
    [SerializeField] private int paketCayBaslangicAltin = 3;
    [SerializeField] private bool paketModundaBuyut = true;
    [SerializeField] private float paketOlcekCarpani = 1.25f;

    [Header("Mevcut Görseller")]
    [Tooltip("Aktif olduğunda objedeki diğer çocuk objeleri (ör. eski Bardak/Gorsel) gizler.")]
    [SerializeField] private bool digerCocuklariGizle = true;

    [Header("Test (0'dan büyük girersen doğrudan bu sayıya göre dönüşür)")]
    [SerializeField] private int manuelAltinTest = 0;

    private readonly List<GameObject> gizlenenObjeler = new List<GameObject>();
    private GameObject teaPosetKarakter;
    private GameObject cayPaketKarakter;
    private bool ilkKurulumYapildi;
    private bool paketAktif;
    private Vector3 ilkOlcek;

    private static readonly string[] OlasilikliAlanAdlari =
    {
        "odulSayisi", "OdulSayisi", "toplananOdul", "ToplananOdul",
        "altinSayisi", "AltinSayisi", "altin", "Altin",
        "puan", "Puan", "skor", "Skor", "sayac", "Sayac",
        "toplanan", "Toplanan", "para", "Para", "coin", "Coin", "adet", "Adet"
    };

    private void Awake()
    {
        ilkOlcek = transform.localScale;
        KarakterleriHazirla();
    }

    private void OnEnable()
    {
        KarakterleriHazirla();
        DegerKontrolEt(force: true);
    }

    private void Update()
    {
        KarakterleriHazirla();
        DegerKontrolEt(force: false);
    }

    private void KarakterleriHazirla()
    {
        if (ilkKurulumYapildi && teaPosetKarakter != null && cayPaketKarakter != null)
            return;

        if (digerCocuklariGizle)
        {
            gizlenenObjeler.Clear();
            for (int i = 0; i < transform.childCount; i++)
            {
                Transform cocuk = transform.GetChild(i);
                if (cocuk == null) continue;
                if (cocuk.name == "TEA_Poset_Karakter" || cocuk.name == "CAY_Paket_Karakter") continue;
                if (cocuk.gameObject.activeSelf)
                {
                    cocuk.gameObject.SetActive(false);
                    gizlenenObjeler.Add(cocuk.gameObject);
                }
            }
        }

        Transform mevcutTea = transform.Find("TEA_Poset_Karakter");
        teaPosetKarakter = mevcutTea != null ? mevcutTea.gameObject : TeaPosetKarakteriOlustur();

        Transform mevcutCay = transform.Find("CAY_Paket_Karakter");
        cayPaketKarakter = mevcutCay != null ? mevcutCay.gameObject : CayPaketKarakteriOlustur();

        ilkKurulumYapildi = true;
    }

    private void DegerKontrolEt(bool force)
    {
        int altin = manuelAltinTest > 0 ? manuelAltinTest : MevcutAltinSayisiniOku();
        bool buyukPaketOlsun = altin >= paketCayBaslangicAltin || altin > cayPosetiMaksAltin;

        if (force || buyukPaketOlsun != paketAktif)
        {
            paketAktif = buyukPaketOlsun;
            GorunumuUygula(paketAktif);
        }
    }

    private void GorunumuUygula(bool buyukPaket)
    {
        if (teaPosetKarakter != null) teaPosetKarakter.SetActive(!buyukPaket);
        if (cayPaketKarakter != null) cayPaketKarakter.SetActive(buyukPaket);

        if (paketModundaBuyut)
        {
            transform.localScale = buyukPaket
                ? ilkOlcek * paketOlcekCarpani
                : ilkOlcek;
        }
    }

    private int MevcutAltinSayisiniOku()
    {
        MonoBehaviour[] tumDavranislar = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None);
        foreach (MonoBehaviour mb in tumDavranislar)
        {
            if (mb == null || mb == this) continue;
            if (TryGetIntMember(mb, out int deger))
                return deger;
        }

        // Yedek: Ekrandaki UI Text bileşenlerinden sayısal puan/altın okumayı dene.
        Text[] uiYazilar = FindObjectsByType<Text>(FindObjectsSortMode.None);
        foreach (Text t in uiYazilar)
        {
            if (t == null || string.IsNullOrWhiteSpace(t.text)) continue;
            Match m = Regex.Match(t.text, @"\d+");
            if (m.Success && int.TryParse(m.Value, out int sayi))
                return sayi;
        }

        return 0;
    }

    private static bool TryGetIntMember(object hedef, out int sonuc)
    {
        sonuc = 0;
        if (hedef == null) return false;

        BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        System.Type tip = hedef.GetType();

        foreach (string ad in OlasilikliAlanAdlari)
        {
            FieldInfo alan = tip.GetField(ad, flags);
            if (alan != null && alan.FieldType == typeof(int))
            {
                sonuc = (int)alan.GetValue(hedef);
                return true;
            }

            PropertyInfo ozellik = tip.GetProperty(ad, flags);
            if (ozellik != null && ozellik.CanRead && ozellik.PropertyType == typeof(int))
            {
                sonuc = (int)ozellik.GetValue(hedef);
                return true;
            }
        }

        return false;
    }

    private GameObject TeaPosetKarakteriOlustur()
    {
        GameObject kok = new GameObject("TEA_Poset_Karakter");
        kok.transform.SetParent(transform, false);

        Color kremPoset = new Color(0.92f, 0.89f, 0.80f);
        Color maviCizgi = new Color(0.66f, 0.78f, 0.88f);
        Color yaprak = new Color(0.32f, 0.29f, 0.22f);
        Color yanak = new Color(0.92f, 0.45f, 0.42f);
        Color kolRenk = new Color(0.34f, 0.20f, 0.16f);
        Color beyaz = new Color(0.96f, 0.96f, 0.96f);

        ParcaKutu(kok.transform, "PosetGovde", new Vector3(0f, 0.75f, 0f), new Vector3(0.76f, 0.84f, 0.24f), kremPoset);
        ParcaKutu(kok.transform, "UstBant", new Vector3(0f, 1.14f, 0f), new Vector3(0.78f, 0.10f, 0.26f), maviCizgi);
        ParcaKutu(kok.transform, "AltYaprakSeridi", new Vector3(0f, 0.45f, 0.01f), new Vector3(0.77f, 0.24f, 0.25f), yaprak);

        ParcaKutu(kok.transform, "SolGoz", new Vector3(-0.15f, 0.88f, 0.13f), new Vector3(0.14f, 0.16f, 0.03f), beyaz);
        ParcaKutu(kok.transform, "SagGoz", new Vector3(0.15f, 0.88f, 0.13f), new Vector3(0.14f, 0.16f, 0.03f), beyaz);
        ParcaKutu(kok.transform, "SolYanak", new Vector3(-0.26f, 0.74f, 0.13f), new Vector3(0.11f, 0.08f, 0.02f), yanak);
        ParcaKutu(kok.transform, "SagYanak", new Vector3(0.26f, 0.74f, 0.13f), new Vector3(0.11f, 0.08f, 0.02f), yanak);

        ParcaKutu(kok.transform, "TeaEtiket", new Vector3(0f, 0.58f, 0.135f), new Vector3(0.38f, 0.17f, 0.03f), new Color(0.94f, 0.84f, 0.52f));
        YaziEkle(kok.transform, "TEA", new Vector3(0f, 0.58f, 0.16f), 0.034f, new Color(0.18f, 0.14f, 0.10f));

        ParcaKutu(kok.transform, "SolKol", new Vector3(-0.47f, 0.72f, 0f), new Vector3(0.22f, 0.10f, 0.10f), kolRenk);
        ParcaKutu(kok.transform, "SagKol", new Vector3(0.47f, 0.72f, 0f), new Vector3(0.22f, 0.10f, 0.10f), kolRenk);
        ParcaKutu(kok.transform, "SolEldiven", new Vector3(-0.60f, 0.72f, 0f), new Vector3(0.13f, 0.14f, 0.14f), beyaz);
        ParcaKutu(kok.transform, "SagEldiven", new Vector3(0.60f, 0.72f, 0f), new Vector3(0.13f, 0.14f, 0.14f), beyaz);

        ParcaKutu(kok.transform, "SolBacak", new Vector3(-0.16f, 0.22f, 0f), new Vector3(0.10f, 0.24f, 0.10f), kolRenk);
        ParcaKutu(kok.transform, "SagBacak", new Vector3(0.16f, 0.22f, 0f), new Vector3(0.10f, 0.24f, 0.10f), kolRenk);
        ParcaKutu(kok.transform, "SolAyakkabi", new Vector3(-0.16f, 0.07f, 0.05f), new Vector3(0.18f, 0.12f, 0.26f), beyaz);
        ParcaKutu(kok.transform, "SagAyakkabi", new Vector3(0.16f, 0.07f, 0.05f), new Vector3(0.18f, 0.12f, 0.26f), beyaz);

        return kok;
    }

    private GameObject CayPaketKarakteriOlustur()
    {
        GameObject kok = new GameObject("CAY_Paket_Karakter");
        kok.transform.SetParent(transform, false);

        Color kirmizi = new Color(0.84f, 0.22f, 0.18f);
        Color yesil = new Color(0.18f, 0.68f, 0.34f);
        Color krem = new Color(0.95f, 0.90f, 0.78f);
        Color ten = new Color(0.95f, 0.78f, 0.65f);
        Color koyu = new Color(0.16f, 0.16f, 0.18f);

        ParcaKutu(kok.transform, "PaketGovde", new Vector3(0f, 0.80f, 0f), new Vector3(0.78f, 0.96f, 0.34f), kirmizi);
        ParcaKutu(kok.transform, "UstYesilSerit", new Vector3(0f, 1.24f, 0f), new Vector3(0.80f, 0.10f, 0.36f), yesil);
        ParcaKutu(kok.transform, "AltYesilSerit", new Vector3(0f, 0.36f, 0f), new Vector3(0.80f, 0.10f, 0.36f), yesil);

        ParcaKutu(kok.transform, "SolGoz", new Vector3(-0.15f, 0.98f, 0.18f), new Vector3(0.14f, 0.16f, 0.03f), Color.white);
        ParcaKutu(kok.transform, "SagGoz", new Vector3(0.15f, 0.98f, 0.18f), new Vector3(0.14f, 0.16f, 0.03f), Color.white);
        ParcaKutu(kok.transform, "SolBebek", new Vector3(-0.15f, 0.98f, 0.20f), new Vector3(0.06f, 0.08f, 0.02f), koyu);
        ParcaKutu(kok.transform, "SagBebek", new Vector3(0.15f, 0.98f, 0.20f), new Vector3(0.06f, 0.08f, 0.02f), koyu);

        YaziEkle(kok.transform, "CAY", new Vector3(0f, 0.74f, 0.185f), 0.048f, krem);
        YaziEkle(kok.transform, "TÜRK SİYAH ÇAYI", new Vector3(0f, 0.54f, 0.185f), 0.022f, krem);

        ParcaKutu(kok.transform, "SolKol", new Vector3(-0.48f, 0.76f, 0f), new Vector3(0.22f, 0.10f, 0.10f), ten);
        ParcaKutu(kok.transform, "SagKol", new Vector3(0.48f, 0.76f, 0f), new Vector3(0.22f, 0.10f, 0.10f), ten);
        ParcaKutu(kok.transform, "SolBacak", new Vector3(-0.16f, 0.20f, 0f), new Vector3(0.10f, 0.22f, 0.10f), ten);
        ParcaKutu(kok.transform, "SagBacak", new Vector3(0.16f, 0.20f, 0f), new Vector3(0.10f, 0.22f, 0.10f), ten);
        ParcaKutu(kok.transform, "SolAyak", new Vector3(-0.16f, 0.06f, 0.05f), new Vector3(0.18f, 0.11f, 0.24f), koyu);
        ParcaKutu(kok.transform, "SagAyak", new Vector3(0.16f, 0.06f, 0.05f), new Vector3(0.18f, 0.11f, 0.24f), koyu);

        return kok;
    }

    private static void YaziEkle(Transform ebeveyn, string metin, Vector3 pos, float charSize, Color renk)
    {
        GameObject go = new GameObject("Yazi_" + metin);
        go.transform.SetParent(ebeveyn, false);
        go.transform.localPosition = pos;
        TextMesh tm = go.AddComponent<TextMesh>();
        tm.text = metin;
        tm.fontSize = 48;
        tm.characterSize = charSize;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.alignment = TextAlignment.Center;
        tm.fontStyle = FontStyle.Bold;
        tm.color = renk;
    }

    private static void ParcaKutu(Transform ebeveyn, string ad, Vector3 pos, Vector3 olcek, Color renk)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = ad;
        go.transform.SetParent(ebeveyn, false);
        go.transform.localPosition = pos;
        go.transform.localScale = olcek;
        DestroyImmediate(go.GetComponent<Collider>());

        Renderer r = go.GetComponent<Renderer>();
        if (r == null) return;
        Shader sh = Shader.Find("Universal Render Pipeline/Lit");
        if (sh == null) sh = Shader.Find("Standard");
        if (sh == null) sh = Shader.Find("Unlit/Color");
        if (sh != null)
        {
            Material mat = new Material(sh);
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", renk);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", renk);
            r.sharedMaterial = mat;
        }
    }
}