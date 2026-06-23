using AFAPP.Features.Authentication.Models;

namespace AFAPP.Features.Authentication.Infrastructure
{
    public class AfappAuthClient : IAfappAuthClient
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public AfappAuthClient(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<TokenResponse> RequestNewTokenAsync(CancellationToken cancellationToken)
        {
            // En un entorno productivo, estas credenciales se leen desde Azure Key Vault o Secrets de manera segura
            var credentials = new AuthCredentialsRequest
            {
                ClientId = _configuration["AfappApi:ClientId"] ?? throw new ArgumentNullException("ClientId de AFAPP no configurado."),
                ClientSecret = _configuration["AfappApi:ClientSecret"] ?? throw new ArgumentNullException("ClientSecret de AFAPP no configurado."),
                Scope = _configuration["AfappApi:Scope"] ?? "api://afapp/.default"
            };

            var response = await _httpClient.PostAsJsonAsync("oauth2/v2.0/token", credentials, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
                throw new HttpRequestException($"Error al autenticar con AFAPP. Status: {response.StatusCode}. Detalle: {errorContent}");
            }

            var tokenData = await response.Content.ReadFromJsonAsync<TokenResponse>(cancellationToken: cancellationToken);
            return tokenData ?? throw new InvalidOperationException("La respuesta del servidor de autenticación AFAPP retornó un cuerpo vacío.");
        }
    }
}
