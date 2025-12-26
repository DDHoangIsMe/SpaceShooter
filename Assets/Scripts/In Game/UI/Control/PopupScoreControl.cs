

using System;
using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class PopupScoreControl : MonoBehaviour
{
    private const int TIME_COMBO_END = 15;
    private const float SMALL_SCALE = 0.5f;

    [SerializeField]
    private GameControl _gameCtrl;
    [SerializeField]
    private GameObject _scoreCompact, _comboCompact;
    [SerializeField]
    private TextMeshProUGUI _scoreName, _scoreValue, _comboName, _comboValue;
    [SerializeField]
    private Transform _scoreAura, _comboAura;

    private Coroutine _comboCoroutine;
    private int _curCombo = 0;

    public int OnGainScore(int type)
    {
        if (_comboCoroutine != null)
        {
            StopCoroutine(_comboCoroutine);
            _comboCoroutine = null;
        }
        _curCombo++;
        _comboCoroutine = StartCoroutine(CountDownCombo());

        int totalScore = ValueData.SCORE_VALUE[type] + (_curCombo / 2) * 10;
        InitComboPact(type, totalScore);
        return totalScore;
    }

    private void InitComboPact(int type, int total)
    {
        _comboValue.text = _curCombo.ToString();
        ShowPact(_comboCompact, _comboName, _comboValue, _comboAura, true, InitScorePact, type, total);
    }

    private void InitScorePact(int type, int total)
    {
        _scoreName.text = ValueData.SCORE_NAME[type];
        _scoreName.color = ValueData.COLOR_TYPE[type];
        _scoreValue.text = total.ToString();
        ShowPact(_scoreCompact, _scoreName, _scoreValue, _scoreAura);
    }

    private IEnumerator CountDownCombo()
    {
        yield return new WaitForSeconds(TIME_COMBO_END);
        _curCombo = 0;
        _comboCoroutine = null;
    }

    private void ShowPact(GameObject pact, TextMeshProUGUI nameTxt, TextMeshProUGUI valueTxt, Transform aura, bool condition = true, Action<int, int> callback = null, int type = -1, int total = -1)
    {
        if (condition)
        {
            //Setup
            pact.transform.localScale = Vector3.one * SMALL_SCALE;
            valueTxt.transform.localScale = Vector3.one * SMALL_SCALE;
            aura.localScale = Vector3.one * SMALL_SCALE;
            nameTxt.alpha = 0;
            valueTxt.alpha = 0;
            pact.SetActive(true);

            //Start
            nameTxt.DOFade(1, 0.2f);
            valueTxt.DOFade(1, 0.2f);
            pact.transform.DOScale(1, 0.24f).SetEase(Ease.OutBack);
            aura.DOScale(20, 0.24f).SetEase(Ease.OutBack);
            valueTxt.transform.DOScale(1, 0.24f).SetEase(Ease.OutBack).OnComplete(() =>
            {
                nameTxt.DOFade(0, 0.2f).SetDelay(0.2f);
                valueTxt.DOFade(0, 0.2f).SetDelay(0.2f).OnComplete(() => {
                    if (callback != null)
                        callback(type, total);
                    pact.SetActive(false);
                });
                aura.DOScale(0, 0.2f).SetDelay(0.2f);
            });
        }
        else
        {
            if (callback != null)
                callback(type, total);
        }
    }
}