using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace TCGDex.Sdk.Models
{
    /// <summary>
    /// Serie containing sets
    /// </summary>
    public class Serie
    {
        /// <summary>
        /// The Serie sets
        /// </summary>
        public List<Set> Sets { get; set; }
        /// <summary>
        /// The Serie unique ID
        /// </summary>
        public string Id { get; set; }
        /// <summary>
        /// The Serie name
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// The Serie Logo
        /// </summary>
        [JsonPropertyName("logo")]
        public string LogoBaseUrl { get; set; }
    }
}
