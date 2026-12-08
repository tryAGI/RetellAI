
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum CampaignContactChatRecordChatStatus
    {
        /// <summary>
        ///
        /// </summary>
        Ended,
        /// <summary>
        ///
        /// </summary>
        Error,
        /// <summary>
        ///
        /// </summary>
        Ongoing,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CampaignContactChatRecordChatStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CampaignContactChatRecordChatStatus value)
        {
            return value switch
            {
                CampaignContactChatRecordChatStatus.Ended => "ended",
                CampaignContactChatRecordChatStatus.Error => "error",
                CampaignContactChatRecordChatStatus.Ongoing => "ongoing",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CampaignContactChatRecordChatStatus? ToEnum(string value)
        {
            return value switch
            {
                "ended" => CampaignContactChatRecordChatStatus.Ended,
                "error" => CampaignContactChatRecordChatStatus.Error,
                "ongoing" => CampaignContactChatRecordChatStatus.Ongoing,
                _ => null,
            };
        }
    }
}