using AFAPP.Features.Authentication.Infrastructure;
using AFAPP.Features.Authentication.Services;

namespace AFAPP.Features.Authentication
{
    public static class AutenticacionDependencyInjection
    {
        public static IServiceCollection AddAutenticacionModule(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDistributedMemoryCache();

            services.AddScoped<IAuthTokenCache, MemoryTokenCache>();
            services.AddScoped<IAuthService, AuthService>();

            services.AddHttpClient<IAfappAuthClient, AfappAuthClient>(client =>
            {
                client.BaseAddress = new Uri(configuration["AfappApi:BaseUrl"] ?? "https://api.afapp.cl/");
                client.Timeout = TimeSpan.FromSeconds(15); 
            })
            .AddStandardResilienceHandler(options =>
            {
                options.Retry.MaxRetryAttempts = 3;
                options.Retry.Delay = TimeSpan.FromSeconds(2);
                options.Retry.BackoffType = Polly.DelayBackoffType.Exponential; 
                options.Retry.UseJitter = true;

                options.AttemptTimeout.Timeout = TimeSpan.FromSeconds(5);
            });

            return services;
        }
    }
}
