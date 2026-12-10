#nullable enable

namespace RetellAI
{
    public partial interface IRetellAiClient
    {
        /// <summary>
        /// Create a batch test that runs test case definitions from create-test-case-definition against a Retell LLM or conversation flow version that an agent uses, as in that agent's `response_engine`. Poll get-batch-test for its status and read each run with list-test-runs.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.TestCaseBatchJob> CreateBatchTestAsync(

            global::RetellAI.CreateBatchTestRequest request,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a batch test that runs test case definitions from create-test-case-definition against a Retell LLM or conversation flow version that an agent uses, as in that agent's `response_engine`. Poll get-batch-test for its status and read each run with list-test-runs.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.AutoSDKHttpResponse<global::RetellAI.TestCaseBatchJob>> CreateBatchTestAsResponseAsync(

            global::RetellAI.CreateBatchTestRequest request,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a batch test that runs test case definitions from create-test-case-definition against a Retell LLM or conversation flow version that an agent uses, as in that agent's `response_engine`. Poll get-batch-test for its status and read each run with list-test-runs.
        /// </summary>
        /// <param name="testCaseDefinitionIds">
        /// Array of test case definition IDs to run
        /// </param>
        /// <param name="responseEngine">
        /// Response engine for test cases. Custom LLM is not supported.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.TestCaseBatchJob> CreateBatchTestAsync(
            global::System.Collections.Generic.IList<string> testCaseDefinitionIds,
            global::RetellAI.RetellResponseEngine responseEngine,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}