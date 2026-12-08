
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum CampaignContactCallRecordType
    {
        /// <summary>
        ///
        /// </summary>
        Call,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CampaignContactCallRecordTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CampaignContactCallRecordType value)
        {
            return value switch
            {
                CampaignContactCallRecordType.Call => "call",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CampaignContactCallRecordType? ToEnum(string value)
        {
            return value switch
            {
                "call" => CampaignContactCallRecordType.Call,
                _ => null,
            };
        }
    }
}