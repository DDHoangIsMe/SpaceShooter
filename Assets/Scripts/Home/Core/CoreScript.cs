
using UnityEngine;
using UnityEngine.UI;

public class CoreScript : MonoBehaviour
{
    [SerializeField]
    private GameObject _eventSystem, _loadObj, _socialObj;
    [SerializeField]
    private PopupBase _inputNamePanel, _noInternetPanel, _leavePanel, _policyPanel, _notiPanel;
    [SerializeField]
    private Button _startBtn;
    [SerializeField]
    private PlayfabLogin _loggin;

    void Awake()
    {
        // QualitySettings.vSyncCount = 0; // Tắt VSync
        // Application.targetFrameRate = 30;


        DontDestroyOnLoad(_eventSystem);
        _leavePanel.Init((res) =>
        {
            Application.Quit();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        });
        _noInternetPanel.Init((res) =>
        {
            TurnLoading(true);
            PlayfabLogin.Instance.LoginUser();
        });
        _policyPanel.Init((res) =>
        {
            GameManage.Instance.PolicyAgreement = 1;
        });
    }

    void Start()
    {
        if (GameManage.Instance.PolicyAgreement == 0)
        {
            Invoke(nameof(ShowPolicyPanel), 2.5f);
        }
    }

    void ShowPolicyPanel()
    {
        _policyPanel.gameObject.SetActive(true);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (CloseAllPopup(_inputNamePanel, _noInternetPanel, _leavePanel, _notiPanel))
            {
                _leavePanel.gameObject.SetActive(true);
            }
        }
    }

    public void OnStartBtn()
    {
        TurnLoading(true);

        //Check connection
        if (!InternetConnection.IsConnect || !PlayfabLogin.Instance.IsLoad)
        {
            DataLoadedFail();
            AdsManager.Instance.InitAds();
        }
        //Check Data
        else if (DataPlayfab.UnitDatas.Count == 0)
        {
            DataLoadedFail();
        }
        //Init player
        else if (GameManage.Instance.PlayerName == "")
        {
            _inputNamePanel.gameObject.SetActive(true);
            _inputNamePanel.Init(InputNameRes);
            _startBtn.interactable = true;
        }
        //Noti of game
        else if (
            (DataPlayfab.NoticeMainMenu.Forced == NoticeType.Compusory &&
            DataPlayfab.NoticeMainMenu.Version != Application.version) ||
            DataPlayfab.NoticeMainMenu.Forced == NoticeType.Pending
        )
        {
            _notiPanel.gameObject.SetActive(true);
            TurnLoading(false);
            _startBtn.interactable = true;
        }
        //Enter
        else
        {
            TurnLoading(true);
            SceneManage.Instance.ChangeSceneWithLoading(ValueData.HOME_SCENE_NAME, ValueData.LOAD_SCENE_NAME);
        }
    }

    private void InputNameRes(ParamPopupResponse res)
    {
        OnStartBtn();
    }

    public void DataLoadedSuccess()
    {
        // _startBtn.gameObject.SetActive(true);
        _startBtn.interactable = true;
        _loadObj.SetActive(false);
        Invoke("ShowSocial", 2f);
    }

    private void ShowSocial()
    {
        _socialObj.SetActive(true);
    }

    public void DataLoadedFail()
    {
        _noInternetPanel.gameObject.SetActive(true);
        _startBtn.interactable = true;
        TurnLoading();
    }

    private bool CloseAllPopup(params PopupBase[] popups)
    {
        foreach (PopupBase item in popups)
        {
            if (item.gameObject.activeInHierarchy)
            {
                item.OnCloseBtn();
                return false;
            }
        }
        return true;
    }

    private void TurnLoading(bool state = false)
    {
        if (InternetConnection.IsConnect || !state)
        {
            _loadObj.SetActive(state);
        }
    }

}