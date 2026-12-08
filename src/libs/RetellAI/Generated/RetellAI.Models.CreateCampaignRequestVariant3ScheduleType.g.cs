
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateCampaignRequestVariant3ScheduleType
    {
        /// <summary>
        ///
        /// </summary>
        Scheduled,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateCampaignRequestVariant3ScheduleTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateCampaignRequestVariant3ScheduleType value)
        {
            return value switch
            {
                CreateCampaignRequestVariant3ScheduleType.Scheduled => "scheduled",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateCampaignRequestVariant3ScheduleType? ToEnum(string value)
        {
            return value switch
            {
                "scheduled" => CreateCampaignRequestVariant3ScheduleType.Scheduled,
                _ => null,
            };
        }
    }
}