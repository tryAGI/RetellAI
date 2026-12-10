#nullable enable

namespace RetellAI
{
    public partial interface IRetellAiClient
    {
        /// <summary>
        /// List a campaign's enrolled contacts and where each is in its sequence, with filters and pagination. Use get-campaign-contact for one contact.
        /// </summary>
        /// <param name="campaignId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.CampaignContactListResponse> ListCampaignContactsAsync(
            string campaignId,

            global::RetellAI.ListCampaignContactsRequest request,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List a campaign's enrolled contacts and where each is in its sequence, with filters and pagination. Use get-campaign-contact for one contact.
        /// </summary>
        /// <param name="campaignId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.AutoSDKHttpResponse<global::RetellAI.CampaignContactListResponse>> ListCampaignContactsAsResponseAsync(
            string campaignId,

            global::RetellAI.ListCampaignContactsRequest request,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List a campaign's enrolled contacts and where each is in its sequence, with filters and pagination. Use get-campaign-contact for one contact.
        /// </summary>
        /// <param name="campaignId"></param>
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.CampaignContactListResponse> ListCampaignContactsAsync(
            string campaignId,
            int? limit = default,
            global::RetellAI.ListCampaignContactsRequestSortOrder? sortOrder = default,
            string? paginationKey = default,
            global::RetellAI.CampaignContactFilter? filterCriteria = default,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}