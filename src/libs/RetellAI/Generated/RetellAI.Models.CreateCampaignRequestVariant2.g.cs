
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateCampaignRequestVariant2
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("schedule_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.CreateCampaignRequestVariant2ScheduleTypeJsonConverter))]
        public global::RetellAI.CreateCampaignRequestVariant2ScheduleType ScheduleType { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateCampaignRequestVariant2" /> class.
        /// </summary>
        /// <param name="scheduleType"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateCampaignRequestVariant2(
            global::RetellAI.CreateCampaignRequestVariant2ScheduleType scheduleType)
        {
            this.ScheduleType = scheduleType;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateCampaignRequestVariant2" /> class.
        /// </summary>
        public CreateCampaignRequestVariant2()
        {
        }

    }
}