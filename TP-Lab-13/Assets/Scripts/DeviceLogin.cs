using PlayFab;
using PlayFab.ClientModels;
using System;
using UnityEngine;

public class DeviceLogin : ILogin
{
    private string deviceId;
public DeviceLogin(string deviceId)
    {
        this.deviceId = deviceId;
    }

    public void Login(Action<LoginResult> onSuccess, Action<PlayFabError> onFailure)
    {
        var request = new LoginWithCustomIDRequest
        {
            CustomId = deviceId,
            CreateAccount = true
        };

        PlayFabClientAPI.LoginWithCustomID(request, onSuccess, onFailure );
    }
}
