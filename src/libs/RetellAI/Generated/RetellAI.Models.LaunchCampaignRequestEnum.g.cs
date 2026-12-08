
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class LaunchCampaignRequestEnum
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("schedule_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.LaunchCampaignRequestEnumScheduleTypeJsonConverter))]
        public global::RetellAI.LaunchCampaignRequestEnumScheduleType? ScheduleType { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="LaunchCampaignRequestEnum" /> class.
        /// </summary>
        /// <param name="scheduleType"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public LaunchCampaignRequestEnum(
            global::RetellAI.LaunchCampaignRequestEnumScheduleType? scheduleType)
        {
            this.ScheduleType = scheduleType;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LaunchCampaignRequestEnum" /> class.
        /// </summary>
        public LaunchCampaignRequestEnum()
        {
        }

    }
}