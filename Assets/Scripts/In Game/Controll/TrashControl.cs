
using DG.Tweening;
using UnityEngine;

public enum StateTrash
{
    In,
    Out,
    Trash
}

public class TrashControl : MonoBehaviour
{
    private const float TIME_ANIMATION = 0.3f, SIZE_ANIMATION = 1.4f;

    [SerializeField]
    private GameObject _auraObj, _splashObj;
    [SerializeField]
    private Transform _iconObj, _infoObj;
    [SerializeField]
    private SpriteRenderer _icon;
    [SerializeField]
    private Sprite _spriteOff, _spriteOn;

    private Tween _vibrateTween;
    private float _orgSize;

    void Awake()
    {
        _orgSize = _iconObj.localScale.x;
    }

    void OnMouseDown()
    {
        VibrateIconOn();
    }

    void OnMouseUp()
    {
        VibrateIconOff();
    }

    public void ShowAction(StateTrash state)
    {
        bool IsShow = state == StateTrash.In;
        _auraObj.SetActive(IsShow);
        _icon.sprite = IsShow ? _spriteOn : _spriteOff;
        
        if (IsShow)
        {
            VibrateIconOn();
        }
        else 
        {
            VibrateIconOff();
            if (state == StateTrash.Trash)
            {
                SplashEffect();
            }
        }
    }

    private void VibrateIconOn()
    {
        //Infor
        _infoObj.gameObject.SetActive(true);
        _infoObj.DOKill();
        _infoObj.localScale = new Vector3(0, 1, 1);
        _infoObj.DOScaleX(1, 0.1f);

        //Icon
        _iconObj.DOKill();
        _iconObj.rotation = Quaternion.Euler(Vector3.zero);
        _iconObj.localScale = Vector3.one * _orgSize;
        
        _iconObj.DOScale(_orgSize * SIZE_ANIMATION, TIME_ANIMATION).SetEase(Ease.OutBack);
        _iconObj.DOShakeRotation(TIME_ANIMATION, new Vector3(0, 0, 9), 10).OnComplete(() =>
        {
            _iconObj.rotation = Quaternion.Euler(Vector3.zero);
        });
    }

    private void VibrateIconOff()
    {
        //Infor
        _infoObj.DOKill();
        _infoObj.localScale = Vector3.one;
        _infoObj.DOScaleY(0, 0.1f).OnComplete(() =>_infoObj.gameObject.SetActive(false));

        //Icon
        _iconObj.DOKill();
        _iconObj.rotation = Quaternion.Euler(Vector3.zero);
        _iconObj.localScale = Vector3.one * (_orgSize * SIZE_ANIMATION);
        
        _iconObj.DOScale(_orgSize, TIME_ANIMATION).SetEase(Ease.OutBack);
        _iconObj.DOShakeRotation(TIME_ANIMATION, new Vector3(0, 0, 9), 10).OnComplete(() =>
        {
            _iconObj.rotation = Quaternion.Euler(Vector3.zero);
        });
    }

    private void SplashEffect()
    {
        _splashObj.SetActive(true);
        _splashObj.GetComponent<ParticleSystem>().Play(true);
    }


}