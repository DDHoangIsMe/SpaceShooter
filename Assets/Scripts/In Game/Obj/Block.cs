using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;

public class Block : MonoBehaviour//, ITokenDispose
{
    [SerializeField]
    protected SpriteRenderer _block, _cover;

    protected int _typeBlockData;
    // protected CoroutineToken _token;

    protected virtual void Awake()
    {
        if (_block == null)
        {
            _block = transform.GetChild(0).GetComponent<SpriteRenderer>();
        }
        if (_cover == null)
        {
            _cover = transform.GetChild(1).GetComponent<SpriteRenderer>();
        }
    }

    void OnDisable()
    {
        HideBlock();

        // ((ITokenDispose)this).DisposeToken(ref _token);
        // if (TimeCounter.Instance != null)
        // {
        //     _token = TimeCounter.Instance.StartCountDownWToken(-1, () =>
        //     {
        //         transform?.SetParent(GameControl.Instance.DynamicPos ?? null);
        //     });
        // }
    }

    public virtual void ChangeSpriteBlock(string name, int type = 0)
    {
        if (!_block.gameObject.activeInHierarchy)
        {
            _block.gameObject.SetActive(true);
        }
        _block.sprite = GameControl.Instance.GetSpriteBlock(name);
        _typeBlockData = type;
    }

    public virtual void ChangeSpriteCover(string name)
    {
        if (!_cover.gameObject.activeInHierarchy)
        {
            _cover.gameObject.SetActive(true);
        }
        _cover.sprite = GameControl.Instance.GetSpriteBlock(name);
    }

    public virtual void HideBlock()
    {
        _block.gameObject.SetActive(false);
        HideCover();
    }

    public virtual void HideCover()
    {
        _cover.gameObject.SetActive(false);
    }
}
