
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// The provider to buy every number from.
    /// </summary>
    public enum PurchaseCampaignNumbersRequestNumberProvider
    {
        /// <summary>
        ///
        /// </summary>
        Telnyx,
        /// <summary>
        ///
        /// </summary>
        Twilio,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PurchaseCampaignNumbersRequestNumberProviderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PurchaseCampaignNumbersRequestNumberProvider value)
        {
            return value switch
            {
                PurchaseCampaignNumbersRequestNumberProvider.Telnyx => "telnyx",
                PurchaseCampaignNumbersRequestNumberProvider.Twilio => "twilio",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PurchaseCampaignNumbersRequestNumberProvider? ToEnum(string value)
        {
            return value switch
            {
                "telnyx" => PurchaseCampaignNumbersRequestNumberProvider.Telnyx,
                "twilio" => PurchaseCampaignNumbersRequestNumberProvider.Twilio,
                _ => null,
            };
        }
    }
}