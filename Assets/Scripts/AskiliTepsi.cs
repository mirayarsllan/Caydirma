using UnityEngine;

/// <summary>
/// Bölüm 6: çaycı çırağının askılı tepsisi. Yolun üstünde sarkaç gibi sağa sola sallanır.
/// Kök = askının tutulduğu yer; tepsi aşağıda. Altından kayarak geçilir.
/// </summary>
public class AskiliTepsi : MonoBehaviour
{
    [SerializeField] private float aci = 28f;      // en fazla kaç derece sallanır
    [SerializeField] private float periyot = 1.6f; // bir gidip gelme kaç saniye
    private float kayma;

    private void Start() => kayma = (transform.position.z * 0.37f) % periyot; // tepsiler aynı anda sallanmasın

    private void Update()
    {
        float a = Mathf.Sin((Time.time + kayma) * Mathf.PI * 2f / periyot) * aci;
        transform.localRotation = Quaternion.Euler(0f, 0f, a);
    }
}
