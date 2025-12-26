using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class TabViewHome : MonoBehaviour
{
    protected TabViewController controller;

    [SerializeField] protected Button choiseTab_Btn;
    [SerializeField] protected int indexTab;

    [SerializeField] protected GameObject iconTab;
    [SerializeField] protected Image selectImg;
    [SerializeField] protected GameObject nameTab;

    [SerializeField] protected GameObject notiTab;
    [SerializeField] protected GameObject eventInTab;
    [SerializeField] protected RectTransform recTransform;

    [SerializeField] protected GameObject EffectTab;

    [SerializeField] protected float LocalIconPosOff = 40, LocalIconPosOn = 0;

    public virtual void Init(TabViewController controller)
    {
        this.controller = controller;

        choiseTab_Btn.onClick.RemoveAllListeners();
        choiseTab_Btn.onClick.AddListener(() =>
        {
            controller.OnChooseElementFromSelection(indexTab);
        });

        CheckNotiTab();

        if (indexTab == 1)
        {
            //Tab Event
        }
    }

    public virtual void OnChoiceTab(int indexChoice)
    {
        if (indexChoice == indexTab)
        {
            iconTab.transform.DOKill();
            iconTab.transform.DOLocalMoveY(LocalIconPosOn, 0.2f);
            iconTab.transform.DOScale(1.1f * Vector3.one, 0.2f);

            selectImg.DOKill();
            selectImg.gameObject.SetActive(true);
            selectImg.DOFade(1, 0.2f);

            nameTab.SetActive(true);

            recTransform.sizeDelta = new Vector2(180, recTransform.sizeDelta.y);

            if (eventInTab != null)
            {
                if (indexTab == 1)
                {
                    //Tab Event
                }
            }
        }
        else
        {
            iconTab.transform.DOKill();
            iconTab.transform.DOLocalMoveY(LocalIconPosOff, 0.2f);
            iconTab.transform.DOScale(0.8f * Vector3.one, 0.2f);

            if (selectImg.gameObject.activeInHierarchy)
            {
                selectImg.DOKill();
                selectImg.DOFade(0, 0.2f).OnComplete(() => { selectImg.gameObject.SetActive(false); });
            }


            nameTab.SetActive(false);

            recTransform.sizeDelta = new Vector2(125, recTransform.sizeDelta.y);
        }
    }

    public virtual void CheckNotiTab()
    {
        bool isHasNoti = false;
        if (indexTab == 0)
        {
            //Tab 0
        }
        else if (indexTab == 1)
        {
            //Tab 1
        }
        else if (indexTab == 2)
        {
            //Tab 2
        }
        else if (indexTab == 3)
        {
            //Tab 3
        }
        else if (indexTab == 4)
        {
            //Tab 4
        }

        if (EffectTab != null)
            EffectTab.SetActive(isHasNoti);
    }
}
