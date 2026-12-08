
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// Do-not-call registry scrub scope.
    /// </summary>
    public sealed partial class CampaignContactValidationConfigDnc
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("federal")]
        public bool? Federal { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("states")]
        public bool? States { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignContactValidationConfigDnc" /> class.
        /// </summary>
        /// <param name="federal"></param>
        /// <param name="states"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignContactValidationConfigDnc(
            bool? federal,
            bool? states)
        {
            this.Federal = federal;
            this.States = states;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignContactValidationConfigDnc" /> class.
        /// </summary>
        public CampaignContactValidationConfigDnc()
        {
        }

    }
}