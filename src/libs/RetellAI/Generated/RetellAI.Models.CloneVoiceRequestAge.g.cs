
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// Age of voice.
    /// </summary>
    public enum CloneVoiceRequestAge
    {
        /// <summary>
        ///
        /// </summary>
        MiddleAged,
        /// <summary>
        ///
        /// </summary>
        Old,
        /// <summary>
        ///
        /// </summary>
        Young,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CloneVoiceRequestAgeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CloneVoiceRequestAge value)
        {
            return value switch
            {
                CloneVoiceRequestAge.MiddleAged => "Middle Aged",
                CloneVoiceRequestAge.Old => "Old",
                CloneVoiceRequestAge.Young => "Young",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CloneVoiceRequestAge? ToEnum(string value)
        {
            return value switch
            {
                "Middle Aged" => CloneVoiceRequestAge.MiddleAged,
                "Old" => CloneVoiceRequestAge.Old,
                "Young" => CloneVoiceRequestAge.Young,
                _ => null,
            };
        }
    }
}