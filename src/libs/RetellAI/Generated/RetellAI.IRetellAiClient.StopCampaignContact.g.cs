#nullable enable

namespace RetellAI
{
    public partial interface IRetellAiClient
    {
        /// <summary>
        /// Stop one contact's run through a campaign. Terminal for the contact - no further attempt is scheduled, and a call or chat already in flight finishes without advancing it. Applies to a contact pending validation, enrolled, or in progress; a contact on any other terminal stage returns 409.
        /// </summary>
        /// <param name="campaignId"></param>
        /// <param name="campaignContactId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.StopCampaignContactResponse> StopCampaignContactAsync(
            string campaignId,
            string campaignContactId,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Stop one contact's run through a campaign. Terminal for the contact - no further attempt is scheduled, and a call or chat already in flight finishes without advancing it. Applies to a contact pending validation, enrolled, or in progress; a contact on any other terminal stage returns 409.
        /// </summary>
        /// <param name="campaignId"></param>
        /// <param name="campaignContactId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.AutoSDKHttpResponse<global::RetellAI.StopCampaignContactResponse>> StopCampaignContactAsResponseAsync(
            string campaignId,
            string campaignContactId,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}