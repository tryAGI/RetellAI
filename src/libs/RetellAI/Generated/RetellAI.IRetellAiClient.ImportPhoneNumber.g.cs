#nullable enable

namespace RetellAI
{
    public partial interface IRetellAiClient
    {
        /// <summary>
        /// Import a phone number you own from custom telephony (SIP trunk) and bind agents to it. To buy a number from Retell, use create-phone-number instead.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.PhoneNumberResponse> ImportPhoneNumberAsync(

            global::RetellAI.ImportPhoneNumberRequest request,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Import a phone number you own from custom telephony (SIP trunk) and bind agents to it. To buy a number from Retell, use create-phone-number instead.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.AutoSDKHttpResponse<global::RetellAI.PhoneNumberResponse>> ImportPhoneNumberAsResponseAsync(

            global::RetellAI.ImportPhoneNumberRequest request,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Import a phone number you own from custom telephony (SIP trunk) and bind agents to it. To buy a number from Retell, use create-phone-number instead.
        /// </summary>
        /// <param name="phoneNumber">
        /// The number you are trying to import in E.164 format of the number (+country code, then number with no space, no special characters), used as the unique identifier for phone number APIs.<br/>
        /// Example: +14157774444
        /// </param>
        /// <param name="ignoreE164Validation">
        /// If true, E.164 validation for phone_number is skipped. This is useful for internal pseudo numbers when using custom telephony. If omitted, default is true. Must be a boolean literal; string values like "true" or "false" are invalid.<br/>
        /// Example: true
        /// </param>
        /// <param name="codecs">
        /// SIP codec preferences for custom phone numbers and enterprise Bandwidth phone numbers, used for inbound and outbound gateway calls. Include AMR-WB first to prefer HD Voice, with standard codecs after it for fallback. Retell-managed Twilio and Telnyx phone numbers do not support this setting. An empty list uses the gateway's default codecs. Codec names are extensible and are not limited to the examples.<br/>
        /// Example: [PCMU, PCMA, G.722]
        /// </param>
        /// <param name="terminationUri">
        /// The termination uri to uniquely identify your elastic SIP trunk. This is used for outbound calls. For Twilio elastic SIP trunks it always end with ".pstn.twilio.com".<br/>
        /// Example: someuri.pstn.twilio.com
        /// </param>
        /// <param name="sipTrunkAuthUsername">
        /// The username used for authentication for the SIP trunk.<br/>
        /// Example: username
        /// </param>
        /// <param name="sipTrunkAuthPassword">
        /// The password used for authentication for the SIP trunk.<br/>
        /// Example: 123456
        /// </param>
        /// <param name="inboundAgents">
        /// Inbound agents to bind to the number with weights. If set and non-empty, one agent will be picked randomly for each inbound call, with probability proportional to the weight. Total weights must add up to 1.
        /// </param>
        /// <param name="outboundAgents">
        /// Outbound agents to bind to the number with weights. If set and non-empty, one agent will be picked randomly for each outbound call, with probability proportional to the weight. Total weights must add up to 1.
        /// </param>
        /// <param name="nickname">
        /// Nickname of the number. This is for your reference only.<br/>
        /// Example: Frontdesk Number
        /// </param>
        /// <param name="inboundWebhookUrl">
        /// If set, Retell will send a webhook for inbound calls, where you can override the agent ID, set dynamic variables, reject the call, and configure other fields specific to that call. Includes call_inbound.call_id for deduplication across HTTP retries. Early setup failures may not create a call history record.<br/>
        /// Example: https://example.com/inbound-webhook
        /// </param>
        /// <param name="allowedInboundCountryList">
        /// List of ISO 3166-1 alpha-2 country codes from which inbound calls are allowed. If not set or empty, calls from all countries are allowed.<br/>
        /// Example: [US, CA, GB]
        /// </param>
        /// <param name="allowedOutboundCountryList">
        /// List of ISO 3166-1 alpha-2 country codes to which outbound calls are allowed. If not set or empty, calls to all countries are allowed.<br/>
        /// Example: [US, CA]
        /// </param>
        /// <param name="transport">
        /// Outbound transport protocol to update for the phone number. Valid values are "TLS", "TCP" and "UDP". Default is "TCP".<br/>
        /// Example: TCP
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.PhoneNumberResponse> ImportPhoneNumberAsync(
            string phoneNumber,
            string terminationUri,
            bool? ignoreE164Validation = default,
            global::System.Collections.Generic.IList<string>? codecs = default,
            string? sipTrunkAuthUsername = default,
            string? sipTrunkAuthPassword = default,
            global::System.Collections.Generic.IList<global::RetellAI.AgentWeight>? inboundAgents = default,
            global::System.Collections.Generic.IList<global::RetellAI.AgentWeight>? outboundAgents = default,
            string? nickname = default,
            string? inboundWebhookUrl = default,
            global::System.Collections.Generic.IList<string>? allowedInboundCountryList = default,
            global::System.Collections.Generic.IList<string>? allowedOutboundCountryList = default,
            string? transport = default,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}