
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum CampaignSequencePromptConditionType
    {
        /// <summary>
        ///
        /// </summary>
        Prompt,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CampaignSequencePromptConditionTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CampaignSequencePromptConditionType value)
        {
            return value switch
            {
                CampaignSequencePromptConditionType.Prompt => "prompt",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CampaignSequencePromptConditionType? ToEnum(string value)
        {
            return value switch
            {
                "prompt" => CampaignSequencePromptConditionType.Prompt,
                _ => null,
            };
        }
    }
}