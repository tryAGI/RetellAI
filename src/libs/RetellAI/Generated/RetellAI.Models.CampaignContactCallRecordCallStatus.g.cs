
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum CampaignContactCallRecordCallStatus
    {
        /// <summary>
        ///
        /// </summary>
        Ended,
        /// <summary>
        ///
        /// </summary>
        Error,
        /// <summary>
        ///
        /// </summary>
        NotConnected,
        /// <summary>
        ///
        /// </summary>
        Ongoing,
        /// <summary>
        ///
        /// </summary>
        Registered,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CampaignContactCallRecordCallStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CampaignContactCallRecordCallStatus value)
        {
            return value switch
            {
                CampaignContactCallRecordCallStatus.Ended => "ended",
                CampaignContactCallRecordCallStatus.Error => "error",
                CampaignContactCallRecordCallStatus.NotConnected => "not_connected",
                CampaignContactCallRecordCallStatus.Ongoing => "ongoing",
                CampaignContactCallRecordCallStatus.Registered => "registered",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CampaignContactCallRecordCallStatus? ToEnum(string value)
        {
            return value switch
            {
                "ended" => CampaignContactCallRecordCallStatus.Ended,
                "error" => CampaignContactCallRecordCallStatus.Error,
                "not_connected" => CampaignContactCallRecordCallStatus.NotConnected,
                "ongoing" => CampaignContactCallRecordCallStatus.Ongoing,
                "registered" => CampaignContactCallRecordCallStatus.Registered,
                _ => null,
            };
        }
    }
}