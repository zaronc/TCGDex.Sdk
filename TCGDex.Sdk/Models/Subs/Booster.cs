using System.Text.Json.Serialization;

namespace TCGDex.Sdk.Models.Subs
{
    public class Booster
    {
        public string Id { get; set; }
        public string Name { get; set; }
        [JsonPropertyName("logo")]
        public string LogoBaseUrl { get; set; }
        [JsonPropertyName("artwork_front")]
        public string ArtworkFrontBaseUrl { get; set; }
        [JsonPropertyName("artwork_back")]
        public string ArtworkBackBaseUrl { get; set; }
    }
}