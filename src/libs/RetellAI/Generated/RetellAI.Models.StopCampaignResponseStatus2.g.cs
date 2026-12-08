
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum StopCampaignResponseStatus2
    {
        /// <summary>
        ///
        /// </summary>
        Error,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class StopCampaignResponseStatus2Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this StopCampaignResponseStatus2 value)
        {
            return value switch
            {
                StopCampaignResponseStatus2.Error => "error",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static StopCampaignResponseStatus2? ToEnum(string value)
        {
            return value switch
            {
                "error" => StopCampaignResponseStatus2.Error,
                _ => null,
            };
        }
    }
}