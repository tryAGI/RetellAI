
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum StopCampaignResponseStatus4
    {
        /// <summary>
        ///
        /// </summary>
        Error,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class StopCampaignResponseStatus4Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this StopCampaignResponseStatus4 value)
        {
            return value switch
            {
                StopCampaignResponseStatus4.Error => "error",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static StopCampaignResponseStatus4? ToEnum(string value)
        {
            return value switch
            {
                "error" => StopCampaignResponseStatus4.Error,
                _ => null,
            };
        }
    }
}