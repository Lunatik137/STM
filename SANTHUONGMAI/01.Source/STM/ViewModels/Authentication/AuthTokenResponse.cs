using Newtonsoft.Json;

namespace STM.ViewModels.Authentication
{
    public class AuthTokenResponse
    {
        [JsonProperty("access_token")]
        public string AccessToken { get; set; }

        [JsonProperty("refresh_token")]
        public string RefreshToken { get; set; }

        [JsonProperty("scope")]
        public string Scope { get; set; }

        [JsonProperty("token_type")]
        public string TokenType { get; set; }

        public static AuthTokenResponse FromJSON(string source)
        {
            return JsonConvert.DeserializeObject<AuthTokenResponse>(source);
        }
    }
}
