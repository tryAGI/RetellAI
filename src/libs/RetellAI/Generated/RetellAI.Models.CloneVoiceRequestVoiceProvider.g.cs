
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// Voice provider to use for cloning. `openai` and `xai` are available to Enterprise customers; other customers can contact support to enable them. An `openai` clone works only with GPT Live models, and an `xai` clone only with Grok speech-to-speech models.
    /// </summary>
    public enum CloneVoiceRequestVoiceProvider
    {
        /// <summary>
        ///
        /// </summary>
        Cartesia,
        /// <summary>
        ///
        /// </summary>
        Elevenlabs,
        /// <summary>
        ///
        /// </summary>
        FishAudio,
        /// <summary>
        ///
        /// </summary>
        Inworld,
        /// <summary>
        ///
        /// </summary>
        Minimax,
        /// <summary>
        ///
        /// </summary>
        Openai,
        /// <summary>
        ///
        /// </summary>
        Platform,
        /// <summary>
        ///
        /// </summary>
        Xai,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CloneVoiceRequestVoiceProviderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CloneVoiceRequestVoiceProvider value)
        {
            return value switch
            {
                CloneVoiceRequestVoiceProvider.Cartesia => "cartesia",
                CloneVoiceRequestVoiceProvider.Elevenlabs => "elevenlabs",
                CloneVoiceRequestVoiceProvider.FishAudio => "fish_audio",
                CloneVoiceRequestVoiceProvider.Inworld => "inworld",
                CloneVoiceRequestVoiceProvider.Minimax => "minimax",
                CloneVoiceRequestVoiceProvider.Openai => "openai",
                CloneVoiceRequestVoiceProvider.Platform => "platform",
                CloneVoiceRequestVoiceProvider.Xai => "xai",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CloneVoiceRequestVoiceProvider? ToEnum(string value)
        {
            return value switch
            {
                "cartesia" => CloneVoiceRequestVoiceProvider.Cartesia,
                "elevenlabs" => CloneVoiceRequestVoiceProvider.Elevenlabs,
                "fish_audio" => CloneVoiceRequestVoiceProvider.FishAudio,
                "inworld" => CloneVoiceRequestVoiceProvider.Inworld,
                "minimax" => CloneVoiceRequestVoiceProvider.Minimax,
                "openai" => CloneVoiceRequestVoiceProvider.Openai,
                "platform" => CloneVoiceRequestVoiceProvider.Platform,
                "xai" => CloneVoiceRequestVoiceProvider.Xai,
                _ => null,
            };
        }
    }
}