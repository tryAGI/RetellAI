
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// Override settings for this chat session. Supplied overrides are saved when the chat is created and do not modify the saved agent or response engine. Swapped agents use their own settings.
    /// </summary>
    public sealed partial class ChatAgentOverrideRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent")]
        public global::RetellAI.ChatAgentRequest? Agent { get; set; }

        /// <summary>
        /// Settings for this chat's Retell LLM response engine. Prompts and tools cannot be overridden.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("retell_llm")]
        public global::RetellAI.ChatRetellLlmOverride? RetellLlm { get; set; }

        /// <summary>
        /// Settings for this chat's conversation flow response engine. Nodes, prompts, and tools cannot be overridden. Node knowledge bases remain additive, and node retrieval settings take precedence.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("conversation_flow")]
        public global::RetellAI.ChatConversationFlowOverride? ConversationFlow { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ChatAgentOverrideRequest" /> class.
        /// </summary>
        /// <param name="agent"></param>
        /// <param name="retellLlm">
        /// Settings for this chat's Retell LLM response engine. Prompts and tools cannot be overridden.
        /// </param>
        /// <param name="conversationFlow">
        /// Settings for this chat's conversation flow response engine. Nodes, prompts, and tools cannot be overridden. Node knowledge bases remain additive, and node retrieval settings take precedence.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ChatAgentOverrideRequest(
            global::RetellAI.ChatAgentRequest? agent,
            global::RetellAI.ChatRetellLlmOverride? retellLlm,
            global::RetellAI.ChatConversationFlowOverride? conversationFlow)
        {
            this.Agent = agent;
            this.RetellLlm = retellLlm;
            this.ConversationFlow = conversationFlow;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ChatAgentOverrideRequest" /> class.
        /// </summary>
        public ChatAgentOverrideRequest()
        {
        }

    }
}