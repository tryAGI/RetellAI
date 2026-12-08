
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// A window on one day of the week, from start to end in minutes after midnight. 1440 is the end of the day, and start must be less than end.
    /// </summary>
    public sealed partial class CampaignSequenceContactWindowRule
    {
        /// <summary>
        /// Day of week. Matches server-side DayOfWeek enum.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("day")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.DayOfWeekJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::RetellAI.DayOfWeek Day { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Start { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int End { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignSequenceContactWindowRule" /> class.
        /// </summary>
        /// <param name="day">
        /// Day of week. Matches server-side DayOfWeek enum.
        /// </param>
        /// <param name="start"></param>
        /// <param name="end"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignSequenceContactWindowRule(
            global::RetellAI.DayOfWeek day,
            int start,
            int end)
        {
            this.Day = day;
            this.Start = start;
            this.End = end;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignSequenceContactWindowRule" /> class.
        /// </summary>
        public CampaignSequenceContactWindowRule()
        {
        }

    }
}