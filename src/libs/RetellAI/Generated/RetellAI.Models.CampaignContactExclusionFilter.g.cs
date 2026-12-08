
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// Contacts the campaign never enrolls, whatever enrollment_filter matches. Conditions are connected with OR.
    /// </summary>
    public sealed partial class CampaignContactExclusionFilter
    {
        /// <summary>
        /// Contacts de-selected from filter-driven enrollment, at most 1,000.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("contact_id")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.AllOfJsonConverter<global::RetellAI.EnumFilter, global::RetellAI.CampaignContactExclusionFilterContactId>))]
        public global::RetellAI.AllOf<global::RetellAI.EnumFilter, global::RetellAI.CampaignContactExclusionFilterContactId>? ContactId { get; set; }

        /// <summary>
        /// Skip phone numbers matching any of these entries.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("campaign")]
        public global::System.Collections.Generic.IList<global::RetellAI.CampaignHistoryFilter>? Campaign { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignContactExclusionFilter" /> class.
        /// </summary>
        /// <param name="contactId">
        /// Contacts de-selected from filter-driven enrollment, at most 1,000.
        /// </param>
        /// <param name="campaign">
        /// Skip phone numbers matching any of these entries.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignContactExclusionFilter(
            global::RetellAI.AllOf<global::RetellAI.EnumFilter, global::RetellAI.CampaignContactExclusionFilterContactId>? contactId,
            global::System.Collections.Generic.IList<global::RetellAI.CampaignHistoryFilter>? campaign)
        {
            this.ContactId = contactId;
            this.Campaign = campaign;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignContactExclusionFilter" /> class.
        /// </summary>
        public CampaignContactExclusionFilter()
        {
        }

    }
}