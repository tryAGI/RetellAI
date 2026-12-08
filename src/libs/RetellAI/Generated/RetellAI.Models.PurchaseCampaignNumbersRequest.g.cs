
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PurchaseCampaignNumbersRequest
    {
        /// <summary>
        /// The provider to buy every number from.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("number_provider")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.PurchaseCampaignNumbersRequestNumberProviderJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::RetellAI.PurchaseCampaignNumbersRequestNumberProvider NumberProvider { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PurchaseCampaignNumbersRequest" /> class.
        /// </summary>
        /// <param name="numberProvider">
        /// The provider to buy every number from.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PurchaseCampaignNumbersRequest(
            global::RetellAI.PurchaseCampaignNumbersRequestNumberProvider numberProvider)
        {
            this.NumberProvider = numberProvider;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PurchaseCampaignNumbersRequest" /> class.
        /// </summary>
        public PurchaseCampaignNumbersRequest()
        {
        }

    }
}