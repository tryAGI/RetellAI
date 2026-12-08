
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateCampaignRequestVariant2ScheduleType
    {
        /// <summary>
        ///
        /// </summary>
        Now,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateCampaignRequestVariant2ScheduleTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateCampaignRequestVariant2ScheduleType value)
        {
            return value switch
            {
                CreateCampaignRequestVariant2ScheduleType.Now => "now",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateCampaignRequestVariant2ScheduleType? ToEnum(string value)
        {
            return value switch
            {
                "now" => CreateCampaignRequestVariant2ScheduleType.Now,
                _ => null,
            };
        }
    }
}