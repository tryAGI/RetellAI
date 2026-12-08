
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum CampaignSequenceAgentBindingType
    {
        /// <summary>
        ///
        /// </summary>
        Const,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CampaignSequenceAgentBindingTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CampaignSequenceAgentBindingType value)
        {
            return value switch
            {
                CampaignSequenceAgentBindingType.Const => "const",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CampaignSequenceAgentBindingType? ToEnum(string value)
        {
            return value switch
            {
                "const" => CampaignSequenceAgentBindingType.Const,
                _ => null,
            };
        }
    }
}