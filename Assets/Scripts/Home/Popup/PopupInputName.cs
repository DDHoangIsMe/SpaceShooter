using System.Linq;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class PopupInputName : PopupBase
{
    [SerializeField]
    private GameObject _textInvalid;
    [SerializeField]
    private TextMeshProUGUI _nameTxt;
    [SerializeField]
    private DOTweenAnimation _effectFail;

    public override void OnClickYesNoBtn(bool param)
    {
        if (_nameTxt.text.Length >= 3 && _nameTxt.text.Length <= 15)
        {
            GameManage.Instance.PlayerName = _nameTxt.text;
            base.OnClickYesNoBtn(param);
        }
        else
        {
            _textInvalid.SetActive(true);
            _effectFail.DORestart(true);
        }
    }
    public override void OnEnable()
    {
        base.OnEnable();
        _textInvalid.SetActive(false);
    }
}