using Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Content : MonoBehaviour
{
    [SerializeField] private Image image;
    [SerializeField] private TMP_Text description;
    [SerializeField] private Button button;
    
    public void SetData(ContentData data)
    {
        image.sprite = data.Sprite;
        description.text = data.Description;
        button.onClick.AddListener(data.OnButtonClick);
    }
}