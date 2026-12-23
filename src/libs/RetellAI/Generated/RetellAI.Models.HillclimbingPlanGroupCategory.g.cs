
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// fix_now: a change to the agent would address it, and this hillclimbing run makes it. fixable_later: a change to the agent would address it, in a later hillclimbing run. intentional: the agent's setup tells it to behave this way. outside_agent: the cause is outside the agent, such as the user's own systems or staff. already_fixed: the issues came from calls on another version, and the version being improved already handles them.
    /// </summary>
    public enum HillclimbingPlanGroupCategory
    {
        /// <summary>
        /// a change to the agent would address it, and this hillclimbing run makes it. fixable_later: a change to the agent would address it, in a later hillclimbing run. intentional: the agent's setup tells it to behave this way. outside_agent: the cause is outside the agent, such as the user's own systems or staff. already_fixed: the issues came from calls on another version, and the version being improved already handles them.
        /// </summary>
        AlreadyFixed,
        /// <summary>
        /// a change to the agent would address it, and this hillclimbing run makes it. fixable_later: a change to the agent would address it, in a later hillclimbing run. intentional: the agent's setup tells it to behave this way. outside_agent: the cause is outside the agent, such as the user's own systems or staff. already_fixed: the issues came from calls on another version, and the version being improved already handles them.
        /// </summary>
        FixNow,
        /// <summary>
        /// a change to the agent would address it, and this hillclimbing run makes it. fixable_later: a change to the agent would address it, in a later hillclimbing run. intentional: the agent's setup tells it to behave this way. outside_agent: the cause is outside the agent, such as the user's own systems or staff. already_fixed: the issues came from calls on another version, and the version being improved already handles them.
        /// </summary>
        FixableLater,
        /// <summary>
        /// a change to the agent would address it, and this hillclimbing run makes it. fixable_later: a change to the agent would address it, in a later hillclimbing run. intentional: the agent's setup tells it to behave this way. outside_agent: the cause is outside the agent, such as the user's own systems or staff. already_fixed: the issues came from calls on another version, and the version being improved already handles them.
        /// </summary>
        Intentional,
        /// <summary>
        /// a change to the agent would address it, and this hillclimbing run makes it. fixable_later: a change to the agent would address it, in a later hillclimbing run. intentional: the agent's setup tells it to behave this way. outside_agent: the cause is outside the agent, such as the user's own systems or staff. already_fixed: the issues came from calls on another version, and the version being improved already handles them.
        /// </summary>
        OutsideAgent,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class HillclimbingPlanGroupCategoryExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this HillclimbingPlanGroupCategory value)
        {
            return value switch
            {
                HillclimbingPlanGroupCategory.AlreadyFixed => "already_fixed",
                HillclimbingPlanGroupCategory.FixNow => "fix_now",
                HillclimbingPlanGroupCategory.FixableLater => "fixable_later",
                HillclimbingPlanGroupCategory.Intentional => "intentional",
                HillclimbingPlanGroupCategory.OutsideAgent => "outside_agent",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static HillclimbingPlanGroupCategory? ToEnum(string value)
        {
            return value switch
            {
                "already_fixed" => HillclimbingPlanGroupCategory.AlreadyFixed,
                "fix_now" => HillclimbingPlanGroupCategory.FixNow,
                "fixable_later" => HillclimbingPlanGroupCategory.FixableLater,
                "intentional" => HillclimbingPlanGroupCategory.Intentional,
                "outside_agent" => HillclimbingPlanGroupCategory.OutsideAgent,
                _ => null,
            };
        }
    }
}