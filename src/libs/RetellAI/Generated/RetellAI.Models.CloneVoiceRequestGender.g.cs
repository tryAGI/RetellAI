
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// Gender of voice.
    /// </summary>
    public enum CloneVoiceRequestGender
    {
        /// <summary>
        ///
        /// </summary>
        Female,
        /// <summary>
        ///
        /// </summary>
        Male,
        /// <summary>
        ///
        /// </summary>
        Neutral,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CloneVoiceRequestGenderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CloneVoiceRequestGender value)
        {
            return value switch
            {
                CloneVoiceRequestGender.Female => "female",
                CloneVoiceRequestGender.Male => "male",
                CloneVoiceRequestGender.Neutral => "neutral",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CloneVoiceRequestGender? ToEnum(string value)
        {
            return value switch
            {
                "female" => CloneVoiceRequestGender.Female,
                "male" => CloneVoiceRequestGender.Male,
                "neutral" => CloneVoiceRequestGender.Neutral,
                _ => null,
            };
        }
    }
}