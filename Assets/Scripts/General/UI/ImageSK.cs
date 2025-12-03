using UnityEngine;
using Sirenix.OdinInspector;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine.EventSystems;

//if exist this extension, then use it, if it not exist in project make sure this not error
using Coffee.UIExtensions;

public class ImageSK : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField]
    private bool UseOtherSprite;
    [ShowIfGroup("UseOtherSprite", true)]
    [BoxGroup("UseOtherSprite/Sprite Config"), SerializeField]
    private Image _thisImage;
    [BoxGroup("UseOtherSprite/Sprite Config"), SerializeField]
    private Sprite _activeSprite, _inActiveSprite;

    [SerializeField]
    private bool UseScale;
    [ShowIfGroup("UseScale", true)]
    [BoxGroup("UseScale/Sprite Config"), SerializeField]
    private float _activeScale = 1.2f;

    [SerializeField]
    private bool UseShiny;
    [ShowIfGroup("UseShiny", true)]
    [BoxGroup("UseShiny/Sprite Config"), SerializeField]
    private ShinyEffectForUGUI _shinyPart;

    [SerializeField]
    private bool UseActive;
    [ShowIfGroup("UseActive", true)]
    [BoxGroup("UseActive/Target Config"), SerializeField]
    private GameObject _activeObj;

    private Vector3 _orgScale = Vector3.one;
    private Tween _scaleAnim;
    private bool _isShiny = true;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (UseOtherSprite)
        {
            _thisImage.sprite = _activeSprite;
        }
        if (UseScale)
        {
            if (_scaleAnim != null)
            {
                _scaleAnim.Kill();
            }
            _scaleAnim = transform.DOScale(_orgScale * _activeScale, 0.2f).SetEase(Ease.OutBack);
        }
        if (_isShiny && UseShiny && _shinyPart.gameObject.activeInHierarchy)
        {
            _shinyPart.Play();
        }
        if (UseActive)
        {
            if (_activeObj != null)
            {
                _activeObj.SetActive(true);
            }
        }
        // SoundManager.Instance.PlaySFXByName(ValueData.SOUND_NAMES[(int)SoundNameEnum.Pause]);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (UseOtherSprite)
        {
            _thisImage.sprite = _inActiveSprite;
        }
        if (UseScale)
        {
            if (_scaleAnim != null)
            {
                _scaleAnim.Kill();
            }
            transform.DOScale(_orgScale, 0.2f).SetEase(Ease.InBack);
        }
        if (UseActive)
        {
            if (_activeObj != null)
            {
                _activeObj.SetActive(false);
            }
        }
    }

    void OnDisable()
    {
        if (UseOtherSprite)
        {
            _thisImage.sprite = _inActiveSprite;
        }
    }
}