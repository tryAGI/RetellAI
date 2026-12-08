
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum UploadAndLaunchCampaignRequestCampaignEnumScheduleType
    {
        /// <summary>
        ///
        /// </summary>
        Now,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UploadAndLaunchCampaignRequestCampaignEnumScheduleTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UploadAndLaunchCampaignRequestCampaignEnumScheduleType value)
        {
            return value switch
            {
                UploadAndLaunchCampaignRequestCampaignEnumScheduleType.Now => "now",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UploadAndLaunchCampaignRequestCampaignEnumScheduleType? ToEnum(string value)
        {
            return value switch
            {
                "now" => UploadAndLaunchCampaignRequestCampaignEnumScheduleType.Now,
                _ => null,
            };
        }
    }
}