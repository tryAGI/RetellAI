
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CampaignContactChatRecord
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.CampaignContactChatRecordTypeJsonConverter))]
        public global::RetellAI.CampaignContactChatRecordType Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("node_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string NodeId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("attempt_index")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int AttemptIndex { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_timestamp")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double StartTimestamp { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("chat_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ChatId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("chat_status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.CampaignContactChatRecordChatStatusJsonConverter))]
        public global::RetellAI.CampaignContactChatRecordChatStatus? ChatStatus { get; set; }

        /// <summary>
        /// Outcome this chat settled its node with. Absent when it produced none, such as a chat the lead never replied to.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("outcome_id")]
        public string? OutcomeId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignContactChatRecord" /> class.
        /// </summary>
        /// <param name="nodeId"></param>
        /// <param name="attemptIndex"></param>
        /// <param name="startTimestamp"></param>
        /// <param name="chatId"></param>
        /// <param name="type"></param>
        /// <param name="chatStatus"></param>
        /// <param name="outcomeId">
        /// Outcome this chat settled its node with. Absent when it produced none, such as a chat the lead never replied to.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignContactChatRecord(
            string nodeId,
            int attemptIndex,
            double startTimestamp,
            string chatId,
            global::RetellAI.CampaignContactChatRecordType type,
            global::RetellAI.CampaignContactChatRecordChatStatus? chatStatus,
            string? outcomeId)
        {
            this.Type = type;
            this.NodeId = nodeId ?? throw new global::System.ArgumentNullException(nameof(nodeId));
            this.AttemptIndex = attemptIndex;
            this.StartTimestamp = startTimestamp;
            this.ChatId = chatId ?? throw new global::System.ArgumentNullException(nameof(chatId));
            this.ChatStatus = chatStatus;
            this.OutcomeId = outcomeId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignContactChatRecord" /> class.
        /// </summary>
        public CampaignContactChatRecord()
        {
        }

    }
}