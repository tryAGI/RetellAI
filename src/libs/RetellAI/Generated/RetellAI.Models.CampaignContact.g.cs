
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CampaignContact
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("campaign_contact_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CampaignContactId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("contact_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ContactId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("phone_number")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string PhoneNumber { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stage")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.CampaignContactStageJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::RetellAI.CampaignContactStage Stage { get; set; }

        /// <summary>
        /// Why the contact failed, present when stage is enroll_failed or failed. New values may be added; treat an unknown value as a generic failure.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("failed_reason")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.CampaignContactFailedReasonJsonConverter))]
        public global::RetellAI.CampaignContactFailedReason? FailedReason { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("current_node_id")]
        public string? CurrentNodeId { get; set; }

        /// <summary>
        /// When the next call or message is due, as a Unix timestamp in milliseconds. Present only while the contact is enrolled and waiting for that attempt; absent once the attempt is picked up and on every terminal stage.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("next_attempt_timestamp")]
        public double? NextAttemptTimestamp { get; set; }

        /// <summary>
        /// Whether any step of the campaign has reached out to this contact on any channel, answered or not.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("contacted")]
        public bool? Contacted { get; set; }

        /// <summary>
        /// Whether the contact engaged with any step on any channel: a person answered a call (voicemail excluded) or replied to a message.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("connected")]
        public bool? Connected { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_timestamp")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double CreatedTimestamp { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("modified_timestamp")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double ModifiedTimestamp { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignContact" /> class.
        /// </summary>
        /// <param name="campaignContactId"></param>
        /// <param name="contactId"></param>
        /// <param name="phoneNumber"></param>
        /// <param name="stage"></param>
        /// <param name="createdTimestamp"></param>
        /// <param name="modifiedTimestamp"></param>
        /// <param name="failedReason">
        /// Why the contact failed, present when stage is enroll_failed or failed. New values may be added; treat an unknown value as a generic failure.
        /// </param>
        /// <param name="currentNodeId"></param>
        /// <param name="nextAttemptTimestamp">
        /// When the next call or message is due, as a Unix timestamp in milliseconds. Present only while the contact is enrolled and waiting for that attempt; absent once the attempt is picked up and on every terminal stage.
        /// </param>
        /// <param name="contacted">
        /// Whether any step of the campaign has reached out to this contact on any channel, answered or not.
        /// </param>
        /// <param name="connected">
        /// Whether the contact engaged with any step on any channel: a person answered a call (voicemail excluded) or replied to a message.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignContact(
            string campaignContactId,
            string contactId,
            string phoneNumber,
            global::RetellAI.CampaignContactStage stage,
            double createdTimestamp,
            double modifiedTimestamp,
            global::RetellAI.CampaignContactFailedReason? failedReason,
            string? currentNodeId,
            double? nextAttemptTimestamp,
            bool? contacted,
            bool? connected)
        {
            this.CampaignContactId = campaignContactId ?? throw new global::System.ArgumentNullException(nameof(campaignContactId));
            this.ContactId = contactId ?? throw new global::System.ArgumentNullException(nameof(contactId));
            this.PhoneNumber = phoneNumber ?? throw new global::System.ArgumentNullException(nameof(phoneNumber));
            this.Stage = stage;
            this.FailedReason = failedReason;
            this.CurrentNodeId = currentNodeId;
            this.NextAttemptTimestamp = nextAttemptTimestamp;
            this.Contacted = contacted;
            this.Connected = connected;
            this.CreatedTimestamp = createdTimestamp;
            this.ModifiedTimestamp = modifiedTimestamp;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignContact" /> class.
        /// </summary>
        public CampaignContact()
        {
        }

    }
}