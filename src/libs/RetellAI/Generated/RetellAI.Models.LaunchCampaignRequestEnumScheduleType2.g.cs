
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum LaunchCampaignRequestEnumScheduleType2
    {
        /// <summary>
        ///
        /// </summary>
        Scheduled,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class LaunchCampaignRequestEnumScheduleType2Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this LaunchCampaignRequestEnumScheduleType2 value)
        {
            return value switch
            {
                LaunchCampaignRequestEnumScheduleType2.Scheduled => "scheduled",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static LaunchCampaignRequestEnumScheduleType2? ToEnum(string value)
        {
            return value switch
            {
                "scheduled" => LaunchCampaignRequestEnumScheduleType2.Scheduled,
                _ => null,
            };
        }
    }
}