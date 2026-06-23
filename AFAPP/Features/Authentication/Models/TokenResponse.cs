using System.Text.Json.Serialization;

namespace AFAPP.Features.Authentication.Models
{
    public class TokenResponse
    {
        [JsonPropertyName("access_token")]
        public string AccessToken { get; set; } = string.Empty;

        [JsonPropertyName("token_type")]
        public string TokenType { get; set; } = string.Empty;

        [JsonPropertyName("expires_in")]
        public int ExpiresIn { get; set; } // Segundos de vigencia (ej: 3600)

        // Campo calculado para validar expiración internamente
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsExpired => DateTime.UtcNow >= CreatedAt.AddSeconds(ExpiresIn - 30); // Margen de 30s de seguridad
    }
}
