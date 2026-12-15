using System.Text.Json.Serialization;

namespace WhatsappBusiness.CloudApi.Response
{
    public class WhatsAppBusinessSolutionAccessTokenResponse
    {
        [JsonPropertyName("access_token")]
        public string AccessToken { get; set; }

        [JsonPropertyName("expires_at")]
        public long ExpiresAt { get; set; }
    }
}
