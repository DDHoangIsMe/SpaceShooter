using System.Collections;
using BlockQueue.Tool.Modul;
using UnityEngine;
using UnityEngine.SceneManagement;

using System.Collections.Generic;

public class SceneManage : Singleton<SceneManage>, ISubject
{
    private static string LOADING_SCENE = "LoadingScene";
    private AsyncOperation _asyncOperation;

    #region ISubject Implementation
    private readonly List<IObserver> _observers = new List<IObserver>();

    public void Attach(IObserver observer)
    {
        if (!_observers.Contains(observer))
        {
            _observers.Add(observer);
        }
    }

    public void Detach(IObserver observer)
    {
        if (_observers.Contains(observer))
        {
            _observers.Remove(observer);
        }
    }

    public void Notify()
    {
        foreach (var observer in _observers)
        {
            observer.Response(this);
        }
    }
    #endregion

    #region Core Scene
    public void ChangeScene(string sceneName)
    {
        if (Application.CanStreamedLevelBeLoaded(sceneName))
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
        }
    }

    public AsyncOperation AddScene(string sceneName)
    {
        if (Application.CanStreamedLevelBeLoaded(sceneName))
        {
            return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
        }
        else
        {
            return null;
        }
    }

    public void RemoveScene(string sceneName)
    {
        Scene scene = SceneManager.GetSceneByName(sceneName);
        if (scene.IsValid() && scene.isLoaded)
        {
            SceneManager.UnloadSceneAsync(sceneName);
        }
        else
        {
            // $"Scene '{sceneName}' is not loaded or does not exist.".LogError();
        }
    }

    public void RemoveAllAdditiveScenes()
    {
        int sceneCount = SceneManager.sceneCount;
        for (int i = 0; i < sceneCount; i++)
        {
            Scene scene = SceneManager.GetSceneAt(i);
            if (scene.isLoaded && scene.name != SceneManager.GetActiveScene().name)
            {
                SceneManager.UnloadSceneAsync(scene);
            }
        }
    }

    public void ActiveScene(string sceneName)
    {
        Scene scene = SceneManager.GetSceneByName(sceneName);
        if (scene.IsValid() && scene.isLoaded)
        {
            SceneManager.SetActiveScene(scene);
            Time.timeScale = 1f; // Resume time if it was paused
        }
        else
        {
            throw new System.Exception("Missing Scene");
        }
    }
    #endregion

    public void ChangeSceneWithLoading(string sceneName, string subSceneName = null, float timeAnimate = 1f, float minTimeLoad = 1f)
    {
        // int soundIdx = 0;
        // switch (sceneName)
        // {
        //     case ValueData.CORE_SCENE_NAME:
        //         soundIdx = 0;
        //         break;
        //     case ValueData.HOME_SCENE_NAME:
        //         soundIdx = 1;
        //         break;
        //     case ValueData.GAME_SCENE_NAME:
        //         soundIdx = 2;
        //         break;
        // }

        // if (SceneManager.GetActiveScene().name != ValueData.CORE_SCENE)
        // {
        //     switch (SceneManager.GetActiveScene().name)
        //     {
        //         case ValueData.HOME:
        //             SoundManager.Instance.ChangeMusicSmoothly(ValueData.BG_NAMES[(int)BGNameEnum.Combat_Loop], 1);
        //             break;
        //         case ValueData.STAGE_EASY:
        //             SoundManager.Instance.ChangeMusicSmoothly(ValueData.BG_NAMES[(int)BGNameEnum.Exploration_Loop], 1);
        //             break;
        //     }
        // }
        StartCoroutine(ChangeSceneWithLoadingIE(sceneName, subSceneName, timeAnimate, minTimeLoad));
    }

    public IEnumerator ChangeSceneWithLoadingIE(string sceneName, string subSceneName = null, float timeAnimate = 1f, float minTimeLoad = 1f)
    {
        // Setting up
        // Application.backgroundLoadingPriority = ThreadPriority.High;
        Scene currentScene = SceneManager.GetActiveScene();
        subSceneName ??= LOADING_SCENE;

        // Load loading scene
        _asyncOperation = AddScene(subSceneName);
        if (_asyncOperation != null)
        {
            yield return WaitForSceneLoad(_asyncOperation);
            while (!_asyncOperation.isDone)
            {
                yield return new WaitForSeconds(1);
            }

            ActiveScene(subSceneName);
        }
        yield return null;

        Notify();
        yield return new WaitForSeconds(timeAnimate);

        // Unload current scene and load target scene
        RemoveScene(currentScene.name);
        _asyncOperation = AddScene(sceneName);
        _asyncOperation.completed += (op) => { 
            // Application.backgroundLoadingPriority = ThreadPriority.Low; 
        };

        if (_asyncOperation != null)
        {
            yield return WaitForSceneLoad(_asyncOperation, minTimeLoad);
            ActiveScene(sceneName);
        }
        
        Notify();
        yield return new WaitForSeconds(timeAnimate);
        RemoveScene(subSceneName);
    }

    private IEnumerator WaitForSceneLoad(AsyncOperation asyncOperation, float minTimeLoad = 0f)
    {
        asyncOperation.allowSceneActivation = false;
        float timer = 0f;
        float interval = 0.2f;

        while (asyncOperation.progress < 0.9f || timer < minTimeLoad)
        {
            timer += interval;
            yield return new WaitForSeconds(interval);
        }
        
        asyncOperation.allowSceneActivation = true;
        yield return null;
    }
}
