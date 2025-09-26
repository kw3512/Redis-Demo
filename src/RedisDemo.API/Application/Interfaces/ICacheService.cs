namespace RedisDemo.API.Application.Interfaces
{
    public interface ICacheService
    {
        T? GetData<T>(string key);
        void SetData<T>(string key, T data);
        void DeleteData<T>(string key);
    }
}
