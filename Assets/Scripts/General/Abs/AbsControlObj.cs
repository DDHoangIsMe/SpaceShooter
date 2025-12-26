using System.Collections.Generic;
using UnityEngine;

//T is child 
//T1 is parameter
public abstract class AbstractControlObj<T, T1> : MonoBehaviour, IControlObj<T1> where T : IChildObj<T1>
{
    [SerializeField]
    protected List<T> _listObj = new List<T>();

    protected bool _isIdx = false;

    protected virtual void Awake()
    {
        Init();
    }

    void OnDestroy()
    {
        //GC take care
        T[] temp = _listObj.ToArray();
        _listObj.Clear();
        foreach (T item in temp)
        {
            if (item != null)
                item.Dispose();
        }
    }

    public virtual void Init()
    {
        try
        {
            if (_listObj.Count == 0)
            {
                for (int i = 0; i < transform.childCount; i++)
                {
                    Transform child = transform.GetChild(i);
                    _listObj.Add(child.GetComponent<T>());
                }
            }
        }
        catch
        {
            //Log error if initialization fails
        }

        for (int i = 0; i < _listObj.Count; i++)
        {
            if (_isIdx)
            {
                _listObj[i].Init(ListenEventInit, i);
            }
            else
            {
                _listObj[i].Init(ListenEventInit);
            }

        }
    }

    public abstract void ListenEventInit(T1 param);
    public abstract void ListenEventInit(T1 param, int idx);
}