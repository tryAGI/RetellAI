
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// The campaign, as JSON. The create-campaign body without campaign_type and contact_source, plus the column mapping and the launch schedule. number_config needs number_pool and number_rotation_mode.
    /// </summary>
    public sealed partial class UploadAndLaunchCampaignRequestCampaign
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
        /// CSV headers mapped to contact fields. field_name is the contact field and external_field_name is the CSV header. Exactly one mapping must target phone_number. Unmapped columns become per-row dynamic variables.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("column_mapping")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::RetellAI.CRMSyncMapping> ColumnMapping { get; set; }

        /// <summary>
        /// Sequence fields, all optional. Omitted fields stay unchanged, null clears an optional field.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sequence")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::RetellAI.CampaignSequenceInput Sequence { get; set; }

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
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("schedule_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.UploadAndLaunchCampaignRequestCampaignScheduleTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::RetellAI.UploadAndLaunchCampaignRequestCampaignScheduleType ScheduleType { get; set; }

        /// <summary>
        /// Unix timestamp in milliseconds. Required when schedule_type is scheduled; must be in the future.<br/>
        /// Example: 1735718400000
        /// </summary>
        /// <example>1735718400000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("schedule_timestamp")]
        public double? ScheduleTimestamp { get; set; }

        /// <summary>
        /// Country for parsing phone numbers without a country code. Defaults to US.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("default_country")]
        public string? DefaultCountry { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UploadAndLaunchCampaignRequestCampaign" /> class.
        /// </summary>
        /// <param name="name">
        /// Name of the campaign. Only used for your own reference.<br/>
        /// Example: Q3 Solar Outbound
        /// </param>
        /// <param name="columnMapping">
        /// CSV headers mapped to contact fields. field_name is the contact field and external_field_name is the CSV header. Exactly one mapping must target phone_number. Unmapped columns become per-row dynamic variables.
        /// </param>
        /// <param name="sequence">
        /// Sequence fields, all optional. Omitted fields stay unchanged, null clears an optional field.
        /// </param>
        /// <param name="scheduleType"></param>
        /// <param name="numberConfig">
        /// The numbers the campaign dials from, how it picks one, and how fast it dials. On update an omitted field is kept and null clears it.
        /// </param>
        /// <param name="campaignContactValidationConfig"></param>
        /// <param name="scheduleTimestamp">
        /// Unix timestamp in milliseconds. Required when schedule_type is scheduled; must be in the future.<br/>
        /// Example: 1735718400000
        /// </param>
        /// <param name="defaultCountry">
        /// Country for parsing phone numbers without a country code. Defaults to US.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UploadAndLaunchCampaignRequestCampaign(
            string name,
            global::System.Collections.Generic.IList<global::RetellAI.CRMSyncMapping> columnMapping,
            global::RetellAI.CampaignSequenceInput sequence,
            global::RetellAI.UploadAndLaunchCampaignRequestCampaignScheduleType scheduleType,
            global::RetellAI.CampaignNumberConfig? numberConfig,
            global::RetellAI.CampaignContactValidationConfig? campaignContactValidationConfig,
            double? scheduleTimestamp,
            string? defaultCountry)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.ColumnMapping = columnMapping ?? throw new global::System.ArgumentNullException(nameof(columnMapping));
            this.Sequence = sequence ?? throw new global::System.ArgumentNullException(nameof(sequence));
            this.NumberConfig = numberConfig;
            this.CampaignContactValidationConfig = campaignContactValidationConfig;
            this.ScheduleType = scheduleType;
            this.ScheduleTimestamp = scheduleTimestamp;
            this.DefaultCountry = defaultCountry;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UploadAndLaunchCampaignRequestCampaign" /> class.
        /// </summary>
        public UploadAndLaunchCampaignRequestCampaign()
        {
        }

    }
}