
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum PauseCampaignResponseStatus3
    {
        /// <summary>
        ///
        /// </summary>
        Error,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PauseCampaignResponseStatus3Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PauseCampaignResponseStatus3 value)
        {
            return value switch
            {
                PauseCampaignResponseStatus3.Error => "error",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PauseCampaignResponseStatus3? ToEnum(string value)
        {
            return value switch
            {
                "error" => PauseCampaignResponseStatus3.Error,
                _ => null,
            };
        }
    }
}