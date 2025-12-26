using System;
using System.Collections.Generic;
using System.Linq;
using PlayFab;
using PlayFab.ClientModels;
using SpaceShooter.Data;
using SpaceShooter.Model;
using UnityEngine;

public class PlayfabLogin : Singleton<PlayfabLogin>
{
    [SerializeField]
    private CoreScript _coreOnce;

    internal bool IsLoad = false;
    private Action _callbackLeaderBoard;

    public void Start()
    {
        if (string.IsNullOrEmpty(PlayFabSettings.TitleId))
        {
            PlayFabSettings.TitleId = "1E4512";
        }
        LoginUser();
    }

    public void GetPublicData()
    {
        if (!IsLoad)
            GetPublicTitleData();

        GetStatistic("Level");
        GetLeaderboard();
    }

    #region Login
    public void LoginUser()
    {
        if (!InternetConnection.IsConnect)
            return;

#if UNITY_ANDROID
        var requestLoginAndroid = new LoginWithAndroidDeviceIDRequest
        {
            AndroidDeviceId = SystemInfo.deviceUniqueIdentifier,
            CreateAccount = true
        };
        PlayFabClientAPI.LoginWithAndroidDeviceID(requestLoginAndroid, OnLoginSuccess, OnLoginFailure);
#endif
#if UNITY_IOS
        var requestIOS = new LoginWithIOSDeviceIDRequest
        {
            IosDeviceId = SystemInfo.deviceUniqueIdentifier,
            CreateAccount = true
        }
        PlayFabClientAPI.LoginWithIOSDeviceIDRequest(requestIOS, OnLoginSuccess, OnLoginFailure);
#endif
    }

    private void OnLoginSuccess(LoginResult result)
    {
        // DataPlayfab.LoggedIn = true;
        GetPlayerInfo();
        GetPublicData();
    }

    private void OnLoginFailure(PlayFabError error)
    {
        Debug.Log(error.ErrorMessage);
        if (_coreOnce != null)
        {
            _coreOnce.DataLoadedFail();
        }
    }

    // private void DefaultLoginSuccess(LoginResult result)
    // {
    //     GetPublicData();
    // }
    #endregion

    #region UserInfo
    public void GetPlayerInfo()
    {
        PlayFabClientAPI.GetAccountInfo(new GetAccountInfoRequest(), OnGetAccountInfoSuccess, OnError);
    }

    private void OnGetAccountInfoSuccess(GetAccountInfoResult result)
    {
        DataPlayfab.UserInfo = result;
        if (GameManage.Instance.PlayerName == "")
        {
            GameManage.Instance.PlayerName = result.AccountInfo.TitleInfo.DisplayName;
        }
        if (string.IsNullOrEmpty(result.AccountInfo.TitleInfo.DisplayName))
        {
            PlayFabClientAPI.UpdateUserTitleDisplayName(new UpdateUserTitleDisplayNameRequest
            {
                DisplayName = GameManage.Instance.PlayerName
            },
            (res) => { },
            (error) => { }
            );
        }

    }

    private void OnError(PlayFabError error)
    {
        Debug.LogError("Lỗi khi lấy thông tin tài khoản: " + error.GenerateErrorReport());
    }
    #endregion


    #region LeaderBoard
    public void GetLeaderboard()
    {
        var request = new GetLeaderboardRequest
        {
            StatisticName = "Level", // Tên thống kê bạn đã dùng
            StartPosition = 0,           // Vị trí bắt đầu (0 là top 1)
            MaxResultsCount = 10        // Số lượng người chơi muốn lấy
        };

        PlayFabClientAPI.GetLeaderboard(request, OnLeaderboardGet, OnLeaderboardError);
    }

    private void OnLeaderboardGet(GetLeaderboardResult result)
    {
        // "try new leader board".LogInfo();
        DataPlayfab.LeaderboardResult = result;
        if (_callbackLeaderBoard != null)
        {
            // "callback LB".LogInfo();
            _callbackLeaderBoard();
            _callbackLeaderBoard = null;
        }
    }

    private void OnLeaderboardError(PlayFabError error)
    {
        Debug.LogError("Lỗi khi lấy thông tin bảng xếp hạng: " + error.GenerateErrorReport());
    }

    private void GetStatistic(string statName)
    {
        var request = new GetPlayerStatisticsRequest
        {
            StatisticNames = new List<string>() { statName }
        };
        PlayFabClientAPI.GetPlayerStatistics
        (
            request,
            (result) =>
            {
                try
                {
                    GameManage.Instance.MaxLevel = Math.Max(GameManage.Instance.MaxLevel, result.Statistics[0].Value);
                }
                catch {}
            },
            (error) => { }
        );
    }

    public bool UpdateStatistic(string statName, int newValue, Action callback = null)
    {
        // "Try to pos statis".LogInfo();
        var request = new UpdatePlayerStatisticsRequest
        {
            Statistics = new List<StatisticUpdate> {
                new StatisticUpdate {
                    StatisticName = statName,
                    Value = newValue
                }
            }
        };

        _callbackLeaderBoard = callback;
        PlayFabClientAPI.UpdatePlayerStatistics(request,
            result => GetLeaderboard(),
            error => Debug.LogError("Lỗi khi cập nhật statistic: " + error.GenerateErrorReport()));

        return true;
    }
    #endregion

    #region Title data
    public void GetPublicTitleData()
    {
        var request = new GetTitleDataRequest();

        PlayFabClientAPI.GetTitleData(request, OnTitleDataReceived, OnErrorTitleData);
    }

    private void OnTitleDataReceived(GetTitleDataResult result)
    {
        if (result.Data != null)
        {
            GetCodeData(result);
            GetLinkData(result);
            GetLevelData(result);
            GetNotiData(result);
            IsLoad = true;
            if (_coreOnce != null)
            {
                _coreOnce.DataLoadedSuccess();
            }
        }
        else
        {
            if (_coreOnce != null)
            {
                _coreOnce.DataLoadedFail();
            }
        }
    }

    private void OnErrorTitleData(PlayFabError error)
    {
        if (_coreOnce != null)
        {
            _coreOnce.DataLoadedFail();
        }
    }

    private void GetCodeData(GetTitleDataResult result)
    {
        if (result.Data.ContainsKey("Code"))
        {
            DataPlayfab.CodeInfo = ConvertData.StringToData<ModelGiftCode[]>(result.Data["Code"]);
        }
    }

    private void GetLinkData(GetTitleDataResult result)
    {
        if (result.Data.ContainsKey("CHPlayLink"))
        {
            DataPlayfab.CHPlayLink = result.Data["CHPlayLink"];
        }
        if (result.Data.ContainsKey("DiscordLink"))
        {
            DataPlayfab.DiscordLink = result.Data["DiscordLink"];
        }
        if (result.Data.ContainsKey("FaceBookLink"))
        {
            DataPlayfab.FaceLink = result.Data["FaceBookLink"];
        }
    }

    private void GetNotiData(GetTitleDataResult result)
    {
        if (result.Data.ContainsKey("UpdateInfo"))
        {
            DataPlayfab.NoticeMainMenu = ConvertData.StringToData<ModelNotice>(result.Data["UpdateInfo"]);
        }
    }
    
    private void GetLevelData(GetTitleDataResult result)
    {
        string[] dataName = new string[] { ValueData.LEVEL_CAMPAIGN_NAME };

        foreach (string name in dataName)
        {
            DataPlayfab.UnitDatas.Add(name, result.Data[name]);
        }
    }
#endregion
}