
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CampaignResponse
    {
        /// <summary>
        /// Unique id of the campaign.<br/>
        /// Example: campaign_dbcc4412483ebfc348abb
        /// </summary>
        /// <example>campaign_dbcc4412483ebfc348abb</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("campaign_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CampaignId { get; set; }

        /// <summary>
        /// Name of the campaign.<br/>
        /// Example: Q3 Solar Outbound
        /// </summary>
        /// <example>Q3 Solar Outbound</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("campaign_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.CampaignResponseCampaignTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::RetellAI.CampaignResponseCampaignType CampaignType { get; set; }

        /// <summary>
        /// launching lasts from launch until enrollment ends, when the campaign becomes running or scheduled. stopped and completed are terminal. Re-running a campaign means duplicating it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.CampaignResponseStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::RetellAI.CampaignResponseStatus Status { get; set; }

        /// <summary>
        /// Creation-wizard page the draft is parked on. Present only while status is draft, and only a bookmark - the server does not enforce step ordering.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("draft_step")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.CampaignResponseDraftStepJsonConverter))]
        public global::RetellAI.CampaignResponseDraftStep? DraftStep { get; set; }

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
        /// When the campaign is armed to start, as a Unix timestamp in milliseconds. Written once by launch, so it is absent while the campaign is a draft.<br/>
        /// Example: 1735718400000
        /// </summary>
        /// <example>1735718400000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("scheduled_timestamp")]
        public double? ScheduledTimestamp { get; set; }

        /// <summary>
        /// Example: 1735700000000
        /// </summary>
        /// <example>1735700000000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_timestamp")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double CreatedTimestamp { get; set; }

        /// <summary>
        /// Example: 1735700500000
        /// </summary>
        /// <example>1735700500000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_modified_timestamp")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double UserModifiedTimestamp { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignResponse" /> class.
        /// </summary>
        /// <param name="campaignId">
        /// Unique id of the campaign.<br/>
        /// Example: campaign_dbcc4412483ebfc348abb
        /// </param>
        /// <param name="name">
        /// Name of the campaign.<br/>
        /// Example: Q3 Solar Outbound
        /// </param>
        /// <param name="campaignType"></param>
        /// <param name="status">
        /// launching lasts from launch until enrollment ends, when the campaign becomes running or scheduled. stopped and completed are terminal. Re-running a campaign means duplicating it.
        /// </param>
        /// <param name="createdTimestamp">
        /// Example: 1735700000000
        /// </param>
        /// <param name="userModifiedTimestamp">
        /// Example: 1735700500000
        /// </param>
        /// <param name="draftStep">
        /// Creation-wizard page the draft is parked on. Present only while status is draft, and only a bookmark - the server does not enforce step ordering.
        /// </param>
        /// <param name="numberConfig">
        /// The numbers the campaign dials from, how it picks one, and how fast it dials. On update an omitted field is kept and null clears it.
        /// </param>
        /// <param name="campaignContactValidationConfig"></param>
        /// <param name="contactSource">
        /// Which contacts the campaign enrolls.
        /// </param>
        /// <param name="scheduledTimestamp">
        /// When the campaign is armed to start, as a Unix timestamp in milliseconds. Written once by launch, so it is absent while the campaign is a draft.<br/>
        /// Example: 1735718400000
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignResponse(
            string campaignId,
            string name,
            global::RetellAI.CampaignResponseCampaignType campaignType,
            global::RetellAI.CampaignResponseStatus status,
            double createdTimestamp,
            double userModifiedTimestamp,
            global::RetellAI.CampaignResponseDraftStep? draftStep,
            global::RetellAI.CampaignNumberConfig? numberConfig,
            global::RetellAI.CampaignContactValidationConfig? campaignContactValidationConfig,
            global::RetellAI.CampaignContactSource? contactSource,
            double? scheduledTimestamp)
        {
            this.CampaignId = campaignId ?? throw new global::System.ArgumentNullException(nameof(campaignId));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.CampaignType = campaignType;
            this.Status = status;
            this.DraftStep = draftStep;
            this.NumberConfig = numberConfig;
            this.CampaignContactValidationConfig = campaignContactValidationConfig;
            this.ContactSource = contactSource;
            this.ScheduledTimestamp = scheduledTimestamp;
            this.CreatedTimestamp = createdTimestamp;
            this.UserModifiedTimestamp = userModifiedTimestamp;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignResponse" /> class.
        /// </summary>
        public CampaignResponse()
        {
        }

    }
}