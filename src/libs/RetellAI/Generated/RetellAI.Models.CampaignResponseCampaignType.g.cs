
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum CampaignResponseCampaignType
    {
        /// <summary>
        ///
        /// </summary>
        AlwaysOn,
        /// <summary>
        ///
        /// </summary>
        OneTime,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CampaignResponseCampaignTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CampaignResponseCampaignType value)
        {
            return value switch
            {
                CampaignResponseCampaignType.AlwaysOn => "always_on",
                CampaignResponseCampaignType.OneTime => "one_time",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CampaignResponseCampaignType? ToEnum(string value)
        {
            return value switch
            {
                "always_on" => CampaignResponseCampaignType.AlwaysOn,
                "one_time" => CampaignResponseCampaignType.OneTime,
                _ => null,
            };
        }
    }
}