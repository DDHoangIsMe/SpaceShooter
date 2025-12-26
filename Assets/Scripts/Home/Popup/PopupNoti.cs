using TMPro;
using UnityEngine;

public class PopupNoti : PopupBase
{
    [SerializeField]
    private GameObject _updBtn;
    [SerializeField]
    private TextMeshProUGUI _verTxt;

    void Awake()
    {
        UpdateVisual<ParamPopup>();
    }

    public override void UpdateVisual<T>(T param = null)
    {
        ModelNotice data = DataPlayfab.NoticeMainMenu;

        //Noti normal
        if (Application.version == data.Version || data.Forced == NoticeType.Notify)
        {
            _updBtn.SetActive(Application.version != data.Version);
            _message.text = data.UpdateInfor;
        }
        else // Noti update
        {
            _updBtn.SetActive(true);
            _message.text = data.UpdateRequire;
        }
        _verTxt.text = $"--Version: {Application.version}--";
    }
    
    public void OnClickCHPlay()
    {
        if (DataPlayfab.CHPlayLink == null)
            return;
        Application.OpenURL(DataPlayfab.CHPlayLink);
    }
}