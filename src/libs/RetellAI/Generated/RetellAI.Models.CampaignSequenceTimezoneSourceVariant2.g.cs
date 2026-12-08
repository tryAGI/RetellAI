
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CampaignSequenceTimezoneSourceVariant2
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.CampaignSequenceTimezoneSourceVariant2TypeJsonConverter))]
        public global::RetellAI.CampaignSequenceTimezoneSourceVariant2Type Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("variable_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string VariableName { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignSequenceTimezoneSourceVariant2" /> class.
        /// </summary>
        /// <param name="variableName"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignSequenceTimezoneSourceVariant2(
            string variableName,
            global::RetellAI.CampaignSequenceTimezoneSourceVariant2Type type)
        {
            this.Type = type;
            this.VariableName = variableName ?? throw new global::System.ArgumentNullException(nameof(variableName));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignSequenceTimezoneSourceVariant2" /> class.
        /// </summary>
        public CampaignSequenceTimezoneSourceVariant2()
        {
        }

    }
}