using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
 
/// <summary>
/// Menü: Caydirma > Pembe Prefablari Onar (acik sahneden)
/// Malzemesi kopuk (pembe görünen) prefabları, AÇIK SAHNEDEKİ sağlam kopyalarından onarır:
///  - Assets/Prefabs altındaki her prefabda kopuk malzeme arar
///  - Sahnede aynı addaki (ya da o prefabdan gelen) sağlam objeyi bulur
///  - Oradaki malzemeleri Assets/Materials/Onarilan içine dosya olarak kaydeder ve prefaba bağlar
/// Play modunda (oyun sırasında oluşan objelerden) de çalışır. Sahne değişmez; sadece prefablar ve yeni malzeme dosyaları değişir. Tekrar çalıştırılabilir.
/// Örnek: level3'ü aç, menüyü çalıştır → tanıtım kartındaki pembe engeller düzelir.
/// </summary>
public static class PrefabRenkOnarici
{
    private const string MalzemeKlasoru = "Assets/Materials/Onarilan";
 
    [MenuItem("Caydirma/Pembe Prefablari Onar (acik sahneden)")]
    private static void Onar()
    {
        // Açık sahnedeki (Play modunda oyun sırasında oluşanlar dahil) bütün objeler
        var sahneObjeleri = new List<GameObject>();
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (!EditorUtility.IsPersistent(t.gameObject)) sahneObjeleri.Add(t.gameObject);
 
        var kaydedilen = new Dictionary<Material, Material>(); // sahnedeki malzeme → dosya olarak kaydedilmiş hali
        int onarilan = 0, bulunamayan = 0, tahminle = 0;
        var bulunamayanlar = new List<string>();
 
        foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefabs" }))
        {
            string yol = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(yol);
            if (prefab == null || !KopukMu(prefab)) continue;
 
            GameObject kaynak = SaglamKopyaBul(prefab, sahneObjeleri);
            if (kaynak == null)
            {
                // Sahnede kopyası yoksa: aynı bölümün malzeme klasöründen parça adına en uygun malzemeyi seç
                if (TahminleOnar(yol, prefab.name)) tahminle++;
                else { bulunamayan++; bulunamayanlar.Add(prefab.name); }
                continue;
            }
 
            GameObject icerik = PrefabUtility.LoadPrefabContents(yol);
            bool degisti = false;
            foreach (Renderer r in icerik.GetComponentsInChildren<Renderer>(true))
            {
                Renderer esi = EsRenderer(icerik.transform, r, kaynak.transform);
                if (esi == null) continue;
                Material[] yeni = esi.sharedMaterials;
                for (int i = 0; i < yeni.Length; i++)
                    yeni[i] = DosyayaKaydet(yeni[i], kaydedilen);
                if (yeni.Length > 0) { r.sharedMaterials = yeni; degisti = true; }
            }
            if (degisti)
            {
                PrefabUtility.SaveAsPrefabAsset(icerik, yol);
                onarilan++;
            }
            PrefabUtility.UnloadPrefabContents(icerik);
        }
 
        AssetDatabase.SaveAssets();
        string mesaj = onarilan + " prefab sahneden, " + tahminle + " prefab malzeme adlarından tahminle onarıldı.";
        if (bulunamayan > 0)
            mesaj += "\nSahnede sağlam kopyası bulunamayanlar (" + bulunamayan + "): " + string.Join(", ", bulunamayanlar) +
                     "\nBunlar başka bir bölümdeyse o sahneyi açıp menüyü tekrar çalıştır.";
        Debug.Log("PrefabRenkOnarici: " + mesaj);
        EditorUtility.DisplayDialog("Pembe Prefablar", mesaj, "Tamam");
    }
 
    // ---------------- Tahminle onarma ----------------
 
    // Parça adlarındaki kelimelerin malzeme adlarındaki karşılıkları
    private static readonly Dictionary<string, string[]> Esler = new Dictionary<string, string[]>
    {
        { "bas", new[] { "ten" } }, { "yuz", new[] { "ten" } }, { "el", new[] { "ten" } }, { "kol", new[] { "kiyafet", "ten" } },
        { "govde", new[] { "kiyafet", "govde", "metal" } }, { "beden", new[] { "kiyafet" } }, { "gomlek", new[] { "kiyafet" } },
        { "bacak", new[] { "pantolon", "kiyafet" } }, { "sac", new[] { "sac" } }, { "goz", new[] { "siyah", "goz" } },
        { "tekerlek", new[] { "tekerlek" } }, { "teker", new[] { "tekerlek" } }, { "sap", new[] { "tutacak", "kulp", "sap" } },
        { "tutacak", new[] { "tutacak", "kulp" } }, { "sepet", new[] { "tel", "sepet", "metal" } }, { "tel", new[] { "tel" } },
        { "kutu", new[] { "karton", "koli" } }, { "koli", new[] { "koli", "karton" } }, { "bant", new[] { "bant" } },
        { "kavanoz", new[] { "bal", "cam" } }, { "bal", new[] { "bal" } }, { "leke", new[] { "birikinti", "lekesi", "dokulen" } },
        { "su", new[] { "su", "islak" } }, { "zemin", new[] { "islak", "birikinti" } }, { "tabela", new[] { "indirim", "tabela" } },
        { "levha", new[] { "levha", "uyari" } }, { "direk", new[] { "ayak", "metal" } }, { "ayak", new[] { "ayak" } },
        { "konserve", new[] { "konserve", "teneke", "urun" } }, { "etiket", new[] { "etiket" } }, { "raf", new[] { "raf" } },
        { "cips", new[] { "urun", "sari" } }, { "kirinti", new[] { "sari", "urun" } }, { "sise", new[] { "urun", "sut" } },
        { "icecek", new[] { "urun" } }, { "musteri", new[] { "musteri" } }, { "araba", new[] { "araba" } },
    };
 
    private static List<string> Kelimeler(string s)
    {
        var liste = new List<string>();
        var sb = new System.Text.StringBuilder();
        foreach (char c0 in s)
        {
            char c = TurkceSade(c0);
            if (char.IsUpper(c0) && sb.Length > 0) { liste.Add(sb.ToString()); sb.Clear(); }
            if (char.IsLetter(c)) sb.Append(char.ToLowerInvariant(c));
            else if (sb.Length > 0) { liste.Add(sb.ToString()); sb.Clear(); }
        }
        if (sb.Length > 0) liste.Add(sb.ToString());
        return liste;
    }
 
    private static char TurkceSade(char c)
    {
        switch (c)
        {
            case 'ı': return 'i'; case 'İ': return 'I'; case 'ş': return 's'; case 'Ş': return 'S'; case 'ğ': return 'g';
            case 'Ğ': return 'G'; case 'ü': return 'u'; case 'Ü': return 'U'; case 'ö': return 'o'; case 'Ö': return 'O';
            case 'ç': return 'c'; case 'Ç': return 'C'; default: return c;
        }
    }
 
    private static bool TahminleOnar(string prefabYolu, string prefabAdi)
    {
        // Assets/Prefabs/Bolum3/X.prefab → Assets/Materials/Bolum3
        string klasor = Path.GetFileName(Path.GetDirectoryName(prefabYolu));
        string malzemeKlasoru = "Assets/Materials/" + klasor;
        if (!AssetDatabase.IsValidFolder(malzemeKlasoru)) return false;
        var malzemeler = new List<Material>();
        foreach (string g in AssetDatabase.FindAssets("t:Material", new[] { malzemeKlasoru }))
        {
            Material m = AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(g));
            if (m != null && !Bozuk(m)) malzemeler.Add(m);
        }
        if (malzemeler.Count == 0) return false;
 
        GameObject icerik = PrefabUtility.LoadPrefabContents(prefabYolu);
        bool degisti = false;
        List<string> prefabKelime = Kelimeler(prefabAdi);
        foreach (Renderer r in icerik.GetComponentsInChildren<Renderer>(true))
        {
            if (r is ParticleSystemRenderer || r.GetComponent<TMPro.TMP_Text>() != null) continue;
            Material[] ms = r.sharedMaterials;
            bool burada = false;
            for (int i = 0; i < ms.Length; i++)
            {
                if (!Bozuk(ms[i])) continue;
                ms[i] = EnUygun(malzemeler, prefabKelime, Kelimeler(Yol(icerik.transform, r.transform)));
                burada = true;
            }
            if (burada) { r.sharedMaterials = ms; degisti = true; }
        }
        if (degisti) PrefabUtility.SaveAsPrefabAsset(icerik, prefabYolu);
        PrefabUtility.UnloadPrefabContents(icerik);
        return degisti;
    }
 
    private static Material EnUygun(List<Material> malzemeler, List<string> prefabKelime, List<string> parcaKelime)
    {
        var aranan = new List<string>(parcaKelime);
        foreach (string k in parcaKelime)
            if (Esler.TryGetValue(k, out string[] es)) aranan.AddRange(es);
 
        Material enIyi = null;
        int enIyiPuan = -1;
        foreach (Material m in malzemeler)
        {
            string ad = string.Concat(Kelimeler(m.name));
            int puan = 0;
            foreach (string k in aranan) if (k.Length >= 2 && ad.Contains(k)) puan += 3;
            foreach (string k in prefabKelime) if (k.Length >= 3 && ad.Contains(k)) puan += 2;
            if (puan > enIyiPuan) { enIyiPuan = puan; enIyi = m; }
        }
        if (enIyiPuan <= 0)
        {
            // Hiç benzerlik yoksa: parçaya göre sabit ama farklı bir malzeme (her şey aynı renk olmasın)
            int h = 0;
            foreach (char c in string.Concat(prefabKelime) + string.Concat(parcaKelime)) h = h * 31 + c;
            enIyi = malzemeler[Mathf.Abs(h) % malzemeler.Count];
        }
        return enIyi;
    }
 
    /// <summary>Malzemesi boş ya da shader'ı bozuk renderer var mı?</summary>
    private static bool KopukMu(GameObject g)
    {
        foreach (Renderer r in g.GetComponentsInChildren<Renderer>(true))
        {
            if (r is ParticleSystemRenderer || r.GetComponent<TMPro.TMP_Text>() != null) continue;
            foreach (Material m in r.sharedMaterials)
                if (Bozuk(m)) return true;
        }
        return false;
    }
 
    private static bool Bozuk(Material m) =>
        m == null || m.shader == null || m.shader.name == "Hidden/InternalErrorShader" || !m.shader.isSupported;
 
    private static bool Saglam(GameObject g)
    {
        bool rendererVar = false;
        foreach (Renderer r in g.GetComponentsInChildren<Renderer>(true))
        {
            if (r is ParticleSystemRenderer || r.GetComponent<TMPro.TMP_Text>() != null) continue;
            rendererVar = true;
            foreach (Material m in r.sharedMaterials) if (Bozuk(m)) return false;
        }
        return rendererVar;
    }
 
    /// <summary>Sahnede bu prefabın sağlam bir kopyası: önce prefabdan gelenler, sonra adı aynı olanlar.</summary>
    private static GameObject SaglamKopyaBul(GameObject prefab, List<GameObject> objeler)
    {
        foreach (GameObject g in objeler)
            if (PrefabUtility.GetCorrespondingObjectFromSource(g) == prefab && PrefabUtility.IsAnyPrefabInstanceRoot(g) && Saglam(g))
                return g;
 
        string ad = prefab.name.ToLowerInvariant();
        GameObject yedek = null;
        foreach (GameObject g in objeler)
        {
            string n = g.name.Replace("(Clone)", "").Trim().ToLowerInvariant();
            bool uyuyor = n == ad || n.StartsWith(ad + " ") || n.StartsWith(ad + "_") || n.StartsWith(ad + "(");
            if (!uyuyor || !Saglam(g)) continue;
            if (AyniYapi(prefab, g)) return g;
            if (yedek == null) yedek = g; // yapı biraz farklı olsa da kullanılabilir
        }
        return yedek;
    }
 
    private static bool AyniYapi(GameObject a, GameObject b) =>
        a.GetComponentsInChildren<Renderer>(true).Length == b.GetComponentsInChildren<Renderer>(true).Length;
 
    /// <summary>Prefabdaki renderer'ın sahnedeki eşi: aynı yol (çocuk adları), bulunamazsa aynı sıradaki.</summary>
    private static Renderer EsRenderer(Transform prefabKok, Renderer r, Transform sahneKok)
    {
        string yol = Yol(prefabKok, r.transform);
        Transform es = yol.Length == 0 ? sahneKok : sahneKok.Find(yol);
        if (es != null && es.TryGetComponent(out Renderer er)) return er;
 
        Renderer[] p = prefabKok.GetComponentsInChildren<Renderer>(true);
        Renderer[] s = sahneKok.GetComponentsInChildren<Renderer>(true);
        int i = System.Array.IndexOf(p, r);
        if (s.Length == 0 || i < 0) return null;
        return s[Mathf.Min(i, s.Length - 1)];
    }
 
    private static string Yol(Transform kok, Transform t)
    {
        var parcalar = new List<string>();
        for (Transform x = t; x != null && x != kok; x = x.parent) parcalar.Insert(0, x.name);
        return string.Join("/", parcalar);
    }
 
    /// <summary>Sahnenin içine gömülü (dosyası olmayan) malzemeyi Assets/Materials/Onarilan içine kaydeder.</summary>
    private static Material DosyayaKaydet(Material m, Dictionary<Material, Material> kaydedilen)
    {
        if (m == null || AssetDatabase.Contains(m)) return m;
        if (kaydedilen.TryGetValue(m, out Material k)) return k;
 
        if (!AssetDatabase.IsValidFolder(MalzemeKlasoru))
            AssetDatabase.CreateFolder("Assets/Materials", "Onarilan");
        string ad = string.IsNullOrEmpty(m.name) ? "Malzeme" : m.name;
        foreach (char c in Path.GetInvalidFileNameChars()) ad = ad.Replace(c, '_');
        string yol = AssetDatabase.GenerateUniqueAssetPath(MalzemeKlasoru + "/" + ad + ".mat");
        Material kopya = new Material(m);
        AssetDatabase.CreateAsset(kopya, yol);
        kaydedilen[m] = kopya;
        return kopya;
    }
}
 