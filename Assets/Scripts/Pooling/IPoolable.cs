namespace NumberMatch.Pooling
{
    public interface IPoolable
    {
        void OnRentFromPool();
        void OnReturnToPool();
    }
}
