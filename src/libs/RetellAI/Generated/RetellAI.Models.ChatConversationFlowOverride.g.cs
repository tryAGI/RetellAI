
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// Settings for this chat's conversation flow response engine. Nodes, prompts, and tools cannot be overridden. Node knowledge bases remain additive, and node retrieval settings take precedence.
    /// </summary>
    public sealed partial class ChatConversationFlowOverride
    {
        /// <summary>
        /// Model settings for this chat. Omitted settings are inherited. type is required when primary is supplied. Chat supports cascading text models without a backup model.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model_config")]
        public global::RetellAI.ChatModelConfig? ModelConfig { get; set; }

        /// <summary>
        /// Replaces the flow's knowledge base IDs. Omit to inherit them, or set to null or an empty array to clear them. Node knowledge bases are unaffected.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("knowledge_base_ids")]
        public global::System.Collections.Generic.IList<string>? KnowledgeBaseIds { get; set; }

        /// <summary>
        /// Replaces the flow's retrieval settings. Omitted keys use defaults of 3 for top_k and 0.6 for filter_score. Null resets to these defaults.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("kb_config")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.OneOfJsonConverter<global::RetellAI.KBConfig, object>))]
        public global::RetellAI.OneOf<global::RetellAI.KBConfig, object>? KbConfig { get; set; }

        /// <summary>
        /// Who starts the chat.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_speaker")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.ChatConversationFlowOverrideStartSpeakerJsonConverter))]
        public global::RetellAI.ChatConversationFlowOverrideStartSpeaker? StartSpeaker { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ChatConversationFlowOverride" /> class.
        /// </summary>
        /// <param name="modelConfig">
        /// Model settings for this chat. Omitted settings are inherited. type is required when primary is supplied. Chat supports cascading text models without a backup model.
        /// </param>
        /// <param name="knowledgeBaseIds">
        /// Replaces the flow's knowledge base IDs. Omit to inherit them, or set to null or an empty array to clear them. Node knowledge bases are unaffected.
        /// </param>
        /// <param name="kbConfig">
        /// Replaces the flow's retrieval settings. Omitted keys use defaults of 3 for top_k and 0.6 for filter_score. Null resets to these defaults.
        /// </param>
        /// <param name="startSpeaker">
        /// Who starts the chat.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ChatConversationFlowOverride(
            global::RetellAI.ChatModelConfig? modelConfig,
            global::System.Collections.Generic.IList<string>? knowledgeBaseIds,
            global::RetellAI.OneOf<global::RetellAI.KBConfig, object>? kbConfig,
            global::RetellAI.ChatConversationFlowOverrideStartSpeaker? startSpeaker)
        {
            this.ModelConfig = modelConfig;
            this.KnowledgeBaseIds = knowledgeBaseIds;
            this.KbConfig = kbConfig;
            this.StartSpeaker = startSpeaker;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ChatConversationFlowOverride" /> class.
        /// </summary>
        public ChatConversationFlowOverride()
        {
        }

    }
}