
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// Sequence fields, all optional. Omitted fields stay unchanged, null clears an optional field.
    /// </summary>
    public sealed partial class CampaignSequenceInput
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_node_id")]
        public string? StartNodeId { get; set; }

        /// <summary>
        /// Nodes keyed by campaign_sequence_node_id. A complete node replaces or adds that node, null deletes it, and omitted nodes remain unchanged.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("nodes")]
        public global::System.Collections.Generic.Dictionary<string, global::RetellAI.CampaignSequenceNodeUpdate>? Nodes { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("global_outcomes")]
        public global::System.Collections.Generic.IList<global::RetellAI.CampaignSequenceOutcome>? GlobalOutcomes { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timezone_source")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.CampaignSequenceTimezoneSourceJsonConverter))]
        public global::RetellAI.CampaignSequenceTimezoneSource? TimezoneSource { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fallback_timezone")]
        public string? FallbackTimezone { get; set; }

        /// <summary>
        /// When the sequence may reach a contact, in the contact's local time. In a sequence patch, omitted fields stay unchanged and null clears exclude_holiday_dates.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("contact_window")]
        public global::RetellAI.CampaignSequenceContactWindow? ContactWindow { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_double_dial")]
        public bool? EnableDoubleDial { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_callback")]
        public bool? EnableCallback { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignSequenceInput" /> class.
        /// </summary>
        /// <param name="startNodeId"></param>
        /// <param name="nodes">
        /// Nodes keyed by campaign_sequence_node_id. A complete node replaces or adds that node, null deletes it, and omitted nodes remain unchanged.
        /// </param>
        /// <param name="globalOutcomes"></param>
        /// <param name="timezoneSource"></param>
        /// <param name="fallbackTimezone"></param>
        /// <param name="contactWindow">
        /// When the sequence may reach a contact, in the contact's local time. In a sequence patch, omitted fields stay unchanged and null clears exclude_holiday_dates.
        /// </param>
        /// <param name="enableDoubleDial"></param>
        /// <param name="enableCallback"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignSequenceInput(
            string? startNodeId,
            global::System.Collections.Generic.Dictionary<string, global::RetellAI.CampaignSequenceNodeUpdate>? nodes,
            global::System.Collections.Generic.IList<global::RetellAI.CampaignSequenceOutcome>? globalOutcomes,
            global::RetellAI.CampaignSequenceTimezoneSource? timezoneSource,
            string? fallbackTimezone,
            global::RetellAI.CampaignSequenceContactWindow? contactWindow,
            bool? enableDoubleDial,
            bool? enableCallback)
        {
            this.StartNodeId = startNodeId;
            this.Nodes = nodes;
            this.GlobalOutcomes = globalOutcomes;
            this.TimezoneSource = timezoneSource;
            this.FallbackTimezone = fallbackTimezone;
            this.ContactWindow = contactWindow;
            this.EnableDoubleDial = enableDoubleDial;
            this.EnableCallback = enableCallback;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignSequenceInput" /> class.
        /// </summary>
        public CampaignSequenceInput()
        {
        }

    }
}