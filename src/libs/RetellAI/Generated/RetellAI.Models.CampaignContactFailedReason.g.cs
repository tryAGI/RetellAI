
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// Why the contact failed, present when stage is enroll_failed or failed. New values may be added; treat an unknown value as a generic failure.
    /// </summary>
    public enum CampaignContactFailedReason
    {
        /// <summary>
        ///
        /// </summary>
        AgentAuditFailed,
        /// <summary>
        ///
        /// </summary>
        AgentNotFound,
        /// <summary>
        ///
        /// </summary>
        AreaCodeNotSubscribed,
        /// <summary>
        ///
        /// </summary>
        DestinationNotAllowed,
        /// <summary>
        ///
        /// </summary>
        DoNotCall,
        /// <summary>
        ///
        /// </summary>
        Duplicated,
        /// <summary>
        ///
        /// </summary>
        FederalDnc,
        /// <summary>
        ///
        /// </summary>
        InvalidAgentType,
        /// <summary>
        ///
        /// </summary>
        InvalidDestination,
        /// <summary>
        ///
        /// </summary>
        Landline,
        /// <summary>
        ///
        /// </summary>
        NoNumberAvailable,
        /// <summary>
        ///
        /// </summary>
        ReassignedNumber,
        /// <summary>
        ///
        /// </summary>
        RestrictedDestination,
        /// <summary>
        ///
        /// </summary>
        StateDnc,
        /// <summary>
        ///
        /// </summary>
        TcpaLitigator,
        /// <summary>
        ///
        /// </summary>
        ValidationTimeout,
        /// <summary>
        ///
        /// </summary>
        Voip,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CampaignContactFailedReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CampaignContactFailedReason value)
        {
            return value switch
            {
                CampaignContactFailedReason.AgentAuditFailed => "agent_audit_failed",
                CampaignContactFailedReason.AgentNotFound => "agent_not_found",
                CampaignContactFailedReason.AreaCodeNotSubscribed => "area_code_not_subscribed",
                CampaignContactFailedReason.DestinationNotAllowed => "destination_not_allowed",
                CampaignContactFailedReason.DoNotCall => "do_not_call",
                CampaignContactFailedReason.Duplicated => "duplicated",
                CampaignContactFailedReason.FederalDnc => "federal_dnc",
                CampaignContactFailedReason.InvalidAgentType => "invalid_agent_type",
                CampaignContactFailedReason.InvalidDestination => "invalid_destination",
                CampaignContactFailedReason.Landline => "landline",
                CampaignContactFailedReason.NoNumberAvailable => "no_number_available",
                CampaignContactFailedReason.ReassignedNumber => "reassigned_number",
                CampaignContactFailedReason.RestrictedDestination => "restricted_destination",
                CampaignContactFailedReason.StateDnc => "state_dnc",
                CampaignContactFailedReason.TcpaLitigator => "tcpa_litigator",
                CampaignContactFailedReason.ValidationTimeout => "validation_timeout",
                CampaignContactFailedReason.Voip => "voip",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CampaignContactFailedReason? ToEnum(string value)
        {
            return value switch
            {
                "agent_audit_failed" => CampaignContactFailedReason.AgentAuditFailed,
                "agent_not_found" => CampaignContactFailedReason.AgentNotFound,
                "area_code_not_subscribed" => CampaignContactFailedReason.AreaCodeNotSubscribed,
                "destination_not_allowed" => CampaignContactFailedReason.DestinationNotAllowed,
                "do_not_call" => CampaignContactFailedReason.DoNotCall,
                "duplicated" => CampaignContactFailedReason.Duplicated,
                "federal_dnc" => CampaignContactFailedReason.FederalDnc,
                "invalid_agent_type" => CampaignContactFailedReason.InvalidAgentType,
                "invalid_destination" => CampaignContactFailedReason.InvalidDestination,
                "landline" => CampaignContactFailedReason.Landline,
                "no_number_available" => CampaignContactFailedReason.NoNumberAvailable,
                "reassigned_number" => CampaignContactFailedReason.ReassignedNumber,
                "restricted_destination" => CampaignContactFailedReason.RestrictedDestination,
                "state_dnc" => CampaignContactFailedReason.StateDnc,
                "tcpa_litigator" => CampaignContactFailedReason.TcpaLitigator,
                "validation_timeout" => CampaignContactFailedReason.ValidationTimeout,
                "voip" => CampaignContactFailedReason.Voip,
                _ => null,
            };
        }
    }
}