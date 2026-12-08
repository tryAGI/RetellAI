
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// Default Value: desc
    /// </summary>
    public enum ListCampaignContactsRequestSortOrder
    {
        /// <summary>
        ///
        /// </summary>
        Asc,
        /// <summary>
        ///
        /// </summary>
        Desc,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListCampaignContactsRequestSortOrderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListCampaignContactsRequestSortOrder value)
        {
            return value switch
            {
                ListCampaignContactsRequestSortOrder.Asc => "asc",
                ListCampaignContactsRequestSortOrder.Desc => "desc",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListCampaignContactsRequestSortOrder? ToEnum(string value)
        {
            return value switch
            {
                "asc" => ListCampaignContactsRequestSortOrder.Asc,
                "desc" => ListCampaignContactsRequestSortOrder.Desc,
                _ => null,
            };
        }
    }
}