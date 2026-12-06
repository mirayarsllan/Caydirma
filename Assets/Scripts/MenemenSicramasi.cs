using UnityEngine;

public class MenemenSicramasi : MonoBehaviour
{
    [SerializeField] private Collider sicramaAlani;
    [SerializeField] private Transform damlalar;
    [SerializeField] private Transform kabarcik;
    [SerializeField] private float baslangicKaymasi = 0f;
    [SerializeField] private float periyot = 3f;
    [SerializeField] private float sicramaSuresi = 1f;

    private void Update()
    {
        float faz = (Time.time + baslangicKaymasi) % periyot;
        bool sicriyor = faz < sicramaSuresi;

        if (sicramaAlani != null) sicramaAlani.enabled = sicriyor;
        if (damlalar != null) damlalar.gameObject.SetActive(sicriyor);
        if (kabarcik != null)
        {
            float s = 1f + Mathf.Sin(Time.time * 8f) * 0.04f;
            kabarcik.localScale = new Vector3(s, 1f, s);
        }
    }
}