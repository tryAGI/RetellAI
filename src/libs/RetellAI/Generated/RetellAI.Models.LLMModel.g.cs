
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// Available LLM models for agents.
    /// </summary>
    public enum LLMModel
    {
        /// <summary>
        ///
        /// </summary>
        Claude45Haiku,
        /// <summary>
        ///
        /// </summary>
        Claude46Sonnet,
        /// <summary>
        ///
        /// </summary>
        Claude5Opus,
        /// <summary>
        ///
        /// </summary>
        Claude5Sonnet,
        /// <summary>
        ///
        /// </summary>
        Claude55Haiku,
        /// <summary>
        ///
        /// </summary>
        Claude55Opus,
        /// <summary>
        ///
        /// </summary>
        Claude55Sonnet,
        /// <summary>
        ///
        /// </summary>
        Claude56Sonnet,
        /// <summary>
        ///
        /// </summary>
        Gemini30Flash,
        /// <summary>
        ///
        /// </summary>
        Gemini31FlashLite,
        /// <summary>
        ///
        /// </summary>
        Gemini35Flash,
        /// <summary>
        ///
        /// </summary>
        Gemini35FlashLite,
        /// <summary>
        ///
        /// </summary>
        Gemini36Flash,
        /// <summary>
        ///
        /// </summary>
        Gemini37Flash,
        /// <summary>
        ///
        /// </summary>
        Gemini38Flash,
        /// <summary>
        ///
        /// </summary>
        Gemini4Argon,
        /// <summary>
        ///
        /// </summary>
        Gemini4Carbon,
        /// <summary>
        ///
        /// </summary>
        Gemini4Hydrogen,
        /// <summary>
        ///
        /// </summary>
        Gemini4Neon,
        /// <summary>
        ///
        /// </summary>
        GeminiHelium,
        /// <summary>
        ///
        /// </summary>
        Gpt41,
        /// <summary>
        ///
        /// </summary>
        Gpt41Mini,
        /// <summary>
        ///
        /// </summary>
        Gpt5,
        /// <summary>
        ///
        /// </summary>
        Gpt5Mini,
        /// <summary>
        ///
        /// </summary>
        Gpt5Nano,
        /// <summary>
        ///
        /// </summary>
        Gpt51,
        /// <summary>
        ///
        /// </summary>
        Gpt52,
        /// <summary>
        ///
        /// </summary>
        Gpt54,
        /// <summary>
        ///
        /// </summary>
        Gpt54Mini,
        /// <summary>
        ///
        /// </summary>
        Gpt54Nano,
        /// <summary>
        ///
        /// </summary>
        Gpt55,
        /// <summary>
        ///
        /// </summary>
        Gpt56Luna,
        /// <summary>
        ///
        /// </summary>
        Gpt56Terra,
        /// <summary>
        ///
        /// </summary>
        Gpt6Astra,
        /// <summary>
        ///
        /// </summary>
        Gpt6Luna,
        /// <summary>
        ///
        /// </summary>
        Gpt6Sol,
        /// <summary>
        ///
        /// </summary>
        Gpt61Sol,
        /// <summary>
        ///
        /// </summary>
        Gpt61Terra,
        /// <summary>
        ///
        /// </summary>
        Gpt62Astra,
        /// <summary>
        ///
        /// </summary>
        Gpt62Sol,
        /// <summary>
        ///
        /// </summary>
        Gpt63Astra,
        /// <summary>
        ///
        /// </summary>
        Tell1,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class LLMModelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this LLMModel value)
        {
            return value switch
            {
                LLMModel.Claude45Haiku => "claude-4.5-haiku",
                LLMModel.Claude46Sonnet => "claude-4.6-sonnet",
                LLMModel.Claude5Opus => "claude-5-opus",
                LLMModel.Claude5Sonnet => "claude-5-sonnet",
                LLMModel.Claude55Haiku => "claude-5.5-haiku",
                LLMModel.Claude55Opus => "claude-5.5-opus",
                LLMModel.Claude55Sonnet => "claude-5.5-sonnet",
                LLMModel.Claude56Sonnet => "claude-5.6-sonnet",
                LLMModel.Gemini30Flash => "gemini-3.0-flash",
                LLMModel.Gemini31FlashLite => "gemini-3.1-flash-lite",
                LLMModel.Gemini35Flash => "gemini-3.5-flash",
                LLMModel.Gemini35FlashLite => "gemini-3.5-flash-lite",
                LLMModel.Gemini36Flash => "gemini-3.6-flash",
                LLMModel.Gemini37Flash => "gemini-3.7-flash",
                LLMModel.Gemini38Flash => "gemini-3.8-flash",
                LLMModel.Gemini4Argon => "gemini-4-argon",
                LLMModel.Gemini4Carbon => "gemini-4-carbon",
                LLMModel.Gemini4Hydrogen => "gemini-4-hydrogen",
                LLMModel.Gemini4Neon => "gemini-4-neon",
                LLMModel.GeminiHelium => "gemini-helium",
                LLMModel.Gpt41 => "gpt-4.1",
                LLMModel.Gpt41Mini => "gpt-4.1-mini",
                LLMModel.Gpt5 => "gpt-5",
                LLMModel.Gpt5Mini => "gpt-5-mini",
                LLMModel.Gpt5Nano => "gpt-5-nano",
                LLMModel.Gpt51 => "gpt-5.1",
                LLMModel.Gpt52 => "gpt-5.2",
                LLMModel.Gpt54 => "gpt-5.4",
                LLMModel.Gpt54Mini => "gpt-5.4-mini",
                LLMModel.Gpt54Nano => "gpt-5.4-nano",
                LLMModel.Gpt55 => "gpt-5.5",
                LLMModel.Gpt56Luna => "gpt-5.6-luna",
                LLMModel.Gpt56Terra => "gpt-5.6-terra",
                LLMModel.Gpt6Astra => "gpt-6-astra",
                LLMModel.Gpt6Luna => "gpt-6-luna",
                LLMModel.Gpt6Sol => "gpt-6-sol",
                LLMModel.Gpt61Sol => "gpt-6.1-sol",
                LLMModel.Gpt61Terra => "gpt-6.1-terra",
                LLMModel.Gpt62Astra => "gpt-6.2-astra",
                LLMModel.Gpt62Sol => "gpt-6.2-sol",
                LLMModel.Gpt63Astra => "gpt-6.3-astra",
                LLMModel.Tell1 => "tell-1",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static LLMModel? ToEnum(string value)
        {
            return value switch
            {
                "claude-4.5-haiku" => LLMModel.Claude45Haiku,
                "claude-4.6-sonnet" => LLMModel.Claude46Sonnet,
                "claude-5-opus" => LLMModel.Claude5Opus,
                "claude-5-sonnet" => LLMModel.Claude5Sonnet,
                "claude-5.5-haiku" => LLMModel.Claude55Haiku,
                "claude-5.5-opus" => LLMModel.Claude55Opus,
                "claude-5.5-sonnet" => LLMModel.Claude55Sonnet,
                "claude-5.6-sonnet" => LLMModel.Claude56Sonnet,
                "gemini-3.0-flash" => LLMModel.Gemini30Flash,
                "gemini-3.1-flash-lite" => LLMModel.Gemini31FlashLite,
                "gemini-3.5-flash" => LLMModel.Gemini35Flash,
                "gemini-3.5-flash-lite" => LLMModel.Gemini35FlashLite,
                "gemini-3.6-flash" => LLMModel.Gemini36Flash,
                "gemini-3.7-flash" => LLMModel.Gemini37Flash,
                "gemini-3.8-flash" => LLMModel.Gemini38Flash,
                "gemini-4-argon" => LLMModel.Gemini4Argon,
                "gemini-4-carbon" => LLMModel.Gemini4Carbon,
                "gemini-4-hydrogen" => LLMModel.Gemini4Hydrogen,
                "gemini-4-neon" => LLMModel.Gemini4Neon,
                "gemini-helium" => LLMModel.GeminiHelium,
                "gpt-4.1" => LLMModel.Gpt41,
                "gpt-4.1-mini" => LLMModel.Gpt41Mini,
                "gpt-5" => LLMModel.Gpt5,
                "gpt-5-mini" => LLMModel.Gpt5Mini,
                "gpt-5-nano" => LLMModel.Gpt5Nano,
                "gpt-5.1" => LLMModel.Gpt51,
                "gpt-5.2" => LLMModel.Gpt52,
                "gpt-5.4" => LLMModel.Gpt54,
                "gpt-5.4-mini" => LLMModel.Gpt54Mini,
                "gpt-5.4-nano" => LLMModel.Gpt54Nano,
                "gpt-5.5" => LLMModel.Gpt55,
                "gpt-5.6-luna" => LLMModel.Gpt56Luna,
                "gpt-5.6-terra" => LLMModel.Gpt56Terra,
                "gpt-6-astra" => LLMModel.Gpt6Astra,
                "gpt-6-luna" => LLMModel.Gpt6Luna,
                "gpt-6-sol" => LLMModel.Gpt6Sol,
                "gpt-6.1-sol" => LLMModel.Gpt61Sol,
                "gpt-6.1-terra" => LLMModel.Gpt61Terra,
                "gpt-6.2-astra" => LLMModel.Gpt62Astra,
                "gpt-6.2-sol" => LLMModel.Gpt62Sol,
                "gpt-6.3-astra" => LLMModel.Gpt63Astra,
                "tell-1" => LLMModel.Tell1,
                _ => null,
            };
        }
    }
}