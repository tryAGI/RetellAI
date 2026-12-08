
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum PauseCampaignResponseStatus
    {
        /// <summary>
        ///
        /// </summary>
        Paused,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PauseCampaignResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PauseCampaignResponseStatus value)
        {
            return value switch
            {
                PauseCampaignResponseStatus.Paused => "paused",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PauseCampaignResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "paused" => PauseCampaignResponseStatus.Paused,
                _ => null,
            };
        }
    }
}