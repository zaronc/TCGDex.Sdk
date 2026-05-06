using System;
using System.Text.Json.Serialization;

namespace TCGDex.Sdk.Models.Subs
{
    public class CardmarketPricing
    {
        public DateTime Updated { get; set; }
        public string Unit { get; set; }
        public decimal? Avg { get; set; }
        public decimal? Low { get; set; }
        public decimal? Trend { get; set; }
        [JsonPropertyName("avg1")]
        public decimal? Avg1Day { get; set; }
        [JsonPropertyName("avg7")]
        public decimal? Avg7Days { get; set; }
        [JsonPropertyName("avg30")]
        public decimal? Avg30Days { get; set; }
        [JsonPropertyName("avg-holo")]
        public decimal? AvgHolo { get; set; }
        [JsonPropertyName("low-holo")]
        public decimal? LowHolo { get; set; }
        [JsonPropertyName("trend-holo")]
        public decimal? TrendHolo { get; set; }
        [JsonPropertyName("avg1-holo")]
        public decimal? Avg1DayHolo { get; set; }
        [JsonPropertyName("avg7-holo")]
        public decimal? Avg7DaysHolo { get; set; }
        [JsonPropertyName("avg30-holo")]
        public decimal? Avg30DaysHolo { get; set; }
    }
}