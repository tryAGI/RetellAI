
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum CampaignContactStage
    {
        /// <summary>
        ///
        /// </summary>
        Completed,
        /// <summary>
        ///
        /// </summary>
        EnrollFailed,
        /// <summary>
        ///
        /// </summary>
        Enrolled,
        /// <summary>
        ///
        /// </summary>
        Failed,
        /// <summary>
        ///
        /// </summary>
        InProgress,
        /// <summary>
        ///
        /// </summary>
        PendingValidation,
        /// <summary>
        ///
        /// </summary>
        Stopped,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CampaignContactStageExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CampaignContactStage value)
        {
            return value switch
            {
                CampaignContactStage.Completed => "completed",
                CampaignContactStage.EnrollFailed => "enroll_failed",
                CampaignContactStage.Enrolled => "enrolled",
                CampaignContactStage.Failed => "failed",
                CampaignContactStage.InProgress => "in_progress",
                CampaignContactStage.PendingValidation => "pending_validation",
                CampaignContactStage.Stopped => "stopped",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CampaignContactStage? ToEnum(string value)
        {
            return value switch
            {
                "completed" => CampaignContactStage.Completed,
                "enroll_failed" => CampaignContactStage.EnrollFailed,
                "enrolled" => CampaignContactStage.Enrolled,
                "failed" => CampaignContactStage.Failed,
                "in_progress" => CampaignContactStage.InProgress,
                "pending_validation" => CampaignContactStage.PendingValidation,
                "stopped" => CampaignContactStage.Stopped,
                _ => null,
            };
        }
    }
}