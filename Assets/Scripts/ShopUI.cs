using System.Collections.Generic;
using Data;
using UnityEngine;
using UnityEngine.UI;

public class ShopUI : MonoBehaviour
{
    [System.Serializable] 
    public struct ContentSetUp
    {
        public Content content;
        public ContentData data;
    }
    
    [SerializeField] private List<ContentSetUp> contentSetUps;
    [SerializeField] private Button exitButton;
    private Player _interactor;
    
    private void Awake()
    {
        ToggleShopVisible(false);

        if (contentSetUps.Count <= 0) return;
        foreach (ContentSetUp? contentSetUp in contentSetUps)
        {
            if (contentSetUp == null) continue;
            
            var content = contentSetUp.Value.content;
            var data = contentSetUp.Value.data;
            
            content.SetData(data);
        }
    }

    private void OnEnable()
    {
        exitButton.onClick.AddListener(OnExitButtonClicked);
    }

    private void OnDisable()
    {
        exitButton.onClick.RemoveAllListeners();
    }

    private void OnExitButtonClicked()
    {
        ToggleShopVisible(false);
        _interactor?.SetShouldStop(true);
    }
    
    public void ToggleShopVisible(bool visible)
    {
        gameObject.SetActive(visible);
    }

    public void SetInteractor(Player interactor) => _interactor = interactor;
}