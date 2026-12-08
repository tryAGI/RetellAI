
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum CampaignContactSourceType
    {
        /// <summary>
        ///
        /// </summary>
        Contact,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CampaignContactSourceTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CampaignContactSourceType value)
        {
            return value switch
            {
                CampaignContactSourceType.Contact => "contact",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CampaignContactSourceType? ToEnum(string value)
        {
            return value switch
            {
                "contact" => CampaignContactSourceType.Contact,
                _ => null,
            };
        }
    }
}