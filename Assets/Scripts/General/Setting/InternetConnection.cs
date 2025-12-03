using UnityEngine;

public static class InternetConnection
{
    public static bool IsConnect
    {
        get => Application.internetReachability != NetworkReachability.NotReachable;
    }
}