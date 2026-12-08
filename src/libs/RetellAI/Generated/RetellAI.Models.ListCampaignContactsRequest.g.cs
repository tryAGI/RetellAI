
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListCampaignContactsRequest
    {
        /// <summary>
        /// Default Value: 50
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("limit")]
        public int? Limit { get; set; }

        /// <summary>
        /// Default Value: desc
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sort_order")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.ListCampaignContactsRequestSortOrderJsonConverter))]
        public global::RetellAI.ListCampaignContactsRequestSortOrder? SortOrder { get; set; }

        /// <summary>
        /// Cursor returned by a previous list response.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pagination_key")]
        public string? PaginationKey { get; set; }

        /// <summary>
        /// Filter criteria for campaign contacts. All conditions are implicitly connected with AND.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("filter_criteria")]
        public global::RetellAI.CampaignContactFilter? FilterCriteria { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListCampaignContactsRequest" /> class.
        /// </summary>
        /// <param name="limit">
        /// Default Value: 50
        /// </param>
        /// <param name="sortOrder">
        /// Default Value: desc
        /// </param>
        /// <param name="paginationKey">
        /// Cursor returned by a previous list response.
        /// </param>
        /// <param name="filterCriteria">
        /// Filter criteria for campaign contacts. All conditions are implicitly connected with AND.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListCampaignContactsRequest(
            int? limit,
            global::RetellAI.ListCampaignContactsRequestSortOrder? sortOrder,
            string? paginationKey,
            global::RetellAI.CampaignContactFilter? filterCriteria)
        {
            this.Limit = limit;
            this.SortOrder = sortOrder;
            this.PaginationKey = paginationKey;
            this.FilterCriteria = filterCriteria;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListCampaignContactsRequest" /> class.
        /// </summary>
        public ListCampaignContactsRequest()
        {
        }

    }
}