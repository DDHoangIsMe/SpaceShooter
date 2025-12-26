public interface ITokenDispose
{
    void DisposeToken(ref CoroutineToken token)
    {
        if (token != null)
        {
            token.CancelToken();    
            token = null;
        }
    }
}