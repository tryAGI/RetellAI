
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum PauseCampaignResponseStatus5
    {
        /// <summary>
        ///
        /// </summary>
        Error,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PauseCampaignResponseStatus5Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PauseCampaignResponseStatus5 value)
        {
            return value switch
            {
                PauseCampaignResponseStatus5.Error => "error",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PauseCampaignResponseStatus5? ToEnum(string value)
        {
            return value switch
            {
                "error" => PauseCampaignResponseStatus5.Error,
                _ => null,
            };
        }
    }
}