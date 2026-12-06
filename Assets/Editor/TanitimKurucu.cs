using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
 
/// <summary>
/// Menü: Caydirma > Bolum Tanitimini Kur   (bir bölüm sahnesi açıkken)
/// BolumYoneticisi objesine BolumTanitimi ekler ve bölümün ödül/engel listesini doldurur.
/// level1, level2 ve level7 hazır. Diğer bölümlerde bileşeni boş ekler: listeyi Inspector'dan
/// doldur (Ad, Model = prefab, Tur = Topla / Zipla / Kay / SeritDegistir / Dikkat).
/// </summary>
public static class TanitimKurucu
{
    private struct Oge
    {
        public string ad, prefab;
        public TanitimTuru tur;
        public Oge(string ad, string prefab, TanitimTuru tur) { this.ad = ad; this.prefab = prefab; this.tur = tur; }
    }
 
    private static readonly Dictionary<string, (string yenilik, Oge[] ogeler)> Bolumler = new Dictionary<string, (string, Oge[])>
    {
        { "level1", ("Su damlası topla: 6 damlada tohumun filizlenip yaprağa dönüşür!", new[]
            {
                new Oge("Su Damlası", "Damla", TanitimTuru.Topla),
                new Oge("Çakıl", "Cakil", TanitimTuru.Zipla),
                new Oge("Kök", "Kok", TanitimTuru.Zipla),
                new Oge("Bahçe Makası", "Makas", TanitimTuru.Kay),
                new Oge("Kuş", "Kus", TanitimTuru.Kay),
                new Oge("Çay Öbeği", "CayObegi", TanitimTuru.SeritDegistir),
            }) },
        { "level2", ("Bantlara dikkat: H hızlandırır, Y yavaşlatır. Yaprağın koştukça kurur!", new[]
            {
                new Oge("Aroma", "Bolum2/Aroma", TanitimTuru.Topla),
                new Oge("Silindir", "Bolum2/Silindir", TanitimTuru.Zipla),
                new Oge("Kasa", "Bolum2/Kasa", TanitimTuru.Zipla),
                new Oge("Kanca", "Bolum2/Kanca", TanitimTuru.Kay),
                new Oge("Kasa Yığını", "Bolum2/KasaYigini", TanitimTuru.SeritDegistir),
            }) },
        { "level4", ("Uzanan ellere dikkat: önce gölgesi yanıp söner! Bal lekesi yavaşlatır, menemen tavası sıçrar.", new[]
            {
                new Oge("Küp Şeker", "Bolum4/Seker", TanitimTuru.Topla),
                new Oge("Tuzluk", "Bolum4/Tuzluk", TanitimTuru.Zipla),
                new Oge("Zeytin", "Bolum4/Zeytin", TanitimTuru.Zipla),
                new Oge("Köprü Kaşık", "Bolum4/Kasik", TanitimTuru.Kay),
                new Oge("Uzanan El", "Bolum4/El", TanitimTuru.Kay),
                new Oge("Çaydanlık", "Bolum4/Caydanlik", TanitimTuru.SeritDegistir),
                new Oge("Bal Lekesi", "Bolum4/Bal", TanitimTuru.Dikkat),
                new Oge("Menemen", "Bolum4/Menemen", TanitimTuru.Dikkat),
            }) },
        { "level5", ("Kahkaha sarsıntısı! \"Ha-ha-ha!\" balonunu görünce hemen zıpla: sarsıntıda yerde olan bardak devrilir.", new[]
            {
                new Oge("Çeyrek Altın", "Bolum5/Altin", TanitimTuru.Topla),
                new Oge("Sarma Tabağı", "Bolum5/Sarma", TanitimTuru.Zipla),
                new Oge("Börek Tepsisi (2 şerit)", "Bolum5/Borek", TanitimTuru.Zipla),
                new Oge("Poğaça Sepeti", "Bolum5/Pogaca", TanitimTuru.Zipla),
                new Oge("Sarmaya Uzanan Çatal", "Bolum5/Catal", TanitimTuru.Kay),
                new Oge("Kek", "Bolum5/Kek", TanitimTuru.SeritDegistir),
            }) },
        { "level6", ("Zıplayan zarlar! Zar seke seke gelir, bazısı şerit değiştirir: sekişine bak, zıpla ya da yana kaç. Kahve telvesi yavaşlatır.", new[]
            {
                new Oge("Çay Fişi", "Bolum6/Fis", TanitimTuru.Topla),
                new Oge("Zıplayan Zar", "Bolum6/Zar", TanitimTuru.Zipla),
                new Oge("Tavla Kutusu", "Bolum6/Kutu", TanitimTuru.Zipla),
                new Oge("Askılı Tepsi", "Bolum6/Tepsi", TanitimTuru.Kay),
                new Oge("Okeyci", "Bolum6/Okeyci", TanitimTuru.Kay),
                new Oge("Okey Taşları", "Bolum6/TasYigini", TanitimTuru.SeritDegistir),
            }) },
        { "level7", ("Kedi peşinde! Yanıp sönen şeritten çık, pati geliyor. Gölge görürsen martı dalıyor. Çaya basarsan yavaşlarsın, kedi yaklaşır.", new[]
            {
                new Oge("Simit", "Final/Simit", TanitimTuru.Topla),
                new Oge("Dalan Martı", "Final/Marti", TanitimTuru.Kay),
                new Oge("Saksı", "Final/Saksi", TanitimTuru.Zipla),
                new Oge("Dökülmüş Çay", "Final/CayLekesi", TanitimTuru.Dikkat),
                new Oge("Sandalye", "Final/Sandalye", TanitimTuru.Zipla),
                new Oge("Işık Zinciri", "Final/IsikZinciri", TanitimTuru.Kay),
            }) },
    };
 
    [MenuItem("Caydirma/Bolum Tanitimini Kur")]
    private static void Kur()
    {
        BolumYoneticisi by = Object.FindFirstObjectByType<BolumYoneticisi>();
        if (by == null)
        {
            EditorUtility.DisplayDialog("Bolum Tanitimi", "Bu sahnede BolumYoneticisi yok. Bir bölüm sahnesi aç (level1, level2...).", "Tamam");
            return;
        }
 
        BolumTanitimi bt = by.GetComponent<BolumTanitimi>();
        if (bt == null) bt = Undo.AddComponent<BolumTanitimi>(by.gameObject);
 
        string sahne = EditorSceneManager.GetActiveScene().name;
        if (!Bolumler.TryGetValue(sahne, out var bilgi))
        {
            // Başka bölümden kopyalanan eski liste yanlış kart göstermesin: temizle.
            SerializedObject bos = new SerializedObject(bt);
            bos.FindProperty("yenilik").stringValue = "";
            bos.FindProperty("ogeler").arraySize = 0;
            bos.ApplyModifiedProperties();
            Debug.LogWarning("TanitimKurucu: " + sahne + " için hazır liste yok. Eski liste temizlendi; listeyi Inspector'dan doldur.");
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            return;
        }
 
        SerializedObject so = new SerializedObject(bt);
        so.FindProperty("yenilik").stringValue = bilgi.yenilik;
        SerializedProperty liste = so.FindProperty("ogeler");
        liste.arraySize = bilgi.ogeler.Length;
        for (int i = 0; i < bilgi.ogeler.Length; i++)
        {
            Oge o = bilgi.ogeler[i];
            string yol = "Assets/Prefabs/" + o.prefab + ".prefab";
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(yol);
            if (prefab == null) Debug.LogWarning("TanitimKurucu: prefab bulunamadı: " + yol);
            SerializedProperty e = liste.GetArrayElementAtIndex(i);
            e.FindPropertyRelative("ad").stringValue = o.ad;
            e.FindPropertyRelative("model").objectReferenceValue = prefab;
            e.FindPropertyRelative("tur").enumValueIndex = (int)o.tur;
        }
        so.ApplyModifiedProperties();
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("TanitimKurucu: " + sahne + " tanıtım kartı hazır (" + bilgi.ogeler.Length + " öğe).");
    }
}
 