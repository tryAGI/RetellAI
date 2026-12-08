
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum LaunchCampaignResponseStatus
    {
        /// <summary>
        ///
        /// </summary>
        Error,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class LaunchCampaignResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this LaunchCampaignResponseStatus value)
        {
            return value switch
            {
                LaunchCampaignResponseStatus.Error => "error",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static LaunchCampaignResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "error" => LaunchCampaignResponseStatus.Error,
                _ => null,
            };
        }
    }
}