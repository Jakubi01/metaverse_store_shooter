using System;
using Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Content : MonoBehaviour
{
    [SerializeField] private Image image;
    [SerializeField] private TMP_Text description;
    [SerializeField] private TMP_Text price;
    [SerializeField] private Button button;

    private int _price;
    private Action _onInsufficientCash; // 잔액 부족 시 실행할 콜백

    private void OnEnable()
    {
        button.onClick.AddListener(OnButtonClick);
    }

    private void OnDisable()
    {
        button.onClick.RemoveListener(OnButtonClick);
    }

    public void SetData(ContentData data, Action onInsufficientCash)
    {
        image.sprite = data.Sprite;
        description.text = data.Description;
        _price = data.Price;
        price.text = _price.ToString();
        _onInsufficientCash = onInsufficientCash;
    }

    private void OnButtonClick()
    {
        if (GameManager.Instance == null) return;
        
        if (GameManager.Instance.Cash < _price) 
        {
            _onInsufficientCash?.Invoke();
            return;
        }
        
        GameManager.Instance.CashChanged(-_price);
    }
}