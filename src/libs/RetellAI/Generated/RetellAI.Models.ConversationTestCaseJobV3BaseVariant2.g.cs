
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ConversationTestCaseJobV3BaseVariant2
    {
        /// <summary>
        /// Why the conversation ended.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_reason")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.ConversationTestCaseJobV3BaseVariant2EndReasonJsonConverter))]
        public global::RetellAI.ConversationTestCaseJobV3BaseVariant2EndReason? EndReason { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("eval_criteria_results")]
        public global::System.Collections.Generic.IList<global::RetellAI.ConversationTestCaseJobV3BaseVariant2EvalCriteriaResult>? EvalCriteriaResults { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ConversationTestCaseJobV3BaseVariant2" /> class.
        /// </summary>
        /// <param name="endReason">
        /// Why the conversation ended.
        /// </param>
        /// <param name="evalCriteriaResults"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ConversationTestCaseJobV3BaseVariant2(
            global::RetellAI.ConversationTestCaseJobV3BaseVariant2EndReason? endReason,
            global::System.Collections.Generic.IList<global::RetellAI.ConversationTestCaseJobV3BaseVariant2EvalCriteriaResult>? evalCriteriaResults)
        {
            this.EndReason = endReason;
            this.EvalCriteriaResults = evalCriteriaResults;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ConversationTestCaseJobV3BaseVariant2" /> class.
        /// </summary>
        public ConversationTestCaseJobV3BaseVariant2()
        {
        }

    }
}