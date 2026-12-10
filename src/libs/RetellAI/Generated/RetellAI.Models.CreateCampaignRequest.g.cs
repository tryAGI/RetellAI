
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateCampaignRequest
    {
        /// <summary>
        /// Name of the campaign. Only used for your own reference.<br/>
        /// Example: Q3 Solar Outbound
        /// </summary>
        /// <example>Q3 Solar Outbound</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// one_time dials a fixed enrolled list and completes. always_on stays running and enrolls contacts as they are created or updated.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("campaign_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.CreateCampaignRequestCampaignTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::RetellAI.CreateCampaignRequestCampaignType CampaignType { get; set; }

        /// <summary>
        /// Creation-wizard page the draft is parked on. A bookmark only - the server does not enforce step ordering.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("draft_step")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.CreateCampaignRequestDraftStepJsonConverter))]
        public global::RetellAI.CreateCampaignRequestDraftStep? DraftStep { get; set; }

        /// <summary>
        /// The numbers the campaign dials from, how it picks one, and how fast it dials. On update an omitted field is kept and null clears it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("number_config")]
        public global::RetellAI.CampaignNumberConfig? NumberConfig { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("campaign_contact_validation_config")]
        public global::RetellAI.CampaignContactValidationConfig? CampaignContactValidationConfig { get; set; }

        /// <summary>
        /// Which contacts the campaign enrolls.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("contact_source")]
        public global::RetellAI.CampaignContactSource? ContactSource { get; set; }

        /// <summary>
        /// Sequence fields, all optional. Omitted fields stay unchanged, null clears an optional field.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sequence")]
        public global::RetellAI.CampaignSequenceInput? Sequence { get; set; }

        /// <summary>
        /// Launch the campaign in this request, now or at schedule_timestamp. Omit to create a draft, which places no calls until launch-campaign launches it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("schedule_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.CreateCampaignRequestScheduleTypeJsonConverter))]
        public global::RetellAI.CreateCampaignRequestScheduleType? ScheduleType { get; set; }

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
        /// Initializes a new instance of the <see cref="CreateCampaignRequest" /> class.
        /// </summary>
        /// <param name="name">
        /// Name of the campaign. Only used for your own reference.<br/>
        /// Example: Q3 Solar Outbound
        /// </param>
        /// <param name="campaignType">
        /// one_time dials a fixed enrolled list and completes. always_on stays running and enrolls contacts as they are created or updated.
        /// </param>
        /// <param name="draftStep">
        /// Creation-wizard page the draft is parked on. A bookmark only - the server does not enforce step ordering.
        /// </param>
        /// <param name="numberConfig">
        /// The numbers the campaign dials from, how it picks one, and how fast it dials. On update an omitted field is kept and null clears it.
        /// </param>
        /// <param name="campaignContactValidationConfig"></param>
        /// <param name="contactSource">
        /// Which contacts the campaign enrolls.
        /// </param>
        /// <param name="sequence">
        /// Sequence fields, all optional. Omitted fields stay unchanged, null clears an optional field.
        /// </param>
        /// <param name="scheduleType">
        /// Launch the campaign in this request, now or at schedule_timestamp. Omit to create a draft, which places no calls until launch-campaign launches it.
        /// </param>
        /// <param name="scheduleTimestamp">
        /// Unix timestamp in milliseconds. Required when schedule_type is scheduled; must be in the future.<br/>
        /// Example: 1735718400000
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateCampaignRequest(
            string name,
            global::RetellAI.CreateCampaignRequestCampaignType campaignType,
            global::RetellAI.CreateCampaignRequestDraftStep? draftStep,
            global::RetellAI.CampaignNumberConfig? numberConfig,
            global::RetellAI.CampaignContactValidationConfig? campaignContactValidationConfig,
            global::RetellAI.CampaignContactSource? contactSource,
            global::RetellAI.CampaignSequenceInput? sequence,
            global::RetellAI.CreateCampaignRequestScheduleType? scheduleType,
            double? scheduleTimestamp)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.CampaignType = campaignType;
            this.DraftStep = draftStep;
            this.NumberConfig = numberConfig;
            this.CampaignContactValidationConfig = campaignContactValidationConfig;
            this.ContactSource = contactSource;
            this.Sequence = sequence;
            this.ScheduleType = scheduleType;
            this.ScheduleTimestamp = scheduleTimestamp;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateCampaignRequest" /> class.
        /// </summary>
        public CreateCampaignRequest()
        {
        }

    }
}