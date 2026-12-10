
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class NodeTransitionMessageVariant2
    {
        /// <summary>
        /// Id of the edge that this transition followed. Set only on normal transitions.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("edge_id")]
        public string? EdgeId { get; set; }

        /// <summary>
        /// Id of the go-back condition that this transition met. Set only on global_go_back transitions.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("go_back_condition_id")]
        public string? GoBackConditionId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeTransitionMessageVariant2" /> class.
        /// </summary>
        /// <param name="edgeId">
        /// Id of the edge that this transition followed. Set only on normal transitions.
        /// </param>
        /// <param name="goBackConditionId">
        /// Id of the go-back condition that this transition met. Set only on global_go_back transitions.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public NodeTransitionMessageVariant2(
            string? edgeId,
            string? goBackConditionId)
        {
            this.EdgeId = edgeId;
            this.GoBackConditionId = goBackConditionId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeTransitionMessageVariant2" /> class.
        /// </summary>
        public NodeTransitionMessageVariant2()
        {
        }

    }
}