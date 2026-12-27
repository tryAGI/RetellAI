
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ChartConfigWithIdVariant2
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("chart_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ChartId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ChartConfigWithIdVariant2" /> class.
        /// </summary>
        /// <param name="chartId"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ChartConfigWithIdVariant2(
            string chartId)
        {
            this.ChartId = chartId ?? throw new global::System.ArgumentNullException(nameof(chartId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ChartConfigWithIdVariant2" /> class.
        /// </summary>
        public ChartConfigWithIdVariant2()
        {
        }

    }
}