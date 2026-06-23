using AFAPP.Features.Authentication.Models;

namespace AFAPP.Features.Authentication.Infrastructure
{
    public interface IAfappAuthClient
    {
        Task<TokenResponse> RequestNewTokenAsync(CancellationToken cancellationToken);
    }
}
