
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// Counts keyed by ISO 3166-1 alpha-2 country code, then by area code, regular, or toll_free. Only US and CA are supported. The counts total at most 3000 numbers.<br/>
    /// Example: {"US":{"773":3,"regular":2,"toll_free":1},"CA":{"416":2}}
    /// </summary>
    public sealed partial class CampaignNumberAutoFillConfig
    {
        /// <summary>
        /// Counts keyed by area code, regular, or toll_free. Area codes are digit strings, so leading zeros are preserved. Omit a selection that buys no numbers.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("US")]
        public global::RetellAI.CampaignNumberAutoFillCountry? Us { get; set; }

        /// <summary>
        /// Counts keyed by area code, regular, or toll_free. Area codes are digit strings, so leading zeros are preserved. Omit a selection that buys no numbers.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("CA")]
        public global::RetellAI.CampaignNumberAutoFillCountry? Ca { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignNumberAutoFillConfig" /> class.
        /// </summary>
        /// <param name="us">
        /// Counts keyed by area code, regular, or toll_free. Area codes are digit strings, so leading zeros are preserved. Omit a selection that buys no numbers.
        /// </param>
        /// <param name="ca">
        /// Counts keyed by area code, regular, or toll_free. Area codes are digit strings, so leading zeros are preserved. Omit a selection that buys no numbers.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignNumberAutoFillConfig(
            global::RetellAI.CampaignNumberAutoFillCountry? us,
            global::RetellAI.CampaignNumberAutoFillCountry? ca)
        {
            this.Us = us;
            this.Ca = ca;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignNumberAutoFillConfig" /> class.
        /// </summary>
        public CampaignNumberAutoFillConfig()
        {
        }

    }
}