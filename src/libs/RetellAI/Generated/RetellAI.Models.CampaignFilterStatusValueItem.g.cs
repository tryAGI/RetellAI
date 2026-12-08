
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum CampaignFilterStatusValueItem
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
    public static class CampaignFilterStatusValueItemExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CampaignFilterStatusValueItem value)
        {
            return value switch
            {
                CampaignFilterStatusValueItem.Completed => "completed",
                CampaignFilterStatusValueItem.Draft => "draft",
                CampaignFilterStatusValueItem.Launching => "launching",
                CampaignFilterStatusValueItem.Paused => "paused",
                CampaignFilterStatusValueItem.Running => "running",
                CampaignFilterStatusValueItem.Scheduled => "scheduled",
                CampaignFilterStatusValueItem.Stopped => "stopped",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CampaignFilterStatusValueItem? ToEnum(string value)
        {
            return value switch
            {
                "completed" => CampaignFilterStatusValueItem.Completed,
                "draft" => CampaignFilterStatusValueItem.Draft,
                "launching" => CampaignFilterStatusValueItem.Launching,
                "paused" => CampaignFilterStatusValueItem.Paused,
                "running" => CampaignFilterStatusValueItem.Running,
                "scheduled" => CampaignFilterStatusValueItem.Scheduled,
                "stopped" => CampaignFilterStatusValueItem.Stopped,
                _ => null,
            };
        }
    }
}