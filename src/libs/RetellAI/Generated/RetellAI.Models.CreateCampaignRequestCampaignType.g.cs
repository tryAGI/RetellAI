
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// one_time dials a fixed enrolled list and completes. always_on stays running and enrolls contacts as they are created or updated.
    /// </summary>
    public enum CreateCampaignRequestCampaignType
    {
        /// <summary>
        ///
        /// </summary>
        AlwaysOn,
        /// <summary>
        ///
        /// </summary>
        OneTime,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateCampaignRequestCampaignTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateCampaignRequestCampaignType value)
        {
            return value switch
            {
                CreateCampaignRequestCampaignType.AlwaysOn => "always_on",
                CreateCampaignRequestCampaignType.OneTime => "one_time",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateCampaignRequestCampaignType? ToEnum(string value)
        {
            return value switch
            {
                "always_on" => CreateCampaignRequestCampaignType.AlwaysOn,
                "one_time" => CreateCampaignRequestCampaignType.OneTime,
                _ => null,
            };
        }
    }
}