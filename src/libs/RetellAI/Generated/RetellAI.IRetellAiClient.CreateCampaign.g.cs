#nullable enable

namespace RetellAI
{
    public partial interface IRetellAiClient
    {
        /// <summary>
        /// Create an outbound campaign that calls or texts contacts through a sequence of steps. Without schedule_type it is only a draft and places no calls until launch-campaign launches it. For a one-off list of calls use create-batch-call. The campaign uses the sequence the request carries, or the default sequence when it carries none. With schedule_type it is created launching, as launch-campaign would leave it, and becomes running or scheduled once its contacts have enrolled asynchronously; the request then needs everything a launch needs, such as contact_source, a sequence whose every node has an outbound_agent (the default sequence has none), and number_config's number_pool and number_rotation_mode, and fails with 422 when the campaign is not ready to launch.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.CampaignWithSequenceResponse> CreateCampaignAsync(

            global::RetellAI.CreateCampaignRequest request,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create an outbound campaign that calls or texts contacts through a sequence of steps. Without schedule_type it is only a draft and places no calls until launch-campaign launches it. For a one-off list of calls use create-batch-call. The campaign uses the sequence the request carries, or the default sequence when it carries none. With schedule_type it is created launching, as launch-campaign would leave it, and becomes running or scheduled once its contacts have enrolled asynchronously; the request then needs everything a launch needs, such as contact_source, a sequence whose every node has an outbound_agent (the default sequence has none), and number_config's number_pool and number_rotation_mode, and fails with 422 when the campaign is not ready to launch.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.AutoSDKHttpResponse<global::RetellAI.CampaignWithSequenceResponse>> CreateCampaignAsResponseAsync(

            global::RetellAI.CreateCampaignRequest request,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create an outbound campaign that calls or texts contacts through a sequence of steps. Without schedule_type it is only a draft and places no calls until launch-campaign launches it. For a one-off list of calls use create-batch-call. The campaign uses the sequence the request carries, or the default sequence when it carries none. With schedule_type it is created launching, as launch-campaign would leave it, and becomes running or scheduled once its contacts have enrolled asynchronously; the request then needs everything a launch needs, such as contact_source, a sequence whose every node has an outbound_agent (the default sequence has none), and number_config's number_pool and number_rotation_mode, and fails with 422 when the campaign is not ready to launch.
        /// </summary>
        /// <param name="name">
        /// Name of the campaign. Only used for your own reference.<br/>
        /// Example: Q3 Solar Outbound
        /// </param>
        /// <param name="campaignType">
        /// one_time dials a fixed enrolled list and completes. always_on stays running and enrolls contacts as they are created or updated.
        /// </param>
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
        /// Sequence fields, all optional. Omitted fields stay unchanged, null clears an optional field.
        /// </param>
        /// <param name="scheduleType">
        /// Launch the campaign in this request, now or at schedule_timestamp. Omit to create a draft, which places no calls until launch-campaign launches it.
        /// </param>
        /// <param name="scheduleTimestamp">
        /// Unix timestamp in milliseconds. Required when schedule_type is scheduled; must be in the future.<br/>
        /// Example: 1735718400000
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.CampaignWithSequenceResponse> CreateCampaignAsync(
            string name,
            global::RetellAI.CreateCampaignRequestCampaignType campaignType,
            global::RetellAI.CreateCampaignRequestDraftStep? draftStep = default,
            global::RetellAI.CampaignNumberConfig? numberConfig = default,
            global::RetellAI.CampaignContactValidationConfig? campaignContactValidationConfig = default,
            global::RetellAI.CampaignContactSource? contactSource = default,
            global::RetellAI.CampaignSequenceInput? sequence = default,
            global::RetellAI.CreateCampaignRequestScheduleType? scheduleType = default,
            double? scheduleTimestamp = default,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}