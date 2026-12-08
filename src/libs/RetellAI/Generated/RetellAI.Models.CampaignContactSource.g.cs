
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// Which contacts the campaign enrolls.
    /// </summary>
    public sealed partial class CampaignContactSource
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.CampaignContactSourceTypeJsonConverter))]
        public global::RetellAI.CampaignContactSourceType Type { get; set; }

        /// <summary>
        /// Contact filter, same shape as list-contacts filter_criteria. All keys optional and AND'd together.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enrollment_filter")]
        public global::RetellAI.ContactFilterCriteria? EnrollmentFilter { get; set; }

        /// <summary>
        /// Contacts the campaign never enrolls, whatever enrollment_filter matches. Conditions are connected with OR.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("exclusion_filter")]
        public global::RetellAI.CampaignContactExclusionFilter? ExclusionFilter { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignContactSource" /> class.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="enrollmentFilter">
        /// Contact filter, same shape as list-contacts filter_criteria. All keys optional and AND'd together.
        /// </param>
        /// <param name="exclusionFilter">
        /// Contacts the campaign never enrolls, whatever enrollment_filter matches. Conditions are connected with OR.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignContactSource(
            global::RetellAI.CampaignContactSourceType type,
            global::RetellAI.ContactFilterCriteria? enrollmentFilter,
            global::RetellAI.CampaignContactExclusionFilter? exclusionFilter)
        {
            this.Type = type;
            this.EnrollmentFilter = enrollmentFilter;
            this.ExclusionFilter = exclusionFilter;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignContactSource" /> class.
        /// </summary>
        public CampaignContactSource()
        {
        }

    }
}