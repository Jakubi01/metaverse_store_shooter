using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(BoxCollider))]
public class Portal : MonoBehaviour
{
    [SerializeField] private SceneManagerExtensions.SceneIndex worldType;
    [SerializeField] private TMP_Text description;

    private Transform _camTransform;

    private void Awake()
    {
        var col = GetComponent<BoxCollider>();
        col.isTrigger = true;
        col.center = new Vector3(0f, 1f, 0f);
        col.size = new Vector3(5f, 2f, 2f);

        var text = worldType.ToString();
        const string target = "Scene";
        description.text = text.Replace(target, string.Empty);
    }

    private void Start()
    {
        _camTransform = Camera.main?.transform;
    }

    private void LateUpdate()
    {
        if (!_camTransform) return;

        var dir = transform.position - _camTransform.position;
        dir.y = 0;
        transform.rotation = Quaternion.LookRotation(dir);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        
        SceneManagerExtensions.SceneChange(worldType);
    }
}
