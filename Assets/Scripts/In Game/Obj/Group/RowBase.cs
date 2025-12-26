using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class RowBase<T> : MonoBehaviour where T : MonoBehaviour
{
    private const float FIXED_SIZE = 0.12f;

    protected List<T> _listBlock = new List<T>();
    protected abstract string nameObj { get; }
    // protected CoroutineToken _token;

    protected virtual void Start()
    {
        transform.localScale = Vector3.one;
    }

    protected T AddBlock()
    {
        GameObject block = PoolManage.Instance.GetObjFromPool(ValueData.RESOURCE_PATH_DEFAULT + nameObj, ValueData.MIN_BLOCK);
        block.transform.SetParent(transform);
        block.transform.SetAsLastSibling();
        
        block.transform.localScale = Vector3.one * FIXED_SIZE;
        block.SetActive(true);
        _listBlock.Add(block.GetComponent<T>());

        return block.GetComponent<T>();
    }

    protected virtual void OnDisable()
    {
        foreach(var item in _listBlock)
        {
            item.gameObject.SetActive(false);
        }
        _listBlock.Clear();

        // ((ITokenDispose)this).DisposeToken(ref _token);
        // if (TimeCounter.Instance != null)
        // {
        //     _token = TimeCounter.Instance.StartCountDownWToken(-1, () =>
        //     {
        //         transform?.SetParent(GameControl.Instance.DynamicPos ?? null);
        //     });
        // }
    }
}