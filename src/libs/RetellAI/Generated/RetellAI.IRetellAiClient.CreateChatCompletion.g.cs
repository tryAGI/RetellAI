#nullable enable

namespace RetellAI
{
    public partial interface IRetellAiClient
    {
        /// <summary>
        /// Send a user message to an ongoing chat started by create-chat and get the agent's reply. Fails once the chat has ended. To test an agent without a chat, use agent-playground-completion.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.CreateChatCompletionResponse> CreateChatCompletionAsync(

            global::RetellAI.CreateChatCompletionRequest request,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Send a user message to an ongoing chat started by create-chat and get the agent's reply. Fails once the chat has ended. To test an agent without a chat, use agent-playground-completion.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.AutoSDKHttpResponse<global::RetellAI.CreateChatCompletionResponse>> CreateChatCompletionAsResponseAsync(

            global::RetellAI.CreateChatCompletionRequest request,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Send a user message to an ongoing chat started by create-chat and get the agent's reply. Fails once the chat has ended. To test an agent without a chat, use agent-playground-completion.
        /// </summary>
        /// <param name="chatId">
        /// Unique id of the chat to create completion.<br/>
        /// Example: oBeDLoLOeuAbiuaMFXRtDOLriTJ5tSxD
        /// </param>
        /// <param name="content">
        /// User message to generate agent chat completion. The message is stored before the agent replies. An empty string stores no message and only has the agent take its turn.<br/>
        /// Example: hi how are you doing?
        /// </param>
        /// <param name="idempotencyKey">
        /// Identifies this user message for 24 hours, so that a request retried with the same key does not store the message a second time. Without it, every request stores a new message.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.CreateChatCompletionResponse> CreateChatCompletionAsync(
            string chatId,
            string content,
            string? idempotencyKey = default,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}