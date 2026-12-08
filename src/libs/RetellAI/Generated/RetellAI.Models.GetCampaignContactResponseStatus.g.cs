
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum GetCampaignContactResponseStatus
    {
        /// <summary>
        ///
        /// </summary>
        Error,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetCampaignContactResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetCampaignContactResponseStatus value)
        {
            return value switch
            {
                GetCampaignContactResponseStatus.Error => "error",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetCampaignContactResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "error" => GetCampaignContactResponseStatus.Error,
                _ => null,
            };
        }
    }
}