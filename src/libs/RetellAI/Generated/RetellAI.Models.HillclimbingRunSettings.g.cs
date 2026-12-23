
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// What the user picks on the start card or modal. Fixed once the hillclimbing run starts.
    /// </summary>
    public sealed partial class HillclimbingRunSettings
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AgentId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_version")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int AgentVersion { get; set; }

        /// <summary>
        /// Calls the user added by hand. They are always included.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("picked_call_ids")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> PickedCallIds { get; set; }

        /// <summary>
        /// Filter criteria for calls. All conditions are implicitly connected with AND.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("call_filter")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::RetellAI.CallFilter CallFilter { get; set; }

        /// <summary>
        /// Set when started from a business goal's modal, or when the call filter is exactly one business goal verdict.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("business_goal_id")]
        public string? BusinessGoalId { get; set; }

        /// <summary>
        /// The user's free-text instructions for Conductor.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("extra_instructions")]
        public string? ExtraInstructions { get; set; }

        /// <summary>
        /// Put the result in a new draft, or edit `agent_version` in place.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("create_new_draft")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool CreateNewDraft { get; set; }

        /// <summary>
        /// Also review each call's recording, for issues the transcript doesn't show.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("review_audio")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool ReviewAudio { get; set; }

        /// <summary>
        /// Wait for the user to approve the plan before improving.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("require_plan_approval")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool RequirePlanApproval { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="HillclimbingRunSettings" /> class.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="agentVersion"></param>
        /// <param name="pickedCallIds">
        /// Calls the user added by hand. They are always included.
        /// </param>
        /// <param name="callFilter">
        /// Filter criteria for calls. All conditions are implicitly connected with AND.
        /// </param>
        /// <param name="createNewDraft">
        /// Put the result in a new draft, or edit `agent_version` in place.
        /// </param>
        /// <param name="reviewAudio">
        /// Also review each call's recording, for issues the transcript doesn't show.
        /// </param>
        /// <param name="requirePlanApproval">
        /// Wait for the user to approve the plan before improving.
        /// </param>
        /// <param name="businessGoalId">
        /// Set when started from a business goal's modal, or when the call filter is exactly one business goal verdict.
        /// </param>
        /// <param name="extraInstructions">
        /// The user's free-text instructions for Conductor.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public HillclimbingRunSettings(
            string agentId,
            int agentVersion,
            global::System.Collections.Generic.IList<string> pickedCallIds,
            global::RetellAI.CallFilter callFilter,
            bool createNewDraft,
            bool reviewAudio,
            bool requirePlanApproval,
            string? businessGoalId,
            string? extraInstructions)
        {
            this.AgentId = agentId ?? throw new global::System.ArgumentNullException(nameof(agentId));
            this.AgentVersion = agentVersion;
            this.PickedCallIds = pickedCallIds ?? throw new global::System.ArgumentNullException(nameof(pickedCallIds));
            this.CallFilter = callFilter ?? throw new global::System.ArgumentNullException(nameof(callFilter));
            this.BusinessGoalId = businessGoalId;
            this.ExtraInstructions = extraInstructions;
            this.CreateNewDraft = createNewDraft;
            this.ReviewAudio = reviewAudio;
            this.RequirePlanApproval = requirePlanApproval;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="HillclimbingRunSettings" /> class.
        /// </summary>
        public HillclimbingRunSettings()
        {
        }

    }
}