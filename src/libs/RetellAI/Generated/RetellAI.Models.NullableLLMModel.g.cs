
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// Available LLM models for agents.
    /// </summary>
    public enum NullableLLMModel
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
        OpenapiJsonNullSentinelValue2bf936000fe44250987aE5ddb203e464,
        /// <summary>
        ///
        /// </summary>
        Tell1,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class NullableLLMModelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this NullableLLMModel value)
        {
            return value switch
            {
                NullableLLMModel.Claude45Haiku => "claude-4.5-haiku",
                NullableLLMModel.Claude46Sonnet => "claude-4.6-sonnet",
                NullableLLMModel.Claude5Opus => "claude-5-opus",
                NullableLLMModel.Claude5Sonnet => "claude-5-sonnet",
                NullableLLMModel.Claude55Haiku => "claude-5.5-haiku",
                NullableLLMModel.Claude55Opus => "claude-5.5-opus",
                NullableLLMModel.Claude55Sonnet => "claude-5.5-sonnet",
                NullableLLMModel.Claude56Sonnet => "claude-5.6-sonnet",
                NullableLLMModel.Gemini30Flash => "gemini-3.0-flash",
                NullableLLMModel.Gemini31FlashLite => "gemini-3.1-flash-lite",
                NullableLLMModel.Gemini35Flash => "gemini-3.5-flash",
                NullableLLMModel.Gemini35FlashLite => "gemini-3.5-flash-lite",
                NullableLLMModel.Gemini36Flash => "gemini-3.6-flash",
                NullableLLMModel.Gemini37Flash => "gemini-3.7-flash",
                NullableLLMModel.Gemini38Flash => "gemini-3.8-flash",
                NullableLLMModel.Gemini4Argon => "gemini-4-argon",
                NullableLLMModel.Gemini4Carbon => "gemini-4-carbon",
                NullableLLMModel.Gemini4Hydrogen => "gemini-4-hydrogen",
                NullableLLMModel.Gemini4Neon => "gemini-4-neon",
                NullableLLMModel.GeminiHelium => "gemini-helium",
                NullableLLMModel.Gpt41 => "gpt-4.1",
                NullableLLMModel.Gpt41Mini => "gpt-4.1-mini",
                NullableLLMModel.Gpt5 => "gpt-5",
                NullableLLMModel.Gpt5Mini => "gpt-5-mini",
                NullableLLMModel.Gpt5Nano => "gpt-5-nano",
                NullableLLMModel.Gpt51 => "gpt-5.1",
                NullableLLMModel.Gpt52 => "gpt-5.2",
                NullableLLMModel.Gpt54 => "gpt-5.4",
                NullableLLMModel.Gpt54Mini => "gpt-5.4-mini",
                NullableLLMModel.Gpt54Nano => "gpt-5.4-nano",
                NullableLLMModel.Gpt55 => "gpt-5.5",
                NullableLLMModel.Gpt56Luna => "gpt-5.6-luna",
                NullableLLMModel.Gpt56Terra => "gpt-5.6-terra",
                NullableLLMModel.Gpt6Astra => "gpt-6-astra",
                NullableLLMModel.Gpt6Luna => "gpt-6-luna",
                NullableLLMModel.Gpt6Sol => "gpt-6-sol",
                NullableLLMModel.Gpt61Sol => "gpt-6.1-sol",
                NullableLLMModel.Gpt61Terra => "gpt-6.1-terra",
                NullableLLMModel.Gpt62Astra => "gpt-6.2-astra",
                NullableLLMModel.Gpt62Sol => "gpt-6.2-sol",
                NullableLLMModel.Gpt63Astra => "gpt-6.3-astra",
                NullableLLMModel.OpenapiJsonNullSentinelValue2bf936000fe44250987aE5ddb203e464 => "openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464",
                NullableLLMModel.Tell1 => "tell-1",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static NullableLLMModel? ToEnum(string value)
        {
            return value switch
            {
                "claude-4.5-haiku" => NullableLLMModel.Claude45Haiku,
                "claude-4.6-sonnet" => NullableLLMModel.Claude46Sonnet,
                "claude-5-opus" => NullableLLMModel.Claude5Opus,
                "claude-5-sonnet" => NullableLLMModel.Claude5Sonnet,
                "claude-5.5-haiku" => NullableLLMModel.Claude55Haiku,
                "claude-5.5-opus" => NullableLLMModel.Claude55Opus,
                "claude-5.5-sonnet" => NullableLLMModel.Claude55Sonnet,
                "claude-5.6-sonnet" => NullableLLMModel.Claude56Sonnet,
                "gemini-3.0-flash" => NullableLLMModel.Gemini30Flash,
                "gemini-3.1-flash-lite" => NullableLLMModel.Gemini31FlashLite,
                "gemini-3.5-flash" => NullableLLMModel.Gemini35Flash,
                "gemini-3.5-flash-lite" => NullableLLMModel.Gemini35FlashLite,
                "gemini-3.6-flash" => NullableLLMModel.Gemini36Flash,
                "gemini-3.7-flash" => NullableLLMModel.Gemini37Flash,
                "gemini-3.8-flash" => NullableLLMModel.Gemini38Flash,
                "gemini-4-argon" => NullableLLMModel.Gemini4Argon,
                "gemini-4-carbon" => NullableLLMModel.Gemini4Carbon,
                "gemini-4-hydrogen" => NullableLLMModel.Gemini4Hydrogen,
                "gemini-4-neon" => NullableLLMModel.Gemini4Neon,
                "gemini-helium" => NullableLLMModel.GeminiHelium,
                "gpt-4.1" => NullableLLMModel.Gpt41,
                "gpt-4.1-mini" => NullableLLMModel.Gpt41Mini,
                "gpt-5" => NullableLLMModel.Gpt5,
                "gpt-5-mini" => NullableLLMModel.Gpt5Mini,
                "gpt-5-nano" => NullableLLMModel.Gpt5Nano,
                "gpt-5.1" => NullableLLMModel.Gpt51,
                "gpt-5.2" => NullableLLMModel.Gpt52,
                "gpt-5.4" => NullableLLMModel.Gpt54,
                "gpt-5.4-mini" => NullableLLMModel.Gpt54Mini,
                "gpt-5.4-nano" => NullableLLMModel.Gpt54Nano,
                "gpt-5.5" => NullableLLMModel.Gpt55,
                "gpt-5.6-luna" => NullableLLMModel.Gpt56Luna,
                "gpt-5.6-terra" => NullableLLMModel.Gpt56Terra,
                "gpt-6-astra" => NullableLLMModel.Gpt6Astra,
                "gpt-6-luna" => NullableLLMModel.Gpt6Luna,
                "gpt-6-sol" => NullableLLMModel.Gpt6Sol,
                "gpt-6.1-sol" => NullableLLMModel.Gpt61Sol,
                "gpt-6.1-terra" => NullableLLMModel.Gpt61Terra,
                "gpt-6.2-astra" => NullableLLMModel.Gpt62Astra,
                "gpt-6.2-sol" => NullableLLMModel.Gpt62Sol,
                "gpt-6.3-astra" => NullableLLMModel.Gpt63Astra,
                "openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464" => NullableLLMModel.OpenapiJsonNullSentinelValue2bf936000fe44250987aE5ddb203e464,
                "tell-1" => NullableLLMModel.Tell1,
                _ => null,
            };
        }
    }
}