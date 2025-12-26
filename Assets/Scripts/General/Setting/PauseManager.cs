using System;
using UnityEngine;

public class PauseManager : Singleton<PauseManager>
{
    public event Action OnUnpauseEvent;
    private float _previousTimeScale = 1f;
    private bool _isPaused = false;

    private bool _isAdsShowing = false;

#if UNITY_EDITOR
    void Start()
    {
        // PlayerPrefs.DeleteKey("HEART");
    }
#endif

    public void Pause(bool isAds = false)
    {
        _isAdsShowing = isAds ? true : _isAdsShowing;

        if (_isPaused) return;

        _previousTimeScale = Time.timeScale != 0 ? Time.timeScale : _previousTimeScale;
        Time.timeScale = 0f;
        AudioListener.pause = true;

        _isPaused = true;
    }

    public void Resume(bool fromAds = false)
    {
        _isAdsShowing = fromAds ? false : _isAdsShowing;
    
        if (!_isPaused || (!fromAds && _isAdsShowing)) return;

        Time.timeScale = _previousTimeScale;
        AudioListener.pause = false;

        _isPaused = false;
        OnUnpauseEvent?.Invoke();
    }

    public void TogglePause()
    {
        if (_isPaused)
            Resume();
        else
            Pause();
    }

    void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            Pause();
        }
        else if (!_isAdsShowing)
        {
            Resume();
        }
    }

}