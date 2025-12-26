using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AdsManager : Singleton<AdsManager>
{
    public InitializeAds initializeAds;
    public BannerAds bannerAds;
    public InterstitialAds interstitialAds;
    public RewardedAds rewardedAds;

    private bool _isInit = true;

    private void Awake()
    {
        InitAds();
    }

    public void InitAds()
    {
        if (InternetConnection.IsConnect && _isInit)
        {
            _isInit = false;
            bannerAds.LoadBannerAd();
            interstitialAds.LoadInterstitialAd();
            rewardedAds.LoadRewardedAd();
            initializeAds.InitAds();
        }
    }
}