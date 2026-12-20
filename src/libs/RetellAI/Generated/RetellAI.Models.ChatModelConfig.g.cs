
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// Model settings for this chat. Omitted settings are inherited. type is required when primary is supplied. Chat supports cascading text models without a backup model.
    /// </summary>
    public sealed partial class ChatModelConfig
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.ChatModelConfigTypeJsonConverter))]
        public global::RetellAI.ChatModelConfigType? Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("primary")]
        public global::RetellAI.TextModelRef? Primary { get; set; }

        /// <summary>
        /// Randomness of the response, from 0 to 1. Defaults to 0; a lower value is recommended for tool calling.<br/>
        /// Example: 0
        /// </summary>
        /// <example>0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("temperature")]
        public double? Temperature { get; set; }

        /// <summary>
        /// Set to null to remove an inherited backup model.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("backup")]
        public object? Backup { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ChatModelConfig" /> class.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="primary"></param>
        /// <param name="temperature">
        /// Randomness of the response, from 0 to 1. Defaults to 0; a lower value is recommended for tool calling.<br/>
        /// Example: 0
        /// </param>
        /// <param name="backup">
        /// Set to null to remove an inherited backup model.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ChatModelConfig(
            global::RetellAI.ChatModelConfigType? type,
            global::RetellAI.TextModelRef? primary,
            double? temperature,
            object? backup)
        {
            this.Type = type;
            this.Primary = primary;
            this.Temperature = temperature;
            this.Backup = backup;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ChatModelConfig" /> class.
        /// </summary>
        public ChatModelConfig()
        {
        }

    }
}