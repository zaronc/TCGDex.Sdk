using System.Collections.Generic;

namespace TCGDex.Sdk.Models
{
    /// <summary>
    /// String endpoint model
    /// </summary>
    public class StringEndpoint
    {
        /// <summary>
        /// The endpoint value
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// The cards that contain `name` in them
        /// </summary>
        public List<CardBrief> Cards { get; set; }
    }

}
