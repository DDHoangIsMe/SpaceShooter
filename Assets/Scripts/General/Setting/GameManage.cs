using System;
using System.Collections.Generic;
using System.Globalization;
using SpaceShooter.Data;
using UnityEngine;

public enum ProcessState
{
    None,
    Loading,
    Loaded,
    In_Progress,
    Paused,
    Completed,
    Fail
}

public class GameManage : Singleton<GameManage>
{
    public static event Action<int> CallFragChange;
    public static event Action CallGoldChange;


    void Awake()
    {
        //Set max frame rate to 60 FPS
        Application.targetFrameRate = 60;
    }

    private const string HIGH_SCORE = "High Score";
    private const string MAX_LEVEL = "Max lvl";
    private const string LEVEL = "Level";
    private const string VOLUME_SFX = "Volumn sound effect";
    private const string VOLUME_BGM = "Volumn back ground music";
    private const string PLAYER_NAME = "Player's name";
    private const string POLICY_AGREE = "Policy acception";
    // private const string STAGE = "Stage type";
    // private const string MAX_ALLY = "Max ally";
    // private const string DAMAGE_ADDED = "Artifact damage boost";
    // private const string WAVE_COIN = "Artifact coin boost";
    // private const string START_COIN = "Start coins";
    // private const string START_DIAMOND = "Start diamonds";
    // private const string UPGRADE_CHAMP_ARTIFACT = "Upgrades";
    // private const string GOLD = "GOLD";
    // private const string STAR = "STAR";
    // private const string HEART = "HEART";
    // private const string ARTIFACT_POINT = "Artifact upgrade points";
    // private const string QUEST_DAILY = "Quest daily";
    // private const string USED_CODE = "Used code";

    // private const string HAVE_ACCOUNT = "Have account on play fab";
    // private const string SPEED_UP = "Gamepass Speed Up";
    // private const string VIP_GP = "Gamepass V.I.P";
    private const string NO_ADS = "Gamepass No Ads";

#region Name
    public int HihgScore
    {
        get => DefaultGet(HIGH_SCORE, 0);
        set => DefaultSet(HIGH_SCORE, value);
    }

    public int MaxLevel
    {
        get => DefaultGet(MAX_LEVEL, 1);
        set
        {
            DefaultSet(MAX_LEVEL, value);
        }
    }

    public int Level
    {
        get => DefaultGet(LEVEL, 1);
        set
        {
            DefaultSet(LEVEL, value);
            if (value > MaxLevel)
            {
                MaxLevel++;
                // if (VIP)
                // {
                //     PlayfabLogin.Instance.UpdateStatistic("Level", MaxLevel);
                // }
            }
        }
    }
    
    public float VolumnSFX
    {
        get => DefaultGet(VOLUME_SFX, 0.4f);
        set
        {
            DefaultSet(VOLUME_SFX, value);
            SoundManager.Instance.SetVolumeSFX(value);
        }
    }

    public float VolumnBGM
    {
        get => DefaultGet(VOLUME_BGM, 0.4f);
        set
        {
            DefaultSet(VOLUME_BGM, value);
            SoundManager.Instance.SetVolumeBGM(value);
        }
    }
    
    public string PlayerName
    {
        get => DefaultGet(PLAYER_NAME, "");
        set
        {
            DefaultSet(PLAYER_NAME, value);
        }
    }

    public int PolicyAgreement
    {
        get => DefaultGet(POLICY_AGREE, 0);
        set
        {
            DefaultSet(POLICY_AGREE, 1);
        }
    }

    public bool NoAds
    {
        get => bool.Parse(DefaultGet(NO_ADS, "False"));
        set
        {
            DefaultSet(NO_ADS, value);
        }
    }
    
    // public int Stage
    // {
    //     get => DefaultGet(STAGE, 0);
    //     set
    //     {
    //         DefaultSet(STAGE, value);
    //     }
    // }

    // public int MaxAlly
    // {
    //     get => DefaultGet(MAX_ALLY, 0);
    //     set
    //     {
    //         DefaultSet(MAX_ALLY, value);
    //     }
    // }

    // public int DamageBoost
    // {
    //     get => DefaultGet(DAMAGE_ADDED, 0);
    //     set
    //     {
    //         DefaultSet(DAMAGE_ADDED, value);
    //     }
    // }

    // public float WaveCoin
    // {
    //     get => DefaultGet(WAVE_COIN, 0);
    //     set
    //     {
    //         DefaultSet(WAVE_COIN, value);
    //     }
    // }
    
    // public int StartCoin
    // {
    //     get => DefaultGet(START_COIN, 0);
    //     set
    //     {
    //         DefaultSet(START_COIN, value);
    //     }
    // }

    // public int StartDiamond
    // {
    //     get => DefaultGet(START_DIAMOND, 0);
    //     set
    //     {
    //         DefaultSet(START_DIAMOND, value);
    //     }
    // }

    // public int Gold
    // {
    //     get => DefaultGet(GOLD, 0);
    //     set
    //     {
    //         DefaultSet(GOLD, value);
    //         CallGoldChange();
    //     }
    // }
    
    // public int Star
    // {
    //     get => DefaultGet(STAR, 0);
    //     set
    //     {
    //         DefaultSet(STAR, value);
    //     }
    // }
    
    // public DateTime Heart
    // {
    //     get
    //     {
    //         return DateTime.ParseExact(
    //         DefaultGet(HEART, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")),
    //         "yyyy-MM-dd HH:mm:ss",
    //         CultureInfo.InvariantCulture
    //         );
    //     } 
    //     set
    //     {
    //         DefaultSet(HEART, value.ToString("yyyy-MM-dd HH:mm:ss"));
    //     }
    // } 
    
    // private string UpgradeC
    // {
    //     get => DefaultGet(UPGRADE_CHAMP_ARTIFACT, "");
    //     set
    //     {
    //         DefaultSet(UPGRADE_CHAMP_ARTIFACT, value);
    //     }
    // }

    // public int Artifact
    // {
    //     get => DefaultGet(ARTIFACT_POINT, 6);
    //     set
    //     {
    //         DefaultSet(ARTIFACT_POINT, value);
    //     }
    // }

    // public string QuestDailyRaw
    // {
    //     get => DefaultGet(QUEST_DAILY, "");
    //     set
    //     {
    //         DefaultSet(QUEST_DAILY, value);
    //     }
    // }

    // public List<int> UsedCode
    // {
    //     get => ConvertData.StringToMultiData<int>(DefaultGet(USED_CODE, "[]"));
    //     set
    //     {
    //         DefaultSet(USED_CODE, ConvertData.DataToString(value));
    //     }
    // }

    // public bool HaveAccount
    // {
    //     get => bool.Parse(DefaultGet(HAVE_ACCOUNT, "False"));
    //     set
    //     {
    //         DefaultSet(HAVE_ACCOUNT, value);
    //     }
    // }

    // public bool SpeedUp
    // {
    //     get => bool.Parse(DefaultGet(SPEED_UP, "False"));
    //     set
    //     {
    //         DefaultSet(SPEED_UP, value);
    //     }
    // }

    // public bool VIP
    // {
    //     get => bool.Parse(DefaultGet(VIP_GP, "False"));
    //     set
    //     {
    //         DefaultSet(VIP_GP, value);
    //     }
    // }


#endregion

    public bool IsEndless = false;

#region Common tool
    private T DefaultGet<T>(string name, T val)
    {
        if (PlayerPrefs.HasKey(name))
        {
            object value;
            if (val is int round)
            {
                value = PlayerPrefs.GetInt(name);
            }
            else if (val is float numb)
            {
                value = PlayerPrefs.GetFloat(name);
            }
            else
            {
                value = PlayerPrefs.GetString(name);
            }
            return (T)value;
        }
        return val;
    }

    private void DefaultSet<T>(string name, T val) 
    {
        if (val is int round)
        {
            PlayerPrefs.SetInt(name, round);
        }
        else if (val is float numb)
        {
            PlayerPrefs.SetFloat(name, numb);
        }
        else
        {
            PlayerPrefs.SetString(name, val.ToString());
        }
        PlayerPrefs.Save();
    }
#endregion
    public float FPS
    {
        get
        {
            return 1f / Time.unscaledDeltaTime;
        }
    }

}
