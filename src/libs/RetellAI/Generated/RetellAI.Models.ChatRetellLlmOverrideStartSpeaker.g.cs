
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// Who starts the chat.
    /// </summary>
    public enum ChatRetellLlmOverrideStartSpeaker
    {
        /// <summary>
        ///
        /// </summary>
        Agent,
        /// <summary>
        ///
        /// </summary>
        User,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ChatRetellLlmOverrideStartSpeakerExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ChatRetellLlmOverrideStartSpeaker value)
        {
            return value switch
            {
                ChatRetellLlmOverrideStartSpeaker.Agent => "agent",
                ChatRetellLlmOverrideStartSpeaker.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ChatRetellLlmOverrideStartSpeaker? ToEnum(string value)
        {
            return value switch
            {
                "agent" => ChatRetellLlmOverrideStartSpeaker.Agent,
                "user" => ChatRetellLlmOverrideStartSpeaker.User,
                _ => null,
            };
        }
    }
}