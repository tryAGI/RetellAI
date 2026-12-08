
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CampaignNumberPoolEntry
    {
        /// <summary>
        /// Countries and area codes this number serves.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("coverage")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::RetellAI.CampaignNumberPoolEntryCoverageItem> Coverage { get; set; }

        /// <summary>
        /// Whether this number also serves leads no coverage entry covers.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("others")]
        public bool? Others { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignNumberPoolEntry" /> class.
        /// </summary>
        /// <param name="coverage">
        /// Countries and area codes this number serves.
        /// </param>
        /// <param name="others">
        /// Whether this number also serves leads no coverage entry covers.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignNumberPoolEntry(
            global::System.Collections.Generic.IList<global::RetellAI.CampaignNumberPoolEntryCoverageItem> coverage,
            bool? others)
        {
            this.Coverage = coverage ?? throw new global::System.ArgumentNullException(nameof(coverage));
            this.Others = others;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignNumberPoolEntry" /> class.
        /// </summary>
        public CampaignNumberPoolEntry()
        {
        }

    }
}