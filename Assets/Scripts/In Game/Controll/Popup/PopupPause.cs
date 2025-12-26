using UnityEngine;
using UnityEngine.UI;

public class PopupPause : PopupBase
{
    [SerializeField]
    private Slider _sliderSFX, _sliderBGM;
    [SerializeField]
    private GameObject _confirmBox;

    void Start()
    {
        _sliderBGM.value = GameManage.Instance.VolumnBGM;
        _sliderSFX.value = GameManage.Instance.VolumnSFX;
    }

    public void OnChangeBGM(Slider slide)
    {
        GameManage.Instance.VolumnBGM = slide.value;
    }

    public void OnChangeSFX(Slider slide)
    {
        GameManage.Instance.VolumnSFX = slide.value;
    }

    public void OnLeaveBtn()
    {
        _confirmBox.SetActive(true);
    }

    public override void OnClickYesNoBtn(bool param)
    {
        if (param)
        {
            GameControl.Instance.EndGame(StateEndGame.Loose);
            OnCloseBtn();
        }
        else
        {
            _confirmBox.SetActive(false);
        }
    }

    void OnDisable()
    {
        _confirmBox.SetActive(false);
    }
}