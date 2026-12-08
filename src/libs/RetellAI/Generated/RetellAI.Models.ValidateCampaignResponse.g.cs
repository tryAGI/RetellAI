
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ValidateCampaignResponse
    {
        /// <summary>
        /// Reasons launch-campaign would reject this campaign. Empty when the campaign is ready to launch.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("problems")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Problems { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ValidateCampaignResponse" /> class.
        /// </summary>
        /// <param name="problems">
        /// Reasons launch-campaign would reject this campaign. Empty when the campaign is ready to launch.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ValidateCampaignResponse(
            global::System.Collections.Generic.IList<string> problems)
        {
            this.Problems = problems ?? throw new global::System.ArgumentNullException(nameof(problems));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ValidateCampaignResponse" /> class.
        /// </summary>
        public ValidateCampaignResponse()
        {
        }

    }
}