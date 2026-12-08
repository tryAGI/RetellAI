
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum PauseCampaignResponseStatus4
    {
        /// <summary>
        ///
        /// </summary>
        Error,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PauseCampaignResponseStatus4Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PauseCampaignResponseStatus4 value)
        {
            return value switch
            {
                PauseCampaignResponseStatus4.Error => "error",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PauseCampaignResponseStatus4? ToEnum(string value)
        {
            return value switch
            {
                "error" => PauseCampaignResponseStatus4.Error,
                _ => null,
            };
        }
    }
}