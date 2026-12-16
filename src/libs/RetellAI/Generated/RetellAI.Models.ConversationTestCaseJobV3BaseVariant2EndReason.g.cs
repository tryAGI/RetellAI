
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// Why the conversation ended.
    /// </summary>
    public enum ConversationTestCaseJobV3BaseVariant2EndReason
    {
        /// <summary>
        ///
        /// </summary>
        AgentEnded,
        /// <summary>
        ///
        /// </summary>
        AgentNotResponding,
        /// <summary>
        ///
        /// </summary>
        CallerNotResponding,
        /// <summary>
        ///
        /// </summary>
        LoopDetected,
        /// <summary>
        ///
        /// </summary>
        MaxDurationReached,
        /// <summary>
        ///
        /// </summary>
        UtteranceLimitReached,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ConversationTestCaseJobV3BaseVariant2EndReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ConversationTestCaseJobV3BaseVariant2EndReason value)
        {
            return value switch
            {
                ConversationTestCaseJobV3BaseVariant2EndReason.AgentEnded => "agent_ended",
                ConversationTestCaseJobV3BaseVariant2EndReason.AgentNotResponding => "agent_not_responding",
                ConversationTestCaseJobV3BaseVariant2EndReason.CallerNotResponding => "caller_not_responding",
                ConversationTestCaseJobV3BaseVariant2EndReason.LoopDetected => "loop_detected",
                ConversationTestCaseJobV3BaseVariant2EndReason.MaxDurationReached => "max_duration_reached",
                ConversationTestCaseJobV3BaseVariant2EndReason.UtteranceLimitReached => "utterance_limit_reached",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ConversationTestCaseJobV3BaseVariant2EndReason? ToEnum(string value)
        {
            return value switch
            {
                "agent_ended" => ConversationTestCaseJobV3BaseVariant2EndReason.AgentEnded,
                "agent_not_responding" => ConversationTestCaseJobV3BaseVariant2EndReason.AgentNotResponding,
                "caller_not_responding" => ConversationTestCaseJobV3BaseVariant2EndReason.CallerNotResponding,
                "loop_detected" => ConversationTestCaseJobV3BaseVariant2EndReason.LoopDetected,
                "max_duration_reached" => ConversationTestCaseJobV3BaseVariant2EndReason.MaxDurationReached,
                "utterance_limit_reached" => ConversationTestCaseJobV3BaseVariant2EndReason.UtteranceLimitReached,
                _ => null,
            };
        }
    }
}