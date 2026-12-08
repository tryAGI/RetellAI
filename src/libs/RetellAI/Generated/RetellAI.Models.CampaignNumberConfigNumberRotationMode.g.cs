
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum CampaignNumberConfigNumberRotationMode
    {
        /// <summary>
        ///
        /// </summary>
        LocalPresence,
        /// <summary>
        ///
        /// </summary>
        OpenapiJsonNullSentinelValue2bf936000fe44250987aE5ddb203e464,
        /// <summary>
        ///
        /// </summary>
        RoundRobin,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CampaignNumberConfigNumberRotationModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CampaignNumberConfigNumberRotationMode value)
        {
            return value switch
            {
                CampaignNumberConfigNumberRotationMode.LocalPresence => "local_presence",
                CampaignNumberConfigNumberRotationMode.OpenapiJsonNullSentinelValue2bf936000fe44250987aE5ddb203e464 => "openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464",
                CampaignNumberConfigNumberRotationMode.RoundRobin => "round_robin",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CampaignNumberConfigNumberRotationMode? ToEnum(string value)
        {
            return value switch
            {
                "local_presence" => CampaignNumberConfigNumberRotationMode.LocalPresence,
                "openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464" => CampaignNumberConfigNumberRotationMode.OpenapiJsonNullSentinelValue2bf936000fe44250987aE5ddb203e464,
                "round_robin" => CampaignNumberConfigNumberRotationMode.RoundRobin,
                _ => null,
            };
        }
    }
}