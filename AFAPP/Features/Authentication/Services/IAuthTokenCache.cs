using AFAPP.Features.Authentication.Models;

namespace AFAPP.Features.Authentication.Services
{
    public interface IAuthTokenCache
    {
        Task<TokenResponse?> GetTokenAsync();
        Task SetTokenAsync(TokenResponse token);
    }
}
