
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// Voice-only; ignored on sms nodes.
    /// </summary>
    public sealed partial class CampaignSequenceAttemptVoicemailOverride
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("action")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.VoicemailActionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::RetellAI.VoicemailAction Action { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("detection_prompt")]
        public string? DetectionPrompt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignSequenceAttemptVoicemailOverride" /> class.
        /// </summary>
        /// <param name="action"></param>
        /// <param name="detectionPrompt"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignSequenceAttemptVoicemailOverride(
            global::RetellAI.VoicemailAction action,
            string? detectionPrompt)
        {
            this.Action = action;
            this.DetectionPrompt = detectionPrompt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignSequenceAttemptVoicemailOverride" /> class.
        /// </summary>
        public CampaignSequenceAttemptVoicemailOverride()
        {
        }

    }
}