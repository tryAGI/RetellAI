
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PurchaseCampaignNumbersResponse2
    {
        /// <summary>
        /// Numbers bought, keyed like number_auto_fill_config.<br/>
        /// Example: {"US":{"773":["\u002B17735550100"]}}
        /// </summary>
        /// <example>{"US":{"773":["\u002B17735550100"]}}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("purchased")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.IList<string>>> Purchased { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PurchaseCampaignNumbersResponse2" /> class.
        /// </summary>
        /// <param name="purchased">
        /// Numbers bought, keyed like number_auto_fill_config.<br/>
        /// Example: {"US":{"773":["\u002B17735550100"]}}
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PurchaseCampaignNumbersResponse2(
            global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.IList<string>>> purchased)
        {
            this.Purchased = purchased ?? throw new global::System.ArgumentNullException(nameof(purchased));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PurchaseCampaignNumbersResponse2" /> class.
        /// </summary>
        public PurchaseCampaignNumbersResponse2()
        {
        }

    }
}