
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CampaignSequenceNode
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("campaign_sequence_node_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CampaignSequenceNodeId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("node_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.CampaignSequenceNodeNodeTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::RetellAI.CampaignSequenceNodeNodeType NodeType { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("attempts")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::RetellAI.CampaignSequenceAttempt> Attempts { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("outbound_agent")]
        public global::RetellAI.CampaignSequenceAgentBinding? OutboundAgent { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("inbound_agent")]
        public global::RetellAI.CampaignSequenceAgentBinding? InboundAgent { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("outcomes")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::RetellAI.CampaignSequenceOutcome> Outcomes { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("else_outcome")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.CampaignSequenceElseOutcomeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::RetellAI.CampaignSequenceElseOutcome ElseOutcome { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignSequenceNode" /> class.
        /// </summary>
        /// <param name="campaignSequenceNodeId"></param>
        /// <param name="name"></param>
        /// <param name="nodeType"></param>
        /// <param name="attempts"></param>
        /// <param name="outcomes"></param>
        /// <param name="elseOutcome"></param>
        /// <param name="outboundAgent"></param>
        /// <param name="inboundAgent"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignSequenceNode(
            string campaignSequenceNodeId,
            string name,
            global::RetellAI.CampaignSequenceNodeNodeType nodeType,
            global::System.Collections.Generic.IList<global::RetellAI.CampaignSequenceAttempt> attempts,
            global::System.Collections.Generic.IList<global::RetellAI.CampaignSequenceOutcome> outcomes,
            global::RetellAI.CampaignSequenceElseOutcome elseOutcome,
            global::RetellAI.CampaignSequenceAgentBinding? outboundAgent,
            global::RetellAI.CampaignSequenceAgentBinding? inboundAgent)
        {
            this.CampaignSequenceNodeId = campaignSequenceNodeId ?? throw new global::System.ArgumentNullException(nameof(campaignSequenceNodeId));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.NodeType = nodeType;
            this.Attempts = attempts ?? throw new global::System.ArgumentNullException(nameof(attempts));
            this.OutboundAgent = outboundAgent;
            this.InboundAgent = inboundAgent;
            this.Outcomes = outcomes ?? throw new global::System.ArgumentNullException(nameof(outcomes));
            this.ElseOutcome = elseOutcome;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignSequenceNode" /> class.
        /// </summary>
        public CampaignSequenceNode()
        {
        }

    }
}