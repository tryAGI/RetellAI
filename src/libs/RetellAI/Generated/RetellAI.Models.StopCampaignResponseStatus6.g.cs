
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum StopCampaignResponseStatus6
    {
        /// <summary>
        ///
        /// </summary>
        Error,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class StopCampaignResponseStatus6Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this StopCampaignResponseStatus6 value)
        {
            return value switch
            {
                StopCampaignResponseStatus6.Error => "error",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static StopCampaignResponseStatus6? ToEnum(string value)
        {
            return value switch
            {
                "error" => StopCampaignResponseStatus6.Error,
                _ => null,
            };
        }
    }
}