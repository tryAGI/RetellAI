
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum ResumeCampaignResponseStatus2
    {
        /// <summary>
        ///
        /// </summary>
        Error,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResumeCampaignResponseStatus2Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResumeCampaignResponseStatus2 value)
        {
            return value switch
            {
                ResumeCampaignResponseStatus2.Error => "error",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResumeCampaignResponseStatus2? ToEnum(string value)
        {
            return value switch
            {
                "error" => ResumeCampaignResponseStatus2.Error,
                _ => null,
            };
        }
    }
}