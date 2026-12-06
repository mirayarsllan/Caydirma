using UnityEngine;

public class YuvarlananZeytin : MonoBehaviour
{
    [SerializeField] private Transform gorunum;
    [SerializeField] private int seritDegistir = 0; // -1 sol, 0 sabit, 1 sag
    [SerializeField] private float donmeHizi = 360f;
    [SerializeField] private float seritGenisligi = 2f;

    private bool seritDegisti;

    private void Update()
    {
        if (gorunum != null)
            gorunum.Rotate(donmeHizi * Time.deltaTime, 0f, 0f, Space.Self);

        if (!seritDegisti && seritDegistir != 0 && transform.position.z < 35f)
        {
            seritDegisti = true;
            transform.position += new Vector3(seritDegistir * seritGenisligi, 0f, 0f);
        }
    }
}