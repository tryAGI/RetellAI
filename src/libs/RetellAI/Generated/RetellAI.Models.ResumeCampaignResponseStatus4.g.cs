
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum ResumeCampaignResponseStatus4
    {
        /// <summary>
        ///
        /// </summary>
        Error,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResumeCampaignResponseStatus4Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResumeCampaignResponseStatus4 value)
        {
            return value switch
            {
                ResumeCampaignResponseStatus4.Error => "error",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResumeCampaignResponseStatus4? ToEnum(string value)
        {
            return value switch
            {
                "error" => ResumeCampaignResponseStatus4.Error,
                _ => null,
            };
        }
    }
}