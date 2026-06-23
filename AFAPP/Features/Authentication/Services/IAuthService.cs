namespace AFAPP.Features.Authentication.Services
{
    public interface IAuthService
    {
        Task<string> GetValidTokenAsync(CancellationToken cancellationToken = default);
    }
}
