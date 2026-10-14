using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class Shop : MonoBehaviour
{
    [SerializeField] private ShopUI shopUI;
    private ShopUI _shopUI;

    private void Awake()
    {
        var col = GetComponent<BoxCollider>();
        col.isTrigger = true;
        col.center = new Vector3(0f, 1f, 0f);
        
        _shopUI = shopUI;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        var player = other.gameObject.GetComponentInParent<Player>();
        if (!player) return;
        
        _shopUI?.ToggleShopVisible(true);
        _shopUI?.SetInteractor(player);
        player.SetShouldStop(false);
    }
}