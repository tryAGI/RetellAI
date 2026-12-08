
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum PauseCampaignResponseStatus2
    {
        /// <summary>
        ///
        /// </summary>
        Error,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PauseCampaignResponseStatus2Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PauseCampaignResponseStatus2 value)
        {
            return value switch
            {
                PauseCampaignResponseStatus2.Error => "error",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PauseCampaignResponseStatus2? ToEnum(string value)
        {
            return value switch
            {
                "error" => PauseCampaignResponseStatus2.Error,
                _ => null,
            };
        }
    }
}