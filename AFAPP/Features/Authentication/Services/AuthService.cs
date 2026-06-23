using AFAPP.Features.Authentication.Infrastructure;
using AFAPP.Features.Authentication.Models;

namespace AFAPP.Features.Authentication.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthTokenCache _tokenCache;
        private readonly IAfappAuthClient _afappClient;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            IAuthTokenCache tokenCache,
            IAfappAuthClient afappClient,
            ILogger<AuthService> logger)
        {
            _tokenCache = tokenCache;
            _afappClient = afappClient;
            _logger = logger;
        }

        public Task<string> GetValidTokenAsync(CancellationToken cancellationToken = default)
        {
            return ExecuteGetValidTokenAsync();

            async Task<string> ExecuteGetValidTokenAsync()
            {
                var cachedToken = await _tokenCache.GetTokenAsync();

                if (cachedToken != null && !cachedToken.IsExpired)
                {
                    return cachedToken.AccessToken;
                }

                _logger.LogInformation("El token de AFAPP expiró o no existe. Solicitando uno nuevo...");

                TokenResponse newToken = await _afappClient.RequestNewTokenAsync(cancellationToken);

                await _tokenCache.SetTokenAsync(newToken);

                return newToken.AccessToken;
            }
        }
    }
}
