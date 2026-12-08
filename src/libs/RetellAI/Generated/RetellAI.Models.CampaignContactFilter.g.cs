
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// Filter criteria for campaign contacts. All conditions are implicitly connected with AND.
    /// </summary>
    public sealed partial class CampaignContactFilter
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("campaign_contact_id")]
        public global::RetellAI.StringFilter? CampaignContactId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("contact_id")]
        public global::RetellAI.StringFilter? ContactId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("phone_number")]
        public global::RetellAI.StringFilter? PhoneNumber { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stage")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.AllOfJsonConverter<global::RetellAI.EnumFilter, global::RetellAI.CampaignContactFilterStage>))]
        public global::RetellAI.AllOf<global::RetellAI.EnumFilter, global::RetellAI.CampaignContactFilterStage>? Stage { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("failed_reason")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.AllOfJsonConverter<global::RetellAI.EnumFilter, global::RetellAI.CampaignContactFilterFailedReason>))]
        public global::RetellAI.AllOf<global::RetellAI.EnumFilter, global::RetellAI.CampaignContactFilterFailedReason>? FailedReason { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("current_node_id")]
        public global::RetellAI.StringFilter? CurrentNodeId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("contacted")]
        public global::RetellAI.BooleanFilter? Contacted { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("connected")]
        public global::RetellAI.BooleanFilter? Connected { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_timestamp")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.OneOfJsonConverter<global::RetellAI.NumberFilter, global::RetellAI.RangeFilter>))]
        public global::RetellAI.OneOf<global::RetellAI.NumberFilter, global::RetellAI.RangeFilter>? CreatedTimestamp { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignContactFilter" /> class.
        /// </summary>
        /// <param name="campaignContactId"></param>
        /// <param name="contactId"></param>
        /// <param name="phoneNumber"></param>
        /// <param name="stage"></param>
        /// <param name="failedReason"></param>
        /// <param name="currentNodeId"></param>
        /// <param name="contacted"></param>
        /// <param name="connected"></param>
        /// <param name="createdTimestamp"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignContactFilter(
            global::RetellAI.StringFilter? campaignContactId,
            global::RetellAI.StringFilter? contactId,
            global::RetellAI.StringFilter? phoneNumber,
            global::RetellAI.AllOf<global::RetellAI.EnumFilter, global::RetellAI.CampaignContactFilterStage>? stage,
            global::RetellAI.AllOf<global::RetellAI.EnumFilter, global::RetellAI.CampaignContactFilterFailedReason>? failedReason,
            global::RetellAI.StringFilter? currentNodeId,
            global::RetellAI.BooleanFilter? contacted,
            global::RetellAI.BooleanFilter? connected,
            global::RetellAI.OneOf<global::RetellAI.NumberFilter, global::RetellAI.RangeFilter>? createdTimestamp)
        {
            this.CampaignContactId = campaignContactId;
            this.ContactId = contactId;
            this.PhoneNumber = phoneNumber;
            this.Stage = stage;
            this.FailedReason = failedReason;
            this.CurrentNodeId = currentNodeId;
            this.Contacted = contacted;
            this.Connected = connected;
            this.CreatedTimestamp = createdTimestamp;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignContactFilter" /> class.
        /// </summary>
        public CampaignContactFilter()
        {
        }

    }
}