using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(BoxCollider))]
public class Portal : MonoBehaviour
{
    [SerializeField] private SceneManagerExtension.SceneIndex worldType;

    private void Awake()
    {
        var col = GetComponent<BoxCollider>();
        col.isTrigger = true;
        col.center = new Vector3(0f, 1f, 0f);
        col.size = new Vector3(5f, 2f, 2f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        
        SceneManagerExtension.SceneChange(worldType);
    }
}
