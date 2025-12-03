public interface IControlObj<T>
{
    void Init(bool isIdx = false);

    //Basic role
    void ListenEventInit(T param);

    void ListenEventInit(T param, int idx)
    {

    }
}