using UnityEngine;

/// <summary>
/// Kamerayı karakterin arkasından ve biraz yukarısından takip ettirir.
/// Main Camera objesine eklenir.
/// </summary>
public class KameraTakip : MonoBehaviour
{
    [Tooltip("Takip edilecek karakter (Player).")]
    [SerializeField] private Transform hedef;

    [Tooltip("Kameranın karaktere göre konumu: yukarı (Y) ve geri (Z).")]
    [SerializeField] private Vector3 uzaklik = new Vector3(0f, 4f, -7f);

    [Tooltip("Yana takip yumuşaklığı. Büyük değer = daha hızlı takip.")]
    [SerializeField] private float yanaTakipHizi = 8f;

    private void LateUpdate()
    {
        if (hedef == null) return;

        Vector3 hedefKonum = hedef.position + uzaklik;

        // İleri (Z) hep sabit takip edilir; yana (X) yumuşakça kayar.
        // Yükseklik (Y) sabit kalır, böylece zıplarken kamera sallanmaz.
        float yumusakX = Mathf.Lerp(transform.position.x, hedefKonum.x, yanaTakipHizi * Time.deltaTime);
        transform.position = new Vector3(yumusakX, uzaklik.y, hedefKonum.z);
    }
}
