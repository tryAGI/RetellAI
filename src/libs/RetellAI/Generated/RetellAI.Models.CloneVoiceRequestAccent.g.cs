
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// Accent of voice.
    /// </summary>
    public enum CloneVoiceRequestAccent
    {
        /// <summary>
        ///
        /// </summary>
        American,
        /// <summary>
        ///
        /// </summary>
        Argentine,
        /// <summary>
        ///
        /// </summary>
        Australian,
        /// <summary>
        ///
        /// </summary>
        Brazilian,
        /// <summary>
        ///
        /// </summary>
        British,
        /// <summary>
        ///
        /// </summary>
        Chinese,
        /// <summary>
        ///
        /// </summary>
        Dutch,
        /// <summary>
        ///
        /// </summary>
        Filipino,
        /// <summary>
        ///
        /// </summary>
        French,
        /// <summary>
        ///
        /// </summary>
        German,
        /// <summary>
        ///
        /// </summary>
        Indian,
        /// <summary>
        ///
        /// </summary>
        Indonesian,
        /// <summary>
        ///
        /// </summary>
        Irish,
        /// <summary>
        ///
        /// </summary>
        Italian,
        /// <summary>
        ///
        /// </summary>
        Japanese,
        /// <summary>
        ///
        /// </summary>
        Mexican,
        /// <summary>
        ///
        /// </summary>
        Portuguese,
        /// <summary>
        ///
        /// </summary>
        Singaporean,
        /// <summary>
        ///
        /// </summary>
        Spanish,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CloneVoiceRequestAccentExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CloneVoiceRequestAccent value)
        {
            return value switch
            {
                CloneVoiceRequestAccent.American => "American",
                CloneVoiceRequestAccent.Argentine => "Argentine",
                CloneVoiceRequestAccent.Australian => "Australian",
                CloneVoiceRequestAccent.Brazilian => "Brazilian",
                CloneVoiceRequestAccent.British => "British",
                CloneVoiceRequestAccent.Chinese => "Chinese",
                CloneVoiceRequestAccent.Dutch => "Dutch",
                CloneVoiceRequestAccent.Filipino => "Filipino",
                CloneVoiceRequestAccent.French => "French",
                CloneVoiceRequestAccent.German => "German",
                CloneVoiceRequestAccent.Indian => "Indian",
                CloneVoiceRequestAccent.Indonesian => "Indonesian",
                CloneVoiceRequestAccent.Irish => "Irish",
                CloneVoiceRequestAccent.Italian => "Italian",
                CloneVoiceRequestAccent.Japanese => "Japanese",
                CloneVoiceRequestAccent.Mexican => "Mexican",
                CloneVoiceRequestAccent.Portuguese => "Portuguese",
                CloneVoiceRequestAccent.Singaporean => "Singaporean",
                CloneVoiceRequestAccent.Spanish => "Spanish",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CloneVoiceRequestAccent? ToEnum(string value)
        {
            return value switch
            {
                "American" => CloneVoiceRequestAccent.American,
                "Argentine" => CloneVoiceRequestAccent.Argentine,
                "Australian" => CloneVoiceRequestAccent.Australian,
                "Brazilian" => CloneVoiceRequestAccent.Brazilian,
                "British" => CloneVoiceRequestAccent.British,
                "Chinese" => CloneVoiceRequestAccent.Chinese,
                "Dutch" => CloneVoiceRequestAccent.Dutch,
                "Filipino" => CloneVoiceRequestAccent.Filipino,
                "French" => CloneVoiceRequestAccent.French,
                "German" => CloneVoiceRequestAccent.German,
                "Indian" => CloneVoiceRequestAccent.Indian,
                "Indonesian" => CloneVoiceRequestAccent.Indonesian,
                "Irish" => CloneVoiceRequestAccent.Irish,
                "Italian" => CloneVoiceRequestAccent.Italian,
                "Japanese" => CloneVoiceRequestAccent.Japanese,
                "Mexican" => CloneVoiceRequestAccent.Mexican,
                "Portuguese" => CloneVoiceRequestAccent.Portuguese,
                "Singaporean" => CloneVoiceRequestAccent.Singaporean,
                "Spanish" => CloneVoiceRequestAccent.Spanish,
                _ => null,
            };
        }
    }
}