
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// Phone numbers enrolled in a campaign, optionally narrowed by whether the campaign contacted or connected with them. Conditions are connected with AND.
    /// </summary>
    public sealed partial class CampaignHistoryFilter
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("campaign_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CampaignId { get; set; }

        /// <summary>
        /// Whether any step of the campaign reached out to the number on any channel, answered or not.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("contacted")]
        public global::RetellAI.BooleanFilter? Contacted { get; set; }

        /// <summary>
        /// Whether the number engaged with any step of the campaign on any channel: a person answered a call (voicemail excluded) or replied to a message.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("connected")]
        public global::RetellAI.BooleanFilter? Connected { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignHistoryFilter" /> class.
        /// </summary>
        /// <param name="campaignId"></param>
        /// <param name="contacted">
        /// Whether any step of the campaign reached out to the number on any channel, answered or not.
        /// </param>
        /// <param name="connected">
        /// Whether the number engaged with any step of the campaign on any channel: a person answered a call (voicemail excluded) or replied to a message.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignHistoryFilter(
            string campaignId,
            global::RetellAI.BooleanFilter? contacted,
            global::RetellAI.BooleanFilter? connected)
        {
            this.CampaignId = campaignId ?? throw new global::System.ArgumentNullException(nameof(campaignId));
            this.Contacted = contacted;
            this.Connected = connected;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignHistoryFilter" /> class.
        /// </summary>
        public CampaignHistoryFilter()
        {
        }

    }
}