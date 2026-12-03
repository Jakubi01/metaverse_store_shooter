using System;
using System.Collections.Generic;
using System.Threading;
using Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopUI : MonoBehaviour
{
    [Serializable] 
    public struct ContentSetUp
    {
        public Content content;
        public ContentData data;
    }
    
    [SerializeField] private List<ContentSetUp> contentSetUps;
    [SerializeField] private Button exitButton;
    [SerializeField] private TMP_Text warningMessage;
    
    private Player _interactor;
    private CancellationTokenSource _warningCts;
    
    private void Awake()
    {
        ToggleShopVisible(false);
        warningMessage.gameObject.SetActive(false);

        if (contentSetUps == null || contentSetUps.Count <= 0) return;
        
        foreach (var contentSetUp in contentSetUps)
        {
            if (contentSetUp.content == null) continue;
            
            contentSetUp.content.SetData(contentSetUp.data, () => _ = ShowWarningMessage());
        }
    }

    private void OnEnable()
    {
        exitButton.onClick.AddListener(OnExitButtonClicked);
    }

    private void OnDisable()
    {
        exitButton.onClick.RemoveListener(OnExitButtonClicked);
        
        CancelWarningTimer();
        warningMessage.gameObject.SetActive(false);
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

    private async Awaitable ShowWarningMessage()
    {
        // 이전에 실행 중이던 타이머가 있다면 취소
        CancelWarningTimer();
        _warningCts = new CancellationTokenSource();

        try
        {
            warningMessage.gameObject.SetActive(true);
            
            // 토큰을 전달하여 취소 가능하게 대기
            await Awaitable.WaitForSecondsAsync(1f, _warningCts.Token);
            
            // 대기 중 오브젝트가 파괴되지 않았는지 확인
            if (warningMessage != null)
            {
                warningMessage.gameObject.SetActive(false);
            }
        }
        catch (OperationCanceledException)
        {
            // ignore
        }
    }

    private void CancelWarningTimer()
    {
        if (_warningCts != null)
        {
            _warningCts.Cancel();
            _warningCts.Dispose();
            _warningCts = null;
        }
    }
}
