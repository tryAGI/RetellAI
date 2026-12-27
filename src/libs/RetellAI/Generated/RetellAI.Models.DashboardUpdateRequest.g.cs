
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// Partial dashboard update. Omitted fields remain unchanged.
    /// </summary>
    public sealed partial class DashboardUpdateRequest
    {
        /// <summary>
        /// Display name of the dashboard.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Per-chart updates merged into the stored charts. Each chart is written on its own key, so concurrent edits to different charts do not conflict.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("chart_updates")]
        public global::RetellAI.ChartUpdatesMap? ChartUpdates { get; set; }

        /// <summary>
        /// Dashboard date rule. Rolling presets count calendar days including today in the dashboard timezone; custom fixed dates remain unchanged.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("time")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.ChartTimeRangeJsonConverter))]
        public global::RetellAI.ChartTimeRange? Time { get; set; }

        /// <summary>
        /// IANA timezone for dashboard date boundaries and time buckets.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timezone")]
        public string? Timezone { get; set; }

        /// <summary>
        /// Dashboard-level filter criteria applied to all charts.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("filter_criteria")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.AnyOfJsonConverter<global::RetellAI.StoredCallFilter?, global::RetellAI.ChatFilter>))]
        public global::RetellAI.AnyOf<global::RetellAI.StoredCallFilter?, global::RetellAI.ChatFilter>? FilterCriteria { get; set; }

        /// <summary>
        /// Dashboard-level group/breakdown criteria applied to all charts.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("group_criteria")]
        public global::System.Collections.Generic.IList<global::RetellAI.ChartGroupItem>? GroupCriteria { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DashboardUpdateRequest" /> class.
        /// </summary>
        /// <param name="name">
        /// Display name of the dashboard.
        /// </param>
        /// <param name="chartUpdates">
        /// Per-chart updates merged into the stored charts. Each chart is written on its own key, so concurrent edits to different charts do not conflict.
        /// </param>
        /// <param name="time">
        /// Dashboard date rule. Rolling presets count calendar days including today in the dashboard timezone; custom fixed dates remain unchanged.
        /// </param>
        /// <param name="timezone">
        /// IANA timezone for dashboard date boundaries and time buckets.
        /// </param>
        /// <param name="filterCriteria">
        /// Dashboard-level filter criteria applied to all charts.
        /// </param>
        /// <param name="groupCriteria">
        /// Dashboard-level group/breakdown criteria applied to all charts.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DashboardUpdateRequest(
            string? name,
            global::RetellAI.ChartUpdatesMap? chartUpdates,
            global::RetellAI.ChartTimeRange? time,
            string? timezone,
            global::RetellAI.AnyOf<global::RetellAI.StoredCallFilter?, global::RetellAI.ChatFilter>? filterCriteria,
            global::System.Collections.Generic.IList<global::RetellAI.ChartGroupItem>? groupCriteria)
        {
            this.Name = name;
            this.ChartUpdates = chartUpdates;
            this.Time = time;
            this.Timezone = timezone;
            this.FilterCriteria = filterCriteria;
            this.GroupCriteria = groupCriteria;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DashboardUpdateRequest" /> class.
        /// </summary>
        public DashboardUpdateRequest()
        {
        }

    }
}