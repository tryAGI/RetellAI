
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum ResumeCampaignResponseStatus
    {
        /// <summary>
        ///
        /// </summary>
        Running,
        /// <summary>
        ///
        /// </summary>
        Scheduled,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResumeCampaignResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResumeCampaignResponseStatus value)
        {
            return value switch
            {
                ResumeCampaignResponseStatus.Running => "running",
                ResumeCampaignResponseStatus.Scheduled => "scheduled",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResumeCampaignResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "running" => ResumeCampaignResponseStatus.Running,
                "scheduled" => ResumeCampaignResponseStatus.Scheduled,
                _ => null,
            };
        }
    }
}