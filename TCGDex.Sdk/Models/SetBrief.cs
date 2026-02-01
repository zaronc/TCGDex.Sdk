using System.Text.Json.Serialization;
using TCGDex.Sdk.Models.Subs;

namespace TCGDex.Sdk.Models
{
    /// <summary>
    /// Set brief model
    /// </summary>
    public class SetBrief
    {
        /// <summary>
        /// Globally unique set ID
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// The Set name
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// The Set Logo incomplete URL (use GetLogoUrl/GetLogo)
        /// </summary>
        [JsonPropertyName("logo")]
        public string LogoBaseUrl { get; set; }

        /// <summary>
        /// The Set Symbol incomplete URL (use GetSymbolUrl/GetSymbol)
        /// </summary>
        [JsonPropertyName("symbol")]
        public string SymbolBaseUrl { get; set; }

        /// <summary>
        /// The number of cards in the set
        /// </summary>
        public SetCardCountBrief CardCount { get; set; }
    }
}
