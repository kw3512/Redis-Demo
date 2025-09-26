using Microsoft.Extensions.Caching.Distributed;
using RedisDemo.API.Application.Interfaces;
using System.Text.Json;

namespace RedisDemo.API.Infrastructure
{
    public class RedisCacheService(IDistributedCache? _redisCache) : ICacheService
    {       
        public T? GetData<T>(string key)
        {
            var data = _redisCache?.GetString(key);
            if (data is null)
                return default;

            return JsonSerializer.Deserialize<T>(data);
        }

        public void SetData<T>(string key, T data)
        {
           var options = new DistributedCacheEntryOptions()
           { 
               AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30)
           };

            _redisCache?.SetString(key, JsonSerializer.Serialize(data), options);
        }

        public void DeleteData<T>(string key)
        {
            _redisCache?.Remove(key);
        }
    }
}
