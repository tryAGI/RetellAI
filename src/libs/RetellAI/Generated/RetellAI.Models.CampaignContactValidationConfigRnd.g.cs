
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CampaignContactValidationConfigRnd
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("consent_age_days")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int ConsentAgeDays { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignContactValidationConfigRnd" /> class.
        /// </summary>
        /// <param name="consentAgeDays"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignContactValidationConfigRnd(
            int consentAgeDays)
        {
            this.ConsentAgeDays = consentAgeDays;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignContactValidationConfigRnd" /> class.
        /// </summary>
        public CampaignContactValidationConfigRnd()
        {
        }

    }
}