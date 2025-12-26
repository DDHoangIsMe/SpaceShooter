using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI.Extensions;

public class TabViewController : MonoBehaviour
{
    [SerializeField] private HorizontalScrollSnap scrollViewController;
    public List<TabViewHome> listElement;
    public int currentIndexChooser;

    void Start()
    {
        Init();
    }

    public void Init()
    {
        scrollViewController.OnSelectionPageChangedEvent.AddListener(ChangeTab);

        for (int i = 0; i < listElement.Count; i++)
        {
            listElement[i].Init(this);
        }

        OnChooseElementFromSelection(currentIndexChooser);
    }

    public void OnChooseElementFromSelection(int index)
    {
        scrollViewController.GoToScreen(index);
        for (int i = 0; i < listElement.Count; i++)
        {
            listElement[i].OnChoiceTab(index);
        }
        currentIndexChooser = index;
    }

    public void ChangeTab(int index)
    {
        for (int i = 0; i < listElement.Count; i++)
        {
            listElement[i].OnChoiceTab(index);
        }

        if (currentIndexChooser == index)
        {
            return;
        }
        else
        {
            currentIndexChooser = index;
        }
        switch (index)
        {
            case 0:
                {
                    break;
                }
            case 1:
                {

                    break;
                }
            case 2:
                {

                    break;
                }

            case 3:
                {
                    break;
                }
            case 4:
                {

                    break;
                }
        }
    }

    private void CheckNotiTabs()
    {
        for (int i = 0; i < listElement.Count; i++)
        {
            listElement[i].CheckNotiTab();
        }
    }
}
