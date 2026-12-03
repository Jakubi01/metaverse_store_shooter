using TMPro;
using UnityEngine;

public class Cash : MonoBehaviour
{
    [SerializeField] private TMP_Text cashText;

    private void Awake()
    {
        var gameManager = GameManager.Instance;
        if (!gameManager) return;
        
        cashText.text = gameManager.Cash.ToString();
        gameManager.cashChangedAction += value => cashText.text = value.ToString();
    }
}