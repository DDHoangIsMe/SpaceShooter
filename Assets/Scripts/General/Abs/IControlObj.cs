public interface IControlObj<T>
{
    void Init();

    //Basic role
    void ListenEventInit(T param);

    void ListenEventInit(T param, int idx);
}