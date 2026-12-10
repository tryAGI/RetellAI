#nullable enable

namespace RetellAI
{
    public partial interface IRetellAiClient
    {
        /// <summary>
        /// Create a new outbound phone call. For many calls at once use create-batch-call, for multi-step outreach create-campaign, and for a browser call create-web-call. The call uses the outbound agent bound to `from_number` (see list-phone-numbers), or the voice agent in `override_agent_id`; with neither, the request fails.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.V2PhoneCallResponse> CreatePhoneCallAsync(

            global::RetellAI.CreatePhoneCallRequest request,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a new outbound phone call. For many calls at once use create-batch-call, for multi-step outreach create-campaign, and for a browser call create-web-call. The call uses the outbound agent bound to `from_number` (see list-phone-numbers), or the voice agent in `override_agent_id`; with neither, the request fails.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.AutoSDKHttpResponse<global::RetellAI.V2PhoneCallResponse>> CreatePhoneCallAsResponseAsync(

            global::RetellAI.CreatePhoneCallRequest request,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a new outbound phone call. For many calls at once use create-batch-call, for multi-step outreach create-campaign, and for a browser call create-web-call. The call uses the outbound agent bound to `from_number` (see list-phone-numbers), or the voice agent in `override_agent_id`; with neither, the request fails.
        /// </summary>
        /// <param name="idempotencyKey">
        /// Optional key to retry the same request for up to one hour without creating another call. Use a new key for each new call.
        /// </param>
        /// <param name="fromNumber">
        /// The number you own in E.164 format. Must be a number purchased from Retell or imported to Retell.<br/>
        /// Example: +14157774444
        /// </param>
        /// <param name="toNumber">
        /// The number you want to call, in E.164 format. If using a number purchased from Retell, only US numbers are supported as destination.<br/>
        /// Example: +12137774445
        /// </param>
        /// <param name="overrideAgentId">
        /// For this particular call, override the agent used with this agent id. This does not bind the agent to this number, this is for one time override.<br/>
        /// Example: oBeDLoLOeuAbiuaMFXRtDOLriTJ5tSxD
        /// </param>
        /// <param name="overrideAgentVersion">
        /// Agent version reference. Supports a numeric version (for example 3) or a tag/environment name (for example "prod"). The string "latest" resolves to the most recently created version (the largest version number), and "latest_published" resolves to the most recently published version. When a tag is provided, resolution uses that exact tag assignment (including its dynamic variables). If the tag exists but is currently unassigned, it resolves to latest. When a numeric version, latest, or latest_published is provided, resolution applies dynamic variables from the preferred tag for that resolved version (most recently assigned), if any.
        /// </param>
        /// <param name="agentOverride">
        /// Override configuration for agent, retell LLM, or conversation flow settings for a specific call.
        /// </param>
        /// <param name="metadata">
        /// An arbitrary object for storage purpose only. You can put anything here like your internal customer id associated with the call. Not used for processing. You can later get this field from the call object.
        /// </param>
        /// <param name="retellLlmDynamicVariables">
        /// Add optional dynamic variables in key value pairs of string that injects into your Response Engine prompt and tool description. Only applicable for Response Engine.<br/>
        /// Example: {"customer_name":"John Doe"}
        /// </param>
        /// <param name="customSipHeaders">
        /// Add optional custom SIP headers to the call.<br/>
        /// Example: {"X-Custom-Header":"Custom Value"}
        /// </param>
        /// <param name="ignoreE164Validation">
        /// If true, the e.164 validation will be ignored for the from_number. This can be useful when you want to dial to internal pseudo numbers. This only applies when you are using custom telephony and does not apply when you are using Retell Telephony. If omitted, the default value is false.<br/>
        /// Example: true
        /// </param>
        /// <param name="honorInternalDnc">
        /// If true, the call is rejected with a 400 error when the contact for to_number is marked do_not_call. The check is skipped when the organization has opted out of contacts. If omitted, the default value is false.<br/>
        /// Example: true
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.V2PhoneCallResponse> CreatePhoneCallAsync(
            string fromNumber,
            string toNumber,
            string? idempotencyKey = default,
            string? overrideAgentId = default,
            global::RetellAI.AgentVersionReference? overrideAgentVersion = default,
            global::RetellAI.AgentOverrideRequest? agentOverride = default,
            object? metadata = default,
            global::System.Collections.Generic.Dictionary<string, string>? retellLlmDynamicVariables = default,
            global::System.Collections.Generic.Dictionary<string, string>? customSipHeaders = default,
            bool? ignoreE164Validation = default,
            bool? honorInternalDnc = default,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}