
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class RetellLlmRequestVariant2
    {
        /// <summary>
        /// General prompt appended to system prompt no matter what state the agent is in.<br/>
        /// - System prompt (with state) = general prompt + state prompt.<br/>
        /// - System prompt (no state) = general prompt.<br/>
        /// Example: You are ...
        /// </summary>
        /// <example>You are ...</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("general_prompt")]
        public string? GeneralPrompt { get; set; }

        /// <summary>
        /// Prompt for the voice model when model_config.type is duplex: the agent's persona, speaking style, and when to hand a request to the backend. general_prompt is the backend's prompt, so put procedures, tool rules, and business facts there. At most 15,000 tokens. Required for duplex. Kept when you switch models.<br/>
        /// Example: You are a friendly voice assistant for ...
        /// </summary>
        /// <example>You are a friendly voice assistant for ...</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("voice_prompt")]
        public string? VoicePrompt { get; set; }

        /// <summary>
        /// Name of the starting state. Required if states is not empty.<br/>
        /// Example: information_collection
        /// </summary>
        /// <example>information_collection</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("starting_state")]
        public string? StartingState { get; set; }

        /// <summary>
        /// Default dynamic variables represented as key-value pairs of strings. These are injected into your Retell LLM prompt and tool description when specific values are not provided in a request. Only applicable for Retell LLM.<br/>
        /// Example: {"customer_name":"John Doe"}
        /// </summary>
        /// <example>{"customer_name":"John Doe"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("default_dynamic_variables")]
        public global::System.Collections.Generic.Dictionary<string, string>? DefaultDynamicVariables { get; set; }

        /// <summary>
        /// A list of MCPs to use for this LLM.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mcps")]
        public global::System.Collections.Generic.IList<global::RetellAI.Mcp>? Mcps { get; set; }

        /// <summary>
        /// Whether this Retell LLM is used for warm transfer. Can only be set at creation, and is ignored on update.<br/>
        /// Example: false
        /// </summary>
        /// <example>false</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_transfer_llm")]
        public bool? IsTransferLlm { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RetellLlmRequestVariant2" /> class.
        /// </summary>
        /// <param name="generalPrompt">
        /// General prompt appended to system prompt no matter what state the agent is in.<br/>
        /// - System prompt (with state) = general prompt + state prompt.<br/>
        /// - System prompt (no state) = general prompt.<br/>
        /// Example: You are ...
        /// </param>
        /// <param name="voicePrompt">
        /// Prompt for the voice model when model_config.type is duplex: the agent's persona, speaking style, and when to hand a request to the backend. general_prompt is the backend's prompt, so put procedures, tool rules, and business facts there. At most 15,000 tokens. Required for duplex. Kept when you switch models.<br/>
        /// Example: You are a friendly voice assistant for ...
        /// </param>
        /// <param name="startingState">
        /// Name of the starting state. Required if states is not empty.<br/>
        /// Example: information_collection
        /// </param>
        /// <param name="defaultDynamicVariables">
        /// Default dynamic variables represented as key-value pairs of strings. These are injected into your Retell LLM prompt and tool description when specific values are not provided in a request. Only applicable for Retell LLM.<br/>
        /// Example: {"customer_name":"John Doe"}
        /// </param>
        /// <param name="mcps">
        /// A list of MCPs to use for this LLM.
        /// </param>
        /// <param name="isTransferLlm">
        /// Whether this Retell LLM is used for warm transfer. Can only be set at creation, and is ignored on update.<br/>
        /// Example: false
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RetellLlmRequestVariant2(
            string? generalPrompt,
            string? voicePrompt,
            string? startingState,
            global::System.Collections.Generic.Dictionary<string, string>? defaultDynamicVariables,
            global::System.Collections.Generic.IList<global::RetellAI.Mcp>? mcps,
            bool? isTransferLlm)
        {
            this.GeneralPrompt = generalPrompt;
            this.VoicePrompt = voicePrompt;
            this.StartingState = startingState;
            this.DefaultDynamicVariables = defaultDynamicVariables;
            this.Mcps = mcps;
            this.IsTransferLlm = isTransferLlm;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RetellLlmRequestVariant2" /> class.
        /// </summary>
        public RetellLlmRequestVariant2()
        {
        }

    }
}