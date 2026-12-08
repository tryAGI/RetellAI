
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// Independently selectable handbook prompts for voice agents. An empty object enables the Retell-provided prompt. Set custom_prompt to use custom instructions, or omit a handbook to disable it.
    /// </summary>
    public sealed partial class VoiceHandbookConfig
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
        [global::System.Text.Json.Serialization.JsonPropertyName("natural_filler_words")]
        public global::RetellAI.HandbookEntryConfig? NaturalFillerWords { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("high_empathy")]
        public global::RetellAI.HandbookEntryConfig? HighEmpathy { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("echo_verification")]
        public global::RetellAI.HandbookEntryConfig? EchoVerification { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("nato_phonetic_alphabet")]
        public global::RetellAI.HandbookEntryConfig? NatoPhoneticAlphabet { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("speech_normalization")]
        public global::RetellAI.HandbookEntryConfig? SpeechNormalization { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("smart_matching")]
        public global::RetellAI.HandbookEntryConfig? SmartMatching { get; set; }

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
        /// Initializes a new instance of the <see cref="VoiceHandbookConfig" /> class.
        /// </summary>
        /// <param name="customerSupport">
        /// Configuration for an enabled handbook. Omit custom_prompt or set it to null to use the Retell-provided prompt. An empty string intentionally injects no prompt for this handbook.
        /// </param>
        /// <param name="conversational">
        /// Configuration for an enabled handbook. Omit custom_prompt or set it to null to use the Retell-provided prompt. An empty string intentionally injects no prompt for this handbook.
        /// </param>
        /// <param name="naturalFillerWords"></param>
        /// <param name="highEmpathy"></param>
        /// <param name="echoVerification"></param>
        /// <param name="natoPhoneticAlphabet"></param>
        /// <param name="speechNormalization"></param>
        /// <param name="smartMatching"></param>
        /// <param name="aiDisclosure"></param>
        /// <param name="scopeBoundaries"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public VoiceHandbookConfig(
            global::RetellAI.HandbookEntryConfig? customerSupport,
            global::RetellAI.HandbookEntryConfig? conversational,
            global::RetellAI.HandbookEntryConfig? naturalFillerWords,
            global::RetellAI.HandbookEntryConfig? highEmpathy,
            global::RetellAI.HandbookEntryConfig? echoVerification,
            global::RetellAI.HandbookEntryConfig? natoPhoneticAlphabet,
            global::RetellAI.HandbookEntryConfig? speechNormalization,
            global::RetellAI.HandbookEntryConfig? smartMatching,
            global::RetellAI.HandbookEntryConfig? aiDisclosure,
            global::RetellAI.HandbookEntryConfig? scopeBoundaries)
        {
            this.CustomerSupport = customerSupport;
            this.Conversational = conversational;
            this.NaturalFillerWords = naturalFillerWords;
            this.HighEmpathy = highEmpathy;
            this.EchoVerification = echoVerification;
            this.NatoPhoneticAlphabet = natoPhoneticAlphabet;
            this.SpeechNormalization = speechNormalization;
            this.SmartMatching = smartMatching;
            this.AiDisclosure = aiDisclosure;
            this.ScopeBoundaries = scopeBoundaries;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="VoiceHandbookConfig" /> class.
        /// </summary>
        public VoiceHandbookConfig()
        {
        }

    }
}