
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// Filter criteria for campaigns. All conditions are implicitly connected with AND.
    /// </summary>
    public sealed partial class CampaignFilter
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.AllOfJsonConverter<global::RetellAI.EnumFilter, global::RetellAI.CampaignFilterStatus>))]
        public global::RetellAI.AllOf<global::RetellAI.EnumFilter, global::RetellAI.CampaignFilterStatus>? Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_timestamp")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.OneOfJsonConverter<global::RetellAI.NumberFilter, global::RetellAI.RangeFilter>))]
        public global::RetellAI.OneOf<global::RetellAI.NumberFilter, global::RetellAI.RangeFilter>? CreatedTimestamp { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignFilter" /> class.
        /// </summary>
        /// <param name="status"></param>
        /// <param name="createdTimestamp"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignFilter(
            global::RetellAI.AllOf<global::RetellAI.EnumFilter, global::RetellAI.CampaignFilterStatus>? status,
            global::RetellAI.OneOf<global::RetellAI.NumberFilter, global::RetellAI.RangeFilter>? createdTimestamp)
        {
            this.Status = status;
            this.CreatedTimestamp = createdTimestamp;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignFilter" /> class.
        /// </summary>
        public CampaignFilter()
        {
        }

    }
}