#nullable enable

namespace RetellAI
{
    public partial interface IRetellAiClient
    {
        /// <summary>
        /// Launch a campaign, either immediately or at a future time. This is the only way out of draft. Returns 422 if the draft is not ready. The campaign becomes launching while enrollment runs asynchronously, then running or scheduled. While launching it can be stopped, which ends enrollment, but not edited, paused or deleted. Poll get-campaign until the status moves on.
        /// </summary>
        /// <param name="campaignId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.LaunchCampaignResponse> LaunchCampaignAsync(
            string campaignId,

            global::RetellAI.LaunchCampaignRequest request,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Launch a campaign, either immediately or at a future time. This is the only way out of draft. Returns 422 if the draft is not ready. The campaign becomes launching while enrollment runs asynchronously, then running or scheduled. While launching it can be stopped, which ends enrollment, but not edited, paused or deleted. Poll get-campaign until the status moves on.
        /// </summary>
        /// <param name="campaignId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.AutoSDKHttpResponse<global::RetellAI.LaunchCampaignResponse>> LaunchCampaignAsResponseAsync(
            string campaignId,

            global::RetellAI.LaunchCampaignRequest request,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Launch a campaign, either immediately or at a future time. This is the only way out of draft. Returns 422 if the draft is not ready. The campaign becomes launching while enrollment runs asynchronously, then running or scheduled. While launching it can be stopped, which ends enrollment, but not edited, paused or deleted. Poll get-campaign until the status moves on.
        /// </summary>
        /// <param name="campaignId"></param>
        /// <param name="scheduleType">
        /// Required - there is no implicit immediate dial.
        /// </param>
        /// <param name="scheduleTimestamp">
        /// Unix timestamp in milliseconds. Required when schedule_type is scheduled; must be in the future.<br/>
        /// Example: 1735718400000
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.LaunchCampaignResponse> LaunchCampaignAsync(
            string campaignId,
            global::RetellAI.LaunchCampaignRequestScheduleType scheduleType,
            double? scheduleTimestamp = default,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}