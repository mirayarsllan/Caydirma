using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
 
/// <summary>Tanıtım kartındaki bir şeyin oyuncudan ne istediği.</summary>
public enum TanitimTuru { Topla, Zipla, Kay, SeritDegistir, Dikkat }
 
[Serializable]
public class TanitimOgesi
{
    public string ad;                 // "Su Damlası"
    public GameObject model;          // prefab (Assets/Prefabs/...)
    public TanitimTuru tur;
}
 
/// <summary>
/// Bölüm başı tanıtım kartı: bölüm açılınca oyun durur, ekranda bölümün adı, yeniliği,
/// toplanacak ödül ve kaçılacak engeller dönen 3D modellerle gösterilir. Enter'a basınca oyun başlar.
/// Aynı oyun içinde bir bölümün kartı bir kez çıkar (çarpıp yeniden başlayınca tekrar çıkmaz).
/// BolumYoneticisi objesine eklenir. Doldurmak için: Caydirma > Bolum Tanitimini Kur (1, 2 ve 7 için hazır).
/// </summary>
public class BolumTanitimi : MonoBehaviour
{
    [SerializeField] private TanitimOgesi[] ogeler;
    [Tooltip("Bu bölümün yeniliği, tek cümle.")]
    [TextArea] [SerializeField] private string yenilik;
    [Tooltip("Açıksa kart her yeniden başlayışta çıkar (denemek için).")]
    [SerializeField] private bool herSeferindeGoster;
 
    private static readonly HashSet<string> gosterilenler = new HashSet<string>();
 
    private const float Uzaklik = 2.2f;   // modellerin kameraya uzaklığı (metre)
    private GameObject modelKoku, ekran;
    private readonly List<Transform> donenler = new List<Transform>();
    private TMP_Text basla;
    private bool acik;
    private readonly List<Renderer> gizlenenler = new List<Renderer>();
 
    private IEnumerator Start()
    {
        string sahne = SceneManager.GetActiveScene().name;
        if (!herSeferindeGoster && gosterilenler.Contains(sahne)) yield break;
        gosterilenler.Add(sahne);
 
        Camera kamera = Camera.main;
        if (kamera == null || BolumYoneticisi.Ornek == null) yield break;
 
        BolumYoneticisi.Ornek.Duraklat(true);
        yield return null; // kamera yerine otursun, diğer Start'lar bitsin
        Kur(kamera);
        acik = true;
    }
 
    private void Update()
    {
        if (!acik) return;
 
        foreach (Transform t in donenler)
            if (t != null) t.Rotate(0f, 60f * Time.unscaledDeltaTime, 0f, Space.Self);
        if (basla != null)
            basla.alpha = 0.55f + 0.45f * Mathf.Sin(Time.unscaledTime * 4f);
 
        Keyboard k = Keyboard.current;
        if (k != null && (k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame))
            Kapat();
    }
 
    private void Kapat()
    {
        acik = false;
        if (modelKoku != null) Destroy(modelKoku);
        if (ekran != null) Destroy(ekran);
        foreach (Renderer r in gizlenenler) if (r != null) r.enabled = true;
        gizlenenler.Clear();
        if (BolumYoneticisi.Ornek != null) BolumYoneticisi.Ornek.Duraklat(false);
    }
 
    // ---------------- Kurulum ----------------
 
    private void Kur(Camera kamera)
    {
        // Arkada bölüm yarı saydam görünür; sadece oyuncu gizlenir ki kartın ortasını kapatmasın. Kapanınca geri açılır.
        PlayerController oyuncu = FindFirstObjectByType<PlayerController>();
        if (oyuncu != null)
            foreach (Renderer r in oyuncu.GetComponentsInChildren<Renderer>())
                if (r.enabled) { r.enabled = false; gizlenenler.Add(r); }
 
        float yariBoy = Uzaklik * Mathf.Tan(kamera.fieldOfView * 0.5f * Mathf.Deg2Rad);
        float yariEn = yariBoy * kamera.aspect;
 
        // Ekran: kameranın hemen önünde koyu bir perde ve yazılar. Modeller perdenin önünde durur.
        ekran = new GameObject("TanitimEkrani", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        Canvas c = ekran.GetComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceCamera;
        c.worldCamera = kamera;
        c.planeDistance = Uzaklik + 0.5f;
        c.sortingOrder = 50;
        CanvasScaler cs = ekran.GetComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1920, 1080);
        cs.matchWidthOrHeight = 0.5f;
        RectTransform kokRect = ekran.GetComponent<RectTransform>();
 
        GameObject perde = new GameObject("Perde", typeof(RectTransform), typeof(Image));
        perde.transform.SetParent(ekran.transform, false);
        RectTransform pr = perde.GetComponent<RectTransform>();
        pr.anchorMin = Vector2.zero; pr.anchorMax = Vector2.one; pr.offsetMin = pr.offsetMax = Vector2.zero;
        perde.GetComponent<Image>().color = new Color(0.16f, 0.09f, 0.04f, 0.82f);
 
        int bolum = BolumYoneticisi.Ornek.BolumNumarasi;
        Yazi(kokRect, (bolum + ". BÖLÜM: " + OyunAkisi.BolumAdi(bolum)).ToUpper(new System.Globalization.CultureInfo("tr-TR")),
             new Vector2(0, 450), new Vector2(1700, 100), 72, new Color(1f, 0.83f, 0.3f));
        if (!string.IsNullOrEmpty(yenilik))
            Yazi(kokRect, yenilik, new Vector2(0, 360), new Vector2(1500, 90), 34, Color.white, true);
        basla = Yazi(kokRect, "Başlamak için Enter'a bas", new Vector2(0, -470), new Vector2(1200, 70), 40, new Color(0.95f, 0.9f, 0.8f));
 
        // Modeller
        modelKoku = new GameObject("TanitimModelleri");
        modelKoku.transform.SetParent(kamera.transform, false);
 
        var topla = new List<TanitimOgesi>();
        var kac = new List<TanitimOgesi>();
        if (ogeler != null)
            foreach (TanitimOgesi o in ogeler)
                if (o != null && o.model != null) (o.tur == TanitimTuru.Topla ? topla : kac).Add(o);
 
        Satir(kamera, kokRect, "TOPLA", topla, 0.64f, yariEn, yariBoy, new Color(0.55f, 0.9f, 0.45f));
        Satir(kamera, kokRect, "KAÇ", kac, 0.33f, yariEn, yariBoy, new Color(1f, 0.55f, 0.45f));
    }
 
    private void Satir(Camera kamera, RectTransform kokRect, string baslik, List<TanitimOgesi> liste,
                       float ekranY, float yariEn, float yariBoy, Color renk)
    {
        if (liste.Count == 0) return;
 
        Yazi(kokRect, baslik, Vector2.zero, new Vector2(260, 70), 46, renk, false, new Vector2(0.1f, ekranY));
 
        float aralik = Mathf.Min(0.17f, 0.68f / liste.Count);
        float boyut = yariBoy * 0.34f;
        for (int i = 0; i < liste.Count; i++)
        {
            float ekranX = 0.56f + (i - (liste.Count - 1) / 2f) * aralik;
            Vector3 yer = new Vector3((ekranX - 0.5f) * 2f * yariEn, (ekranY - 0.5f) * 2f * yariBoy, Uzaklik);
            ModelKoy(liste[i].model, yer, boyut);
 
            // Yazı modelin altına: ekran oranıyla (anchor) yerleşir, çözünürlükten etkilenmez.
            float altY = ekranY - (boyut * 0.8f) / (2f * yariBoy);
            Yazi(kokRect, liste[i].ad + "\n<size=75%>" + TurYazisi(liste[i].tur) + "</size>",
                 Vector2.zero, new Vector2(Mathf.Min(320f, aralik * 1920f * 0.95f), 90), 30, Color.white, false, new Vector2(ekranX, altY));
        }
    }
 
    /// <summary>Prefab'ın kopyasını koyar: çarpışma ve kodlar çıkarılır, verilen boyuta sığdırılır, kendi ekseninde döner.</summary>
    private void ModelKoy(GameObject prefab, Vector3 yer, float boyut)
    {
        Transform tutucu = new GameObject("Tutucu").transform;
        tutucu.SetParent(modelKoku.transform, false);
        tutucu.localPosition = yer;
        tutucu.localRotation = Quaternion.Euler(10f, 150f, 0f);
 
        GameObject m = Instantiate(prefab, tutucu);
        foreach (MonoBehaviour mb in m.GetComponentsInChildren<MonoBehaviour>(true)) DestroyImmediate(mb);
        foreach (Collider col in m.GetComponentsInChildren<Collider>(true)) DestroyImmediate(col);
        m.transform.localPosition = Vector3.zero;
        m.transform.localRotation = Quaternion.identity;
 
        Bounds? sinir = null;
        foreach (Renderer r in m.GetComponentsInChildren<Renderer>())
        {
            if (!r.enabled || r is ParticleSystemRenderer) continue;
            if (sinir == null) sinir = r.bounds; else { Bounds b = sinir.Value; b.Encapsulate(r.bounds); sinir = b; }
        }
        if (sinir == null) return;
 
        float enBuyuk = Mathf.Max(sinir.Value.size.x, sinir.Value.size.y, sinir.Value.size.z);
        float carpan = enBuyuk > 0.0001f ? boyut / enBuyuk : 1f;
        m.transform.localScale *= carpan;
        // Modelin ortası tutucunun tam üstüne gelsin (kendi ortasında dönsün).
        Vector3 orta = (sinir.Value.center - tutucu.position) * carpan + tutucu.position;
        m.transform.position += tutucu.position - orta;
        donenler.Add(tutucu);
    }
 
    private static string TurYazisi(TanitimTuru tur)
    {
        switch (tur)
        {
            case TanitimTuru.Topla: return "Topla";
            case TanitimTuru.Zipla: return "Zıpla (Space)";
            case TanitimTuru.Kay: return "Kay (S)";
            case TanitimTuru.SeritDegistir: return "Şerit değiştir (A / D)";
            default: return "Dikkat!";
        }
    }
 
    private static TMP_Text Yazi(RectTransform ebeveyn, string metin, Vector2 konum, Vector2 boyut, float punto, Color renk,
                                 bool sar = false, Vector2? capa = null)
    {
        GameObject g = new GameObject("Yazi", typeof(RectTransform));
        g.transform.SetParent(ebeveyn, false);
        RectTransform r = g.GetComponent<RectTransform>();
        r.anchorMin = r.anchorMax = capa ?? new Vector2(0.5f, 0.5f);
        r.anchoredPosition = konum;
        r.sizeDelta = boyut;
        TextMeshProUGUI t = g.AddComponent<TextMeshProUGUI>();
        t.text = metin;
        t.fontSize = punto;
        t.enableAutoSizing = true;
        t.fontSizeMin = 16;
        t.fontSizeMax = punto;
        t.fontStyle = FontStyles.Bold;
        t.alignment = TextAlignmentOptions.Center;
        t.textWrappingMode = sar ? TextWrappingModes.Normal : TextWrappingModes.NoWrap;
        t.color = renk;
        t.raycastTarget = false;
        return t;
    }
}
 