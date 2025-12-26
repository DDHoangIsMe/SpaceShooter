using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using DG.Tweening;
// using PlayFab.Internal;
using SpaceShooter.Data;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class PoolObject : MonoBehaviour
{
    private GameObject objectToPool;
    public int amountToPool = 10;
    public bool shouldExpand = true;

    private List<GameObject> pooledObjects = new List<GameObject>();
    private Coroutine _preloadCor;
    private int _modelExclude = 0; // for exclude model in pool
    private AsyncOperationHandle<GameObject> _handle;

    public async Task InitTypeObj(ParamInitPool param)
    {
        amountToPool = param.Quantity;
        switch (param.Source)
        {
            case SourcePooling.Resources:
                InitTypeResource(param.Name);
                break;
            case SourcePooling.Addressables:
                _handle = await LoadData.LoadFromAddressables<GameObject>(param.Name);
                objectToPool = _handle.Result;
                objectToPool.SetActive(false);
                _preloadCor = StartCoroutine(InitPool());
                // //release the handle when use 1 time only
                // LoadData.UnloadAddressable(objectToPool);
                break;
            default:
                break;
        }
    }

    public void InitTypeResource(string name, int quantity = 0)
    {
        if (quantity > 0)
        {
            amountToPool = quantity;
        }

        objectToPool = LoadData.LoadFromResources<GameObject>(name);
        objectToPool.SetActive(false);
        _preloadCor = StartCoroutine(InitPool());
    }

    private IEnumerator InitPool()
    {
        while (pooledObjects.Count < amountToPool)
        {
            if (CheckGoodFpsCondition())
            {
                GameObject obj = Instantiate(objectToPool);
                obj.SetActive(false);
                obj.transform.SetParent(this.transform);
                pooledObjects.Add(obj);
            }
            yield return new WaitForSeconds(1);
        }
        _preloadCor = null;
    }

    public GameObject GetObjectFromPool()
    {
        for (int i = 0; i < pooledObjects.Count; i++)
        {
            if (!pooledObjects[i].activeInHierarchy)
            {
                return pooledObjects[i];
            }
        }

        if (shouldExpand)
        {
            GameObject obj = Instantiate(objectToPool);
            obj.SetActive(false);
            obj.transform.SetParent(this.transform);
            pooledObjects.Add(obj);
            if (pooledObjects.Count < amountToPool && _preloadCor == null)
            {
                _preloadCor = StartCoroutine(InitPool());
            }
            return obj;
        }
        return null;
    }

    public void ReturnObjectToPool(GameObject obj)
    {
        StopAllCoroutines();
        if (pooledObjects.Count > amountToPool)
        {
            Destroy(obj);
        }
        else
        {
            obj.SetActive(false);
        }
    }

    #region Extension
    public int GetNumberObj()
    {
        int sum = 0;
        foreach (GameObject item in pooledObjects)
        {
            if (item.activeInHierarchy)
            {
                sum++;
            }
        }
        return sum - _modelExclude;
    }

    public void AddModelExclude(int value)
    {
        _modelExclude += value;
        if (_modelExclude < 0)
        {
            // $"{gameObject.name}error exclude".LogError();
        }
    }
    #endregion

    #region Static Get Fps
    public static float CurrentFPS { get; private set; }
    private static int _lastUpdatedFrame = -1;

    public static bool CheckGoodFpsCondition()
    {
        if (_lastUpdatedFrame != Time.frameCount)
        {
            CurrentFPS = GameManage.Instance.FPS;
            _lastUpdatedFrame = Time.frameCount;
        }
        return CurrentFPS > 55;
    }
    #endregion

    #region Destroy handle
    public void OptimizeTrunk()
    {
        //_preloadCor stop this coroutine
        if (_preloadCor != null)
        {
            StopCoroutine(_preloadCor);
            _preloadCor = null;
        }
        for (int i = pooledObjects.Count - 1; i >= 0; i--)
        {
            if (pooledObjects[i] != null)
            {
                pooledObjects[i].SetActive(false);
                DOTween.Kill(pooledObjects[i], true);
                DestroyNextFrame(pooledObjects[i]);
            }
            else
            {
                pooledObjects.RemoveAt(i);
            }
        }

        if (_handle.IsValid())
        {
            Addressables.Release(_handle);
        }
    }

    IEnumerator DestroyNextFrame(GameObject obj)
    {
        yield return null;
        Destroy(obj);
    }
    #endregion

}
