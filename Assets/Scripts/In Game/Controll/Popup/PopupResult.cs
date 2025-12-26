using System;
using UnityEngine;

public class PopupReSult : PopupBase
{
    [SerializeField]
    private GameObject[] _stars;
    [SerializeField]
    private GameObject _nextBtn, _bgEffect;

    void Awake()
    {
        int stars = Math.Clamp(_stars.Length - GameControl.Instance.GetCompletedTargets(), 0, _stars.Length);

        if (!GameManage.Instance.IsEndless && (GameManage.Instance.Level < GameManage.Instance.MaxLevel || stars == _stars.Length))
        {
            _nextBtn.SetActive(true);
        }
        else
        {
            _nextBtn.SetActive(false);
        }
        _message.text = GameControl.Instance.GetScore().ToString();

        for (int i = 0; i < stars; i++)
        {
            _stars[i].SetActive(true);
        }
    }

    public override void OnEnable()
    {
        base.OnEnable();
        _bgEffect.SetActive(true);
    }

    public override void OnClickIdx(int idx)
    {
        if (ActiveMode)
        {
            _callBack(new ParamPopupResponse(null, idx));
            SetActiveMode = false;
        }
    }
}