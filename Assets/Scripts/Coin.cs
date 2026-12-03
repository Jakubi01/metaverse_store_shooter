using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] private int value;

    private void Awake()
    {
        if (!TryGetComponent(out SphereCollider sc))
        {
            sc = gameObject.AddComponent<SphereCollider>();
        }

        if (TryGetComponent(out MeshFilter meshFilter) && meshFilter.sharedMesh != null)
        {
            sc.center = meshFilter.sharedMesh.bounds.center;
            sc.radius = meshFilter.sharedMesh.bounds.extents.magnitude;
        }

        sc.isTrigger = true;
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        
        GameManager.Instance.CashChanged(value);
        Destroy(gameObject);
    }
}