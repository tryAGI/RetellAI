
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum CampaignSequenceNodeNodeType
    {
        /// <summary>
        ///
        /// </summary>
        PhoneCall,
        /// <summary>
        ///
        /// </summary>
        Sms,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CampaignSequenceNodeNodeTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CampaignSequenceNodeNodeType value)
        {
            return value switch
            {
                CampaignSequenceNodeNodeType.PhoneCall => "phone_call",
                CampaignSequenceNodeNodeType.Sms => "sms",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CampaignSequenceNodeNodeType? ToEnum(string value)
        {
            return value switch
            {
                "phone_call" => CampaignSequenceNodeNodeType.PhoneCall,
                "sms" => CampaignSequenceNodeNodeType.Sms,
                _ => null,
            };
        }
    }
}