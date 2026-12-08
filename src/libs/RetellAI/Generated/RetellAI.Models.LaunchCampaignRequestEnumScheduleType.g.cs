
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum LaunchCampaignRequestEnumScheduleType
    {
        /// <summary>
        ///
        /// </summary>
        Now,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class LaunchCampaignRequestEnumScheduleTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this LaunchCampaignRequestEnumScheduleType value)
        {
            return value switch
            {
                LaunchCampaignRequestEnumScheduleType.Now => "now",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static LaunchCampaignRequestEnumScheduleType? ToEnum(string value)
        {
            return value switch
            {
                "now" => LaunchCampaignRequestEnumScheduleType.Now,
                _ => null,
            };
        }
    }
}