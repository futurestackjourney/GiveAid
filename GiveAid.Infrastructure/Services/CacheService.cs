using GiveAid.Application.Interfaces.Services;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Infrastructure.Services
{
    public class CacheService :ICacheService
    {
        private readonly IMemoryCache _cache;

        public CacheService(IMemoryCache cache)
        {
            _cache = cache;
        }

        public Task<T> GetAsync<T>(string cacheKey)
        {
            _cache.TryGetValue(cacheKey, out T value);
            return Task.FromResult(value);
        }

        public Task SetAsync<T>(string cacheKey, T value, TimeSpan duration)
        {
            _cache.Set(cacheKey, value, duration);
            return Task.CompletedTask;
        }

        public Task RemoveAsync(string cacheKey)
        {
            _cache.Remove(cacheKey);
            return Task.CompletedTask;
        }
    }
}
