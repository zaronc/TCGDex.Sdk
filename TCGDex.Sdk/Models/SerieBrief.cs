using System.Text.Json.Serialization;

namespace TCGDex.Sdk.Models
{
    /// <summary>
    /// Biref of a Serie
    /// </summary>
    public class SerieBrief
    {
        /// <summary>
        /// The Serie unique ID
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// The Serie name
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// The Serie Logo (basically also the first set logo)
        /// </summary>
        [JsonPropertyName("logo")]
        public string LogoBaseUrl { get; set; }
    }
}
