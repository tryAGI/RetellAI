
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// Mobile is never filterable.
    /// </summary>
    public sealed partial class CampaignContactValidationConfigLineType
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("filter_landline")]
        public bool? FilterLandline { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("filter_voip")]
        public bool? FilterVoip { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignContactValidationConfigLineType" /> class.
        /// </summary>
        /// <param name="filterLandline"></param>
        /// <param name="filterVoip"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignContactValidationConfigLineType(
            bool? filterLandline,
            bool? filterVoip)
        {
            this.FilterLandline = filterLandline;
            this.FilterVoip = filterVoip;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignContactValidationConfigLineType" /> class.
        /// </summary>
        public CampaignContactValidationConfigLineType()
        {
        }

    }
}