using UnityEngine;

/// <summary>
/// Uzak manzarayı (dağlar, tepeler, bulutlar) kamerayla birlikte ileri taşır.
/// Böylece koşarken dağlar hep aynı uzaklıkta kalır, tıpkı konsept resimdeki gibi.
/// </summary>
public class ArkaPlanTakip : MonoBehaviour
{
    [SerializeField] private Transform hedef; // Boş bırakılırsa Main Camera kullanılır.

    private void LateUpdate()
    {
        if (hedef == null && Camera.main != null) hedef = Camera.main.transform;
        if (hedef == null) return;

        Vector3 konum = transform.position;
        konum.z = hedef.position.z;
        transform.position = konum;
    }
}
