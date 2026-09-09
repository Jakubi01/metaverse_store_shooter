using TMPro;
using UnityEngine;
using UnityEngine.UI;

public static class StaticUserInfo
{
    public const string USERNAME = "SpecialUsername";
    public const string PASSWORD = "0000";
}

public class LogIn : MonoBehaviour
{
    [SerializeField] private InputField inputFieldID;
    [SerializeField] private InputField inputFieldPassword;
    [SerializeField] private TextMeshPro warningText;
    [SerializeField] private Button logInButton;

    private const string WARNINGMESSAGE = "Please enter your ";

    private void Awake()
    {
        if (warningText)
        {
            warningText.gameObject.SetActive(false);
        }

        if (logInButton)
        {
            logInButton.gameObject.SetActive(false);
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
        string id = inputFieldID.text;
        string password = inputFieldPassword.text;

        bool isIdEmpty = string.IsNullOrEmpty(id);
        bool isPasswordEmpty = string.IsNullOrEmpty(password);

        if (isIdEmpty && isPasswordEmpty)
        {
            const string alertMessage = WARNINGMESSAGE + "ID and PW";
            ShowAlert(alertMessage);
        }
        else if (isIdEmpty)
        {
            const string alertMessage = WARNINGMESSAGE + "ID";
            ShowAlert(alertMessage);
        }
        else if (isPasswordEmpty)
        {
            const string alertMessage = WARNINGMESSAGE + "PW";
            ShowAlert(alertMessage);
        }
    }
    
    private void ShowAlert(string alertMessage)
    {
        warningText.text = alertMessage;
        warningText.gameObject.SetActive(true);
    }
}