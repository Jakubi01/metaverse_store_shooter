using UnityEngine;
using UnityEngine.UI;

public class ShopUI : MonoBehaviour
{
    [SerializeField] private Button exitButton; 
    
    private void Awake()
    {
        exitButton.onClick.AddListener(OnExitButtonClicked);
        
        ToggleShopVisible(false);
    }

    private void OnDisable()
    {
        exitButton.onClick.RemoveAllListeners();
    }

    private void OnExitButtonClicked()
    {
        ToggleShopVisible(false);
    }
    
    public void ToggleShopVisible(bool visible)
    {
        gameObject.SetActive(visible);
    }
}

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
        col.size = new Vector3(4f, 2f, 4f);
        
        _shopUI = shopUI;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        _shopUI?.ToggleShopVisible(true);
    }
}