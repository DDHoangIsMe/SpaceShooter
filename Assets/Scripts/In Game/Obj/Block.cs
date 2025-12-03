using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;

public class Block : MonoBehaviour
{
    [SerializeField]
    private SpriteRenderer _block, _cover;

    void Awake()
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

    public void ChangeSpriteBlock(string name)
    {
        if (_block.gameObject.activeInHierarchy)
        {
            _block.gameObject.SetActive(true);
        }
        _block.sprite = GameControl.GetSpriteBlock(name);
    }

    public void ChangeSpriteCover(string name)
    {
        if (_cover.gameObject.activeInHierarchy)
        {
            _cover.gameObject.SetActive(true);
        }
        _cover.sprite = GameControl.GetSpriteBlock(name);
    }

    public void HideBlock()
    {
        _block.gameObject.SetActive(false);
        HideCover();
    }

    public void HideCover()
    {
        _cover.gameObject.SetActive(false);
    }
}
