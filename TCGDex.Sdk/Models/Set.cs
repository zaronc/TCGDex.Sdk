using System.Collections.Generic;
using System.Text.Json.Serialization;
using TCGDex.Sdk.Models.Subs;

namespace TCGDex.Sdk.Models
{
    /// <summary>
    /// Set model
    /// </summary>
    public class Set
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
        /// The series this set is a part of
        /// </summary>
        public List<Serie> Serie { get; set; }

        /// <summary>
        /// The TCG Online Code
        /// </summary>
        public string TcgOnline { get; set; }

        /// <summary>
        /// The Set release date as yyyy-mm-dd
        /// </summary>
        public string ReleaseDate { get; set; }

        /// <summary>
        /// The set legality (won't indicate if a card is banned)
        /// </summary>
        public Legal Legal { get; set; }

        /// <summary>
        /// The number of cards in the set
        /// </summary>
        public SetCardCount CardCount { get; set; }

        /// <summary>
        /// The cards contained in this set
        /// </summary>
        public List<CardBrief> Cards { get; set; }
    }
}
