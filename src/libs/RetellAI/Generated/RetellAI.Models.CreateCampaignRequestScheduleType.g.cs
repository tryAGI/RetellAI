
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// Launch the campaign in this request, now or at schedule_timestamp. Omit to create a draft, which places no calls until launch-campaign launches it.
    /// </summary>
    public enum CreateCampaignRequestScheduleType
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
    public static class CreateCampaignRequestScheduleTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateCampaignRequestScheduleType value)
        {
            return value switch
            {
                CreateCampaignRequestScheduleType.Now => "now",
                CreateCampaignRequestScheduleType.Scheduled => "scheduled",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateCampaignRequestScheduleType? ToEnum(string value)
        {
            return value switch
            {
                "now" => CreateCampaignRequestScheduleType.Now,
                "scheduled" => CreateCampaignRequestScheduleType.Scheduled,
                _ => null,
            };
        }
    }
}