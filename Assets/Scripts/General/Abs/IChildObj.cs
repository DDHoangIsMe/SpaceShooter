using System;

public interface IChildObj<T> : IDisposable
{
    void Init(Action<T> param)
    {

    }
    
    void Init(Action<T, int> param, int? idx)
    {

    }

    //Request from parent
    void Response<T0>(T0 param);
}