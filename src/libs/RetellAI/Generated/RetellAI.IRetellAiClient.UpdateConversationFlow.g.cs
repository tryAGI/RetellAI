#nullable enable

namespace RetellAI
{
    public partial interface IRetellAiClient
    {
        /// <summary>
        /// Update a conversation flow's nodes, prompts, tools or knowledge bases; this is how to change what a flow agent says. Without `version` it edits the latest version. A published version cannot be edited, so create a new draft with create-agent-version first. A list you send, such as `nodes` or `tools`, replaces the stored list, so to change one node or tool send the full list from get-conversation-flow. Build App tools with get-app-tool-schema first.
        /// </summary>
        /// <param name="conversationFlowId"></param>
        /// <param name="version">
        /// Example: 1
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.ConversationFlowResponse> UpdateConversationFlowAsync(
            string conversationFlowId,

            global::RetellAI.ConversationFlow request,
            int? version = default,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a conversation flow's nodes, prompts, tools or knowledge bases; this is how to change what a flow agent says. Without `version` it edits the latest version. A published version cannot be edited, so create a new draft with create-agent-version first. A list you send, such as `nodes` or `tools`, replaces the stored list, so to change one node or tool send the full list from get-conversation-flow. Build App tools with get-app-tool-schema first.
        /// </summary>
        /// <param name="conversationFlowId"></param>
        /// <param name="version">
        /// Example: 1
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.AutoSDKHttpResponse<global::RetellAI.ConversationFlowResponse>> UpdateConversationFlowAsResponseAsync(
            string conversationFlowId,

            global::RetellAI.ConversationFlow request,
            int? version = default,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a conversation flow's nodes, prompts, tools or knowledge bases; this is how to change what a flow agent says. Without `version` it edits the latest version. A published version cannot be edited, so create a new draft with create-agent-version first. A list you send, such as `nodes` or `tools`, replaces the stored list, so to change one node or tool send the full list from get-conversation-flow. Build App tools with get-app-tool-schema first.
        /// </summary>
        /// <param name="conversationFlowId"></param>
        /// <param name="version">
        /// Example: 1
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.ConversationFlowResponse> UpdateConversationFlowAsync(
            string conversationFlowId,
            int? version = default,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}