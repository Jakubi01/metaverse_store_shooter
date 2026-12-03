using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
        
    public int Cash { get; private set; }
    public Action<int> cashChangedAction;
        
    private void Awake()
    {
        if (!Instance)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Cash = 1000;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void CashChanged(int amount)
    {
        if (amount == 0) return;
        Cash += amount;
        cashChangedAction?.Invoke(Cash);
    }
}