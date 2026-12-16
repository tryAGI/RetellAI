
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("response_engine")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.ResponseEngineJsonConverter))]
        public global::RetellAI.ResponseEngine? ResponseEngine { get; set; }

        /// <summary>
        /// The name of the agent. Only used for your own reference.<br/>
        /// Example: Jarvis
        /// </summary>
        /// <example>Jarvis</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_name")]
        public string? AgentName { get; set; }

        /// <summary>
        /// Optional description of the agent version. Used for your own reference and documentation.<br/>
        /// Example: Customer support agent for handling product inquiries
        /// </summary>
        /// <example>Customer support agent for handling product inquiries</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("version_description")]
        public string? VersionDescription { get; set; }

        /// <summary>
        /// Optional title of the agent version. Used for your own reference.<br/>
        /// Example: Production hotfix
        /// </summary>
        /// <example>Production hotfix</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("version_title")]
        public string? VersionTitle { get; set; }

        /// <summary>
        /// Unique voice id used for the agent. Use a `voice_id` from list-voices, or one returned by clone-voice or add-community-voice.<br/>
        /// Example: retell-Cimo
        /// </summary>
        /// <example>retell-Cimo</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("voice_id")]
        public string? VoiceId { get; set; }

        /// <summary>
        /// Select the voice model used for the selected voice. Each provider has a set of available voice models. Set to null to remove voice model selection, and default ones will apply. Check out dashboard for more details of each voice model.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voice_model")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.AgentRequestVoiceModelJsonConverter))]
        public global::RetellAI.AgentRequestVoiceModel? VoiceModel { get; set; }

        /// <summary>
        /// When TTS provider for the selected voice is experiencing outages, we would use fallback voices listed here for the agent. Voice id and the fallback voice ids must be from different TTS providers. The system would go through the list in order, if the first one in the list is also having outage, it would use the next one. Set to null to remove voice fallback for the agent.<br/>
        /// Example: [cartesia-Cimo, minimax-Cimo]
        /// </summary>
        /// <example>[cartesia-Cimo, minimax-Cimo]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("fallback_voice_ids")]
        public global::System.Collections.Generic.IList<string>? FallbackVoiceIds { get; set; }

        /// <summary>
        /// Controls how stable the voice is. Value ranging from [0,2]. Lower value means more stable, and higher value means more variant speech generation. Check the dashboard to see what provider supports this feature. If unset, default value 1 will apply.<br/>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("voice_temperature")]
        public double? VoiceTemperature { get; set; }

        /// <summary>
        /// Controls speed of voice. Value ranging from [0.5,2]. Lower value means slower speech, while higher value means faster speech rate. If unset, default value 1 will apply.<br/>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("voice_speed")]
        public double? VoiceSpeed { get; set; }

        /// <summary>
        /// If set to true, will enable dynamic voice speed adjustment based on the user's speech rate and conversation context. If unset, default value false will apply.<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_dynamic_voice_speed")]
        public bool? EnableDynamicVoiceSpeed { get; set; }

        /// <summary>
        /// If set to true, the agent will dynamically adjust how quickly it responds based on the user's speech rate and past turn-taking behavior in the call. If unset, default value false will apply.<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_dynamic_responsiveness")]
        public bool? EnableDynamicResponsiveness { get; set; }

        /// <summary>
        /// If set, will control the volume of the agent. Value ranging from [0,2]. Lower value means quieter agent speech, while higher value means louder agent speech. If unset, default value 1 will apply.<br/>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("volume")]
        public double? Volume { get; set; }

        /// <summary>
        /// Master toggle for expressive mode. When true, the agent may add expressive voice tags to the audio it generates. Only applicable for platform voices. If unset, defaults to false.<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_expressive_mode")]
        public bool? EnableExpressiveMode { get; set; }

        /// <summary>
        /// The expressive voice tags Retell pre-teaches the model to use when enable_expressive_mode is true. Custom tags defined in the system prompt are still allowed. If empty, the agent follows general expressive guidance without a fixed tag set.<br/>
        /// Example: [empathetic, excited, sigh, clear throat, emphasis]
        /// </summary>
        /// <example>[empathetic, excited, sigh, clear throat, emphasis]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("expressive_emotion_tags")]
        public global::System.Collections.Generic.IList<global::RetellAI.AgentRequestExpressiveEmotionTag>? ExpressiveEmotionTags { get; set; }

        /// <summary>
        /// Custom expressive voice guidance to use instead of the default Retell expressive prompt when enable_expressive_mode is true. If omitted or blank, the default expressive prompt will be used.<br/>
        /// Example: Use [sigh] for thoughtful pauses and [excited] for good news.
        /// </summary>
        /// <example>Use [sigh] for thoughtful pauses and [excited] for good news.</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("expressive_mode_prompt")]
        public string? ExpressiveModePrompt { get; set; }

        /// <summary>
        /// Controls how responsive is the agent. Value ranging from [0,1]. Lower value means less responsive agent (wait more, respond slower), while higher value means faster exchanges (respond when it can). If unset, default value 1 will apply.<br/>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("responsiveness")]
        public double? Responsiveness { get; set; }

        /// <summary>
        /// Controls how sensitive the agent is to user interruptions. Value ranging from [0,1]. Lower value means it will take longer / more words for user to interrupt agent, while higher value means it's easier for user to interrupt agent. If unset, default value 1 will apply. When this is set to 0, agent would never be interrupted.<br/>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("interruption_sensitivity")]
        public double? InterruptionSensitivity { get; set; }

        /// <summary>
        /// Controls whether the agent would backchannel (agent interjects the speaker with phrases like "yeah", "uh-huh" to signify interest and engagement). Backchannel when enabled tends to show up more in longer user utterances. If not set, agent will not backchannel.<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_backchannel")]
        public bool? EnableBackchannel { get; set; }

        /// <summary>
        /// Only applicable when enable_backchannel is true. Controls how often the agent would backchannel when a backchannel is possible. Value ranging from [0,1]. Lower value means less frequent backchannel, while higher value means more frequent backchannel. If unset, default value 0.8 will apply.<br/>
        /// Example: 0.9
        /// </summary>
        /// <example>0.9</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("backchannel_frequency")]
        public double? BackchannelFrequency { get; set; }

        /// <summary>
        /// Only applicable when enable_backchannel is true. A list of words that the agent would use as backchannel. If not set, default backchannel words will apply. Check out [backchannel default words](/agent/interaction-configuration#backchannel) for more details. Note that certain voices do not work too well with certain words, so it's recommended to experiment before adding any words.<br/>
        /// Example: [yeah, uh-huh]
        /// </summary>
        /// <example>[yeah, uh-huh]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("backchannel_words")]
        public global::System.Collections.Generic.IList<string>? BackchannelWords { get; set; }

        /// <summary>
        /// If set (in milliseconds), will trigger a reminder to the agent to speak if the user has been silent for the specified duration after some agent speech. Must be a positive number. If unset, default value of 10000 ms (10 s) will apply.<br/>
        /// Example: 10000
        /// </summary>
        /// <example>10000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("reminder_trigger_ms")]
        public double? ReminderTriggerMs { get; set; }

        /// <summary>
        /// If set, controls how many times agent would remind user when user is unresponsive. Must be a non negative integer. If unset, default value of 1 will apply (remind once). Set to 0 to disable agent from reminding.<br/>
        /// Example: 2
        /// </summary>
        /// <example>2</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("reminder_max_count")]
        public int? ReminderMaxCount { get; set; }

        /// <summary>
        /// If set, will add ambient environment sound to the call to make experience more realistic. Currently supports the following options:<br/>
        /// - `coffee-shop`: Coffee shop ambience with people chatting in background. [Listen to Ambience](https://retell-utils-public.s3.us-west-2.amazonaws.com/coffee-shop.wav)<br/>
        /// - `convention-hall`: Convention hall ambience, with some echo and people chatting in background. [Listen to Ambience](https://retell-utils-public.s3.us-west-2.amazonaws.com/convention-hall.wav)<br/>
        /// - `summer-outdoor`: Summer outdoor ambience with cicada chirping. [Listen to Ambience](https://retell-utils-public.s3.us-west-2.amazonaws.com/summer-outdoor.wav)<br/>
        /// - `mountain-outdoor`: Mountain outdoor ambience with birds singing. [Listen to Ambience](https://retell-utils-public.s3.us-west-2.amazonaws.com/mountain-outdoor.wav)<br/>
        /// - `static-noise`: Constant static noise. [Listen to Ambience](https://retell-utils-public.s3.us-west-2.amazonaws.com/static-noise.wav)<br/>
        /// - `call-center`: Call center work noise. [Listen to Ambience](https://retell-utils-public.s3.us-west-2.amazonaws.com/call-center.wav)<br/>
        /// - `custom`: Uploaded audio selected by `custom_ambient_sound_asset_id`, looped for the call.<br/>
        /// Set to `null` to remove ambient sound from this agent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ambient_sound")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.AgentRequestAmbientSoundJsonConverter))]
        public global::RetellAI.AgentRequestAmbientSound? AmbientSound { get; set; }

        /// <summary>
        /// Asset ID of the uploaded background audio. Required when `ambient_sound` is `custom`. Must reference an audio asset owned by the organization, uploaded through create-asset. Omitted fields preserve the existing selection. Switching to a preset or setting `ambient_sound` to null clears this reference.<br/>
        /// Example: asset_abc123def456
        /// </summary>
        /// <example>asset_abc123def456</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("custom_ambient_sound_asset_id")]
        public string? CustomAmbientSoundAssetId { get; set; }

        /// <summary>
        /// If set, will control the volume of the ambient sound. Value ranging from [0,2]. Lower value means quieter ambient sound, while higher value means louder ambient sound. If unset, default value 1 will apply.<br/>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("ambient_sound_volume")]
        public double? AmbientSoundVolume { get; set; }

        /// <summary>
        /// Specifies what language(s) the agent will operate in. Accepts either a single locale (e.g. `en-US`) or an array of locales for multilingual agents (e.g. `["en-US","es-ES"]`). If unset, defaults to `en-US`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("language")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.OneOfJsonConverter<global::RetellAI.Language?, global::System.Collections.Generic.IList<global::RetellAI.Language>>))]
        public global::RetellAI.OneOf<global::RetellAI.Language?, global::System.Collections.Generic.IList<global::RetellAI.Language>>? Language { get; set; }

        /// <summary>
        /// The webhook for agent to listen to call events. See what events it would get at [webhook doc](/features/webhook). If set, will binds webhook events for this agent to the specified url, and will ignore the account level webhook for this agent. Set to `null` to remove webhook url from this agent.<br/>
        /// Example: https://webhook-url-here
        /// </summary>
        /// <example>https://webhook-url-here</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("webhook_url")]
        public string? WebhookUrl { get; set; }

        /// <summary>
        /// Which webhook events this agent should receive. If not set, defaults to call_started, call_ended, call_analyzed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("webhook_events")]
        public global::System.Collections.Generic.IList<global::RetellAI.AgentRequestWebhookEvent>? WebhookEvents { get; set; }

        /// <summary>
        /// The timeout for the webhook in milliseconds. If not set, default value of 10000 will apply.<br/>
        /// Example: 10000
        /// </summary>
        /// <example>10000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("webhook_timeout_ms")]
        public int? WebhookTimeoutMs { get; set; }

        /// <summary>
        /// Provide a customized list of keywords to bias the transcriber model, so that these words are more likely to get transcribed. Commonly used for names, brands, street, etc. Entries may reference dynamic variables with `{{variable}}` syntax.<br/>
        /// Example: [retell, kroger]
        /// </summary>
        /// <example>[retell, kroger]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("boosted_keywords")]
        public global::System.Collections.Generic.IList<string>? BoostedKeywords { get; set; }

        /// <summary>
        /// Contact memory settings for phone calls and SMS chats. Creating an agent defaults enable_update to false and enable_read to true. Updates only change the supplied flags; omitted flags stay unchanged and an empty object has no effect. Set a flag to false to disable it. The configuration cannot be cleared. Existing agents without this configuration have both disabled.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("contact_memory_config")]
        public global::RetellAI.ContactMemoryConfig? ContactMemoryConfig { get; set; }

        /// <summary>
        /// Granular setting to manage how Retell stores sensitive data (transcripts, recordings, logs, etc.).<br/>
        /// This replaces the deprecated `opt_out_sensitive_data_storage` field.<br/>
        /// - `everything`: Store all data including transcripts, recordings, and logs.<br/>
        /// - `everything_except_pii`: Store data without PII when PII is detected.<br/>
        /// - `basic_attributes_only`: Store only basic attributes; no transcripts/recordings/logs.<br/>
        /// If not set, default value of "everything" will apply.<br/>
        /// Example: everything
        /// </summary>
        /// <example>everything</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("data_storage_setting")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.AgentRequestDataStorageSettingJsonConverter))]
        public global::RetellAI.AgentRequestDataStorageSetting? DataStorageSetting { get; set; }

        /// <summary>
        /// Number of days to retain call/chat data before automatic deletion. Must be between 1 and 730 days. If not set, data is retained forever (no automatic deletion).<br/>
        /// Example: 30
        /// </summary>
        /// <example>30</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("data_storage_retention_days")]
        public int? DataStorageRetentionDays { get; set; }

        /// <summary>
        /// Whether this agent opts in for signed URLs for public logs and recordings. When enabled, the generated URLs will include security signatures that restrict access and automatically expire after 24 hours.<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("opt_in_signed_url")]
        public bool? OptInSignedUrl { get; set; }

        /// <summary>
        /// The expiration time for the signed url in milliseconds. Only applicable when opt_in_signed_url is true. If not set, default value of 86400000 (24 hours) will apply.<br/>
        /// Example: 86400000
        /// </summary>
        /// <example>86400000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("signed_url_expiration_ms")]
        public int? SignedUrlExpirationMs { get; set; }

        /// <summary>
        /// A list of words / phrases and their pronunciation to be used to guide the audio synthesize for consistent pronunciation. Check the dashboard to see what provider supports this feature. Set to null to remove pronunciation dictionary from this agent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pronunciation_dictionary")]
        public global::System.Collections.Generic.IList<global::RetellAI.AgentRequestPronunciationDictionaryItem>? PronunciationDictionary { get; set; }

        /// <summary>
        /// If set to true, the agent recognizes requests to stop calling or contacting the user, confirms once, and on a clear yes ends the call with disconnection reason user_requested_dnc and sets do_not_call to true on the contact for the user's phone number. If unset, default value false will apply.<br/>
        /// Example: false
        /// </summary>
        /// <example>false</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_dnc_detection")]
        public bool? EnableDncDetection { get; set; }

        /// <summary>
        /// If users stay silent for a period after agent speech, end the call. The minimum value allowed is 10,000 ms (10 s). By default, this is set to 600000 (10 min).<br/>
        /// Example: 600000
        /// </summary>
        /// <example>600000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_call_after_silence_ms")]
        public int? EndCallAfterSilenceMs { get; set; }

        /// <summary>
        /// Maximum allowed length for the call, will force end the call if reached. The minimum value allowed is 60,000 ms (1 min), and maximum value allowed is 7,200,000 (2 hours). By default, this is set to 3,600,000 (1 hour).<br/>
        /// Example: 3600000
        /// </summary>
        /// <example>3600000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_call_duration_ms")]
        public int? MaxCallDurationMs { get; set; }

        /// <summary>
        /// If this option is set, the call will try to detect voicemail in the first 3 minutes of the call. Actions defined (hangup, or leave a message) will be applied when the voicemail is detected. Set this to null to disable voicemail detection.<br/>
        /// Example: {"action":{"type":"static_text","text":"Please give us a callback tomorrow at 10am."}}
        /// </summary>
        /// <example>{"action":{"type":"static_text","text":"Please give us a callback tomorrow at 10am."}}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("voicemail_option")]
        public global::RetellAI.AgentRequestVoicemailOption? VoicemailOption { get; set; }

        /// <summary>
        /// If this option is set, the call will try to detect IVR in the first 3 minutes of the call. Actions defined will be applied when the IVR is detected. Set this to null to disable IVR detection.<br/>
        /// Example: {"action":{"type":"hangup"}}
        /// </summary>
        /// <example>{"action":{"type":"hangup"}}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("ivr_option")]
        public global::RetellAI.AgentRequestIvrOption? IvrOption { get; set; }

        /// <summary>
        /// If this option is set, the agent prompt will include call screen handling instructions for identity and call purpose questions. Set this to null to disable call screen prompt instructions.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("call_screening_option")]
        public global::RetellAI.CallScreeningOption? CallScreeningOption { get; set; }

        /// <summary>
        /// Post call analysis data to extract from the call. This data will augment the pre-defined variables extracted in the call analysis. This will be available after the call ends.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("post_call_analysis_data")]
        public global::System.Collections.Generic.IList<global::RetellAI.PostCallAnalysisData>? PostCallAnalysisData { get; set; }

        /// <summary>
        /// Available LLM models for agents.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("post_call_analysis_model")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.NullableLLMModelJsonConverter))]
        public global::RetellAI.NullableLLMModel? PostCallAnalysisModel { get; set; }

        /// <summary>
        /// If set, will delay the first message by the specified amount of milliseconds, so that it gives user more time to prepare to take the call. Valid range is [0, 5000]. If not set or set to 0, agent will speak immediately. Only applicable when agent speaks first.<br/>
        /// Example: 1000
        /// </summary>
        /// <example>1000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("begin_message_delay_ms")]
        public int? BeginMessageDelayMs { get; set; }

        /// <summary>
        /// If set, the phone ringing will last for the specified amount of milliseconds. This applies for both outbound call ringtime, and call transfer ringtime. Default to 30000 (30 s). Valid range is [5000, 300000].<br/>
        /// Example: 30000
        /// </summary>
        /// <example>30000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("ring_duration_ms")]
        public int? RingDurationMs { get; set; }

        /// <summary>
        /// If set, determines whether speech to text should focus on latency or accuracy. Default to fast mode. When set to custom, custom_stt_config must be provided.<br/>
        /// Example: fast
        /// </summary>
        /// <example>fast</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("stt_mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.AgentRequestSttModeJsonConverter))]
        public global::RetellAI.AgentRequestSttMode? SttMode { get; set; }

        /// <summary>
        /// Custom STT configuration. Only used when stt_mode is set to custom.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("custom_stt_config")]
        public global::RetellAI.AgentRequestCustomSttConfig? CustomSttConfig { get; set; }

        /// <summary>
        /// If set, determines the vocabulary set to use for transcription. This setting only applies for English agents, for non English agent, this setting is a no-op. Default to general.<br/>
        /// Example: general
        /// </summary>
        /// <example>general</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("vocab_specialization")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.AgentRequestVocabSpecializationJsonConverter))]
        public global::RetellAI.AgentRequestVocabSpecialization? VocabSpecialization { get; set; }

        /// <summary>
        /// If set to true, DTMF input will be accepted and processed. If false, any DTMF input will be ignored. Default to true.<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("allow_user_dtmf")]
        public bool? AllowUserDtmf { get; set; }

        /// <summary>
        /// If set to true, DTMF input will interrupt the agent even when interruption_sensitivity is 0. Can be overridden per conversation or subagent node. Default to false.<br/>
        /// Example: false
        /// </summary>
        /// <example>false</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("allow_dtmf_interruption")]
        public bool? AllowDtmfInterruption { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_dtmf_options")]
        public global::RetellAI.AgentRequestUserDtmfOptions? UserDtmfOptions { get; set; }

        /// <summary>
        /// If set, determines what denoising mode to use. Use "no-denoise" to bypass all audio denoising. Default to noise-cancellation.<br/>
        /// Example: noise-cancellation
        /// </summary>
        /// <example>noise-cancellation</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("denoising_mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.AgentRequestDenoisingModeJsonConverter))]
        public global::RetellAI.AgentRequestDenoisingMode? DenoisingMode { get; set; }

        /// <summary>
        /// Controls the enhancement level for background voice cancellation. Set to 0 to bypass background voice cancellation without BVC charges. Value ranging from [0,1]. Only applicable when denoising_mode is noise-and-background-speech-cancellation. Defaults to 0.8 if no value is configured. Set to null to clear the configured value. Omitting this field preserves the existing value.<br/>
        /// Example: 0.8
        /// </summary>
        /// <example>0.8</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("denoising_enhancement_level")]
        public double? DenoisingEnhancementLevel { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pii_config")]
        public global::RetellAI.PIIConfig? PiiConfig { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("guardrail_config")]
        public global::RetellAI.GuardrailConfig? GuardrailConfig { get; set; }

        /// <summary>
        /// Independently selectable handbook prompts for voice agents. An empty object enables the Retell-provided prompt. Set custom_prompt to use custom instructions, or omit a handbook to disable it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("handbook_config")]
        public global::RetellAI.VoiceHandbookConfig? HandbookConfig { get; set; }

        /// <summary>
        /// Whether to rewrite generated responses with the separately billed colloquial model. This setting is independent of handbook selection and is not supported for speech-to-speech response engines. Defaults to false.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_colloquial_model")]
        public bool? EnableColloquialModel { get; set; }

        /// <summary>
        /// IANA timezone for the agent (e.g. America/New_York). Defaults to America/Los_Angeles if not set.<br/>
        /// Example: America/New_York
        /// </summary>
        /// <example>America/New_York</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("timezone")]
        public string? Timezone { get; set; }

        /// <summary>
        /// Integration (Agent Functions) tools run as a dependency graph during session setup, before the agent's first message. Outputs are injected as dynamic variables. On calls the graph gets one minute unless an outbound caller will be dialed after setup, in which case it gets five minutes. Past that session initialization continues and any remaining tools finish in the background, so their outputs no longer reach the agent's prompt. Set to null to clear.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pre_session_tools")]
        public global::System.Collections.Generic.IList<global::RetellAI.PreSessionTool>? PreSessionTools { get; set; }

        /// <summary>
        /// Integration (Agent Functions) tools run as a dependency graph during teardown, after post-call analysis. Each tool can be gated by a condition. On calls the graph is stopped after five minutes so teardown can finish. Set to null to clear.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("post_session_tools")]
        public global::System.Collections.Generic.IList<global::RetellAI.PostSessionTool>? PostSessionTools { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentRequest" /> class.
        /// </summary>
        /// <param name="responseEngine"></param>
        /// <param name="agentName">
        /// The name of the agent. Only used for your own reference.<br/>
        /// Example: Jarvis
        /// </param>
        /// <param name="versionDescription">
        /// Optional description of the agent version. Used for your own reference and documentation.<br/>
        /// Example: Customer support agent for handling product inquiries
        /// </param>
        /// <param name="versionTitle">
        /// Optional title of the agent version. Used for your own reference.<br/>
        /// Example: Production hotfix
        /// </param>
        /// <param name="voiceId">
        /// Unique voice id used for the agent. Use a `voice_id` from list-voices, or one returned by clone-voice or add-community-voice.<br/>
        /// Example: retell-Cimo
        /// </param>
        /// <param name="voiceModel">
        /// Select the voice model used for the selected voice. Each provider has a set of available voice models. Set to null to remove voice model selection, and default ones will apply. Check out dashboard for more details of each voice model.
        /// </param>
        /// <param name="fallbackVoiceIds">
        /// When TTS provider for the selected voice is experiencing outages, we would use fallback voices listed here for the agent. Voice id and the fallback voice ids must be from different TTS providers. The system would go through the list in order, if the first one in the list is also having outage, it would use the next one. Set to null to remove voice fallback for the agent.<br/>
        /// Example: [cartesia-Cimo, minimax-Cimo]
        /// </param>
        /// <param name="voiceTemperature">
        /// Controls how stable the voice is. Value ranging from [0,2]. Lower value means more stable, and higher value means more variant speech generation. Check the dashboard to see what provider supports this feature. If unset, default value 1 will apply.<br/>
        /// Example: 1
        /// </param>
        /// <param name="voiceSpeed">
        /// Controls speed of voice. Value ranging from [0.5,2]. Lower value means slower speech, while higher value means faster speech rate. If unset, default value 1 will apply.<br/>
        /// Example: 1
        /// </param>
        /// <param name="enableDynamicVoiceSpeed">
        /// If set to true, will enable dynamic voice speed adjustment based on the user's speech rate and conversation context. If unset, default value false will apply.<br/>
        /// Example: true
        /// </param>
        /// <param name="enableDynamicResponsiveness">
        /// If set to true, the agent will dynamically adjust how quickly it responds based on the user's speech rate and past turn-taking behavior in the call. If unset, default value false will apply.<br/>
        /// Example: true
        /// </param>
        /// <param name="volume">
        /// If set, will control the volume of the agent. Value ranging from [0,2]. Lower value means quieter agent speech, while higher value means louder agent speech. If unset, default value 1 will apply.<br/>
        /// Example: 1
        /// </param>
        /// <param name="enableExpressiveMode">
        /// Master toggle for expressive mode. When true, the agent may add expressive voice tags to the audio it generates. Only applicable for platform voices. If unset, defaults to false.<br/>
        /// Example: true
        /// </param>
        /// <param name="expressiveEmotionTags">
        /// The expressive voice tags Retell pre-teaches the model to use when enable_expressive_mode is true. Custom tags defined in the system prompt are still allowed. If empty, the agent follows general expressive guidance without a fixed tag set.<br/>
        /// Example: [empathetic, excited, sigh, clear throat, emphasis]
        /// </param>
        /// <param name="expressiveModePrompt">
        /// Custom expressive voice guidance to use instead of the default Retell expressive prompt when enable_expressive_mode is true. If omitted or blank, the default expressive prompt will be used.<br/>
        /// Example: Use [sigh] for thoughtful pauses and [excited] for good news.
        /// </param>
        /// <param name="responsiveness">
        /// Controls how responsive is the agent. Value ranging from [0,1]. Lower value means less responsive agent (wait more, respond slower), while higher value means faster exchanges (respond when it can). If unset, default value 1 will apply.<br/>
        /// Example: 1
        /// </param>
        /// <param name="interruptionSensitivity">
        /// Controls how sensitive the agent is to user interruptions. Value ranging from [0,1]. Lower value means it will take longer / more words for user to interrupt agent, while higher value means it's easier for user to interrupt agent. If unset, default value 1 will apply. When this is set to 0, agent would never be interrupted.<br/>
        /// Example: 1
        /// </param>
        /// <param name="enableBackchannel">
        /// Controls whether the agent would backchannel (agent interjects the speaker with phrases like "yeah", "uh-huh" to signify interest and engagement). Backchannel when enabled tends to show up more in longer user utterances. If not set, agent will not backchannel.<br/>
        /// Example: true
        /// </param>
        /// <param name="backchannelFrequency">
        /// Only applicable when enable_backchannel is true. Controls how often the agent would backchannel when a backchannel is possible. Value ranging from [0,1]. Lower value means less frequent backchannel, while higher value means more frequent backchannel. If unset, default value 0.8 will apply.<br/>
        /// Example: 0.9
        /// </param>
        /// <param name="backchannelWords">
        /// Only applicable when enable_backchannel is true. A list of words that the agent would use as backchannel. If not set, default backchannel words will apply. Check out [backchannel default words](/agent/interaction-configuration#backchannel) for more details. Note that certain voices do not work too well with certain words, so it's recommended to experiment before adding any words.<br/>
        /// Example: [yeah, uh-huh]
        /// </param>
        /// <param name="reminderTriggerMs">
        /// If set (in milliseconds), will trigger a reminder to the agent to speak if the user has been silent for the specified duration after some agent speech. Must be a positive number. If unset, default value of 10000 ms (10 s) will apply.<br/>
        /// Example: 10000
        /// </param>
        /// <param name="reminderMaxCount">
        /// If set, controls how many times agent would remind user when user is unresponsive. Must be a non negative integer. If unset, default value of 1 will apply (remind once). Set to 0 to disable agent from reminding.<br/>
        /// Example: 2
        /// </param>
        /// <param name="ambientSound">
        /// If set, will add ambient environment sound to the call to make experience more realistic. Currently supports the following options:<br/>
        /// - `coffee-shop`: Coffee shop ambience with people chatting in background. [Listen to Ambience](https://retell-utils-public.s3.us-west-2.amazonaws.com/coffee-shop.wav)<br/>
        /// - `convention-hall`: Convention hall ambience, with some echo and people chatting in background. [Listen to Ambience](https://retell-utils-public.s3.us-west-2.amazonaws.com/convention-hall.wav)<br/>
        /// - `summer-outdoor`: Summer outdoor ambience with cicada chirping. [Listen to Ambience](https://retell-utils-public.s3.us-west-2.amazonaws.com/summer-outdoor.wav)<br/>
        /// - `mountain-outdoor`: Mountain outdoor ambience with birds singing. [Listen to Ambience](https://retell-utils-public.s3.us-west-2.amazonaws.com/mountain-outdoor.wav)<br/>
        /// - `static-noise`: Constant static noise. [Listen to Ambience](https://retell-utils-public.s3.us-west-2.amazonaws.com/static-noise.wav)<br/>
        /// - `call-center`: Call center work noise. [Listen to Ambience](https://retell-utils-public.s3.us-west-2.amazonaws.com/call-center.wav)<br/>
        /// - `custom`: Uploaded audio selected by `custom_ambient_sound_asset_id`, looped for the call.<br/>
        /// Set to `null` to remove ambient sound from this agent.
        /// </param>
        /// <param name="customAmbientSoundAssetId">
        /// Asset ID of the uploaded background audio. Required when `ambient_sound` is `custom`. Must reference an audio asset owned by the organization, uploaded through create-asset. Omitted fields preserve the existing selection. Switching to a preset or setting `ambient_sound` to null clears this reference.<br/>
        /// Example: asset_abc123def456
        /// </param>
        /// <param name="ambientSoundVolume">
        /// If set, will control the volume of the ambient sound. Value ranging from [0,2]. Lower value means quieter ambient sound, while higher value means louder ambient sound. If unset, default value 1 will apply.<br/>
        /// Example: 1
        /// </param>
        /// <param name="language">
        /// Specifies what language(s) the agent will operate in. Accepts either a single locale (e.g. `en-US`) or an array of locales for multilingual agents (e.g. `["en-US","es-ES"]`). If unset, defaults to `en-US`.
        /// </param>
        /// <param name="webhookUrl">
        /// The webhook for agent to listen to call events. See what events it would get at [webhook doc](/features/webhook). If set, will binds webhook events for this agent to the specified url, and will ignore the account level webhook for this agent. Set to `null` to remove webhook url from this agent.<br/>
        /// Example: https://webhook-url-here
        /// </param>
        /// <param name="webhookEvents">
        /// Which webhook events this agent should receive. If not set, defaults to call_started, call_ended, call_analyzed.
        /// </param>
        /// <param name="webhookTimeoutMs">
        /// The timeout for the webhook in milliseconds. If not set, default value of 10000 will apply.<br/>
        /// Example: 10000
        /// </param>
        /// <param name="boostedKeywords">
        /// Provide a customized list of keywords to bias the transcriber model, so that these words are more likely to get transcribed. Commonly used for names, brands, street, etc. Entries may reference dynamic variables with `{{variable}}` syntax.<br/>
        /// Example: [retell, kroger]
        /// </param>
        /// <param name="contactMemoryConfig">
        /// Contact memory settings for phone calls and SMS chats. Creating an agent defaults enable_update to false and enable_read to true. Updates only change the supplied flags; omitted flags stay unchanged and an empty object has no effect. Set a flag to false to disable it. The configuration cannot be cleared. Existing agents without this configuration have both disabled.
        /// </param>
        /// <param name="dataStorageSetting">
        /// Granular setting to manage how Retell stores sensitive data (transcripts, recordings, logs, etc.).<br/>
        /// This replaces the deprecated `opt_out_sensitive_data_storage` field.<br/>
        /// - `everything`: Store all data including transcripts, recordings, and logs.<br/>
        /// - `everything_except_pii`: Store data without PII when PII is detected.<br/>
        /// - `basic_attributes_only`: Store only basic attributes; no transcripts/recordings/logs.<br/>
        /// If not set, default value of "everything" will apply.<br/>
        /// Example: everything
        /// </param>
        /// <param name="dataStorageRetentionDays">
        /// Number of days to retain call/chat data before automatic deletion. Must be between 1 and 730 days. If not set, data is retained forever (no automatic deletion).<br/>
        /// Example: 30
        /// </param>
        /// <param name="optInSignedUrl">
        /// Whether this agent opts in for signed URLs for public logs and recordings. When enabled, the generated URLs will include security signatures that restrict access and automatically expire after 24 hours.<br/>
        /// Example: true
        /// </param>
        /// <param name="signedUrlExpirationMs">
        /// The expiration time for the signed url in milliseconds. Only applicable when opt_in_signed_url is true. If not set, default value of 86400000 (24 hours) will apply.<br/>
        /// Example: 86400000
        /// </param>
        /// <param name="pronunciationDictionary">
        /// A list of words / phrases and their pronunciation to be used to guide the audio synthesize for consistent pronunciation. Check the dashboard to see what provider supports this feature. Set to null to remove pronunciation dictionary from this agent.
        /// </param>
        /// <param name="enableDncDetection">
        /// If set to true, the agent recognizes requests to stop calling or contacting the user, confirms once, and on a clear yes ends the call with disconnection reason user_requested_dnc and sets do_not_call to true on the contact for the user's phone number. If unset, default value false will apply.<br/>
        /// Example: false
        /// </param>
        /// <param name="endCallAfterSilenceMs">
        /// If users stay silent for a period after agent speech, end the call. The minimum value allowed is 10,000 ms (10 s). By default, this is set to 600000 (10 min).<br/>
        /// Example: 600000
        /// </param>
        /// <param name="maxCallDurationMs">
        /// Maximum allowed length for the call, will force end the call if reached. The minimum value allowed is 60,000 ms (1 min), and maximum value allowed is 7,200,000 (2 hours). By default, this is set to 3,600,000 (1 hour).<br/>
        /// Example: 3600000
        /// </param>
        /// <param name="voicemailOption">
        /// If this option is set, the call will try to detect voicemail in the first 3 minutes of the call. Actions defined (hangup, or leave a message) will be applied when the voicemail is detected. Set this to null to disable voicemail detection.<br/>
        /// Example: {"action":{"type":"static_text","text":"Please give us a callback tomorrow at 10am."}}
        /// </param>
        /// <param name="ivrOption">
        /// If this option is set, the call will try to detect IVR in the first 3 minutes of the call. Actions defined will be applied when the IVR is detected. Set this to null to disable IVR detection.<br/>
        /// Example: {"action":{"type":"hangup"}}
        /// </param>
        /// <param name="callScreeningOption">
        /// If this option is set, the agent prompt will include call screen handling instructions for identity and call purpose questions. Set this to null to disable call screen prompt instructions.
        /// </param>
        /// <param name="postCallAnalysisData">
        /// Post call analysis data to extract from the call. This data will augment the pre-defined variables extracted in the call analysis. This will be available after the call ends.
        /// </param>
        /// <param name="postCallAnalysisModel">
        /// Available LLM models for agents.
        /// </param>
        /// <param name="beginMessageDelayMs">
        /// If set, will delay the first message by the specified amount of milliseconds, so that it gives user more time to prepare to take the call. Valid range is [0, 5000]. If not set or set to 0, agent will speak immediately. Only applicable when agent speaks first.<br/>
        /// Example: 1000
        /// </param>
        /// <param name="ringDurationMs">
        /// If set, the phone ringing will last for the specified amount of milliseconds. This applies for both outbound call ringtime, and call transfer ringtime. Default to 30000 (30 s). Valid range is [5000, 300000].<br/>
        /// Example: 30000
        /// </param>
        /// <param name="sttMode">
        /// If set, determines whether speech to text should focus on latency or accuracy. Default to fast mode. When set to custom, custom_stt_config must be provided.<br/>
        /// Example: fast
        /// </param>
        /// <param name="customSttConfig">
        /// Custom STT configuration. Only used when stt_mode is set to custom.
        /// </param>
        /// <param name="vocabSpecialization">
        /// If set, determines the vocabulary set to use for transcription. This setting only applies for English agents, for non English agent, this setting is a no-op. Default to general.<br/>
        /// Example: general
        /// </param>
        /// <param name="allowUserDtmf">
        /// If set to true, DTMF input will be accepted and processed. If false, any DTMF input will be ignored. Default to true.<br/>
        /// Example: true
        /// </param>
        /// <param name="allowDtmfInterruption">
        /// If set to true, DTMF input will interrupt the agent even when interruption_sensitivity is 0. Can be overridden per conversation or subagent node. Default to false.<br/>
        /// Example: false
        /// </param>
        /// <param name="userDtmfOptions"></param>
        /// <param name="denoisingMode">
        /// If set, determines what denoising mode to use. Use "no-denoise" to bypass all audio denoising. Default to noise-cancellation.<br/>
        /// Example: noise-cancellation
        /// </param>
        /// <param name="denoisingEnhancementLevel">
        /// Controls the enhancement level for background voice cancellation. Set to 0 to bypass background voice cancellation without BVC charges. Value ranging from [0,1]. Only applicable when denoising_mode is noise-and-background-speech-cancellation. Defaults to 0.8 if no value is configured. Set to null to clear the configured value. Omitting this field preserves the existing value.<br/>
        /// Example: 0.8
        /// </param>
        /// <param name="piiConfig"></param>
        /// <param name="guardrailConfig"></param>
        /// <param name="handbookConfig">
        /// Independently selectable handbook prompts for voice agents. An empty object enables the Retell-provided prompt. Set custom_prompt to use custom instructions, or omit a handbook to disable it.
        /// </param>
        /// <param name="enableColloquialModel">
        /// Whether to rewrite generated responses with the separately billed colloquial model. This setting is independent of handbook selection and is not supported for speech-to-speech response engines. Defaults to false.
        /// </param>
        /// <param name="timezone">
        /// IANA timezone for the agent (e.g. America/New_York). Defaults to America/Los_Angeles if not set.<br/>
        /// Example: America/New_York
        /// </param>
        /// <param name="preSessionTools">
        /// Integration (Agent Functions) tools run as a dependency graph during session setup, before the agent's first message. Outputs are injected as dynamic variables. On calls the graph gets one minute unless an outbound caller will be dialed after setup, in which case it gets five minutes. Past that session initialization continues and any remaining tools finish in the background, so their outputs no longer reach the agent's prompt. Set to null to clear.
        /// </param>
        /// <param name="postSessionTools">
        /// Integration (Agent Functions) tools run as a dependency graph during teardown, after post-call analysis. Each tool can be gated by a condition. On calls the graph is stopped after five minutes so teardown can finish. Set to null to clear.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentRequest(
            global::RetellAI.ResponseEngine? responseEngine,
            string? agentName,
            string? versionDescription,
            string? versionTitle,
            string? voiceId,
            global::RetellAI.AgentRequestVoiceModel? voiceModel,
            global::System.Collections.Generic.IList<string>? fallbackVoiceIds,
            double? voiceTemperature,
            double? voiceSpeed,
            bool? enableDynamicVoiceSpeed,
            bool? enableDynamicResponsiveness,
            double? volume,
            bool? enableExpressiveMode,
            global::System.Collections.Generic.IList<global::RetellAI.AgentRequestExpressiveEmotionTag>? expressiveEmotionTags,
            string? expressiveModePrompt,
            double? responsiveness,
            double? interruptionSensitivity,
            bool? enableBackchannel,
            double? backchannelFrequency,
            global::System.Collections.Generic.IList<string>? backchannelWords,
            double? reminderTriggerMs,
            int? reminderMaxCount,
            global::RetellAI.AgentRequestAmbientSound? ambientSound,
            string? customAmbientSoundAssetId,
            double? ambientSoundVolume,
            global::RetellAI.OneOf<global::RetellAI.Language?, global::System.Collections.Generic.IList<global::RetellAI.Language>>? language,
            string? webhookUrl,
            global::System.Collections.Generic.IList<global::RetellAI.AgentRequestWebhookEvent>? webhookEvents,
            int? webhookTimeoutMs,
            global::System.Collections.Generic.IList<string>? boostedKeywords,
            global::RetellAI.ContactMemoryConfig? contactMemoryConfig,
            global::RetellAI.AgentRequestDataStorageSetting? dataStorageSetting,
            int? dataStorageRetentionDays,
            bool? optInSignedUrl,
            int? signedUrlExpirationMs,
            global::System.Collections.Generic.IList<global::RetellAI.AgentRequestPronunciationDictionaryItem>? pronunciationDictionary,
            bool? enableDncDetection,
            int? endCallAfterSilenceMs,
            int? maxCallDurationMs,
            global::RetellAI.AgentRequestVoicemailOption? voicemailOption,
            global::RetellAI.AgentRequestIvrOption? ivrOption,
            global::RetellAI.CallScreeningOption? callScreeningOption,
            global::System.Collections.Generic.IList<global::RetellAI.PostCallAnalysisData>? postCallAnalysisData,
            global::RetellAI.NullableLLMModel? postCallAnalysisModel,
            int? beginMessageDelayMs,
            int? ringDurationMs,
            global::RetellAI.AgentRequestSttMode? sttMode,
            global::RetellAI.AgentRequestCustomSttConfig? customSttConfig,
            global::RetellAI.AgentRequestVocabSpecialization? vocabSpecialization,
            bool? allowUserDtmf,
            bool? allowDtmfInterruption,
            global::RetellAI.AgentRequestUserDtmfOptions? userDtmfOptions,
            global::RetellAI.AgentRequestDenoisingMode? denoisingMode,
            double? denoisingEnhancementLevel,
            global::RetellAI.PIIConfig? piiConfig,
            global::RetellAI.GuardrailConfig? guardrailConfig,
            global::RetellAI.VoiceHandbookConfig? handbookConfig,
            bool? enableColloquialModel,
            string? timezone,
            global::System.Collections.Generic.IList<global::RetellAI.PreSessionTool>? preSessionTools,
            global::System.Collections.Generic.IList<global::RetellAI.PostSessionTool>? postSessionTools)
        {
            this.ResponseEngine = responseEngine;
            this.AgentName = agentName;
            this.VersionDescription = versionDescription;
            this.VersionTitle = versionTitle;
            this.VoiceId = voiceId;
            this.VoiceModel = voiceModel;
            this.FallbackVoiceIds = fallbackVoiceIds;
            this.VoiceTemperature = voiceTemperature;
            this.VoiceSpeed = voiceSpeed;
            this.EnableDynamicVoiceSpeed = enableDynamicVoiceSpeed;
            this.EnableDynamicResponsiveness = enableDynamicResponsiveness;
            this.Volume = volume;
            this.EnableExpressiveMode = enableExpressiveMode;
            this.ExpressiveEmotionTags = expressiveEmotionTags;
            this.ExpressiveModePrompt = expressiveModePrompt;
            this.Responsiveness = responsiveness;
            this.InterruptionSensitivity = interruptionSensitivity;
            this.EnableBackchannel = enableBackchannel;
            this.BackchannelFrequency = backchannelFrequency;
            this.BackchannelWords = backchannelWords;
            this.ReminderTriggerMs = reminderTriggerMs;
            this.ReminderMaxCount = reminderMaxCount;
            this.AmbientSound = ambientSound;
            this.CustomAmbientSoundAssetId = customAmbientSoundAssetId;
            this.AmbientSoundVolume = ambientSoundVolume;
            this.Language = language;
            this.WebhookUrl = webhookUrl;
            this.WebhookEvents = webhookEvents;
            this.WebhookTimeoutMs = webhookTimeoutMs;
            this.BoostedKeywords = boostedKeywords;
            this.ContactMemoryConfig = contactMemoryConfig;
            this.DataStorageSetting = dataStorageSetting;
            this.DataStorageRetentionDays = dataStorageRetentionDays;
            this.OptInSignedUrl = optInSignedUrl;
            this.SignedUrlExpirationMs = signedUrlExpirationMs;
            this.PronunciationDictionary = pronunciationDictionary;
            this.EnableDncDetection = enableDncDetection;
            this.EndCallAfterSilenceMs = endCallAfterSilenceMs;
            this.MaxCallDurationMs = maxCallDurationMs;
            this.VoicemailOption = voicemailOption;
            this.IvrOption = ivrOption;
            this.CallScreeningOption = callScreeningOption;
            this.PostCallAnalysisData = postCallAnalysisData;
            this.PostCallAnalysisModel = postCallAnalysisModel;
            this.BeginMessageDelayMs = beginMessageDelayMs;
            this.RingDurationMs = ringDurationMs;
            this.SttMode = sttMode;
            this.CustomSttConfig = customSttConfig;
            this.VocabSpecialization = vocabSpecialization;
            this.AllowUserDtmf = allowUserDtmf;
            this.AllowDtmfInterruption = allowDtmfInterruption;
            this.UserDtmfOptions = userDtmfOptions;
            this.DenoisingMode = denoisingMode;
            this.DenoisingEnhancementLevel = denoisingEnhancementLevel;
            this.PiiConfig = piiConfig;
            this.GuardrailConfig = guardrailConfig;
            this.HandbookConfig = handbookConfig;
            this.EnableColloquialModel = enableColloquialModel;
            this.Timezone = timezone;
            this.PreSessionTools = preSessionTools;
            this.PostSessionTools = postSessionTools;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentRequest" /> class.
        /// </summary>
        public AgentRequest()
        {
        }

    }
}