
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// One group of similar issues in a hillclimbing run's plan, and what to do about it.
    /// </summary>
    public sealed partial class HillclimbingPlanGroup
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// What the issues in this group have in common.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("definition")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Definition { get; set; }

        /// <summary>
        /// fix_now: a change to the agent would address it, and this hillclimbing run makes it. fixable_later: a change to the agent would address it, in a later hillclimbing run. intentional: the agent's setup tells it to behave this way. outside_agent: the cause is outside the agent, such as the user's own systems or staff. already_fixed: the issues came from calls on another version, and the version being improved already handles them.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("category")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.HillclimbingPlanGroupCategoryJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::RetellAI.HillclimbingPlanGroupCategory Category { get; set; }

        /// <summary>
        /// What Conductor will do, or what the user needs to do.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("action")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Action { get; set; }

        /// <summary>
        /// The issues in this group.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("issue_ids")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<int> IssueIds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="HillclimbingPlanGroup" /> class.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="definition">
        /// What the issues in this group have in common.
        /// </param>
        /// <param name="category">
        /// fix_now: a change to the agent would address it, and this hillclimbing run makes it. fixable_later: a change to the agent would address it, in a later hillclimbing run. intentional: the agent's setup tells it to behave this way. outside_agent: the cause is outside the agent, such as the user's own systems or staff. already_fixed: the issues came from calls on another version, and the version being improved already handles them.
        /// </param>
        /// <param name="action">
        /// What Conductor will do, or what the user needs to do.
        /// </param>
        /// <param name="issueIds">
        /// The issues in this group.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public HillclimbingPlanGroup(
            string name,
            string definition,
            global::RetellAI.HillclimbingPlanGroupCategory category,
            string action,
            global::System.Collections.Generic.IList<int> issueIds)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Definition = definition ?? throw new global::System.ArgumentNullException(nameof(definition));
            this.Category = category;
            this.Action = action ?? throw new global::System.ArgumentNullException(nameof(action));
            this.IssueIds = issueIds ?? throw new global::System.ArgumentNullException(nameof(issueIds));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="HillclimbingPlanGroup" /> class.
        /// </summary>
        public HillclimbingPlanGroup()
        {
        }

    }
}