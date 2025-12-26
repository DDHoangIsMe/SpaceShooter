using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PopupPrivacy : PopupBase
{
    [SerializeField]
    private GameObject _leavePanel;
    [SerializeField]
    private PopupBase _popupTxt;
    [SerializeField]
    private LongTextLoad _txtScriptObj;

    private void ShowPopup(string content)
    {
        ParamPopup temp = new ParamPopup { Message = content };
        _popupTxt.UpdateVisual(temp);
        _popupTxt.gameObject.SetActive(true);
    }

    public void OnClickPrivacy()
    {
        ShowPopup(_txtScriptObj.ContentPolicy);
    }

    public void OnClickTerm()
    {
        ShowPopup(_txtScriptObj.ContentTerm);
    }

    public void OnClickNoBtn()
    {
        _leavePanel.SetActive(true);
    }
}
