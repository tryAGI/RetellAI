
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// launching lasts from launch until enrollment ends, when the campaign becomes running or scheduled. stopped and completed are terminal. Re-running a campaign means duplicating it.
    /// </summary>
    public enum CampaignResponseStatus
    {
        /// <summary>
        ///
        /// </summary>
        Completed,
        /// <summary>
        ///
        /// </summary>
        Draft,
        /// <summary>
        ///
        /// </summary>
        Launching,
        /// <summary>
        ///
        /// </summary>
        Paused,
        /// <summary>
        ///
        /// </summary>
        Running,
        /// <summary>
        ///
        /// </summary>
        Scheduled,
        /// <summary>
        ///
        /// </summary>
        Stopped,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CampaignResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CampaignResponseStatus value)
        {
            return value switch
            {
                CampaignResponseStatus.Completed => "completed",
                CampaignResponseStatus.Draft => "draft",
                CampaignResponseStatus.Launching => "launching",
                CampaignResponseStatus.Paused => "paused",
                CampaignResponseStatus.Running => "running",
                CampaignResponseStatus.Scheduled => "scheduled",
                CampaignResponseStatus.Stopped => "stopped",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CampaignResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "completed" => CampaignResponseStatus.Completed,
                "draft" => CampaignResponseStatus.Draft,
                "launching" => CampaignResponseStatus.Launching,
                "paused" => CampaignResponseStatus.Paused,
                "running" => CampaignResponseStatus.Running,
                "scheduled" => CampaignResponseStatus.Scheduled,
                "stopped" => CampaignResponseStatus.Stopped,
                _ => null,
            };
        }
    }
}