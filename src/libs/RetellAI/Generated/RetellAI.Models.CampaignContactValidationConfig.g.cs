
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CampaignContactValidationConfig
    {
        /// <summary>
        /// Exclude contacts marked do not call in Retell Contacts.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("internal_dnc")]
        public bool? InternalDnc { get; set; }

        /// <summary>
        /// Do-not-call registry scrub scope.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dnc")]
        public global::RetellAI.CampaignContactValidationConfigDnc? Dnc { get; set; }

        /// <summary>
        /// Mobile is never filterable.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("line_type")]
        public global::RetellAI.CampaignContactValidationConfigLineType? LineType { get; set; }

        /// <summary>
        /// Cross-check against TCPA litigation databases.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tcpa")]
        public bool? Tcpa { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rnd")]
        public global::RetellAI.CampaignContactValidationConfigRnd? Rnd { get; set; }

        /// <summary>
        /// Extra contact fields to dedup on.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("additional_dedup")]
        public global::System.Collections.Generic.IList<string>? AdditionalDedup { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignContactValidationConfig" /> class.
        /// </summary>
        /// <param name="internalDnc">
        /// Exclude contacts marked do not call in Retell Contacts.
        /// </param>
        /// <param name="dnc">
        /// Do-not-call registry scrub scope.
        /// </param>
        /// <param name="lineType">
        /// Mobile is never filterable.
        /// </param>
        /// <param name="tcpa">
        /// Cross-check against TCPA litigation databases.
        /// </param>
        /// <param name="rnd"></param>
        /// <param name="additionalDedup">
        /// Extra contact fields to dedup on.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignContactValidationConfig(
            bool? internalDnc,
            global::RetellAI.CampaignContactValidationConfigDnc? dnc,
            global::RetellAI.CampaignContactValidationConfigLineType? lineType,
            bool? tcpa,
            global::RetellAI.CampaignContactValidationConfigRnd? rnd,
            global::System.Collections.Generic.IList<string>? additionalDedup)
        {
            this.InternalDnc = internalDnc;
            this.Dnc = dnc;
            this.LineType = lineType;
            this.Tcpa = tcpa;
            this.Rnd = rnd;
            this.AdditionalDedup = additionalDedup;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignContactValidationConfig" /> class.
        /// </summary>
        public CampaignContactValidationConfig()
        {
        }

    }
}