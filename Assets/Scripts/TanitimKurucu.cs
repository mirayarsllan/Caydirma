using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Menü: Caydirma > Bolum Tanitimini Kur   (bir bölüm sahnesi açıkken)
/// BolumYoneticisi objesine BolumTanitimi ekler ve bölümün ödül/engel listesini doldurur.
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
        { "level3", ("Islak zemine dikkat: sarı tabelalı fayans hızlandırır! İndirim tabelaları ve uzanan kolun altından kay.", new[]
            {
                new Oge("Fiyat Etiketi", "Bolum3/Etiket", TanitimTuru.Topla),
                new Oge("Alışveriş Arabası", "Bolum3/Araba", TanitimTuru.Zipla),
                new Oge("Konserve Kulesi", "Bolum3/Konserve", TanitimTuru.Zipla),
                new Oge("Dökülen Bal", "Bolum3/Bal", TanitimTuru.Zipla),
                new Oge("İndirim Tabelası", "Bolum3/Tabela", TanitimTuru.Kay),
                new Oge("Raf Görevlisi Kolu", "Bolum3/GorevliKolu", TanitimTuru.Kay),
                new Oge("Ürün Kolisi", "Bolum3/Koli", TanitimTuru.SeritDegistir),
                new Oge("Müşteri", "Bolum3/Musteri", TanitimTuru.SeritDegistir),
                new Oge("Islak Zemin", "Bolum3/IslakZemin", TanitimTuru.Dikkat),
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
        { "level7", ("Kedi peşinde! Yanıp sönen şeritten hemen çık, pati geliyor. Yavaşlarsan kedi yaklaşır.", new[]
            {
                new Oge("Simit", "Final/Simit", TanitimTuru.Topla),
                new Oge("Sandalye", "Final/Sandalye", TanitimTuru.Zipla),
                new Oge("Saksı", "Final/Saksi", TanitimTuru.Zipla),
                new Oge("Işık Zinciri", "Final/IsikZinciri", TanitimTuru.Kay),
                new Oge("Semaverli Masa", "Final/Masa", TanitimTuru.SeritDegistir),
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
            Debug.Log("TanitimKurucu: " + sahne + " için hazır liste yok. BolumTanitimi eklendi, listeyi Inspector'dan doldur.");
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