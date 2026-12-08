
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateCampaignRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Creation-wizard page the draft is parked on. A bookmark only - the server does not enforce step ordering.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("draft_step")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.UpdateCampaignRequestDraftStepJsonConverter))]
        public global::RetellAI.UpdateCampaignRequestDraftStep? DraftStep { get; set; }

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
        /// Patch for the campaign's sequence. Only a draft's sequence can change.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sequence")]
        public global::RetellAI.CampaignSequenceInput? Sequence { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateCampaignRequest" /> class.
        /// </summary>
        /// <param name="name"></param>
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
        /// Patch for the campaign's sequence. Only a draft's sequence can change.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateCampaignRequest(
            string? name,
            global::RetellAI.UpdateCampaignRequestDraftStep? draftStep,
            global::RetellAI.CampaignNumberConfig? numberConfig,
            global::RetellAI.CampaignContactValidationConfig? campaignContactValidationConfig,
            global::RetellAI.CampaignContactSource? contactSource,
            global::RetellAI.CampaignSequenceInput? sequence)
        {
            this.Name = name;
            this.DraftStep = draftStep;
            this.NumberConfig = numberConfig;
            this.CampaignContactValidationConfig = campaignContactValidationConfig;
            this.ContactSource = contactSource;
            this.Sequence = sequence;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateCampaignRequest" /> class.
        /// </summary>
        public UpdateCampaignRequest()
        {
        }

    }
}