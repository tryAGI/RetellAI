
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// Counts keyed by area code, regular, or toll_free. Area codes are digit strings, so leading zeros are preserved. Omit a selection that buys no numbers.
    /// </summary>
    public sealed partial class CampaignNumberAutoFillCountry
    {
        /// <summary>
        /// Regular numbers with no area-code preference.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("regular")]
        public int? Regular { get; set; }

        /// <summary>
        /// Toll-free numbers with no prefix preference.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("toll_free")]
        public int? TollFree { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignNumberAutoFillCountry" /> class.
        /// </summary>
        /// <param name="regular">
        /// Regular numbers with no area-code preference.
        /// </param>
        /// <param name="tollFree">
        /// Toll-free numbers with no prefix preference.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignNumberAutoFillCountry(
            int? regular,
            int? tollFree)
        {
            this.Regular = regular;
            this.TollFree = tollFree;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignNumberAutoFillCountry" /> class.
        /// </summary>
        public CampaignNumberAutoFillCountry()
        {
        }

    }
}