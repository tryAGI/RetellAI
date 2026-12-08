
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// When the sequence may reach a contact, in the contact's local time. In a sequence patch, omitted fields stay unchanged and null clears exclude_holiday_dates.
    /// </summary>
    public sealed partial class CampaignSequenceContactWindow
    {
        /// <summary>
        /// Launch requires at least one rule.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rules")]
        public global::System.Collections.Generic.IList<global::RetellAI.CampaignSequenceContactWindowRule>? Rules { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("exclude_holiday_dates")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.OneOfJsonConverter<global::RetellAI.CampaignSequenceHolidayExclusion, object>))]
        public global::RetellAI.OneOf<global::RetellAI.CampaignSequenceHolidayExclusion, object>? ExcludeHolidayDates { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignSequenceContactWindow" /> class.
        /// </summary>
        /// <param name="rules">
        /// Launch requires at least one rule.
        /// </param>
        /// <param name="excludeHolidayDates"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignSequenceContactWindow(
            global::System.Collections.Generic.IList<global::RetellAI.CampaignSequenceContactWindowRule>? rules,
            global::RetellAI.OneOf<global::RetellAI.CampaignSequenceHolidayExclusion, object>? excludeHolidayDates)
        {
            this.Rules = rules;
            this.ExcludeHolidayDates = excludeHolidayDates;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignSequenceContactWindow" /> class.
        /// </summary>
        public CampaignSequenceContactWindow()
        {
        }

    }
}