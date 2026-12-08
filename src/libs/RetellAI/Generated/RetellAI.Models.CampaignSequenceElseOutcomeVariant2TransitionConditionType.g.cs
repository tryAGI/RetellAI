
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum CampaignSequenceElseOutcomeVariant2TransitionConditionType
    {
        /// <summary>
        ///
        /// </summary>
        Prompt,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CampaignSequenceElseOutcomeVariant2TransitionConditionTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CampaignSequenceElseOutcomeVariant2TransitionConditionType value)
        {
            return value switch
            {
                CampaignSequenceElseOutcomeVariant2TransitionConditionType.Prompt => "prompt",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CampaignSequenceElseOutcomeVariant2TransitionConditionType? ToEnum(string value)
        {
            return value switch
            {
                "prompt" => CampaignSequenceElseOutcomeVariant2TransitionConditionType.Prompt,
                _ => null,
            };
        }
    }
}