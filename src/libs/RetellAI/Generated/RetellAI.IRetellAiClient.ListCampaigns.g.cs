#nullable enable

namespace RetellAI
{
    public partial interface IRetellAiClient
    {
        /// <summary>
        /// List campaigns in the organization, most recently modified first.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.AllOf<global::RetellAI.PaginatedResponseBase, global::RetellAI.ListCampaignsResponse2>> ListCampaignsAsync(

            global::RetellAI.ListCampaignsRequest request,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List campaigns in the organization, most recently modified first.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.AutoSDKHttpResponse<global::RetellAI.AllOf<global::RetellAI.PaginatedResponseBase, global::RetellAI.ListCampaignsResponse2>>> ListCampaignsAsResponseAsync(

            global::RetellAI.ListCampaignsRequest request,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List campaigns in the organization, most recently modified first.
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.AllOf<global::RetellAI.PaginatedResponseBase, global::RetellAI.ListCampaignsResponse2>> ListCampaignsAsync(
            int? limit = default,
            global::RetellAI.ListCampaignsRequestSortOrder? sortOrder = default,
            string? paginationKey = default,
            global::RetellAI.CampaignFilter? filterCriteria = default,
            string? searchQuery = default,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}