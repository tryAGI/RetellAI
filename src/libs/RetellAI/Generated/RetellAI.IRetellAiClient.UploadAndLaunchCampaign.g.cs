#nullable enable

namespace RetellAI
{
    public partial interface IRetellAiClient
    {
        /// <summary>
        /// Create a one_time campaign from a CSV and launch it in one request, the way a batch call takes a CSV. Returns the campaign launching. The launch job then imports the CSV, creating or updating contacts, enrolls them, and moves the campaign to running or scheduled. A row whose phone number is not a valid number fails; set default_country for numbers without a country code. Use get-campaign to check the campaign's status.<br/>
        /// Mapped columns update the contact. A `metadata` column holds a JSON object set as metadata on the contact's calls and chats. Every other unmapped column becomes a dynamic variable on them, taking precedence over contact fields. Rows with the same phone number become one campaign contact, the last row winning. Files over 50,000 rows or 50 MB are rejected, as are the batch call columns custom_sip_headers, override_agent_id, override_agent_version and ignore_e164_validation.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.CampaignWithSequenceResponse> UploadAndLaunchCampaignAsync(

            global::RetellAI.UploadAndLaunchCampaignRequest request,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a one_time campaign from a CSV and launch it in one request, the way a batch call takes a CSV. Returns the campaign launching. The launch job then imports the CSV, creating or updating contacts, enrolls them, and moves the campaign to running or scheduled. A row whose phone number is not a valid number fails; set default_country for numbers without a country code. Use get-campaign to check the campaign's status.<br/>
        /// Mapped columns update the contact. A `metadata` column holds a JSON object set as metadata on the contact's calls and chats. Every other unmapped column becomes a dynamic variable on them, taking precedence over contact fields. Rows with the same phone number become one campaign contact, the last row winning. Files over 50,000 rows or 50 MB are rejected, as are the batch call columns custom_sip_headers, override_agent_id, override_agent_version and ignore_e164_validation.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.AutoSDKHttpResponse<global::RetellAI.CampaignWithSequenceResponse>> UploadAndLaunchCampaignAsResponseAsync(

            global::RetellAI.UploadAndLaunchCampaignRequest request,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a one_time campaign from a CSV and launch it in one request, the way a batch call takes a CSV. Returns the campaign launching. The launch job then imports the CSV, creating or updating contacts, enrolls them, and moves the campaign to running or scheduled. A row whose phone number is not a valid number fails; set default_country for numbers without a country code. Use get-campaign to check the campaign's status.<br/>
        /// Mapped columns update the contact. A `metadata` column holds a JSON object set as metadata on the contact's calls and chats. Every other unmapped column becomes a dynamic variable on them, taking precedence over contact fields. Rows with the same phone number become one campaign contact, the last row winning. Files over 50,000 rows or 50 MB are rejected, as are the batch call columns custom_sip_headers, override_agent_id, override_agent_version and ignore_e164_validation.
        /// </summary>
        /// <param name="file">
        /// The CSV, with a header row.
        /// </param>
        /// <param name="filename">
        /// The CSV, with a header row.
        /// </param>
        /// <param name="campaign">
        /// The campaign, as JSON. The create-campaign body without campaign_type and contact_source, plus the column mapping and the launch schedule. number_config needs number_pool and number_rotation_mode.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.CampaignWithSequenceResponse> UploadAndLaunchCampaignAsync(
            byte[] file,
            string filename,
            global::RetellAI.UploadAndLaunchCampaignRequestCampaign campaign,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create a one_time campaign from a CSV and launch it in one request, the way a batch call takes a CSV. Returns the campaign launching. The launch job then imports the CSV, creating or updating contacts, enrolls them, and moves the campaign to running or scheduled. A row whose phone number is not a valid number fails; set default_country for numbers without a country code. Use get-campaign to check the campaign's status.<br/>
        /// Mapped columns update the contact. A `metadata` column holds a JSON object set as metadata on the contact's calls and chats. Every other unmapped column becomes a dynamic variable on them, taking precedence over contact fields. Rows with the same phone number become one campaign contact, the last row winning. Files over 50,000 rows or 50 MB are rejected, as are the batch call columns custom_sip_headers, override_agent_id, override_agent_version and ignore_e164_validation.
        /// </summary>
        /// <param name="file">
        /// The CSV, with a header row.
        /// </param>
        /// <param name="filename">
        /// The CSV, with a header row.
        /// </param>
        /// <param name="campaign">
        /// The campaign, as JSON. The create-campaign body without campaign_type and contact_source, plus the column mapping and the launch schedule. number_config needs number_pool and number_rotation_mode.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.CampaignWithSequenceResponse> UploadAndLaunchCampaignAsync(
            global::System.IO.Stream file,
            string filename,
            global::RetellAI.UploadAndLaunchCampaignRequestCampaign campaign,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a one_time campaign from a CSV and launch it in one request, the way a batch call takes a CSV. Returns the campaign launching. The launch job then imports the CSV, creating or updating contacts, enrolls them, and moves the campaign to running or scheduled. A row whose phone number is not a valid number fails; set default_country for numbers without a country code. Use get-campaign to check the campaign's status.<br/>
        /// Mapped columns update the contact. A `metadata` column holds a JSON object set as metadata on the contact's calls and chats. Every other unmapped column becomes a dynamic variable on them, taking precedence over contact fields. Rows with the same phone number become one campaign contact, the last row winning. Files over 50,000 rows or 50 MB are rejected, as are the batch call columns custom_sip_headers, override_agent_id, override_agent_version and ignore_e164_validation.
        /// </summary>
        /// <param name="file">
        /// The CSV, with a header row.
        /// </param>
        /// <param name="filename">
        /// The CSV, with a header row.
        /// </param>
        /// <param name="campaign">
        /// The campaign, as JSON. The create-campaign body without campaign_type and contact_source, plus the column mapping and the launch schedule. number_config needs number_pool and number_rotation_mode.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.AutoSDKHttpResponse<global::RetellAI.CampaignWithSequenceResponse>> UploadAndLaunchCampaignAsResponseAsync(
            global::System.IO.Stream file,
            string filename,
            global::RetellAI.UploadAndLaunchCampaignRequestCampaign campaign,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create a one_time campaign from a CSV and launch it in one request, the way a batch call takes a CSV. Returns the campaign launching. The launch job then imports the CSV, creating or updating contacts, enrolls them, and moves the campaign to running or scheduled. A row whose phone number is not a valid number fails; set default_country for numbers without a country code. Use get-campaign to check the campaign's status.<br/>
        /// Mapped columns update the contact. A `metadata` column holds a JSON object set as metadata on the contact's calls and chats. Every other unmapped column becomes a dynamic variable on them, taking precedence over contact fields. Rows with the same phone number become one campaign contact, the last row winning. Files over 50,000 rows or 50 MB are rejected, as are the batch call columns custom_sip_headers, override_agent_id, override_agent_version and ignore_e164_validation.
        /// </summary>
        /// <param name="file">
        /// The memory to send as the multipart 'file' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="filename">
        /// The CSV, with a header row.
        /// </param>
        /// <param name="campaign">
        /// The campaign, as JSON. The create-campaign body without campaign_type and contact_source, plus the column mapping and the launch schedule. number_config needs number_pool and number_rotation_mode.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.CampaignWithSequenceResponse> UploadAndLaunchCampaignAsync(
            global::System.ReadOnlyMemory<byte> file,
            string filename,
            global::RetellAI.UploadAndLaunchCampaignRequestCampaign campaign,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a one_time campaign from a CSV and launch it in one request, the way a batch call takes a CSV. Returns the campaign launching. The launch job then imports the CSV, creating or updating contacts, enrolls them, and moves the campaign to running or scheduled. A row whose phone number is not a valid number fails; set default_country for numbers without a country code. Use get-campaign to check the campaign's status.<br/>
        /// Mapped columns update the contact. A `metadata` column holds a JSON object set as metadata on the contact's calls and chats. Every other unmapped column becomes a dynamic variable on them, taking precedence over contact fields. Rows with the same phone number become one campaign contact, the last row winning. Files over 50,000 rows or 50 MB are rejected, as are the batch call columns custom_sip_headers, override_agent_id, override_agent_version and ignore_e164_validation.
        /// </summary>
        /// <param name="file">
        /// The sequence to send as the multipart 'file' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="filename">
        /// The CSV, with a header row.
        /// </param>
        /// <param name="campaign">
        /// The campaign, as JSON. The create-campaign body without campaign_type and contact_source, plus the column mapping and the launch schedule. number_config needs number_pool and number_rotation_mode.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.CampaignWithSequenceResponse> UploadAndLaunchCampaignAsync(
            global::System.Buffers.ReadOnlySequence<byte> file,
            string filename,
            global::RetellAI.UploadAndLaunchCampaignRequestCampaign campaign,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}