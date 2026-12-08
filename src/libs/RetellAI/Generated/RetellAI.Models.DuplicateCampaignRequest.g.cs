
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DuplicateCampaignRequest
    {
        /// <summary>
        /// What the copy takes besides settings. `settings_only` starts the contacts step empty. `settings_and_contacts` also keeps the contact selection. `settings_and_uncontacted_contacts` excludes numbers has been called or texted in the previous campaign.<br/>
        /// Default Value: settings_and_contacts
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.DuplicateCampaignRequestModeJsonConverter))]
        public global::RetellAI.DuplicateCampaignRequestMode? Mode { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DuplicateCampaignRequest" /> class.
        /// </summary>
        /// <param name="mode">
        /// What the copy takes besides settings. `settings_only` starts the contacts step empty. `settings_and_contacts` also keeps the contact selection. `settings_and_uncontacted_contacts` excludes numbers has been called or texted in the previous campaign.<br/>
        /// Default Value: settings_and_contacts
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DuplicateCampaignRequest(
            global::RetellAI.DuplicateCampaignRequestMode? mode)
        {
            this.Mode = mode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DuplicateCampaignRequest" /> class.
        /// </summary>
        public DuplicateCampaignRequest()
        {
        }

    }
}