using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class TimeCounter : Singleton<TimeCounter>
{
    [Obsolete("Use StartCountDownWToken instead.")]
    public Coroutine StartCountDown(float time, Action onComplete = null, TextMeshProUGUI text = null)
    {
        Coroutine temp = StartCoroutine(CountDownCoroutine(time, null, onComplete, text));

        return temp;
    }

    public CoroutineToken StartCountDownWToken(float time, Action onComplete = null, TextMeshProUGUI text = null)
    {
        CoroutineToken token = new CoroutineToken();
        StartCoroutine(CountDownCoroutine(time, token, onComplete, text));
        return token;
    }

    private IEnumerator CountDownCoroutine(float time, CoroutineToken token, Action onComplete = null, TextMeshProUGUI text = null)
    {
        float timeGasp = text != null ? 1 : time;
        if (time < 0)
        {
            yield return null;
        }
        while (0 < time)
        {
            yield return new WaitForSeconds(timeGasp);
            if (token != null)
            {
                if (!token.isRunning)
                {
                    yield break;
                }
            }
            time -= timeGasp;
            if (text != null)
            {
                //format MM:SS
                int minutes = Mathf.FloorToInt((time % 3600) / 60);
                int seconds = Mathf.FloorToInt(time % 60);
                text.text = string.Format("{0:00}:{1:00}", minutes, seconds);
                // text.text = Mathf.CeilToInt(time).ToString();
            }
        }
        onComplete?.Invoke();
        if (text != null)
        {
            text.text = "00:00";
        }
    }

    public CoroutineToken StartCount(TextMeshProUGUI text = null)
    {
        if (text != null)
        {
            text.text = "00:00";
        }
        CoroutineToken token = new CoroutineToken();
        StartCoroutine(CountCoroutine(token, text));
        return token;
    }

    public IEnumerator CountCoroutine(CoroutineToken token, TextMeshProUGUI text = null)
    {
        int time = 0;
        while (time < 1800) // 30 minutes
        {
            yield return new WaitForSeconds(1f);
            if (!token.isRunning)
            {
                yield break;
            }
            time += 1;
            if (text != null)
            {
                //format MM:SS
                int minutes = Mathf.FloorToInt((time % 3600) / 60);
                int seconds = Mathf.FloorToInt(time % 60);
                text.text = string.Format("{0:00}:{1:00}", minutes, seconds);
            }
        }
    }
}

public class CoroutineToken
{
    private bool _isRunning = true;
    public bool isRunning => _isRunning;

    public void CancelToken()
    {
        _isRunning = false;
    }
}
    