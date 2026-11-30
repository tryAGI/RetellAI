
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// Accuracy of the agent's transcription of the caller. Free. Omitted when the caller said nothing.
    /// </summary>
    public sealed partial class AudioTestCasePerformanceMetricsVariant2Transcription
    {
        /// <summary>
        /// Word error rate of the agent's transcription against what the caller said. Words missing from the end of a caller utterance are not counted, since the caller may have been cut off before saying them.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("wer")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Wer { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AudioTestCasePerformanceMetricsVariant2Transcription" /> class.
        /// </summary>
        /// <param name="wer">
        /// Word error rate of the agent's transcription against what the caller said. Words missing from the end of a caller utterance are not counted, since the caller may have been cut off before saying them.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AudioTestCasePerformanceMetricsVariant2Transcription(
            double wer)
        {
            this.Wer = wer;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AudioTestCasePerformanceMetricsVariant2Transcription" /> class.
        /// </summary>
        public AudioTestCasePerformanceMetricsVariant2Transcription()
        {
        }

    }
}