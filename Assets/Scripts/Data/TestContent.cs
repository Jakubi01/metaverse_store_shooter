using UnityEngine;

namespace Data
{
    [CreateAssetMenu(fileName = "TestData", menuName = "Content/Data", order = 1)]
    public class TestContent : ContentData
    {
        public override void OnButtonClick()
        {
            Debug.Log("test button clicked");
        }
    }
}