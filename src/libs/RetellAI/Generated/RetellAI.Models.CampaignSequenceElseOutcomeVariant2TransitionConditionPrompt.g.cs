
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum CampaignSequenceElseOutcomeVariant2TransitionConditionPrompt
    {
        /// <summary>
        ///
        /// </summary>
        Else,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CampaignSequenceElseOutcomeVariant2TransitionConditionPromptExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CampaignSequenceElseOutcomeVariant2TransitionConditionPrompt value)
        {
            return value switch
            {
                CampaignSequenceElseOutcomeVariant2TransitionConditionPrompt.Else => "Else",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CampaignSequenceElseOutcomeVariant2TransitionConditionPrompt? ToEnum(string value)
        {
            return value switch
            {
                "Else" => CampaignSequenceElseOutcomeVariant2TransitionConditionPrompt.Else,
                _ => null,
            };
        }
    }
}