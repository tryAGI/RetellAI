
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CampaignWithSequenceResponseVariant2
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sequence")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::RetellAI.CampaignSequence Sequence { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignWithSequenceResponseVariant2" /> class.
        /// </summary>
        /// <param name="sequence"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignWithSequenceResponseVariant2(
            global::RetellAI.CampaignSequence sequence)
        {
            this.Sequence = sequence ?? throw new global::System.ArgumentNullException(nameof(sequence));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignWithSequenceResponseVariant2" /> class.
        /// </summary>
        public CampaignWithSequenceResponseVariant2()
        {
        }

    }
}