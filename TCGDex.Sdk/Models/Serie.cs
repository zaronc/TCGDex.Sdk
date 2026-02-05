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
        public List<SetBrief> Sets { get; set; }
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
        /// <summary>
        /// First set of the serie
        /// </summary>
        public SetBrief FirstSet { get; set; }
        /// <summary>
        /// Last set of the serie
        /// </summary>
        public SetBrief LastSet { get; set; }
        /// <summary>
        /// Release date of the serie
        /// </summary>
        public string ReleaseDate { get; set; }
    }
}
