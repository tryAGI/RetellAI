
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum CampaignSequenceTimezoneSourceVariant2Type
    {
        /// <summary>
        ///
        /// </summary>
        DynamicVariable,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CampaignSequenceTimezoneSourceVariant2TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CampaignSequenceTimezoneSourceVariant2Type value)
        {
            return value switch
            {
                CampaignSequenceTimezoneSourceVariant2Type.DynamicVariable => "dynamic_variable",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CampaignSequenceTimezoneSourceVariant2Type? ToEnum(string value)
        {
            return value switch
            {
                "dynamic_variable" => CampaignSequenceTimezoneSourceVariant2Type.DynamicVariable,
                _ => null,
            };
        }
    }
}