
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// Creation-wizard page the draft is parked on. Present only while status is draft, and only a bookmark - the server does not enforce step ordering.
    /// </summary>
    public enum CampaignResponseDraftStep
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
    public static class CampaignResponseDraftStepExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CampaignResponseDraftStep value)
        {
            return value switch
            {
                CampaignResponseDraftStep.Contacts => "contacts",
                CampaignResponseDraftStep.Review => "review",
                CampaignResponseDraftStep.Sequence => "sequence",
                CampaignResponseDraftStep.Setup => "setup",
                CampaignResponseDraftStep.Validation => "validation",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CampaignResponseDraftStep? ToEnum(string value)
        {
            return value switch
            {
                "contacts" => CampaignResponseDraftStep.Contacts,
                "review" => CampaignResponseDraftStep.Review,
                "sequence" => CampaignResponseDraftStep.Sequence,
                "setup" => CampaignResponseDraftStep.Setup,
                "validation" => CampaignResponseDraftStep.Validation,
                _ => null,
            };
        }
    }
}