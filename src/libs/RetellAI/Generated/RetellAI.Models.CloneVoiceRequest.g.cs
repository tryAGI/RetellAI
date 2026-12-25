
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CloneVoiceRequest
    {
        /// <summary>
        /// Audio files to use for voice cloning. Up to 25 files allowed. For Cartesia, MiniMax, OpenAI and xAI, only 1 file is supported. For Inworld, up to 3 files are supported.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("files")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<byte[]> Files { get; set; }

        /// <summary>
        /// Required for OpenAI. A recording of the same speaker reading, word for word, "I am the owner of this voice and I consent to OpenAI using this voice to create a synthetic voice model."
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("consent_recording")]
        public byte[]? ConsentRecording { get; set; }

        /// <summary>
        /// Required for OpenAI. A recording of the same speaker reading, word for word, "I am the owner of this voice and I consent to OpenAI using this voice to create a synthetic voice model."
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("consent_recordingname")]
        public string? ConsentRecordingname { get; set; }

        /// <summary>
        /// Name for the cloned voice
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voice_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string VoiceName { get; set; }

        /// <summary>
        /// Voice provider to use for cloning. `openai` and `xai` are available to Enterprise customers; other customers can contact support to enable them. An `openai` clone works only with GPT Live models, and an `xai` clone only with Grok speech-to-speech models.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voice_provider")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.CloneVoiceRequestVoiceProviderJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::RetellAI.CloneVoiceRequestVoiceProvider VoiceProvider { get; set; }

        /// <summary>
        /// Gender of voice.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gender")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.CloneVoiceRequestGenderJsonConverter))]
        public global::RetellAI.CloneVoiceRequestGender? Gender { get; set; }

        /// <summary>
        /// Accent of voice.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("accent")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.CloneVoiceRequestAccentJsonConverter))]
        public global::RetellAI.CloneVoiceRequestAccent? Accent { get; set; }

        /// <summary>
        /// Age of voice.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("age")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.CloneVoiceRequestAgeJsonConverter))]
        public global::RetellAI.CloneVoiceRequestAge? Age { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CloneVoiceRequest" /> class.
        /// </summary>
        /// <param name="files">
        /// Audio files to use for voice cloning. Up to 25 files allowed. For Cartesia, MiniMax, OpenAI and xAI, only 1 file is supported. For Inworld, up to 3 files are supported.
        /// </param>
        /// <param name="voiceName">
        /// Name for the cloned voice
        /// </param>
        /// <param name="voiceProvider">
        /// Voice provider to use for cloning. `openai` and `xai` are available to Enterprise customers; other customers can contact support to enable them. An `openai` clone works only with GPT Live models, and an `xai` clone only with Grok speech-to-speech models.
        /// </param>
        /// <param name="consentRecording">
        /// Required for OpenAI. A recording of the same speaker reading, word for word, "I am the owner of this voice and I consent to OpenAI using this voice to create a synthetic voice model."
        /// </param>
        /// <param name="consentRecordingname">
        /// Required for OpenAI. A recording of the same speaker reading, word for word, "I am the owner of this voice and I consent to OpenAI using this voice to create a synthetic voice model."
        /// </param>
        /// <param name="gender">
        /// Gender of voice.
        /// </param>
        /// <param name="accent">
        /// Accent of voice.
        /// </param>
        /// <param name="age">
        /// Age of voice.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CloneVoiceRequest(
            global::System.Collections.Generic.IList<byte[]> files,
            string voiceName,
            global::RetellAI.CloneVoiceRequestVoiceProvider voiceProvider,
            byte[]? consentRecording,
            string? consentRecordingname,
            global::RetellAI.CloneVoiceRequestGender? gender,
            global::RetellAI.CloneVoiceRequestAccent? accent,
            global::RetellAI.CloneVoiceRequestAge? age)
        {
            this.Files = files ?? throw new global::System.ArgumentNullException(nameof(files));
            this.ConsentRecording = consentRecording;
            this.ConsentRecordingname = consentRecordingname;
            this.VoiceName = voiceName ?? throw new global::System.ArgumentNullException(nameof(voiceName));
            this.VoiceProvider = voiceProvider;
            this.Gender = gender;
            this.Accent = accent;
            this.Age = age;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CloneVoiceRequest" /> class.
        /// </summary>
        public CloneVoiceRequest()
        {
        }

    }
}