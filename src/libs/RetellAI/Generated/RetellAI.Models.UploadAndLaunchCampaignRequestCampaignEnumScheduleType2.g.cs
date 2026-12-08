
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum UploadAndLaunchCampaignRequestCampaignEnumScheduleType2
    {
        /// <summary>
        ///
        /// </summary>
        Scheduled,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UploadAndLaunchCampaignRequestCampaignEnumScheduleType2Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UploadAndLaunchCampaignRequestCampaignEnumScheduleType2 value)
        {
            return value switch
            {
                UploadAndLaunchCampaignRequestCampaignEnumScheduleType2.Scheduled => "scheduled",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UploadAndLaunchCampaignRequestCampaignEnumScheduleType2? ToEnum(string value)
        {
            return value switch
            {
                "scheduled" => UploadAndLaunchCampaignRequestCampaignEnumScheduleType2.Scheduled,
                _ => null,
            };
        }
    }
}