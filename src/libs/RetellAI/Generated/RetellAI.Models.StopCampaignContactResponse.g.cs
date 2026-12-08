
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class StopCampaignContactResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("campaign_contact_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CampaignContactId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stage")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.StopCampaignContactResponseStageJsonConverter))]
        public global::RetellAI.StopCampaignContactResponseStage Stage { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="StopCampaignContactResponse" /> class.
        /// </summary>
        /// <param name="campaignContactId"></param>
        /// <param name="stage"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public StopCampaignContactResponse(
            string campaignContactId,
            global::RetellAI.StopCampaignContactResponseStage stage)
        {
            this.CampaignContactId = campaignContactId ?? throw new global::System.ArgumentNullException(nameof(campaignContactId));
            this.Stage = stage;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="StopCampaignContactResponse" /> class.
        /// </summary>
        public StopCampaignContactResponse()
        {
        }

    }
}