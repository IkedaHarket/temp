namespace AFAPP.Features.Authentication.Models
{
    public class AuthCredentialsRequest
    {
        public string ClientId { get; set; } = string.Empty;
        public string ClientSecret { get; set; } = string.Empty;
        public string GrantType { get; set; } = "client_credentials";
        public string Scope { get; set; } = string.Empty;
    }
}
