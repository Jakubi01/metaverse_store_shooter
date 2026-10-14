using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum ExceptionType
{
    InCorrectId,
    InCorrectPw,
    Both,
    SuccessfulMatch
}

public static class StaticUserInfo
{
    private const string USERNAME = "SpecialUsername";
    private const string PASSWORD = "0000";

    /**
     * exception level
     * 0 -> InCorrect ID
     * 1 -> InCorrect PW
     * 2 -> InCorrect Both
     * 3 -> Successful match
     */
    public static void CompareAccount(string username, string password, out ExceptionType exception)
    {
        if (username != USERNAME && password != PASSWORD)
        {
            exception = ExceptionType.Both;
            return;
        }

        if (username != USERNAME && password == PASSWORD)
        {
            exception = ExceptionType.InCorrectId;
            return;
        }

        if (username == USERNAME && password != PASSWORD)
        {
            exception = ExceptionType.InCorrectPw;
            return;
        }

        exception = ExceptionType.SuccessfulMatch;
    }
}

public class LogIn : MonoBehaviour
{
    [SerializeField] private TMP_InputField inputFieldID;
    [SerializeField] private TMP_InputField inputFieldPassword;
    [SerializeField] private TMP_Text alertMessage;
    [SerializeField] private Button logInButton;

    private const string WarningMessage = "* Please enter your ";
    private const string ErrorMessage = "* Invalid ";

    private void Awake()
    {
        if (alertMessage)
        {
            alertMessage.gameObject.SetActive(false);
        }
    }
    
    private void Start()
    {
        if (!inputFieldID)
        {
            Debug.LogError("inputFieldID is empty");
        }

        if (!inputFieldPassword)
        {
            Debug.LogError("inputFieldPassword is empty");
        }
        
        if (!logInButton)
        {
            Debug.LogError("logInButton is empty");
        }
    }
    
    public void OnSubmitButtonClicked()
    {
        if (!CheckInputField()) return;
        
        StaticUserInfo.CompareAccount(inputFieldID.text, inputFieldPassword.text, out var exception);
        if (!CompareAccount(exception)) return;

        ShowAlert(string.Empty);
        SceneManagerExtensions.SceneChange(SceneManagerExtensions.SceneIndex.SelectScene);
    }
    
    private bool CheckInputField()
    {
        string id = inputFieldID.text;
        string password = inputFieldPassword.text;

        bool isIdEmpty = string.IsNullOrEmpty(id);
        bool isPasswordEmpty = string.IsNullOrEmpty(password);

        if (isIdEmpty && isPasswordEmpty)
        {
            const string message = WarningMessage + "ID and PW";
            ShowAlert(message);
            return false;
        }

        if (isIdEmpty)
        {
            const string message = WarningMessage + "ID";
            ShowAlert(message);
            return false;
        }

        if (isPasswordEmpty)
        {
            const string message = WarningMessage + "PW";
            ShowAlert(message);
            return false;
        }

        return true;
    }

    private bool CompareAccount(ExceptionType exception)
    {
        switch (exception)
        {
            case ExceptionType.InCorrectId:
                const string inCorrectIDMessage = ErrorMessage + "ID";
                ShowAlert(inCorrectIDMessage);
                return false;

            case ExceptionType.InCorrectPw:
                const string inCorrectPwMessage = ErrorMessage + "PW";
                ShowAlert(inCorrectPwMessage);
                return false;

            case ExceptionType.Both:
                const string inCorrectBothMessage = ErrorMessage + "ID and PW";
                ShowAlert(inCorrectBothMessage);
                return false;

            case ExceptionType.SuccessfulMatch:
                return true;
        }
        
        return false;
    }
    
    private void ShowAlert(string message)
    {
        alertMessage.text = message;
        alertMessage.gameObject.SetActive(true);
    }
}