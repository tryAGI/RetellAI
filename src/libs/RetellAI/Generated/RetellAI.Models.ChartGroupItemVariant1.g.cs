
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ChartGroupItemVariant1
    {
        /// <summary>
        /// Breakdown dimension. Call-only values include `batch_call_id`, `call_successful`, `call_status`, and `call_type`. Chat-only values are `chat_successful` and `chat_status`. `direction` is inbound or outbound for phone calls and SMS chats. Call donut charts grouped by `direction` include only phone calls. `agent_version` also separates results by `agent_id`. `time` is added automatically for `line`, `bar`, and `column` and is unsupported for `donut`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.ChartGroupItemVariant1TypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::RetellAI.ChartGroupItemVariant1Type Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ChartGroupItemVariant1" /> class.
        /// </summary>
        /// <param name="type">
        /// Breakdown dimension. Call-only values include `batch_call_id`, `call_successful`, `call_status`, and `call_type`. Chat-only values are `chat_successful` and `chat_status`. `direction` is inbound or outbound for phone calls and SMS chats. Call donut charts grouped by `direction` include only phone calls. `agent_version` also separates results by `agent_id`. `time` is added automatically for `line`, `bar`, and `column` and is unsupported for `donut`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ChartGroupItemVariant1(
            global::RetellAI.ChartGroupItemVariant1Type type)
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ChartGroupItemVariant1" /> class.
        /// </summary>
        public ChartGroupItemVariant1()
        {
        }

    }
}