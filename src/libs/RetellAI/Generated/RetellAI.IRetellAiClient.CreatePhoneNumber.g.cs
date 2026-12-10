#nullable enable

namespace RetellAI
{
    public partial interface IRetellAiClient
    {
        /// <summary>
        /// Buy a new phone number from Retell and bind agents to it. To use a number from your own carrier or SIP trunk, use import-phone-number instead.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.PhoneNumberResponse> CreatePhoneNumberAsync(

            global::RetellAI.CreatePhoneNumberRequest request,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Buy a new phone number from Retell and bind agents to it. To use a number from your own carrier or SIP trunk, use import-phone-number instead.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.AutoSDKHttpResponse<global::RetellAI.PhoneNumberResponse>> CreatePhoneNumberAsResponseAsync(

            global::RetellAI.CreatePhoneNumberRequest request,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Buy a new phone number from Retell and bind agents to it. To use a number from your own carrier or SIP trunk, use import-phone-number instead.
        /// </summary>
        /// <param name="inboundAgents">
        /// Inbound agents to bind to the number with weights. If set and non-empty, one agent will be picked randomly for each inbound call, with probability proportional to the weight. Total weights must add up to 1.
        /// </param>
        /// <param name="outboundAgents">
        /// Outbound agents to bind to the number with weights. If set and non-empty, one agent will be picked randomly for each outbound call, with probability proportional to the weight. Total weights must add up to 1.
        /// </param>
        /// <param name="areaCode">
        /// Area code of the number to obtain. Format is a 3 digit integer. Currently only supports US area code.<br/>
        /// Example: 415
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
        /// <param name="numberProvider">
        /// The provider to purchase the phone number from. Default to twilio. Bandwidth numbers only support UDP transport.<br/>
        /// Example: twilio
        /// </param>
        /// <param name="countryCode">
        /// The ISO 3166-1 alpha-2 country code of the number you are trying to purchase. If left empty, will default to "US".<br/>
        /// Example: US
        /// </param>
        /// <param name="tollFree">
        /// Whether to purchase a toll-free number. Toll-free numbers incur higher costs.
        /// </param>
        /// <param name="phoneNumber">
        /// The number you are trying to purchase in E.164 format of the number (+country code then number with no space and no special characters).<br/>
        /// Example: +14157774444
        /// </param>
        /// <param name="transport">
        /// Outbound transport protocol to use for the phone number. Valid values are "TLS", "TCP" and "UDP". Default is "TCP". For managed Twilio numbers, "TLS" enables TLS signaling and SRTP media in both directions. Telnyx numbers support "TCP" and "UDP". Bandwidth numbers only support "UDP".<br/>
        /// Example: TCP
        /// </param>
        /// <param name="fallbackNumber">
        /// When inbound call concurrency is reached and a slot does not free up after extended ringing, the call will fall back to this number. Can be either a Retell phone number or an external number. Cannot be the same as this phone number, and cannot be a number that already has its own fallback configured (prevents nested forwarding).<br/>
        /// Example: +14155551234
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.PhoneNumberResponse> CreatePhoneNumberAsync(
            global::System.Collections.Generic.IList<global::RetellAI.AgentWeight>? inboundAgents = default,
            global::System.Collections.Generic.IList<global::RetellAI.AgentWeight>? outboundAgents = default,
            int? areaCode = default,
            string? nickname = default,
            string? inboundWebhookUrl = default,
            global::System.Collections.Generic.IList<string>? allowedInboundCountryList = default,
            global::System.Collections.Generic.IList<string>? allowedOutboundCountryList = default,
            global::RetellAI.CreatePhoneNumberRequestNumberProvider? numberProvider = default,
            global::RetellAI.CreatePhoneNumberRequestCountryCode? countryCode = default,
            bool? tollFree = default,
            string? phoneNumber = default,
            string? transport = default,
            string? fallbackNumber = default,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}