
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum ValidateCampaignResponseStatus
    {
        /// <summary>
        ///
        /// </summary>
        Error,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ValidateCampaignResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ValidateCampaignResponseStatus value)
        {
            return value switch
            {
                ValidateCampaignResponseStatus.Error => "error",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ValidateCampaignResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "error" => ValidateCampaignResponseStatus.Error,
                _ => null,
            };
        }
    }
}