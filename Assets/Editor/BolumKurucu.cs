using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEditor;
using UnityEngine;
 
/// <summary>
/// SADECE EDİTÖR ARACI (oyunun içinde çalışmaz).
/// Bölüm yerleşimini aşağıdaki tablodan okuyup prefab'ları sahneye tek tıkla dizer.
/// Menü: Caydirma > Bolum 1 Yerlesimini Kur
///
/// Tabloyu değiştirip menüye tekrar basınca eski yerleşim silinir, yenisi kurulur.
/// Yanlışlık olursa Ctrl+Z ile geri alınır.
/// Bu dosya Assets/Editor klasöründe durmalı.
/// </summary>
public static class BolumKurucu
{
    private const string PrefabKlasoru = "Assets/Prefabs/";
 
    // Şeritlerin X konumları: sol, orta, sağ.
    private static readonly float[] SeritX = { -2f, 0f, 2f };
 
    // Tablodaki ad → hangi prefab ve hangi yükseklikte (Y) duracağı.
    private static readonly Dictionary<string, (string prefab, float y)> Turler =
        new Dictionary<string, (string prefab, float y)>
        {
            { "CayObegi",  ("CayObegi", 1.5f) },
            { "Cakil",     ("Cakil",    0.3f) },
            { "Kok",       ("Kok",      0.2f) },
            { "Makas",     ("Makas",    2.0f) },
            { "Kus",       ("Kus",      2.3f) },
            { "Damla",     ("Damla",    1.0f) },
            { "DamlaHava", ("Damla",    2.3f) }, // zıplayınca alınan damla
            { "DamlaAlt",  ("Damla",    0.5f) }, // makas/kuş altında: eğilince alınan damla
        };
 
    // ------------------------------------------------------------------
    // BÖLÜM 1: ÇAY TARLASI
    // Her satır: Z   Sol   Orta   Sağ     ("-" = boş)
    // ------------------------------------------------------------------
    private const string Bolum1 = @"
// Yolda 24 damla var, en fazla 20'si toplanabilir. Damla türleri:
//  - Tek damla: yolun ortasında, düz git al.
//  - Kaç ve al: senin şeridinde engel var, damla yan şeritte. Kaçarken alırsın.
//  - Seçim: iki (ya da üç) şeritte damla var, sadece birini alabilirsin.
//  - Havada (DamlaHava): engelin üstünde, zıplayarak alınır. Bazen yerdeki damlayla seçim.
//  - Altta (DamlaAlt): sadece 2 tane, makasın altında, eğilerek alınır.
// Yıldız (BolumYoneticisi): 0-10 → 1, 11-17 → 2, 18-20 → 3.
 
// --- A: Tanışma (her hareket tek tek) ---
25   -          Damla      -
32   -          -          Damla
39   -          Damla      -
60   -          CayObegi   Damla
95   Cakil      Cakil      Cakil
95   -          DamlaHava  -
125  Makas      Makas      Makas
125  -          DamlaAlt   -
 
// --- B: Karışım ---
150  CayObegi   Damla      CayObegi
165  -          Kok        -
165  -          DamlaHava  -
180  Kus        Kus        Damla
200  -          CayObegi   Damla
215  CayObegi   Damla      Cakil
235  Makas      Makas      Makas
250  Kok        Damla      Kok
250  DamlaHava  -          -
 
// --- C: Son koşu ---
270  Damla      CayObegi   Damla
285  Kus        Damla      Kus
298  Damla      Cakil      -
298  -          DamlaHava  -
312  CayObegi   CayObegi   Damla
325  Makas      Makas      Makas
325  DamlaAlt   -          -
340  Damla      CayObegi   Damla
355  Kok        Damla      Kok
370  -          Damla      -
";
 
    [MenuItem("Caydirma/Bolum 1 Yerlesimini Kur")]
    private static void Bolum1Kur() => Kur(Bolum1);
 
    /// <summary>Tabloyu satır satır okuyup prefab'ları yerleştirir.</summary>
    private static void Kur(string yerlesim)
    {
        Transform engeller = GrupBul("Engeller");
        Transform damlalar = GrupBul("Damlalar");
        Temizle(engeller);
        Temizle(damlalar);
 
        int engelSayisi = 0, damlaSayisi = 0;
 
        foreach (string hamSatir in yerlesim.Split('\n'))
        {
            string satir = hamSatir.Trim();
            if (satir.Length == 0 || satir.StartsWith("//")) continue;
 
            string[] parca = satir.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
            if (parca.Length != 4)
            {
                Debug.LogWarning("BolumKurucu: 4 sütun olmalı (Z Sol Orta Sağ): " + satir);
                continue;
            }
 
            float z = float.Parse(parca[0], CultureInfo.InvariantCulture);
 
            for (int serit = 0; serit < 3; serit++)
            {
                string tur = parca[serit + 1];
                if (tur == "-") continue;
 
                if (!Turler.TryGetValue(tur, out var bilgi))
                {
                    Debug.LogWarning("BolumKurucu: bilinmeyen ad '" + tur + "' (satır: " + satir + ")");
                    continue;
                }
 
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabKlasoru + bilgi.prefab + ".prefab");
                if (prefab == null)
                {
                    Debug.LogError("BolumKurucu: prefab bulunamadı: " + PrefabKlasoru + bilgi.prefab + ".prefab");
                    return;
                }
 
                bool damlaMi = bilgi.prefab == "Damla";
                var obje = (GameObject)PrefabUtility.InstantiatePrefab(prefab, damlaMi ? damlalar : engeller);
                obje.transform.position = new Vector3(SeritX[serit], bilgi.y, z);
                obje.name = tur + "_Z" + z;
                Undo.RegisterCreatedObjectUndo(obje, "Bolum yerlesimi");
 
                if (damlaMi) damlaSayisi++; else engelSayisi++;
            }
        }
 
        Debug.Log($"BolumKurucu: {engelSayisi} engel ve {damlaSayisi} damla yerleştirildi.");
    }
 
    /// <summary>Sahnede bu adda bir grup objesi yoksa oluşturur.</summary>
    private static Transform GrupBul(string ad)
    {
        GameObject grup = GameObject.Find(ad);
        if (grup == null)
        {
            grup = new GameObject(ad);
            Undo.RegisterCreatedObjectUndo(grup, "Bolum yerlesimi");
        }
        return grup.transform;
    }
 
    /// <summary>Grubun içindeki eski objeleri siler.</summary>
    private static void Temizle(Transform grup)
    {
        for (int i = grup.childCount - 1; i >= 0; i--)
            Undo.DestroyObjectImmediate(grup.GetChild(i).gameObject);
    }
    public static void KahvehaneSusle(params object[] _)
{
}
}