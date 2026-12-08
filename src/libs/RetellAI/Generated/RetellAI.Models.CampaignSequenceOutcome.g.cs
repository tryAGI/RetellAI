
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CampaignSequenceOutcome
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("outcome_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string OutcomeId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Target node id, or one of the exit sentinels "exit" / "successful-exit". A draft campaign may leave it empty or unresolved until launch.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("destination_node_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DestinationNodeId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("delay_ms")]
        public double? DelayMs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transition_condition")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.CampaignSequenceTransitionConditionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::RetellAI.CampaignSequenceTransitionCondition TransitionCondition { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("contact_field_mapping")]
        public global::System.Collections.Generic.IList<global::RetellAI.CampaignSequenceContactFieldMapping>? ContactFieldMapping { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignSequenceOutcome" /> class.
        /// </summary>
        /// <param name="outcomeId"></param>
        /// <param name="name"></param>
        /// <param name="destinationNodeId">
        /// Target node id, or one of the exit sentinels "exit" / "successful-exit". A draft campaign may leave it empty or unresolved until launch.
        /// </param>
        /// <param name="transitionCondition"></param>
        /// <param name="delayMs"></param>
        /// <param name="contactFieldMapping"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignSequenceOutcome(
            string outcomeId,
            string name,
            string destinationNodeId,
            global::RetellAI.CampaignSequenceTransitionCondition transitionCondition,
            double? delayMs,
            global::System.Collections.Generic.IList<global::RetellAI.CampaignSequenceContactFieldMapping>? contactFieldMapping)
        {
            this.OutcomeId = outcomeId ?? throw new global::System.ArgumentNullException(nameof(outcomeId));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.DestinationNodeId = destinationNodeId ?? throw new global::System.ArgumentNullException(nameof(destinationNodeId));
            this.DelayMs = delayMs;
            this.TransitionCondition = transitionCondition;
            this.ContactFieldMapping = contactFieldMapping;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignSequenceOutcome" /> class.
        /// </summary>
        public CampaignSequenceOutcome()
        {
        }

    }
}