using UnityEngine;

/// <summary>Basit animasyon: objeyi kendi ekseni etrafında döndürür (kıvırma silindirleri gibi).</summary>
public class Donme : MonoBehaviour
{
    [SerializeField] private Vector3 eksen = Vector3.right;
    [SerializeField] private float hiz = 360f;

    public void Ayarla(Vector3 yeniEksen, float yeniHiz) { eksen = yeniEksen; hiz = yeniHiz; }

    private void Update()
    {
        transform.Rotate(eksen, hiz * Time.deltaTime, Space.Self);
    }
}
