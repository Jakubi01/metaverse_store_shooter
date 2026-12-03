using TMPro;
using UnityEngine;
using UnityEngine.UI;

// [CreateAssetMenu(fileName = "Data", menuName = "Content/Data", order = 1)]
namespace Data
{
    public abstract class ContentData : ScriptableObject
    {
        [SerializeField] private Sprite image;
        [SerializeField] private string description;
        [SerializeField] private int price;
    
        public Sprite Sprite => image;
        public string Description => description;
        public int Price => price;
    }
}