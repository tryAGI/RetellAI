
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public enum ListCampaignsRequestSortOrder
    {
        /// <summary>
        ///
        /// </summary>
        Ascending,
        /// <summary>
        ///
        /// </summary>
        Descending,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListCampaignsRequestSortOrderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListCampaignsRequestSortOrder value)
        {
            return value switch
            {
                ListCampaignsRequestSortOrder.Ascending => "ascending",
                ListCampaignsRequestSortOrder.Descending => "descending",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListCampaignsRequestSortOrder? ToEnum(string value)
        {
            return value switch
            {
                "ascending" => ListCampaignsRequestSortOrder.Ascending,
                "descending" => ListCampaignsRequestSortOrder.Descending,
                _ => null,
            };
        }
    }
}