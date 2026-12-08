
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum PurchaseCampaignNumbersResponseStatus
    {
        /// <summary>
        ///
        /// </summary>
        Error,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PurchaseCampaignNumbersResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PurchaseCampaignNumbersResponseStatus value)
        {
            return value switch
            {
                PurchaseCampaignNumbersResponseStatus.Error => "error",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PurchaseCampaignNumbersResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "error" => PurchaseCampaignNumbersResponseStatus.Error,
                _ => null,
            };
        }
    }
}