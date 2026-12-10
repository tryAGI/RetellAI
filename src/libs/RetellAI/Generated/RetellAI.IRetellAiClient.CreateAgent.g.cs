#nullable enable

namespace RetellAI
{
    public partial interface IRetellAiClient
    {
        /// <summary>
        /// Create a voice agent, for phone and web calls; for chat or SMS use create-chat-agent. Create its response engine first, usually a Retell LLM (create-retell-llm) or conversation flow (create-conversation-flow), and pass its id in `response_engine`. The prompt and the tools used during the conversation live on the response engine; the voice (`voice_id`) and call settings live on the agent.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.AgentResponse> CreateAgentAsync(

            global::RetellAI.AllOf<global::RetellAI.AgentRequest, global::RetellAI.CreateAgentRequest2> request,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a voice agent, for phone and web calls; for chat or SMS use create-chat-agent. Create its response engine first, usually a Retell LLM (create-retell-llm) or conversation flow (create-conversation-flow), and pass its id in `response_engine`. The prompt and the tools used during the conversation live on the response engine; the voice (`voice_id`) and call settings live on the agent.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.AutoSDKHttpResponse<global::RetellAI.AgentResponse>> CreateAgentAsResponseAsync(

            global::RetellAI.AllOf<global::RetellAI.AgentRequest, global::RetellAI.CreateAgentRequest2> request,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a voice agent, for phone and web calls; for chat or SMS use create-chat-agent. Create its response engine first, usually a Retell LLM (create-retell-llm) or conversation flow (create-conversation-flow), and pass its id in `response_engine`. The prompt and the tools used during the conversation live on the response engine; the voice (`voice_id`) and call settings live on the agent.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.AgentResponse> CreateAgentAsync(
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}