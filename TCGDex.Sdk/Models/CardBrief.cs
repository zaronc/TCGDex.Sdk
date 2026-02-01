using System.Text.Json.Serialization;

namespace TCGDex.Sdk.Models
{
    /// <summary>
    /// Model for a card brief
    /// </summary>
    public class CardBrief
    {
        // Globally unique card ID based on the set ID and the card's ID within the set
        public string Id { get; set; }

        // ID indexing this card within its set, usually just its number
        public string LocalId { get; set; }

        // Card name
        public string Name { get; set; }

        // Card image URL without the extension and quality
        [JsonPropertyName("image")]
        public string ImageBaseUrl { get; set; }
    }
}
