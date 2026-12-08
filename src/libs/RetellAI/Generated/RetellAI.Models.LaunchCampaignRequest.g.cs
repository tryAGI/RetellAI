
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class LaunchCampaignRequest
    {
        /// <summary>
        /// Required - there is no implicit immediate dial.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("schedule_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.LaunchCampaignRequestScheduleTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::RetellAI.LaunchCampaignRequestScheduleType ScheduleType { get; set; }

        /// <summary>
        /// Unix timestamp in milliseconds. Required when schedule_type is scheduled; must be in the future.<br/>
        /// Example: 1735718400000
        /// </summary>
        /// <example>1735718400000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("schedule_timestamp")]
        public double? ScheduleTimestamp { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="LaunchCampaignRequest" /> class.
        /// </summary>
        /// <param name="scheduleType">
        /// Required - there is no implicit immediate dial.
        /// </param>
        /// <param name="scheduleTimestamp">
        /// Unix timestamp in milliseconds. Required when schedule_type is scheduled; must be in the future.<br/>
        /// Example: 1735718400000
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public LaunchCampaignRequest(
            global::RetellAI.LaunchCampaignRequestScheduleType scheduleType,
            double? scheduleTimestamp)
        {
            this.ScheduleType = scheduleType;
            this.ScheduleTimestamp = scheduleTimestamp;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LaunchCampaignRequest" /> class.
        /// </summary>
        public LaunchCampaignRequest()
        {
        }

    }
}