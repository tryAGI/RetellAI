
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class StopCampaignResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("campaign_id")]
        public string? CampaignId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.StopCampaignResponseStatusJsonConverter))]
        public global::RetellAI.StopCampaignResponseStatus? Status { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="StopCampaignResponse" /> class.
        /// </summary>
        /// <param name="campaignId"></param>
        /// <param name="status"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public StopCampaignResponse(
            string? campaignId,
            global::RetellAI.StopCampaignResponseStatus? status)
        {
            this.CampaignId = campaignId;
            this.Status = status;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="StopCampaignResponse" /> class.
        /// </summary>
        public StopCampaignResponse()
        {
        }

    }
}