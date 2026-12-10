#nullable enable

namespace RetellAI
{
    public partial interface IRetellAiClient
    {
        /// <summary>
        /// Create a Retell LLM, the single-prompt response engine that holds an agent's prompt, first message and tools. Create it before the agent, then pass the returned `llm_id` in the `response_engine` of create-agent or create-chat-agent. For a node-based flow use create-conversation-flow instead.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.RetellLLMResponse> CreateRetellLLMAsync(

            global::RetellAI.RetellLlmRequest request,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a Retell LLM, the single-prompt response engine that holds an agent's prompt, first message and tools. Create it before the agent, then pass the returned `llm_id` in the `response_engine` of create-agent or create-chat-agent. For a node-based flow use create-conversation-flow instead.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.AutoSDKHttpResponse<global::RetellAI.RetellLLMResponse>> CreateRetellLLMAsResponseAsync(

            global::RetellAI.RetellLlmRequest request,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a Retell LLM, the single-prompt response engine that holds an agent's prompt, first message and tools. Create it before the agent, then pass the returned `llm_id` in the `response_engine` of create-agent or create-chat-agent. For a node-based flow use create-conversation-flow instead.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.RetellLLMResponse> CreateRetellLLMAsync(
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}