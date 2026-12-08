
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CampaignSequenceAttempt
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("delay_ms")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double DelayMs { get; set; }

        /// <summary>
        /// Voice-only; ignored on sms nodes.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voicemail_override")]
        public global::RetellAI.CampaignSequenceAttemptVoicemailOverride? VoicemailOverride { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignSequenceAttempt" /> class.
        /// </summary>
        /// <param name="delayMs"></param>
        /// <param name="voicemailOverride">
        /// Voice-only; ignored on sms nodes.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignSequenceAttempt(
            double delayMs,
            global::RetellAI.CampaignSequenceAttemptVoicemailOverride? voicemailOverride)
        {
            this.DelayMs = delayMs;
            this.VoicemailOverride = voicemailOverride;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignSequenceAttempt" /> class.
        /// </summary>
        public CampaignSequenceAttempt()
        {
        }

    }
}