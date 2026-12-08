
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CampaignSequenceHolidayExclusion
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.CampaignSequenceHolidayExclusionTypeJsonConverter))]
        public global::RetellAI.CampaignSequenceHolidayExclusionType Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dates")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::System.DateTime> Dates { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignSequenceHolidayExclusion" /> class.
        /// </summary>
        /// <param name="dates"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignSequenceHolidayExclusion(
            global::System.Collections.Generic.IList<global::System.DateTime> dates,
            global::RetellAI.CampaignSequenceHolidayExclusionType type)
        {
            this.Type = type;
            this.Dates = dates ?? throw new global::System.ArgumentNullException(nameof(dates));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignSequenceHolidayExclusion" /> class.
        /// </summary>
        public CampaignSequenceHolidayExclusion()
        {
        }

    }
}