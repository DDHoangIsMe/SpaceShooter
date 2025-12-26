using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public enum SourcePooling
{
    Resources,
    Addressables,
    Persistances,
    None
}

public struct ParamInitPool
{
    public readonly string Name;
    public readonly SourcePooling Source;
    public readonly int Quantity;

    public ParamInitPool(string name = "", SourcePooling source = SourcePooling.Addressables, int quantity = 10)
    {
        Name = name;
        Source = source;
        Quantity = quantity;
    }
}

public class PoolManage : SceneSingleton<PoolManage>
{
    public Dictionary<string, PoolObject> poolDictionary = new Dictionary<string, PoolObject>();

    //Instance load
    public GameObject GetObjectFromPool(string name = "")
    {
        if (poolDictionary.ContainsKey(name))
        {
            return poolDictionary[name].GetObjectFromPool();
        }
        return null;
    }

    #region Use resource only
    /// <summary>
    /// Using Resource get object
    /// </summary>
    /// <param name="name"></param>
    /// <param name="quantity">Minimum object in pool</param>
    /// <returns></returns>
    public GameObject GetObjFromPool(string name, int quantity = 1)
    {
        if (!poolDictionary.ContainsKey(name))
        {
            GeneratePool(name, quantity);
        }
        return poolDictionary[name].GetObjectFromPool();
    }
    
    public void GeneratePool(string name, int quantity)
    {
        GameObject pool = new GameObject(name + "-Pool");
        pool.transform.parent = transform;
        PoolObject poolObject = pool.AddComponent<PoolObject>();
        poolObject.InitTypeResource(name, quantity);
        poolDictionary.Add(name, poolObject);
    }
    #endregion

    #region Use Addressable
    //Preload
    public async Task<GameObject> GetObjectFromPool(ParamInitPool param)
    {
        if (!poolDictionary.ContainsKey(param.Name))
        {
            await GeneratePool(param);
        }
        return poolDictionary[param.Name].GetObjectFromPool();
    }

    private async Task GeneratePool(ParamInitPool param)
    {
        if (!poolDictionary.ContainsKey(param.Name))
        {
            GameObject pool = new GameObject(param.Name + "-Pool");
            pool.transform.parent = transform;
            PoolObject poolObject = pool.AddComponent<PoolObject>();
            await poolObject.InitTypeObj(param);
            poolDictionary.Add(param.Name, poolObject);
        }
    }
    #endregion

    public void SetOffGameObj(GameObject obj, float delayT = 1)
    {
        StartCoroutine(SetOffGameObjIE(obj, delayT));
    }

    private IEnumerator SetOffGameObjIE(GameObject obj, float delayT)
    {
        yield return new WaitForSeconds(delayT);
        if (obj != null)
        {
            obj.SetActive(false);
        }
    }

    // public StringBuilder GetAllObject<T, Y>() where T : ITarget<Y> where Y : IData
    // {
    //     if (poolDictionary.ContainsKey(typeof(T).Name)) 
    //     {
    //         PoolObject temp = poolDictionary[typeof(T).Name];
    //         return temp.GetAllObject<T, Y>();
    //     }

    //     return null as StringBuilder;
    // }

    #region Extension
    public int GetNumberObj(string name)
    {
        if (poolDictionary.ContainsKey(name))
        {
            return poolDictionary[name].GetNumberObj();
        }
        return 0;
    }

    public void AddModelExclude(string name, int value)
    {
        if (poolDictionary.ContainsKey(name))
        {
            poolDictionary[name].AddModelExclude(value);
        }
    }
    #endregion

    public void ClearWorld(string name)
    {
        if (poolDictionary.ContainsKey(name))
        {
            poolDictionary[name].OptimizeTrunk();
        }
    }

    public void ClearWorld()
    {
        foreach (var item in poolDictionary)
        {
            item.Value.OptimizeTrunk();
        }
    }
}
