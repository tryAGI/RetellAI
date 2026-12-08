
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// Independently selectable handbook prompts for chat agents. Only the listed chat-supported handbooks are accepted. An empty object enables the Retell-provided prompt. Set custom_prompt to use custom instructions, or omit a handbook to disable it.
    /// </summary>
    public sealed partial class ChatHandbookConfig
    {
        /// <summary>
        /// Configuration for an enabled handbook. Omit custom_prompt or set it to null to use the Retell-provided prompt. An empty string intentionally injects no prompt for this handbook.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("customer_support")]
        public global::RetellAI.HandbookEntryConfig? CustomerSupport { get; set; }

        /// <summary>
        /// Configuration for an enabled handbook. Omit custom_prompt or set it to null to use the Retell-provided prompt. An empty string intentionally injects no prompt for this handbook.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("conversational")]
        public global::RetellAI.HandbookEntryConfig? Conversational { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("high_empathy")]
        public global::RetellAI.HandbookEntryConfig? HighEmpathy { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ai_disclosure")]
        public global::RetellAI.HandbookEntryConfig? AiDisclosure { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope_boundaries")]
        public global::RetellAI.HandbookEntryConfig? ScopeBoundaries { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ChatHandbookConfig" /> class.
        /// </summary>
        /// <param name="customerSupport">
        /// Configuration for an enabled handbook. Omit custom_prompt or set it to null to use the Retell-provided prompt. An empty string intentionally injects no prompt for this handbook.
        /// </param>
        /// <param name="conversational">
        /// Configuration for an enabled handbook. Omit custom_prompt or set it to null to use the Retell-provided prompt. An empty string intentionally injects no prompt for this handbook.
        /// </param>
        /// <param name="highEmpathy"></param>
        /// <param name="aiDisclosure"></param>
        /// <param name="scopeBoundaries"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ChatHandbookConfig(
            global::RetellAI.HandbookEntryConfig? customerSupport,
            global::RetellAI.HandbookEntryConfig? conversational,
            global::RetellAI.HandbookEntryConfig? highEmpathy,
            global::RetellAI.HandbookEntryConfig? aiDisclosure,
            global::RetellAI.HandbookEntryConfig? scopeBoundaries)
        {
            this.CustomerSupport = customerSupport;
            this.Conversational = conversational;
            this.HighEmpathy = highEmpathy;
            this.AiDisclosure = aiDisclosure;
            this.ScopeBoundaries = scopeBoundaries;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ChatHandbookConfig" /> class.
        /// </summary>
        public ChatHandbookConfig()
        {
        }

    }
}