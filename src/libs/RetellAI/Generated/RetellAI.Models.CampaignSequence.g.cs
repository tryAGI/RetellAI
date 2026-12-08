
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CampaignSequence
    {
        /// <summary>
        /// The same value as the owning campaign's campaign_id.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("campaign_sequence_id")]
        public string? CampaignSequenceId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("org_id")]
        public string? OrgId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_node_id")]
        public string? StartNodeId { get; set; }

        /// <summary>
        /// Nodes keyed by campaign_sequence_node_id.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("nodes")]
        public global::System.Collections.Generic.Dictionary<string, global::RetellAI.CampaignSequenceNode>? Nodes { get; set; }

        /// <summary>
        /// Outcomes evaluated on every node.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("global_outcomes")]
        public global::System.Collections.Generic.IList<global::RetellAI.CampaignSequenceOutcome>? GlobalOutcomes { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timezone_source")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.CampaignSequenceTimezoneSourceJsonConverter))]
        public global::RetellAI.CampaignSequenceTimezoneSource? TimezoneSource { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fallback_timezone")]
        public string? FallbackTimezone { get; set; }

        /// <summary>
        /// When the sequence may reach a contact, in the contact's local time. In a sequence patch, omitted fields stay unchanged and null clears exclude_holiday_dates.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("contact_window")]
        public global::RetellAI.CampaignSequenceContactWindow? ContactWindow { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_double_dial")]
        public bool? EnableDoubleDial { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_callback")]
        public bool? EnableCallback { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_timestamp")]
        public int? CreatedTimestamp { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_modified_timestamp")]
        public int? UserModifiedTimestamp { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignSequence" /> class.
        /// </summary>
        /// <param name="campaignSequenceId">
        /// The same value as the owning campaign's campaign_id.
        /// </param>
        /// <param name="orgId"></param>
        /// <param name="startNodeId"></param>
        /// <param name="nodes">
        /// Nodes keyed by campaign_sequence_node_id.
        /// </param>
        /// <param name="globalOutcomes">
        /// Outcomes evaluated on every node.
        /// </param>
        /// <param name="timezoneSource"></param>
        /// <param name="fallbackTimezone"></param>
        /// <param name="contactWindow">
        /// When the sequence may reach a contact, in the contact's local time. In a sequence patch, omitted fields stay unchanged and null clears exclude_holiday_dates.
        /// </param>
        /// <param name="enableDoubleDial"></param>
        /// <param name="enableCallback"></param>
        /// <param name="createdTimestamp"></param>
        /// <param name="userModifiedTimestamp"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignSequence(
            string? campaignSequenceId,
            string? orgId,
            string? startNodeId,
            global::System.Collections.Generic.Dictionary<string, global::RetellAI.CampaignSequenceNode>? nodes,
            global::System.Collections.Generic.IList<global::RetellAI.CampaignSequenceOutcome>? globalOutcomes,
            global::RetellAI.CampaignSequenceTimezoneSource? timezoneSource,
            string? fallbackTimezone,
            global::RetellAI.CampaignSequenceContactWindow? contactWindow,
            bool? enableDoubleDial,
            bool? enableCallback,
            int? createdTimestamp,
            int? userModifiedTimestamp)
        {
            this.CampaignSequenceId = campaignSequenceId;
            this.OrgId = orgId;
            this.StartNodeId = startNodeId;
            this.Nodes = nodes;
            this.GlobalOutcomes = globalOutcomes;
            this.TimezoneSource = timezoneSource;
            this.FallbackTimezone = fallbackTimezone;
            this.ContactWindow = contactWindow;
            this.EnableDoubleDial = enableDoubleDial;
            this.EnableCallback = enableCallback;
            this.CreatedTimestamp = createdTimestamp;
            this.UserModifiedTimestamp = userModifiedTimestamp;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignSequence" /> class.
        /// </summary>
        public CampaignSequence()
        {
        }

    }
}