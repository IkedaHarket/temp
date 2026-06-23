using AFAPP.Features.Authentication.Models;
using AFAPP.Features.Authentication.Services;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace AFAPP.Features.Authentication.Infrastructure
{
    public class MemoryTokenCache : IAuthTokenCache
    {
        private readonly IDistributedCache _cache;
        private const string CacheKey = "afapp_oauth_token";

        public MemoryTokenCache(IDistributedCache cache)
        {
            _cache = cache;
        }

        public async Task<TokenResponse?> GetTokenAsync()
        {
            var cachedData = await _cache.GetStringAsync(CacheKey);
            if (string.IsNullOrEmpty(cachedData)) return null;

            return JsonSerializer.Deserialize<TokenResponse>(cachedData);
        }

        public async Task SetTokenAsync(TokenResponse token)
        {
            var serializedToken = JsonSerializer.Serialize(token);

            var options = new DistributedCacheEntryOptions
            {
                // Expira de la caché un minuto antes que el token real por seguridad
                AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(token.ExpiresIn - 60)
            };

            await _cache.SetStringAsync(CacheKey, serializedToken, options);
        }
    }
}
