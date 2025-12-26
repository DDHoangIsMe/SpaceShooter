using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json;
using System.Threading.Tasks;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace SpaceShooter.Data
{
    public static class LoadData
    {
        #region Resource
        public static T LoadFromResources<T>(string path) where T : Object
        {
            return Resources.Load<T>(path);
        }

        public static List<T> LoadAllFromResources<T>(string folderPath) where T : Object
        {
            T[] assets = Resources.LoadAll<T>(folderPath);
            return new List<T>(assets);
        }
        public static T LoadTypeFromResources<T>(string path)
        {
            TextAsset assets = LoadFromResources<TextAsset>(path);
            return JsonConvert.DeserializeObject<T>(assets.text);
        }

        public static IEnumerable<T> LoadAllTypeFromResources<T>(string folderPath)
        {
            TextAsset assets = LoadFromResources<TextAsset>(folderPath);

            if (assets == null)
            {
                return new List<T>();
            }

            string json = assets.text;
            List<T> dataList = JsonConvert.DeserializeObject<List<T>>(json);
            return dataList;
        }

        #endregion

        #region Addressable
        public static async Task<AsyncOperationHandle<T>> LoadFromAddressables<T>(string address) where T : Object
        {
            var handle = Addressables.LoadAssetAsync<T>(address);
            await handle.Task;

            if (handle.Status == AsyncOperationStatus.Succeeded)
            {
                return handle;
            }
            else
            {
                return handle;
            }
        }

        public static void UnloadAddressable<T>(T asset)
        {
            if (asset != null)
            {
                Addressables.Release(asset);
            }
            else
            {
                // "Attempted to unload a null addressable asset.".LogWarning();
            }
        }

        // public static async Task<List<AsyncOperationHandle<T>>> LoadAllFromAddressables<T>(IEnumerable<string> addresses) where T : Object
        // {
        //     var tasks = new List<Task<AsyncOperationHandle<T>>>();

        //     foreach (var address in addresses)
        //     {
        //         tasks.Add(LoadFromAddressables<T>(address));
        //     }

        //     var results = await Task.WhenAll(tasks);
        //     return new List<T>(results);
        // }

        #endregion

    }

    public static class ConvertData
    {
        public static string DataToString<T>(T data)
        {
            return JsonConvert.SerializeObject(data);
        }

        public static T StringToData<T>(string raw)
        {
            return JsonConvert.DeserializeObject<T>(raw);
        }

        public static List<T> StringToMultiData<T>(string raw)
        {
            return JsonConvert.DeserializeObject<List<T>>(raw);
        }
    }
}