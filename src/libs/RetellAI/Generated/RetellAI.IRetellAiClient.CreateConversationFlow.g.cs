#nullable enable

namespace RetellAI
{
    public partial interface IRetellAiClient
    {
        /// <summary>
        /// Create a conversation flow, the node-based response engine that holds an agent's nodes, prompts and tools. Create it before the agent, then pass the returned `conversation_flow_id` in the `response_engine` of create-agent or create-chat-agent. For a single prompt use create-retell-llm instead.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.ConversationFlowResponse> CreateConversationFlowAsync(

            global::RetellAI.CreateConversationFlowRequest request,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a conversation flow, the node-based response engine that holds an agent's nodes, prompts and tools. Create it before the agent, then pass the returned `conversation_flow_id` in the `response_engine` of create-agent or create-chat-agent. For a single prompt use create-retell-llm instead.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.AutoSDKHttpResponse<global::RetellAI.ConversationFlowResponse>> CreateConversationFlowAsResponseAsync(

            global::RetellAI.CreateConversationFlowRequest request,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a conversation flow, the node-based response engine that holds an agent's nodes, prompts and tools. Create it before the agent, then pass the returned `conversation_flow_id` in the `response_engine` of create-agent or create-chat-agent. For a single prompt use create-retell-llm instead.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.ConversationFlowResponse> CreateConversationFlowAsync(
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}