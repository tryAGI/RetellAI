#nullable enable

namespace RetellAI
{
    public partial interface IRetellAiClient
    {
        /// <summary>
        /// Create a new knowledge base from files, URLs or text. Indexing runs in the background; poll get-knowledge-base until its `status` is `complete` (or `error`). To let an agent use it, add the returned `knowledge_base_id` to `knowledge_base_ids` on its Retell LLM (update-retell-llm) or conversation flow (update-conversation-flow).
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.KnowledgeBaseResponse> CreateKnowledgeBaseAsync(

            global::RetellAI.KnowledgeBaseRequest request,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a new knowledge base from files, URLs or text. Indexing runs in the background; poll get-knowledge-base until its `status` is `complete` (or `error`). To let an agent use it, add the returned `knowledge_base_id` to `knowledge_base_ids` on its Retell LLM (update-retell-llm) or conversation flow (update-conversation-flow).
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.AutoSDKHttpResponse<global::RetellAI.KnowledgeBaseResponse>> CreateKnowledgeBaseAsResponseAsync(

            global::RetellAI.KnowledgeBaseRequest request,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a new knowledge base from files, URLs or text. Indexing runs in the background; poll get-knowledge-base until its `status` is `complete` (or `error`). To let an agent use it, add the returned `knowledge_base_id` to `knowledge_base_ids` on its Retell LLM (update-retell-llm) or conversation flow (update-conversation-flow).
        /// </summary>
        /// <param name="knowledgeBaseName">
        /// Name of the knowledge base. Must be less than 40 characters.<br/>
        /// Example: Sample KB
        /// </param>
        /// <param name="knowledgeBaseTexts">
        /// Texts to add to the knowledge base.
        /// </param>
        /// <param name="knowledgeBaseFiles">
        /// Files to add to the knowledge base. Limit to 25 files, where each file is limited to 50MB.
        /// </param>
        /// <param name="knowledgeBaseUrls">
        /// URLs to be scraped and added to the knowledge base. Must be valid urls.<br/>
        /// Example: [https://www.example.com, https://www.retellai.com]
        /// </param>
        /// <param name="enableAutoRefresh">
        /// Whether to refresh eligible URL and connected-file sources automatically on a daily cadence.<br/>
        /// Example: true
        /// </param>
        /// <param name="maxChunkSize">
        /// Maximum number of characters per chunk when splitting knowledge base. Default is 2000. content. Immutable after creation.<br/>
        /// Example: 2000
        /// </param>
        /// <param name="minChunkSize">
        /// Minimum number of characters per chunk. Chunks smaller than this will be merged with adjacent chunks. Must be less than max_chunk_size. Immutable after creation. Default is 400.<br/>
        /// Example: 400
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.KnowledgeBaseResponse> CreateKnowledgeBaseAsync(
            string knowledgeBaseName,
            global::System.Collections.Generic.IList<global::RetellAI.KnowledgeBaseRequestKnowledgeBaseText>? knowledgeBaseTexts = default,
            global::System.Collections.Generic.IList<byte[]>? knowledgeBaseFiles = default,
            global::System.Collections.Generic.IList<string>? knowledgeBaseUrls = default,
            bool? enableAutoRefresh = default,
            int? maxChunkSize = default,
            int? minChunkSize = default,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}