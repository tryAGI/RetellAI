
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum ResumeCampaignResponseStatus7
    {
        /// <summary>
        ///
        /// </summary>
        Error,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResumeCampaignResponseStatus7Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResumeCampaignResponseStatus7 value)
        {
            return value switch
            {
                ResumeCampaignResponseStatus7.Error => "error",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResumeCampaignResponseStatus7? ToEnum(string value)
        {
            return value switch
            {
                "error" => ResumeCampaignResponseStatus7.Error,
                _ => null,
            };
        }
    }
}