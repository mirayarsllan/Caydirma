using UnityEngine;
 
/// <summary>
/// Final bardağının koşma animasyonu: kollar ve bacaklar karşılıklı sallanır, çayın üstünden buhar yükselir.
/// Player > Gorsel > Bardak objesine eklenir (FinalKurucu otomatik ekler).
/// </summary>
public class BardakAnimasyonu : MonoBehaviour
{
    [SerializeField] private Transform solKol, sagKol, solBacak, sagBacak;
    [SerializeField] private Transform[] buharlar;
    [SerializeField] private float adimHizi = 14f;
    [SerializeField] private float kolAcisi = 45f;
    [SerializeField] private float bacakAcisi = 40f;
    [SerializeField] private float buharYuksekligi = 0.9f;
    [Tooltip("Kapalıysa bardak koşmaz, yerinde durur (Son sahnesi).")]
    [SerializeField] private bool kosuyor = true;
 
    private Vector3[] buharBaslangic;
 
    /// <summary>Koşmayı açar/kapatır (Son sahnesinde bardak durur).</summary>
    public void KosmaAyarla(bool acik) => kosuyor = acik;
 
    private void Start()
    {
        if (buharlar == null) buharlar = new Transform[0];
        buharBaslangic = new Vector3[buharlar.Length];
        for (int i = 0; i < buharlar.Length; i++)
            buharBaslangic[i] = buharlar[i].localPosition;
    }
 
    private void Update()
    {
        bool bitti = !kosuyor || BolumYoneticisi.Ornek != null && BolumYoneticisi.Ornek.BolumBitti;
        float s = bitti ? 0f : Mathf.Sin(Time.time * adimHizi);
 
        // Sol kol ile sağ bacak birlikte, sağ kol ile sol bacak birlikte sallanır (gerçek koşu gibi).
        if (solKol != null) solKol.localRotation = Quaternion.Euler(s * kolAcisi, 0f, 0f);
        if (sagKol != null) sagKol.localRotation = Quaternion.Euler(-s * kolAcisi, 0f, 0f);
        if (solBacak != null) solBacak.localRotation = Quaternion.Euler(-s * bacakAcisi, 0f, 0f);
        if (sagBacak != null) sagBacak.localRotation = Quaternion.Euler(s * bacakAcisi, 0f, 0f);
 
        // Buhar: yükselir, büyür, sonra başa döner.
        for (int i = 0; i < buharlar.Length; i++)
        {
            float t = Mathf.Repeat(Time.time * 0.6f + i / (float)buharlar.Length, 1f);
            buharlar[i].localPosition = buharBaslangic[i] + new Vector3(Mathf.Sin(t * 6f + i) * 0.08f, t * buharYuksekligi, 0f);
            buharlar[i].localScale = Vector3.one * Mathf.Lerp(0.12f, 0.3f, t) * (1f - t * 0.6f);
        }
    }
}
 