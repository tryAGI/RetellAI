
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CampaignSequenceElseOutcomeVariant2TransitionCondition
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.CampaignSequenceElseOutcomeVariant2TransitionConditionTypeJsonConverter))]
        public global::RetellAI.CampaignSequenceElseOutcomeVariant2TransitionConditionType Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.CampaignSequenceElseOutcomeVariant2TransitionConditionPromptJsonConverter))]
        public global::RetellAI.CampaignSequenceElseOutcomeVariant2TransitionConditionPrompt Prompt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignSequenceElseOutcomeVariant2TransitionCondition" /> class.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="prompt"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignSequenceElseOutcomeVariant2TransitionCondition(
            global::RetellAI.CampaignSequenceElseOutcomeVariant2TransitionConditionType type,
            global::RetellAI.CampaignSequenceElseOutcomeVariant2TransitionConditionPrompt prompt)
        {
            this.Type = type;
            this.Prompt = prompt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignSequenceElseOutcomeVariant2TransitionCondition" /> class.
        /// </summary>
        public CampaignSequenceElseOutcomeVariant2TransitionCondition()
        {
        }

    }
}