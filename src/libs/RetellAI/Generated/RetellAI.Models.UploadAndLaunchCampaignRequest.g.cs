
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UploadAndLaunchCampaignRequest
    {
        /// <summary>
        /// The CSV, with a header row.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("file")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required byte[] File { get; set; }

        /// <summary>
        /// The CSV, with a header row.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("filename")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Filename { get; set; }

        /// <summary>
        /// The campaign, as JSON. The create-campaign body without campaign_type and contact_source, plus the column mapping and the launch schedule. number_config needs number_pool and number_rotation_mode.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("campaign")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::RetellAI.UploadAndLaunchCampaignRequestCampaign Campaign { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UploadAndLaunchCampaignRequest" /> class.
        /// </summary>
        /// <param name="file">
        /// The CSV, with a header row.
        /// </param>
        /// <param name="filename">
        /// The CSV, with a header row.
        /// </param>
        /// <param name="campaign">
        /// The campaign, as JSON. The create-campaign body without campaign_type and contact_source, plus the column mapping and the launch schedule. number_config needs number_pool and number_rotation_mode.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UploadAndLaunchCampaignRequest(
            byte[] file,
            string filename,
            global::RetellAI.UploadAndLaunchCampaignRequestCampaign campaign)
        {
            this.File = file ?? throw new global::System.ArgumentNullException(nameof(file));
            this.Filename = filename ?? throw new global::System.ArgumentNullException(nameof(filename));
            this.Campaign = campaign ?? throw new global::System.ArgumentNullException(nameof(campaign));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UploadAndLaunchCampaignRequest" /> class.
        /// </summary>
        public UploadAndLaunchCampaignRequest()
        {
        }

    }
}