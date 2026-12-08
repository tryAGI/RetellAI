
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CampaignContactCallRecord
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.CampaignContactCallRecordTypeJsonConverter))]
        public global::RetellAI.CampaignContactCallRecordType Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("node_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string NodeId { get; set; }

        /// <summary>
        /// Absent on an inbound call, which is no attempt.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("attempt_index")]
        public int? AttemptIndex { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_timestamp")]
        public double? StartTimestamp { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("call_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CallId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("call_status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.CampaignContactCallRecordCallStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::RetellAI.CampaignContactCallRecordCallStatus CallStatus { get; set; }

        /// <summary>
        /// The reason the call disconnected.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disconnection_reason")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.DisconnectionReasonJsonConverter))]
        public global::RetellAI.DisconnectionReason? DisconnectionReason { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("duration_ms")]
        public double? DurationMs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_double_dial")]
        public bool? IsDoubleDial { get; set; }

        /// <summary>
        /// Dialed at the time the lead asked to be called back.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_callback")]
        public bool? IsCallback { get; set; }

        /// <summary>
        /// Outcome this call settled its node with. Absent when it produced none, such as an unanswered call.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("outcome_id")]
        public string? OutcomeId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignContactCallRecord" /> class.
        /// </summary>
        /// <param name="nodeId"></param>
        /// <param name="callId"></param>
        /// <param name="callStatus"></param>
        /// <param name="type"></param>
        /// <param name="attemptIndex">
        /// Absent on an inbound call, which is no attempt.
        /// </param>
        /// <param name="startTimestamp"></param>
        /// <param name="disconnectionReason">
        /// The reason the call disconnected.
        /// </param>
        /// <param name="durationMs"></param>
        /// <param name="isDoubleDial"></param>
        /// <param name="isCallback">
        /// Dialed at the time the lead asked to be called back.
        /// </param>
        /// <param name="outcomeId">
        /// Outcome this call settled its node with. Absent when it produced none, such as an unanswered call.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignContactCallRecord(
            string nodeId,
            string callId,
            global::RetellAI.CampaignContactCallRecordCallStatus callStatus,
            global::RetellAI.CampaignContactCallRecordType type,
            int? attemptIndex,
            double? startTimestamp,
            global::RetellAI.DisconnectionReason? disconnectionReason,
            double? durationMs,
            bool? isDoubleDial,
            bool? isCallback,
            string? outcomeId)
        {
            this.Type = type;
            this.NodeId = nodeId ?? throw new global::System.ArgumentNullException(nameof(nodeId));
            this.AttemptIndex = attemptIndex;
            this.StartTimestamp = startTimestamp;
            this.CallId = callId ?? throw new global::System.ArgumentNullException(nameof(callId));
            this.CallStatus = callStatus;
            this.DisconnectionReason = disconnectionReason;
            this.DurationMs = durationMs;
            this.IsDoubleDial = isDoubleDial;
            this.IsCallback = isCallback;
            this.OutcomeId = outcomeId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignContactCallRecord" /> class.
        /// </summary>
        public CampaignContactCallRecord()
        {
        }

    }
}