
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum UploadAndLaunchCampaignRequestCampaignScheduleType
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
    public static class UploadAndLaunchCampaignRequestCampaignScheduleTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UploadAndLaunchCampaignRequestCampaignScheduleType value)
        {
            return value switch
            {
                UploadAndLaunchCampaignRequestCampaignScheduleType.Now => "now",
                UploadAndLaunchCampaignRequestCampaignScheduleType.Scheduled => "scheduled",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UploadAndLaunchCampaignRequestCampaignScheduleType? ToEnum(string value)
        {
            return value switch
            {
                "now" => UploadAndLaunchCampaignRequestCampaignScheduleType.Now,
                "scheduled" => UploadAndLaunchCampaignRequestCampaignScheduleType.Scheduled,
                _ => null,
            };
        }
    }
}