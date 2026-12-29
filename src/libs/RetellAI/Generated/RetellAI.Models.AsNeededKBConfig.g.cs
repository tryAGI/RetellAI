
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AsNeededKBConfig
    {
        /// <summary>
        /// When the agent should search the as-needed knowledge bases. Added to the search tool description.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("when_to_search")]
        public string? WhenToSearch { get; set; }

        /// <summary>
        /// If true, the agent speaks while the search runs.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("speak_during_execution")]
        public bool? SpeakDuringExecution { get; set; }

        /// <summary>
        /// Type of execution message. "prompt" means the agent will use execution_message_description as a prompt to generate the message. "static_text" means the agent will speak the execution_message_description directly. Defaults to "prompt".
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("execution_message_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.AsNeededKBConfigExecutionMessageTypeJsonConverter))]
        public global::RetellAI.AsNeededKBConfigExecutionMessageType? ExecutionMessageType { get; set; }

        /// <summary>
        /// The message for the agent to speak while the search runs.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("execution_message_description")]
        public string? ExecutionMessageDescription { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AsNeededKBConfig" /> class.
        /// </summary>
        /// <param name="whenToSearch">
        /// When the agent should search the as-needed knowledge bases. Added to the search tool description.
        /// </param>
        /// <param name="speakDuringExecution">
        /// If true, the agent speaks while the search runs.
        /// </param>
        /// <param name="executionMessageType">
        /// Type of execution message. "prompt" means the agent will use execution_message_description as a prompt to generate the message. "static_text" means the agent will speak the execution_message_description directly. Defaults to "prompt".
        /// </param>
        /// <param name="executionMessageDescription">
        /// The message for the agent to speak while the search runs.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AsNeededKBConfig(
            string? whenToSearch,
            bool? speakDuringExecution,
            global::RetellAI.AsNeededKBConfigExecutionMessageType? executionMessageType,
            string? executionMessageDescription)
        {
            this.WhenToSearch = whenToSearch;
            this.SpeakDuringExecution = speakDuringExecution;
            this.ExecutionMessageType = executionMessageType;
            this.ExecutionMessageDescription = executionMessageDescription;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AsNeededKBConfig" /> class.
        /// </summary>
        public AsNeededKBConfig()
        {
        }

    }
}