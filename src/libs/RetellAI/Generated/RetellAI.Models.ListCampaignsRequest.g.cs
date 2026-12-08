
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListCampaignsRequest
    {
        /// <summary>
        /// Default Value: 50
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("limit")]
        public int? Limit { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sort_order")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.ListCampaignsRequestSortOrderJsonConverter))]
        public global::RetellAI.ListCampaignsRequestSortOrder? SortOrder { get; set; }

        /// <summary>
        /// Cursor from a previous page's pagination_key. Omit for the first page.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pagination_key")]
        public string? PaginationKey { get; set; }

        /// <summary>
        /// Filter criteria for campaigns. All conditions are implicitly connected with AND.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("filter_criteria")]
        public global::RetellAI.CampaignFilter? FilterCriteria { get; set; }

        /// <summary>
        /// Matches a substring of the campaign ID or name. Case-sensitive.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("search_query")]
        public string? SearchQuery { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListCampaignsRequest" /> class.
        /// </summary>
        /// <param name="limit">
        /// Default Value: 50
        /// </param>
        /// <param name="sortOrder"></param>
        /// <param name="paginationKey">
        /// Cursor from a previous page's pagination_key. Omit for the first page.
        /// </param>
        /// <param name="filterCriteria">
        /// Filter criteria for campaigns. All conditions are implicitly connected with AND.
        /// </param>
        /// <param name="searchQuery">
        /// Matches a substring of the campaign ID or name. Case-sensitive.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListCampaignsRequest(
            int? limit,
            global::RetellAI.ListCampaignsRequestSortOrder? sortOrder,
            string? paginationKey,
            global::RetellAI.CampaignFilter? filterCriteria,
            string? searchQuery)
        {
            this.Limit = limit;
            this.SortOrder = sortOrder;
            this.PaginationKey = paginationKey;
            this.FilterCriteria = filterCriteria;
            this.SearchQuery = searchQuery;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListCampaignsRequest" /> class.
        /// </summary>
        public ListCampaignsRequest()
        {
        }

    }
}