using UnityEngine;

/// <summary>
/// Bölüm 4: bal lekesi (zemin etkisi). Üstünden geçerken bardak yavaşlar (HizCarpani).
/// Zıplayarak (havadayken) üstünden geçilirse yavaşlatmaz.
/// </summary>
public class BalLekesi : MonoBehaviour
{
    [SerializeField] private float yavaslatma = 0.6f;
    [SerializeField] private float uzunluk = 5f;     // Z boyunca
    [SerializeField] private float genislik = 1.8f;  // X boyunca

    private static BalLekesi aktif;
    private PlayerController oyuncu;

    private void Start() => oyuncu = FindFirstObjectByType<PlayerController>();

    private void Update()
    {
        if (oyuncu == null) return;
        Vector3 p = oyuncu.transform.position;
        Vector3 m = transform.position;
        bool yerde = p.y < m.y + 1.2f; // karakterin merkezi; zıplarken yükselir
        bool ustunde = yerde && Mathf.Abs(p.x - m.x) < genislik / 2f && Mathf.Abs(p.z - m.z) < uzunluk / 2f;

        if (ustunde && aktif != this) { aktif = this; oyuncu.HizCarpani = yavaslatma; }
        else if (!ustunde && aktif == this) { aktif = null; oyuncu.HizCarpani = 1f; }
    }
}
