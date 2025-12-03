
using DG.Tweening;
using BlockQueue.Tool.Modul;
using UnityEngine;

public class LoadingSceneControl : MonoBehaviour, IObserver
{
    // [SerializeField]
    // private BackgroundControl_0 _bgControl;
    [SerializeField]
    private float _minScale = 0, _maxScale = 20, timeAnimate = 1f;

    private bool _isShow = false;

    void Awake()
    {
        SceneManage.Instance.Attach(this);
    }

    //IObserver Implementation
    public void Response(ISubject subject)
    {
        _isShow = !_isShow;
        if (_isShow)
        {
            transform.localScale = Vector3.zero;
            transform.DOScale(_maxScale, timeAnimate).SetEase(Ease.InSine);
        }
        else
        {
            transform.localScale = Vector3.one * _maxScale;
            transform.DOScale(_minScale, timeAnimate).SetEase(Ease.OutSine);
        }
    }

    void Update()
    {
        // if (Input.GetMouseButtonDown(0))
        // {
        //     _bgControl?.NextBG();
        // }
    }

    void OnDestroy()
    {
        SceneManage.Instance?.Detach(this);
    }
}
