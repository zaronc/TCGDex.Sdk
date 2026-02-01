namespace TCGDex.Sdk.Models.Subs
{
    /// <summary>
    /// Set card count brief
    /// </summary>
    public class SetCardCountBrief
    {
        /// <summary>
        /// Total number of cards
        /// </summary>
        public int Total { get; set; }

        /// <summary>
        /// Number of cards officially (on the bottom of each card)
        /// </summary>
        public int Official { get; set; }
    }
}
