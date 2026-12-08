
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum ResumeCampaignResponseStatus3
    {
        /// <summary>
        ///
        /// </summary>
        Error,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResumeCampaignResponseStatus3Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResumeCampaignResponseStatus3 value)
        {
            return value switch
            {
                ResumeCampaignResponseStatus3.Error => "error",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResumeCampaignResponseStatus3? ToEnum(string value)
        {
            return value switch
            {
                "error" => ResumeCampaignResponseStatus3.Error,
                _ => null,
            };
        }
    }
}