

using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class ChangeImgColor : MonoBehaviour
{
    [SerializeField]
    private Image[] _images;
    [SerializeField]
    private Color32[] _stepColors;
    [SerializeField]
    private Color32 _baseColors;

    public void SetBaseColor(Color32 color)
    {
        _baseColors = color;
        _baseColors.a = 0;
    }

    public void ChangeByTime(float time = 0.4f)
    {
        foreach (Image item in _images)
        {
            item.color = _baseColors;
        }
        StartCoroutine(ChangeByTimeIE(time));
    }

    private IEnumerator ChangeByTimeIE(float time)
    {

        foreach (Color32 color in _stepColors)
        {
            foreach (Image item in _images)
            {
                item.DOColor(color, time);
            }
            yield return new WaitForSeconds(time);
        }
        foreach (Image item in _images)
        {
            item.DOFade(0, time);
        }
        
    }
}