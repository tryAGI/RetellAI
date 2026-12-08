
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum CampaignSequenceTimezoneSourceVariant1Type
    {
        /// <summary>
        ///
        /// </summary>
        AutoDetect,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CampaignSequenceTimezoneSourceVariant1TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CampaignSequenceTimezoneSourceVariant1Type value)
        {
            return value switch
            {
                CampaignSequenceTimezoneSourceVariant1Type.AutoDetect => "auto_detect",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CampaignSequenceTimezoneSourceVariant1Type? ToEnum(string value)
        {
            return value switch
            {
                "auto_detect" => CampaignSequenceTimezoneSourceVariant1Type.AutoDetect,
                _ => null,
            };
        }
    }
}