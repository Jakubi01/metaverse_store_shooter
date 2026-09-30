using UnityEngine;

public class Player : MonoBehaviour
{
    public GameObject charObj;
    public GameObject charObj2;
    
    private void Start()
    {
        switch (Data.selectNumber)
        {
            case 1:
                charObj.SetActive(true);
                charObj2.SetActive(false);
                break;
            case 2:
                charObj.SetActive(false);
                charObj2.SetActive(true);
                break;
        }
    }
}
