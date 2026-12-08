
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// Required - there is no implicit immediate dial.
    /// </summary>
    public enum LaunchCampaignRequestScheduleType
    {
        /// <summary>
        ///
        /// </summary>
        Now,
        /// <summary>
        ///
        /// </summary>
        Scheduled,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class LaunchCampaignRequestScheduleTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this LaunchCampaignRequestScheduleType value)
        {
            return value switch
            {
                LaunchCampaignRequestScheduleType.Now => "now",
                LaunchCampaignRequestScheduleType.Scheduled => "scheduled",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static LaunchCampaignRequestScheduleType? ToEnum(string value)
        {
            return value switch
            {
                "now" => LaunchCampaignRequestScheduleType.Now,
                "scheduled" => LaunchCampaignRequestScheduleType.Scheduled,
                _ => null,
            };
        }
    }
}