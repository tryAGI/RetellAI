
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CampaignNumberPoolEntryCoverageItem
    {
        /// <summary>
        /// Example: US
        /// </summary>
        /// <example>US</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("country")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Country { get; set; }

        /// <summary>
        /// Example: [415, 650]
        /// </summary>
        /// <example>[415, 650]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("area_codes")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> AreaCodes { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignNumberPoolEntryCoverageItem" /> class.
        /// </summary>
        /// <param name="country">
        /// Example: US
        /// </param>
        /// <param name="areaCodes">
        /// Example: [415, 650]
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignNumberPoolEntryCoverageItem(
            string country,
            global::System.Collections.Generic.IList<string> areaCodes)
        {
            this.Country = country ?? throw new global::System.ArgumentNullException(nameof(country));
            this.AreaCodes = areaCodes ?? throw new global::System.ArgumentNullException(nameof(areaCodes));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignNumberPoolEntryCoverageItem" /> class.
        /// </summary>
        public CampaignNumberPoolEntryCoverageItem()
        {
        }

    }
}