
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class MarketEngelEtkisi : MonoBehaviour
{
    private void Awake()
    {
        gameObject.tag = "Engel";
    }
}
