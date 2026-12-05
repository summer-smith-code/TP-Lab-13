using PlayFab;
using PlayFab.ClientModels;
using TMPro;
using UnityEngine;

public class PlayfabManager : MonoBehaviour
{
    public TMP_InputField emailInput;
    public TMP_InputField passwordInput;

    private LoginManager loginManager;
    private string savedEmailKey = "SavedEmail";
    private string userEmail;


    void Start()
    {
        loginManager = new LoginManager();
        // check if email is saved
        if (PlayerPrefs.HasKey(savedEmailKey))
        {
            string savedEmail = PlayerPrefs.GetString(savedEmailKey);
            // Auto login with saved email
            EmailLoginButtonClicked(savedEmail, "SavedPassword");
        }
    }
    public void OnEmailLoginButtonClicked()
    {
        EmailLoginButtonClicked(emailInput.text, passwordInput.text);
    }

    // example method of triggering email login
    public void EmailLoginButtonClicked(string email, string password)
    {
        userEmail = email;

        var request = new LoginWithEmailAddressRequest
        {
            Email = email,
            Password = password
        };

        PlayFabClientAPI.LoginWithEmailAddress(
            request,
            OnLoginSuccess,
            OnLoginFailure
        );
    }

    // example method for triggering device id login
    public void DeviceIDLoginButtonClicked(string deviceID)
    {
        loginManager.SetLoginMethod(new DeviceLogin(deviceID));
        loginManager.Login(OnLoginSuccess, OnLoginFailure);
    }
    private void OnLoginSuccess(LoginResult result)
    {
        Debug.Log("Login successful!");
        // handle saving here
        // save email for future auto-login
        if (!string.IsNullOrEmpty(userEmail)) 
            PlayerPrefs.SetString(savedEmailKey, userEmail);
        //load player data
        LoadPlayerData(result.PlayFabId);
    }
    private void OnLoginFailure(PlayFabError error)
    {
        Debug.LogError("Login failed: " + error.ErrorMessage);
    }

    private void LoadPlayerData(string playFabId)
    {
        var request = new GetUserDataRequest
        {
            PlayFabId = playFabId
        };
        PlayFabClientAPI.GetUserData(request, OnDataSuccess, OnDataFailure);
    }

    private void OnDataSuccess(GetUserDataResult result)
    {
        // process player data here
        Debug.Log("Player data loaded successfully");
    }
    private void OnDataFailure(PlayFabError error)
    {
        Debug.LogError("Failed to load player data " + error.ErrorMessage);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
