#nullable enable

namespace RetellAI
{
    public partial interface IRetellAiClient
    {
        /// <summary>
        /// Buys the numbers in number_auto_fill_config from number_provider and adds them to number_pool. Best effort, with no fallback to another provider. An entry the provider does not sell is skipped; Telnyx sells only US numbers and no toll-free numbers.
        /// </summary>
        /// <param name="campaignId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.AllOf<global::RetellAI.CampaignResponse, global::RetellAI.PurchaseCampaignNumbersResponse2>> PurchaseCampaignNumbersAsync(
            string campaignId,

            global::RetellAI.PurchaseCampaignNumbersRequest request,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Buys the numbers in number_auto_fill_config from number_provider and adds them to number_pool. Best effort, with no fallback to another provider. An entry the provider does not sell is skipped; Telnyx sells only US numbers and no toll-free numbers.
        /// </summary>
        /// <param name="campaignId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.AutoSDKHttpResponse<global::RetellAI.AllOf<global::RetellAI.CampaignResponse, global::RetellAI.PurchaseCampaignNumbersResponse2>>> PurchaseCampaignNumbersAsResponseAsync(
            string campaignId,

            global::RetellAI.PurchaseCampaignNumbersRequest request,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Buys the numbers in number_auto_fill_config from number_provider and adds them to number_pool. Best effort, with no fallback to another provider. An entry the provider does not sell is skipped; Telnyx sells only US numbers and no toll-free numbers.
        /// </summary>
        /// <param name="campaignId"></param>
        /// <param name="numberProvider">
        /// The provider to buy every number from.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.AllOf<global::RetellAI.CampaignResponse, global::RetellAI.PurchaseCampaignNumbersResponse2>> PurchaseCampaignNumbersAsync(
            string campaignId,
            global::RetellAI.PurchaseCampaignNumbersRequestNumberProvider numberProvider,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}