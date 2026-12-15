
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdatePhoneNumberRequest
    {
        /// <summary>
        /// Inbound agents to bind to the number with weights. If set and non-empty, one agent will be picked randomly for each inbound call, with probability proportional to the weight. Total weights must add up to 1.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("inbound_agents")]
        public global::System.Collections.Generic.IList<global::RetellAI.AgentWeight>? InboundAgents { get; set; }

        /// <summary>
        /// Outbound agents to bind to the number with weights. If set and non-empty, one agent will be picked randomly for each outbound call, with probability proportional to the weight. Total weights must add up to 1.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("outbound_agents")]
        public global::System.Collections.Generic.IList<global::RetellAI.AgentWeight>? OutboundAgents { get; set; }

        /// <summary>
        /// Inbound SMS agents to bind to the number with weights. If set and non-empty, one agent will be picked randomly for each inbound SMS, with probability proportional to the weight. Total weights must add up to 1.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("inbound_sms_agents")]
        public global::System.Collections.Generic.IList<global::RetellAI.AgentWeight>? InboundSmsAgents { get; set; }

        /// <summary>
        /// Outbound SMS agents to bind to the number with weights. If set and non-empty, one agent will be picked randomly for each outbound SMS, with probability proportional to the weight. Total weights must add up to 1.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("outbound_sms_agents")]
        public global::System.Collections.Generic.IList<global::RetellAI.AgentWeight>? OutboundSmsAgents { get; set; }

        /// <summary>
        /// Nickname of the number. This is for your reference only.<br/>
        /// Example: Frontdesk Number
        /// </summary>
        /// <example>Frontdesk Number</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("nickname")]
        public string? Nickname { get; set; }

        /// <summary>
        /// If set, Retell will send a webhook for inbound calls, where you can override the agent ID, set dynamic variables, reject the call, and configure other fields specific to that call. Includes call_inbound.call_id for deduplication across HTTP retries. Early setup failures may not create a call history record.<br/>
        /// Example: https://example.com/inbound-webhook
        /// </summary>
        /// <example>https://example.com/inbound-webhook</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("inbound_webhook_url")]
        public string? InboundWebhookUrl { get; set; }

        /// <summary>
        /// If set, Retell will send a webhook for inbound SMS, where you can override the agent ID, set dynamic variables, reject the SMS, and configure other fields specific to that chat. Includes chat_inbound.chat_id for deduplication across HTTP retries. Early setup failures may not create a chat history record.<br/>
        /// Example: https://example.com/inbound-sms-webhook
        /// </summary>
        /// <example>https://example.com/inbound-sms-webhook</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("inbound_sms_webhook_url")]
        public string? InboundSmsWebhookUrl { get; set; }

        /// <summary>
        /// List of ISO 3166-1 alpha-2 country codes from which inbound calls are allowed. If not set or empty, calls from all countries are allowed.<br/>
        /// Example: [US, CA, GB]
        /// </summary>
        /// <example>[US, CA, GB]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowed_inbound_country_list")]
        public global::System.Collections.Generic.IList<string>? AllowedInboundCountryList { get; set; }

        /// <summary>
        /// List of ISO 3166-1 alpha-2 country codes to which outbound calls are allowed. If not set or empty, calls to all countries are allowed.<br/>
        /// Example: [US, CA]
        /// </summary>
        /// <example>[US, CA]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowed_outbound_country_list")]
        public global::System.Collections.Generic.IList<string>? AllowedOutboundCountryList { get; set; }

        /// <summary>
        /// SIP codec preferences for custom phone numbers and enterprise Bandwidth phone numbers, used for inbound and outbound gateway calls. Include AMR-WB first to prefer HD Voice, with standard codecs after it for fallback. Retell-managed Twilio and Telnyx phone numbers do not support this setting. An empty list uses the gateway's default codecs. Codec names are extensible and are not limited to the examples.<br/>
        /// Example: [PCMU, PCMA, G.722]
        /// </summary>
        /// <example>[PCMU, PCMA, G.722]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("codecs")]
        public global::System.Collections.Generic.IList<string>? Codecs { get; set; }

        /// <summary>
        /// The termination uri to update for the phone number. This is used for outbound calls.<br/>
        /// Example: someuri.pstn.twilio.com
        /// </summary>
        /// <example>someuri.pstn.twilio.com</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("termination_uri")]
        public string? TerminationUri { get; set; }

        /// <summary>
        /// The username used for authentication for the SIP trunk to update for the phone number.<br/>
        /// Example: username
        /// </summary>
        /// <example>username</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("auth_username")]
        public string? AuthUsername { get; set; }

        /// <summary>
        /// The password used for authentication for the SIP trunk to update for the phone number.<br/>
        /// Example: 123456
        /// </summary>
        /// <example>123456</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("auth_password")]
        public string? AuthPassword { get; set; }

        /// <summary>
        /// Outbound transport protocol to update for the phone number. Valid values are "TLS", "TCP" and "UDP". Default is "TCP". For managed Twilio numbers, selecting "TLS" moves this number to a secure trunk for inbound and outbound calls. Selecting "TCP" or "UDP" moves it back to the default trunk.<br/>
        /// Example: TCP
        /// </summary>
        /// <example>TCP</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("transport")]
        public string? Transport { get; set; }

        /// <summary>
        /// When inbound call concurrency is reached and a slot does not free up after extended ringing, the call will fall back to this number. Can be either a Retell phone number or an external number. Set to null to remove. Cannot be the same as this phone number, and cannot be a number that already has its own fallback configured (prevents nested forwarding).<br/>
        /// Example: +14155551234
        /// </summary>
        /// <example>+14155551234</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("fallback_number")]
        public string? FallbackNumber { get; set; }

        /// <summary>
        /// Whether to enable inbound fallback for this phone number. When enabled, inbound calls are transferred to the fallback number. Requires fallback_number to be set.<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("inbound_fallback_enabled")]
        public bool? InboundFallbackEnabled { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdatePhoneNumberRequest" /> class.
        /// </summary>
        /// <param name="inboundAgents">
        /// Inbound agents to bind to the number with weights. If set and non-empty, one agent will be picked randomly for each inbound call, with probability proportional to the weight. Total weights must add up to 1.
        /// </param>
        /// <param name="outboundAgents">
        /// Outbound agents to bind to the number with weights. If set and non-empty, one agent will be picked randomly for each outbound call, with probability proportional to the weight. Total weights must add up to 1.
        /// </param>
        /// <param name="inboundSmsAgents">
        /// Inbound SMS agents to bind to the number with weights. If set and non-empty, one agent will be picked randomly for each inbound SMS, with probability proportional to the weight. Total weights must add up to 1.
        /// </param>
        /// <param name="outboundSmsAgents">
        /// Outbound SMS agents to bind to the number with weights. If set and non-empty, one agent will be picked randomly for each outbound SMS, with probability proportional to the weight. Total weights must add up to 1.
        /// </param>
        /// <param name="nickname">
        /// Nickname of the number. This is for your reference only.<br/>
        /// Example: Frontdesk Number
        /// </param>
        /// <param name="inboundWebhookUrl">
        /// If set, Retell will send a webhook for inbound calls, where you can override the agent ID, set dynamic variables, reject the call, and configure other fields specific to that call. Includes call_inbound.call_id for deduplication across HTTP retries. Early setup failures may not create a call history record.<br/>
        /// Example: https://example.com/inbound-webhook
        /// </param>
        /// <param name="inboundSmsWebhookUrl">
        /// If set, Retell will send a webhook for inbound SMS, where you can override the agent ID, set dynamic variables, reject the SMS, and configure other fields specific to that chat. Includes chat_inbound.chat_id for deduplication across HTTP retries. Early setup failures may not create a chat history record.<br/>
        /// Example: https://example.com/inbound-sms-webhook
        /// </param>
        /// <param name="allowedInboundCountryList">
        /// List of ISO 3166-1 alpha-2 country codes from which inbound calls are allowed. If not set or empty, calls from all countries are allowed.<br/>
        /// Example: [US, CA, GB]
        /// </param>
        /// <param name="allowedOutboundCountryList">
        /// List of ISO 3166-1 alpha-2 country codes to which outbound calls are allowed. If not set or empty, calls to all countries are allowed.<br/>
        /// Example: [US, CA]
        /// </param>
        /// <param name="codecs">
        /// SIP codec preferences for custom phone numbers and enterprise Bandwidth phone numbers, used for inbound and outbound gateway calls. Include AMR-WB first to prefer HD Voice, with standard codecs after it for fallback. Retell-managed Twilio and Telnyx phone numbers do not support this setting. An empty list uses the gateway's default codecs. Codec names are extensible and are not limited to the examples.<br/>
        /// Example: [PCMU, PCMA, G.722]
        /// </param>
        /// <param name="terminationUri">
        /// The termination uri to update for the phone number. This is used for outbound calls.<br/>
        /// Example: someuri.pstn.twilio.com
        /// </param>
        /// <param name="authUsername">
        /// The username used for authentication for the SIP trunk to update for the phone number.<br/>
        /// Example: username
        /// </param>
        /// <param name="authPassword">
        /// The password used for authentication for the SIP trunk to update for the phone number.<br/>
        /// Example: 123456
        /// </param>
        /// <param name="transport">
        /// Outbound transport protocol to update for the phone number. Valid values are "TLS", "TCP" and "UDP". Default is "TCP". For managed Twilio numbers, selecting "TLS" moves this number to a secure trunk for inbound and outbound calls. Selecting "TCP" or "UDP" moves it back to the default trunk.<br/>
        /// Example: TCP
        /// </param>
        /// <param name="fallbackNumber">
        /// When inbound call concurrency is reached and a slot does not free up after extended ringing, the call will fall back to this number. Can be either a Retell phone number or an external number. Set to null to remove. Cannot be the same as this phone number, and cannot be a number that already has its own fallback configured (prevents nested forwarding).<br/>
        /// Example: +14155551234
        /// </param>
        /// <param name="inboundFallbackEnabled">
        /// Whether to enable inbound fallback for this phone number. When enabled, inbound calls are transferred to the fallback number. Requires fallback_number to be set.<br/>
        /// Example: true
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdatePhoneNumberRequest(
            global::System.Collections.Generic.IList<global::RetellAI.AgentWeight>? inboundAgents,
            global::System.Collections.Generic.IList<global::RetellAI.AgentWeight>? outboundAgents,
            global::System.Collections.Generic.IList<global::RetellAI.AgentWeight>? inboundSmsAgents,
            global::System.Collections.Generic.IList<global::RetellAI.AgentWeight>? outboundSmsAgents,
            string? nickname,
            string? inboundWebhookUrl,
            string? inboundSmsWebhookUrl,
            global::System.Collections.Generic.IList<string>? allowedInboundCountryList,
            global::System.Collections.Generic.IList<string>? allowedOutboundCountryList,
            global::System.Collections.Generic.IList<string>? codecs,
            string? terminationUri,
            string? authUsername,
            string? authPassword,
            string? transport,
            string? fallbackNumber,
            bool? inboundFallbackEnabled)
        {
            this.InboundAgents = inboundAgents;
            this.OutboundAgents = outboundAgents;
            this.InboundSmsAgents = inboundSmsAgents;
            this.OutboundSmsAgents = outboundSmsAgents;
            this.Nickname = nickname;
            this.InboundWebhookUrl = inboundWebhookUrl;
            this.InboundSmsWebhookUrl = inboundSmsWebhookUrl;
            this.AllowedInboundCountryList = allowedInboundCountryList;
            this.AllowedOutboundCountryList = allowedOutboundCountryList;
            this.Codecs = codecs;
            this.TerminationUri = terminationUri;
            this.AuthUsername = authUsername;
            this.AuthPassword = authPassword;
            this.Transport = transport;
            this.FallbackNumber = fallbackNumber;
            this.InboundFallbackEnabled = inboundFallbackEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdatePhoneNumberRequest" /> class.
        /// </summary>
        public UpdatePhoneNumberRequest()
        {
        }

    }
}