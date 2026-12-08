#nullable enable

namespace RetellAI
{
    public partial interface IRetellAiClient
    {
        /// <summary>
        /// Edit a campaign's configuration. Never changes status - use launch-campaign, pause-campaign, resume-campaign or stop-campaign for that. A draft is fully editable; a launching campaign returns 409 until its launch finishes; once launched only name and number_config's number_pool, number_auto_fill_config, max_concurrency and max_cps_by_provider remain editable; a stopped or completed campaign accepts only name.
        /// </summary>
        /// <param name="campaignId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.CampaignWithSequenceResponse> UpdateCampaignAsync(
            string campaignId,

            global::RetellAI.UpdateCampaignRequest request,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Edit a campaign's configuration. Never changes status - use launch-campaign, pause-campaign, resume-campaign or stop-campaign for that. A draft is fully editable; a launching campaign returns 409 until its launch finishes; once launched only name and number_config's number_pool, number_auto_fill_config, max_concurrency and max_cps_by_provider remain editable; a stopped or completed campaign accepts only name.
        /// </summary>
        /// <param name="campaignId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.AutoSDKHttpResponse<global::RetellAI.CampaignWithSequenceResponse>> UpdateCampaignAsResponseAsync(
            string campaignId,

            global::RetellAI.UpdateCampaignRequest request,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Edit a campaign's configuration. Never changes status - use launch-campaign, pause-campaign, resume-campaign or stop-campaign for that. A draft is fully editable; a launching campaign returns 409 until its launch finishes; once launched only name and number_config's number_pool, number_auto_fill_config, max_concurrency and max_cps_by_provider remain editable; a stopped or completed campaign accepts only name.
        /// </summary>
        /// <param name="campaignId"></param>
        /// <param name="name"></param>
        /// <param name="draftStep">
        /// Creation-wizard page the draft is parked on. A bookmark only - the server does not enforce step ordering.
        /// </param>
        /// <param name="numberConfig">
        /// The numbers the campaign dials from, how it picks one, and how fast it dials. On update an omitted field is kept and null clears it.
        /// </param>
        /// <param name="campaignContactValidationConfig"></param>
        /// <param name="contactSource">
        /// Which contacts the campaign enrolls.
        /// </param>
        /// <param name="sequence">
        /// Patch for the campaign's sequence. Only a draft's sequence can change.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.CampaignWithSequenceResponse> UpdateCampaignAsync(
            string campaignId,
            string? name = default,
            global::RetellAI.UpdateCampaignRequestDraftStep? draftStep = default,
            global::RetellAI.CampaignNumberConfig? numberConfig = default,
            global::RetellAI.CampaignContactValidationConfig? campaignContactValidationConfig = default,
            global::RetellAI.CampaignContactSource? contactSource = default,
            global::RetellAI.CampaignSequenceInput? sequence = default,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}