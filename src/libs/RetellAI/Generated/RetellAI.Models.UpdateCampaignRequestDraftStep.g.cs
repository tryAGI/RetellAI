
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// Creation-wizard page the draft is parked on. A bookmark only - the server does not enforce step ordering.
    /// </summary>
    public enum UpdateCampaignRequestDraftStep
    {
        /// <summary>
        ///
        /// </summary>
        Contacts,
        /// <summary>
        ///
        /// </summary>
        Review,
        /// <summary>
        ///
        /// </summary>
        Sequence,
        /// <summary>
        ///
        /// </summary>
        Setup,
        /// <summary>
        ///
        /// </summary>
        Validation,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UpdateCampaignRequestDraftStepExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateCampaignRequestDraftStep value)
        {
            return value switch
            {
                UpdateCampaignRequestDraftStep.Contacts => "contacts",
                UpdateCampaignRequestDraftStep.Review => "review",
                UpdateCampaignRequestDraftStep.Sequence => "sequence",
                UpdateCampaignRequestDraftStep.Setup => "setup",
                UpdateCampaignRequestDraftStep.Validation => "validation",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateCampaignRequestDraftStep? ToEnum(string value)
        {
            return value switch
            {
                "contacts" => UpdateCampaignRequestDraftStep.Contacts,
                "review" => UpdateCampaignRequestDraftStep.Review,
                "sequence" => UpdateCampaignRequestDraftStep.Sequence,
                "setup" => UpdateCampaignRequestDraftStep.Setup,
                "validation" => UpdateCampaignRequestDraftStep.Validation,
                _ => null,
            };
        }
    }
}