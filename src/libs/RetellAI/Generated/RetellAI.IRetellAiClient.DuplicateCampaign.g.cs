#nullable enable

namespace RetellAI
{
    public partial interface IRetellAiClient
    {
        /// <summary>
        /// Copy a campaign's settings into a new draft named "Duplicated from &lt;source name&gt;". Everything runtime - status, schedule, stats and enrolled contacts - starts over, which is what makes duplicating the way to re-run a stopped or completed campaign. The copy of a campaign launched from a CSV enrolls the same contacts without the CSV's per-row variables and metadata, which are not stored on the contact.
        /// </summary>
        /// <param name="campaignId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.CampaignResponse> DuplicateCampaignAsync(
            string campaignId,

            global::RetellAI.DuplicateCampaignRequest request,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Copy a campaign's settings into a new draft named "Duplicated from &lt;source name&gt;". Everything runtime - status, schedule, stats and enrolled contacts - starts over, which is what makes duplicating the way to re-run a stopped or completed campaign. The copy of a campaign launched from a CSV enrolls the same contacts without the CSV's per-row variables and metadata, which are not stored on the contact.
        /// </summary>
        /// <param name="campaignId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.AutoSDKHttpResponse<global::RetellAI.CampaignResponse>> DuplicateCampaignAsResponseAsync(
            string campaignId,

            global::RetellAI.DuplicateCampaignRequest request,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Copy a campaign's settings into a new draft named "Duplicated from &lt;source name&gt;". Everything runtime - status, schedule, stats and enrolled contacts - starts over, which is what makes duplicating the way to re-run a stopped or completed campaign. The copy of a campaign launched from a CSV enrolls the same contacts without the CSV's per-row variables and metadata, which are not stored on the contact.
        /// </summary>
        /// <param name="campaignId"></param>
        /// <param name="mode">
        /// What the copy takes besides settings. `settings_only` starts the contacts step empty. `settings_and_contacts` also keeps the contact selection. `settings_and_uncontacted_contacts` excludes numbers has been called or texted in the previous campaign.<br/>
        /// Default Value: settings_and_contacts
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.CampaignResponse> DuplicateCampaignAsync(
            string campaignId,
            global::RetellAI.DuplicateCampaignRequestMode? mode = default,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}