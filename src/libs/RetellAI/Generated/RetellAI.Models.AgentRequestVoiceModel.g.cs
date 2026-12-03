
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// Select the voice model used for the selected voice. Each provider has a set of available voice models. Set to null to remove voice model selection, and default ones will apply. Check out dashboard for more details of each voice model.
    /// </summary>
    public enum AgentRequestVoiceModel
    {
        /// <summary>
        ///
        /// </summary>
        Drama3,
        /// <summary>
        ///
        /// </summary>
        ElevenFlashV2,
        /// <summary>
        ///
        /// </summary>
        ElevenFlashV25,
        /// <summary>
        ///
        /// </summary>
        ElevenMultilingualV2,
        /// <summary>
        ///
        /// </summary>
        ElevenV3,
        /// <summary>
        ///
        /// </summary>
        ElevenV3Conversational,
        /// <summary>
        ///
        /// </summary>
        ElevenV4,
        /// <summary>
        ///
        /// </summary>
        ElevenV4Turbo,
        /// <summary>
        ///
        /// </summary>
        Gpt4oMiniTts,
        /// <summary>
        ///
        /// </summary>
        InworldTts2,
        /// <summary>
        ///
        /// </summary>
        InworldTts2Flash,
        /// <summary>
        ///
        /// </summary>
        OpenapiJsonNullSentinelValue2bf936000fe44250987aE5ddb203e464,
        /// <summary>
        ///
        /// </summary>
        S1,
        /// <summary>
        ///
        /// </summary>
        S2Pro,
        /// <summary>
        ///
        /// </summary>
        S21Pro,
        /// <summary>
        ///
        /// </summary>
        S3Pro,
        /// <summary>
        ///
        /// </summary>
        Sonic3,
        /// <summary>
        ///
        /// </summary>
        Sonic3Latest,
        /// <summary>
        ///
        /// </summary>
        Sonic35,
        /// <summary>
        ///
        /// </summary>
        Sonic36,
        /// <summary>
        ///
        /// </summary>
        Speech02Turbo,
        /// <summary>
        ///
        /// </summary>
        Speech28Turbo,
        /// <summary>
        ///
        /// </summary>
        Tts1,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentRequestVoiceModelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentRequestVoiceModel value)
        {
            return value switch
            {
                AgentRequestVoiceModel.Drama3 => "drama-3",
                AgentRequestVoiceModel.ElevenFlashV2 => "eleven_flash_v2",
                AgentRequestVoiceModel.ElevenFlashV25 => "eleven_flash_v2_5",
                AgentRequestVoiceModel.ElevenMultilingualV2 => "eleven_multilingual_v2",
                AgentRequestVoiceModel.ElevenV3 => "eleven_v3",
                AgentRequestVoiceModel.ElevenV3Conversational => "eleven_v3_conversational",
                AgentRequestVoiceModel.ElevenV4 => "eleven_v4",
                AgentRequestVoiceModel.ElevenV4Turbo => "eleven_v4_turbo",
                AgentRequestVoiceModel.Gpt4oMiniTts => "gpt-4o-mini-tts",
                AgentRequestVoiceModel.InworldTts2 => "inworld-tts-2",
                AgentRequestVoiceModel.InworldTts2Flash => "inworld-tts-2-flash",
                AgentRequestVoiceModel.OpenapiJsonNullSentinelValue2bf936000fe44250987aE5ddb203e464 => "openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464",
                AgentRequestVoiceModel.S1 => "s1",
                AgentRequestVoiceModel.S2Pro => "s2-pro",
                AgentRequestVoiceModel.S21Pro => "s2.1-pro",
                AgentRequestVoiceModel.S3Pro => "s3-pro",
                AgentRequestVoiceModel.Sonic3 => "sonic-3",
                AgentRequestVoiceModel.Sonic3Latest => "sonic-3-latest",
                AgentRequestVoiceModel.Sonic35 => "sonic-3.5",
                AgentRequestVoiceModel.Sonic36 => "sonic-3.6",
                AgentRequestVoiceModel.Speech02Turbo => "speech-02-turbo",
                AgentRequestVoiceModel.Speech28Turbo => "speech-2.8-turbo",
                AgentRequestVoiceModel.Tts1 => "tts-1",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentRequestVoiceModel? ToEnum(string value)
        {
            return value switch
            {
                "drama-3" => AgentRequestVoiceModel.Drama3,
                "eleven_flash_v2" => AgentRequestVoiceModel.ElevenFlashV2,
                "eleven_flash_v2_5" => AgentRequestVoiceModel.ElevenFlashV25,
                "eleven_multilingual_v2" => AgentRequestVoiceModel.ElevenMultilingualV2,
                "eleven_v3" => AgentRequestVoiceModel.ElevenV3,
                "eleven_v3_conversational" => AgentRequestVoiceModel.ElevenV3Conversational,
                "eleven_v4" => AgentRequestVoiceModel.ElevenV4,
                "eleven_v4_turbo" => AgentRequestVoiceModel.ElevenV4Turbo,
                "gpt-4o-mini-tts" => AgentRequestVoiceModel.Gpt4oMiniTts,
                "inworld-tts-2" => AgentRequestVoiceModel.InworldTts2,
                "inworld-tts-2-flash" => AgentRequestVoiceModel.InworldTts2Flash,
                "openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464" => AgentRequestVoiceModel.OpenapiJsonNullSentinelValue2bf936000fe44250987aE5ddb203e464,
                "s1" => AgentRequestVoiceModel.S1,
                "s2-pro" => AgentRequestVoiceModel.S2Pro,
                "s2.1-pro" => AgentRequestVoiceModel.S21Pro,
                "s3-pro" => AgentRequestVoiceModel.S3Pro,
                "sonic-3" => AgentRequestVoiceModel.Sonic3,
                "sonic-3-latest" => AgentRequestVoiceModel.Sonic3Latest,
                "sonic-3.5" => AgentRequestVoiceModel.Sonic35,
                "sonic-3.6" => AgentRequestVoiceModel.Sonic36,
                "speech-02-turbo" => AgentRequestVoiceModel.Speech02Turbo,
                "speech-2.8-turbo" => AgentRequestVoiceModel.Speech28Turbo,
                "tts-1" => AgentRequestVoiceModel.Tts1,
                _ => null,
            };
        }
    }
}