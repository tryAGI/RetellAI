
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// The numbers the campaign dials from, how it picks one, and how fast it dials. On update an omitted field is kept and null clears it.
    /// </summary>
    public sealed partial class CampaignNumberConfig
    {
        /// <summary>
        /// Source numbers to dial from, keyed by number. Every number must be owned by this organization. At most 3000 entries.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("number_pool")]
        public global::System.Collections.Generic.Dictionary<string, global::RetellAI.CampaignNumberPoolEntry>? NumberPool { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("number_rotation_mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.CampaignNumberConfigNumberRotationModeJsonConverter))]
        public global::RetellAI.CampaignNumberConfigNumberRotationMode? NumberRotationMode { get; set; }

        /// <summary>
        /// Numbers to buy for number_pool. Saving this does not buy them; call purchase-campaign-numbers.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("number_auto_fill_config")]
        public global::RetellAI.CampaignNumberAutoFillConfig? NumberAutoFillConfig { get; set; }

        /// <summary>
        /// Concurrent calls this campaign may hold. Absent means no per-campaign reservation and org limits apply.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_concurrency")]
        public int? MaxConcurrency { get; set; }

        /// <summary>
        /// Calls per second, keyed by telephony provider.<br/>
        /// Example: {"retell-twilio":5}
        /// </summary>
        /// <example>{"retell-twilio":5}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_cps_by_provider")]
        public global::System.Collections.Generic.Dictionary<string, double>? MaxCpsByProvider { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignNumberConfig" /> class.
        /// </summary>
        /// <param name="numberPool">
        /// Source numbers to dial from, keyed by number. Every number must be owned by this organization. At most 3000 entries.
        /// </param>
        /// <param name="numberRotationMode"></param>
        /// <param name="numberAutoFillConfig">
        /// Numbers to buy for number_pool. Saving this does not buy them; call purchase-campaign-numbers.
        /// </param>
        /// <param name="maxConcurrency">
        /// Concurrent calls this campaign may hold. Absent means no per-campaign reservation and org limits apply.
        /// </param>
        /// <param name="maxCpsByProvider">
        /// Calls per second, keyed by telephony provider.<br/>
        /// Example: {"retell-twilio":5}
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignNumberConfig(
            global::System.Collections.Generic.Dictionary<string, global::RetellAI.CampaignNumberPoolEntry>? numberPool,
            global::RetellAI.CampaignNumberConfigNumberRotationMode? numberRotationMode,
            global::RetellAI.CampaignNumberAutoFillConfig? numberAutoFillConfig,
            int? maxConcurrency,
            global::System.Collections.Generic.Dictionary<string, double>? maxCpsByProvider)
        {
            this.NumberPool = numberPool;
            this.NumberRotationMode = numberRotationMode;
            this.NumberAutoFillConfig = numberAutoFillConfig;
            this.MaxConcurrency = maxConcurrency;
            this.MaxCpsByProvider = maxCpsByProvider;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignNumberConfig" /> class.
        /// </summary>
        public CampaignNumberConfig()
        {
        }

    }
}