
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum CampaignContactConversationRecordDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Call,
        /// <summary>
        ///
        /// </summary>
        Chat,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CampaignContactConversationRecordDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CampaignContactConversationRecordDiscriminatorType value)
        {
            return value switch
            {
                CampaignContactConversationRecordDiscriminatorType.Call => "call",
                CampaignContactConversationRecordDiscriminatorType.Chat => "chat",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CampaignContactConversationRecordDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "call" => CampaignContactConversationRecordDiscriminatorType.Call,
                "chat" => CampaignContactConversationRecordDiscriminatorType.Chat,
                _ => null,
            };
        }
    }
}