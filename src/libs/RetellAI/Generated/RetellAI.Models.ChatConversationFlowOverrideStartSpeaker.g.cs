
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// Who starts the chat.
    /// </summary>
    public enum ChatConversationFlowOverrideStartSpeaker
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
    public static class ChatConversationFlowOverrideStartSpeakerExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ChatConversationFlowOverrideStartSpeaker value)
        {
            return value switch
            {
                ChatConversationFlowOverrideStartSpeaker.Agent => "agent",
                ChatConversationFlowOverrideStartSpeaker.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ChatConversationFlowOverrideStartSpeaker? ToEnum(string value)
        {
            return value switch
            {
                "agent" => ChatConversationFlowOverrideStartSpeaker.Agent,
                "user" => ChatConversationFlowOverrideStartSpeaker.User,
                _ => null,
            };
        }
    }
}