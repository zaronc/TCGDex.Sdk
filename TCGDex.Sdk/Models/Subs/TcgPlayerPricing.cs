using System;
using System.Text.Json.Serialization;

namespace TCGDex.Sdk.Models.Subs
{
    public class TcgPlayerPricing
    {
        public DateTime Updated { get; set; }
        public string Unit { get; set; }
        public TcgPlayerVariant Normal { get; set; }
        public TcgPlayerVariant Holofoil { get; set; }
        [JsonPropertyName("reverse-holofoil")]
        public TcgPlayerVariant ReverseHoloFoil { get; set; }
        [JsonPropertyName("1st-edition")]
        public TcgPlayerVariant FirstEdition { get; set; }
        [JsonPropertyName("1st-edition-holofoil")]
        public TcgPlayerVariant FirstEditionHoloFoil { get; set; }
        public TcgPlayerVariant Unlimited { get; set; }
        [JsonPropertyName("unlimited-holofoil")]
        public TcgPlayerVariant UnlimitedHoloFoil { get; set; }
    }
}