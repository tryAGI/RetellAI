
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum CampaignSequenceHolidayExclusionType
    {
        /// <summary>
        ///
        /// </summary>
        Static,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CampaignSequenceHolidayExclusionTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CampaignSequenceHolidayExclusionType value)
        {
            return value switch
            {
                CampaignSequenceHolidayExclusionType.Static => "static",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CampaignSequenceHolidayExclusionType? ToEnum(string value)
        {
            return value switch
            {
                "static" => CampaignSequenceHolidayExclusionType.Static,
                _ => null,
            };
        }
    }
}