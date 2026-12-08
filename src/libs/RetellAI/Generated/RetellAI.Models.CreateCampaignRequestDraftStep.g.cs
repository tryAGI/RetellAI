
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// Creation-wizard page the draft is parked on. A bookmark only - the server does not enforce step ordering.
    /// </summary>
    public enum CreateCampaignRequestDraftStep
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
    public static class CreateCampaignRequestDraftStepExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateCampaignRequestDraftStep value)
        {
            return value switch
            {
                CreateCampaignRequestDraftStep.Contacts => "contacts",
                CreateCampaignRequestDraftStep.Review => "review",
                CreateCampaignRequestDraftStep.Sequence => "sequence",
                CreateCampaignRequestDraftStep.Setup => "setup",
                CreateCampaignRequestDraftStep.Validation => "validation",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateCampaignRequestDraftStep? ToEnum(string value)
        {
            return value switch
            {
                "contacts" => CreateCampaignRequestDraftStep.Contacts,
                "review" => CreateCampaignRequestDraftStep.Review,
                "sequence" => CreateCampaignRequestDraftStep.Sequence,
                "setup" => CreateCampaignRequestDraftStep.Setup,
                "validation" => CreateCampaignRequestDraftStep.Validation,
                _ => null,
            };
        }
    }
}