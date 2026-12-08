
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum UploadAndLaunchCampaignResponseStatus
    {
        /// <summary>
        ///
        /// </summary>
        Error,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UploadAndLaunchCampaignResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UploadAndLaunchCampaignResponseStatus value)
        {
            return value switch
            {
                UploadAndLaunchCampaignResponseStatus.Error => "error",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UploadAndLaunchCampaignResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "error" => UploadAndLaunchCampaignResponseStatus.Error,
                _ => null,
            };
        }
    }
}