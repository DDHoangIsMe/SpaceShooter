
using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ParamPopup
{
    public string Message;
}

public class ParamPopupResponse
{
    public bool? YesNoQuest;
    public int? Idx;

    public ParamPopupResponse(bool? resBool = null, int? resIdx = null)
    {
        if (resBool != null)
        {
            YesNoQuest = resBool;
        }
        if (resIdx != null)
        {
            Idx = resIdx;
        }
    }
}

public class PopupBase : MonoBehaviour
{
    [SerializeField]
    private Transform _popElement;
    [SerializeField]
    private Button[] _actionBtns;
    [SerializeField]
    protected TextMeshProUGUI _message;

    protected Action<ParamPopupResponse> _callBack;
    public bool ActiveMode { get; private set; }
    public bool SetActiveMode 
    { 
        set
        {
            ActiveMode = value;
        } 
    }

    public virtual void Init(Action<ParamPopupResponse> response)
    {
        _callBack = response;
    }

    //Abstract Function
    public virtual void UpdateVisual<T>(T param) where T : ParamPopup
    {
        _message.text = param.Message.Replace("\\n", "\n");
    }

    #region Mono

    public virtual void OnEnable()
    {
        _popElement.DOKill();
        AnimatePopup(1, 0.7f, Ease.OutBack, true);
    }

    #endregion

    public void OnCloseBtn()
    {
        if (ActiveMode)
        {
            _popElement.DOKill();
            AnimatePopup(0, 0.3f, Ease.InBack, false, () => gameObject.SetActive(false));
        }
    }

    private void AnimatePopup(float scale, float duration, Ease? ease, bool interactable, TweenCallback onComplete = null)
    {
        var tween = _popElement.DOScale(scale, duration);
        ActiveMode = interactable;

        if (ease.HasValue)
            tween.SetEase(ease.Value);
        if (onComplete != null)
            tween.OnComplete(onComplete);

        if (_actionBtns != null)
        {
            foreach (var item in _actionBtns)
            {
                item.interactable = interactable;
            }
        }
    }

    public virtual void OnClickYesNoBtn(bool value)
    {
        if (ActiveMode)
        {
            _callBack(new ParamPopupResponse(value));
            OnCloseBtn();
        }
    }

    public virtual void OnClickIdx(int idx)
    {
        if (ActiveMode)
        {
            _callBack(new ParamPopupResponse(null, idx));
            OnCloseBtn();
        }
    }
}