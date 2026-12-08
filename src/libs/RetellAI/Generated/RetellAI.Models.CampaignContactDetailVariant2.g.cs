
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CampaignContactDetailVariant2
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("node_history")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::RetellAI.CampaignContactNodeHistory> NodeHistory { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("conversation_history")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::RetellAI.CampaignContactConversationRecord> ConversationHistory { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignContactDetailVariant2" /> class.
        /// </summary>
        /// <param name="nodeHistory"></param>
        /// <param name="conversationHistory"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignContactDetailVariant2(
            global::System.Collections.Generic.IList<global::RetellAI.CampaignContactNodeHistory> nodeHistory,
            global::System.Collections.Generic.IList<global::RetellAI.CampaignContactConversationRecord> conversationHistory)
        {
            this.NodeHistory = nodeHistory ?? throw new global::System.ArgumentNullException(nameof(nodeHistory));
            this.ConversationHistory = conversationHistory ?? throw new global::System.ArgumentNullException(nameof(conversationHistory));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignContactDetailVariant2" /> class.
        /// </summary>
        public CampaignContactDetailVariant2()
        {
        }

    }
}