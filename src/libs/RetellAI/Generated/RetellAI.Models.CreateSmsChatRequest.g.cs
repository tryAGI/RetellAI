
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateSmsChatRequest
    {
        /// <summary>
        /// The phone number to send SMS from in E.164 format. Must be a number purchased from Retell or imported to Retell with SMS capability.<br/>
        /// Example: +12137771234
        /// </summary>
        /// <example>+12137771234</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("from_number")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string FromNumber { get; set; }

        /// <summary>
        /// The phone number to send SMS to in E.164 format<br/>
        /// Example: +14155551234
        /// </summary>
        /// <example>+14155551234</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("to_number")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ToNumber { get; set; }

        /// <summary>
        /// For this particular chat, override the agent used with this agent id. This does not bind the agent to this number, this is for one time override.<br/>
        /// Example: oBeDLoLOeuAbiuaMFXRtDOLriTJ5tSxD
        /// </summary>
        /// <example>oBeDLoLOeuAbiuaMFXRtDOLriTJ5tSxD</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("override_agent_id")]
        public string? OverrideAgentId { get; set; }

        /// <summary>
        /// Agent version reference. Supports a numeric version (for example 3) or a tag/environment name (for example "prod"). The string "latest" resolves to the most recently created version (the largest version number), and "latest_published" resolves to the most recently published version. When a tag is provided, resolution uses that exact tag assignment (including its dynamic variables). If the tag exists but is currently unassigned, it resolves to latest. When a numeric version, latest, or latest_published is provided, resolution applies dynamic variables from the preferred tag for that resolved version (most recently assigned), if any.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("override_agent_version")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.AgentVersionReferenceJsonConverter))]
        public global::RetellAI.AgentVersionReference? OverrideAgentVersion { get; set; }

        /// <summary>
        /// An arbitrary object for storage purpose only. You can put anything here like your internal customer id associated with the chat. Not used for processing. You can later get this field from the chat object.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public object? Metadata { get; set; }

        /// <summary>
        /// Add optional dynamic variables in key value pairs of string that injects into your Response Engine prompt and tool description. Only applicable for Response Engine.<br/>
        /// Example: {"customer_name":"John Doe"}
        /// </summary>
        /// <example>{"customer_name":"John Doe"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("retell_llm_dynamic_variables")]
        public global::System.Collections.Generic.Dictionary<string, string>? RetellLlmDynamicVariables { get; set; }

        /// <summary>
        /// If true, the chat is rejected with a 400 error when the contact for to_number is marked do_not_call. The check is skipped when the organization has opted out of contacts. If omitted, the default value is false.<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("honor_internal_dnc")]
        public bool? HonorInternalDnc { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateSmsChatRequest" /> class.
        /// </summary>
        /// <param name="fromNumber">
        /// The phone number to send SMS from in E.164 format. Must be a number purchased from Retell or imported to Retell with SMS capability.<br/>
        /// Example: +12137771234
        /// </param>
        /// <param name="toNumber">
        /// The phone number to send SMS to in E.164 format<br/>
        /// Example: +14155551234
        /// </param>
        /// <param name="overrideAgentId">
        /// For this particular chat, override the agent used with this agent id. This does not bind the agent to this number, this is for one time override.<br/>
        /// Example: oBeDLoLOeuAbiuaMFXRtDOLriTJ5tSxD
        /// </param>
        /// <param name="overrideAgentVersion">
        /// Agent version reference. Supports a numeric version (for example 3) or a tag/environment name (for example "prod"). The string "latest" resolves to the most recently created version (the largest version number), and "latest_published" resolves to the most recently published version. When a tag is provided, resolution uses that exact tag assignment (including its dynamic variables). If the tag exists but is currently unassigned, it resolves to latest. When a numeric version, latest, or latest_published is provided, resolution applies dynamic variables from the preferred tag for that resolved version (most recently assigned), if any.
        /// </param>
        /// <param name="metadata">
        /// An arbitrary object for storage purpose only. You can put anything here like your internal customer id associated with the chat. Not used for processing. You can later get this field from the chat object.
        /// </param>
        /// <param name="retellLlmDynamicVariables">
        /// Add optional dynamic variables in key value pairs of string that injects into your Response Engine prompt and tool description. Only applicable for Response Engine.<br/>
        /// Example: {"customer_name":"John Doe"}
        /// </param>
        /// <param name="honorInternalDnc">
        /// If true, the chat is rejected with a 400 error when the contact for to_number is marked do_not_call. The check is skipped when the organization has opted out of contacts. If omitted, the default value is false.<br/>
        /// Example: true
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateSmsChatRequest(
            string fromNumber,
            string toNumber,
            string? overrideAgentId,
            global::RetellAI.AgentVersionReference? overrideAgentVersion,
            object? metadata,
            global::System.Collections.Generic.Dictionary<string, string>? retellLlmDynamicVariables,
            bool? honorInternalDnc)
        {
            this.FromNumber = fromNumber ?? throw new global::System.ArgumentNullException(nameof(fromNumber));
            this.ToNumber = toNumber ?? throw new global::System.ArgumentNullException(nameof(toNumber));
            this.OverrideAgentId = overrideAgentId;
            this.OverrideAgentVersion = overrideAgentVersion;
            this.Metadata = metadata;
            this.RetellLlmDynamicVariables = retellLlmDynamicVariables;
            this.HonorInternalDnc = honorInternalDnc;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateSmsChatRequest" /> class.
        /// </summary>
        public CreateSmsChatRequest()
        {
        }

    }
}