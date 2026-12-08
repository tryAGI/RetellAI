
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum CampaignSequenceTimezoneSourceVariant3Type
    {
        /// <summary>
        ///
        /// </summary>
        Const,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CampaignSequenceTimezoneSourceVariant3TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CampaignSequenceTimezoneSourceVariant3Type value)
        {
            return value switch
            {
                CampaignSequenceTimezoneSourceVariant3Type.Const => "const",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CampaignSequenceTimezoneSourceVariant3Type? ToEnum(string value)
        {
            return value switch
            {
                "const" => CampaignSequenceTimezoneSourceVariant3Type.Const,
                _ => null,
            };
        }
    }
}