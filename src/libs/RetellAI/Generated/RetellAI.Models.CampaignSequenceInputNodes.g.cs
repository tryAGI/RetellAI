
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// Nodes keyed by campaign_sequence_node_id. A complete node replaces or adds that node, null deletes it, and omitted nodes remain unchanged.
    /// </summary>
    public sealed partial class CampaignSequenceInputNodes
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}