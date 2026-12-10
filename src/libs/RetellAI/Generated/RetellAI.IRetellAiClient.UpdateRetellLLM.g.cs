#nullable enable

namespace RetellAI
{
    public partial interface IRetellAiClient
    {
        /// <summary>
        /// Update a Retell LLM's prompt, tools, knowledge bases or model; this is how to change what an agent says. Without `version` it edits the latest version. A published version cannot be edited, so create a new draft with create-agent-version first. A list you send, such as `general_tools`, replaces the stored list, so to add or change one tool send the full list from get-retell-llm. Build App tools with get-app-tool-schema first.
        /// </summary>
        /// <param name="llmId">
        /// Example: 16b980523634a6dc504898cda492e939
        /// </param>
        /// <param name="version">
        /// Example: 1
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.RetellLLMResponse> UpdateRetellLLMAsync(
            string llmId,

            global::RetellAI.RetellLlmRequest request,
            int? version = default,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a Retell LLM's prompt, tools, knowledge bases or model; this is how to change what an agent says. Without `version` it edits the latest version. A published version cannot be edited, so create a new draft with create-agent-version first. A list you send, such as `general_tools`, replaces the stored list, so to add or change one tool send the full list from get-retell-llm. Build App tools with get-app-tool-schema first.
        /// </summary>
        /// <param name="llmId">
        /// Example: 16b980523634a6dc504898cda492e939
        /// </param>
        /// <param name="version">
        /// Example: 1
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.AutoSDKHttpResponse<global::RetellAI.RetellLLMResponse>> UpdateRetellLLMAsResponseAsync(
            string llmId,

            global::RetellAI.RetellLlmRequest request,
            int? version = default,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a Retell LLM's prompt, tools, knowledge bases or model; this is how to change what an agent says. Without `version` it edits the latest version. A published version cannot be edited, so create a new draft with create-agent-version first. A list you send, such as `general_tools`, replaces the stored list, so to add or change one tool send the full list from get-retell-llm. Build App tools with get-app-tool-schema first.
        /// </summary>
        /// <param name="llmId">
        /// Example: 16b980523634a6dc504898cda492e939
        /// </param>
        /// <param name="version">
        /// Example: 1
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.RetellLLMResponse> UpdateRetellLLMAsync(
            string llmId,
            int? version = default,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}