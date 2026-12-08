
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum CampaignContactChatRecordType
    {
        /// <summary>
        ///
        /// </summary>
        Chat,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CampaignContactChatRecordTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CampaignContactChatRecordType value)
        {
            return value switch
            {
                CampaignContactChatRecordType.Chat => "chat",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CampaignContactChatRecordType? ToEnum(string value)
        {
            return value switch
            {
                "chat" => CampaignContactChatRecordType.Chat,
                _ => null,
            };
        }
    }
}