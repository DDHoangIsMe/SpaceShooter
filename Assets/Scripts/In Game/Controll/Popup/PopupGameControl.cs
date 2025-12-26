using UnityEngine;

public class PopupGameControl : MonoBehaviour
{
    [SerializeField]
    private PopupBase _pausePop, _retryPop, _resultPop;
#region Mono
    void Start()
    {
        _pausePop.Init(PauseResponse);
        _retryPop.Init(RetryResponse);
        _resultPop.Init(ResultResponse);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (_resultPop.gameObject.activeInHierarchy)
            {
                _resultPop.OnClickYesNoBtn(false);
            }
            else if (_retryPop.gameObject.activeInHierarchy)
            {
                _retryPop.OnClickYesNoBtn(false);
            }
            else if (_pausePop.gameObject.activeInHierarchy)
            {
                _pausePop.OnCloseBtn();
            }
            else
            {
                _pausePop.gameObject.SetActive(true);
            }
        }
    }
#endregion

#region Handle Popups
    private void PauseResponse(ParamPopupResponse param)
    {
        if (param.YesNoQuest ?? false)
        {
            if (param.YesNoQuest == true)
            {
                GameControl.Instance.EndGame(StateEndGame.Loose);
            }
        }
    }

    private void RetryResponse(ParamPopupResponse param)
    {
        if (param.YesNoQuest ?? false)
        {
            if (param.YesNoQuest == false)
            {
                GameControl.Instance.EndGame(StateEndGame.Loose);
            }
            else
            {
                //Todo: give more chance
            }
        }
    }

    private void ResultResponse(ParamPopupResponse param)
    {
        switch (param.Idx)
        {
            case 1:
                break;
            case 2:
                SceneManage.Instance.ChangeSceneWithLoading(ValueData.GAME_SCENE_NAME, ValueData.LOAD_SCENE_NAME);
                break;
            case 3:
                break;
            case null:
                break;
        }
    }
#endregion

#region Action Popup
    public void ShowRetryPopup()
    {
        _retryPop.gameObject.SetActive(true);
    }

    public void ShowResultPopup()
    {
        _resultPop.gameObject.SetActive(true);
    }
#endregion

}