
#nullable enable

namespace RetellAI
{
    public partial class RetellAiClient
    {


        private static readonly global::RetellAI.EndPointSecurityRequirement s_UpdateAgentSecurityRequirement0 =
            new global::RetellAI.EndPointSecurityRequirement
            {
                Authorizations = new global::RetellAI.EndPointAuthorizationRequirement[]
                {                    new global::RetellAI.EndPointAuthorizationRequirement
                    {
                        Type = "Http",
                        SchemeId = "ApiKey",
                        Location = "Header",
                        Name = "Bearer",
                        FriendlyName = "Bearer",
                    },
                },
            };
        private static readonly global::RetellAI.EndPointSecurityRequirement[] s_UpdateAgentSecurityRequirements =
            new global::RetellAI.EndPointSecurityRequirement[]
            {                s_UpdateAgentSecurityRequirement0,
            };
        partial void PrepareUpdateAgentArguments(
            global::System.Net.Http.HttpClient httpClient,
            ref string agentId,
            ref global::RetellAI.AgentVersionReference? version,
            global::RetellAI.AgentRequest request);
        partial void PrepareUpdateAgentRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            string agentId,
            global::RetellAI.AgentVersionReference? version,
            global::RetellAI.AgentRequest request);
        partial void ProcessUpdateAgentResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessUpdateAgentResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// Update a voice agent's own settings, such as voice, language and webhook; for chat agents use update-chat-agent. The prompt and the tools used during the conversation live on its response engine; change them with update-retell-llm or update-conversation-flow. Without `version` it edits the latest version. A published version cannot be edited, so create a new draft with create-agent-version first. New calls run the latest version unless the call or its number names an agent version, so they pick up the change; calls in progress keep the old settings.
        /// </summary>
        /// <param name="agentId">
        /// Example: 16b980523634a6dc504898cda492e939
        /// </param>
        /// <param name="version">
        /// Agent version reference. Supports a numeric version (for example 3) or a tag/environment name (for example "prod"). The string "latest" resolves to the most recently created version (the largest version number), and "latest_published" resolves to the most recently published version. When a tag is provided, resolution uses that exact tag assignment (including its dynamic variables). If the tag exists but is currently unassigned, it resolves to latest. When a numeric version, latest, or latest_published is provided, resolution applies dynamic variables from the preferred tag for that resolved version (most recently assigned), if any.
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::RetellAI.AgentResponse> UpdateAgentAsync(
            string agentId,

            global::RetellAI.AgentRequest request,
            global::RetellAI.AgentVersionReference? version = default,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await UpdateAgentAsResponseAsync(
                agentId: agentId,

                request: request,
                version: version,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// Update a voice agent's own settings, such as voice, language and webhook; for chat agents use update-chat-agent. The prompt and the tools used during the conversation live on its response engine; change them with update-retell-llm or update-conversation-flow. Without `version` it edits the latest version. A published version cannot be edited, so create a new draft with create-agent-version first. New calls run the latest version unless the call or its number names an agent version, so they pick up the change; calls in progress keep the old settings.
        /// </summary>
        /// <param name="agentId">
        /// Example: 16b980523634a6dc504898cda492e939
        /// </param>
        /// <param name="version">
        /// Agent version reference. Supports a numeric version (for example 3) or a tag/environment name (for example "prod"). The string "latest" resolves to the most recently created version (the largest version number), and "latest_published" resolves to the most recently published version. When a tag is provided, resolution uses that exact tag assignment (including its dynamic variables). If the tag exists but is currently unassigned, it resolves to latest. When a numeric version, latest, or latest_published is provided, resolution applies dynamic variables from the preferred tag for that resolved version (most recently assigned), if any.
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::RetellAI.AutoSDKHttpResponse<global::RetellAI.AgentResponse>> UpdateAgentAsResponseAsync(
            string agentId,

            global::RetellAI.AgentRequest request,
            global::RetellAI.AgentVersionReference? version = default,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            PrepareArguments(
                client: HttpClient);
            PrepareUpdateAgentArguments(
                httpClient: HttpClient,
                agentId: ref agentId,
                version: ref version,
                request: request);


            var __authorizations = global::RetellAI.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_UpdateAgentSecurityRequirements,
                operationName: "UpdateAgentAsync");

            using var __timeoutCancellationTokenSource = global::RetellAI.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::RetellAI.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::RetellAI.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: true);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::RetellAI.PathBuilder(
                                path: $"/update-agent/{agentId}",
                                baseUri: HttpClient.BaseAddress);
                            __pathBuilder
                                .AddOptionalParameter("version", version?.ToString())
                                ;
                            var __path = __pathBuilder.ToString();
                __path = global::RetellAI.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: new global::System.Net.Http.HttpMethod("PATCH"),
                    requestUri: new global::System.Uri(__path, global::System.UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
                __httpRequest.Version = global::System.Net.HttpVersion.Version11;
                __httpRequest.VersionPolicy = global::System.Net.Http.HttpVersionPolicy.RequestVersionOrHigher;
#endif

            foreach (var __authorization in __authorizations)
            {
                if (__authorization.Type == "Http" ||
                    __authorization.Type == "OAuth2" ||
                    __authorization.Type == "OpenIdConnect")
                {
                    __httpRequest.Headers.Authorization = new global::System.Net.Http.Headers.AuthenticationHeaderValue(
                        scheme: __authorization.Name,
                        parameter: __authorization.Value);
                }
                else if (__authorization.Type == "ApiKey" &&
                         __authorization.Location == "Header")
                {
                    __httpRequest.Headers.Add(__authorization.Name, __authorization.Value);
                }
            }
                            var __httpRequestContentBody = request.ToJson(JsonSerializerContext);
                            var __httpRequestContent = new global::System.Net.Http.StringContent(
                                content: __httpRequestContentBody,
                                encoding: global::System.Text.Encoding.UTF8,
                                mediaType: "application/json");
                            __httpRequest.Content = __httpRequestContent;
                global::RetellAI.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareUpdateAgentRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    agentId: agentId,
                    version: version,
                    request: request);

                return __httpRequest;
            }

            global::System.Net.Http.HttpRequestMessage? __httpRequest = null;
            global::System.Net.Http.HttpResponseMessage? __response = null;
            var __attemptNumber = 0;
            try
            {
                for (var __attempt = 1; __attempt <= __maxAttempts; __attempt++)
                {
                    __attemptNumber = __attempt;
                    __httpRequest = __CreateHttpRequest();
                    await global::RetellAI.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::RetellAI.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "UpdateAgent",
                                methodName: "UpdateAgentAsync",
                                pathTemplate: "$\"/update-agent/{agentId}\"",
                                httpMethod: "PATCH",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                    try
                    {
                        __response = await HttpClient.SendAsync(
                request: __httpRequest,
                completionOption: global::RetellAI.AutoSDKRequestOptionsSupport.GetCompletionOption(clientOptions: Options, requestOptions: requestOptions, fallbackValue: global::System.Net.Http.HttpCompletionOption.ResponseContentRead),
                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                    }
                    catch (global::System.Net.Http.HttpRequestException __exception)
                    {
                        var __retryDelay = global::RetellAI.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::RetellAI.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::RetellAI.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "UpdateAgent",
                                methodName: "UpdateAgentAsync",
                                pathTemplate: "$\"/update-agent/{agentId}\"",
                                httpMethod: "PATCH",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: __exception,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: __willRetry,
                                retryDelay: __willRetry ? __retryDelay : (global::System.TimeSpan?)null,
                                retryReason: "exception",
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        if (!__willRetry)
                        {
                            throw;
                        }

                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::RetellAI.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    if (__response != null &&
                        (requestOptions?.OnResponseHeadersAsync is not null ||
                         Options.OnResponseHeadersAsync is not null))
                    {
                        try
                        {
                            await global::RetellAI.AutoSDKRequestOptionsSupport.OnResponseHeadersAsync(
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                response: __response,
                                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        }
                        catch
                        {
                            __response.Dispose();
                            __response = null;
                            throw;
                        }
                    }

                    if (__response != null &&
                        __attempt < __maxAttempts &&
                        global::RetellAI.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::RetellAI.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::RetellAI.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::RetellAI.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "UpdateAgent",
                                methodName: "UpdateAgentAsync",
                                pathTemplate: "$\"/update-agent/{agentId}\"",
                                httpMethod: "PATCH",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: true,
                                retryDelay: __retryDelay,
                                retryReason: "status:" + ((int)__response.StatusCode).ToString(global::System.Globalization.CultureInfo.InvariantCulture),
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        __response.Dispose();
                        __response = null;
                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::RetellAI.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    break;
                }

                if (__response == null)
                {
                    throw new global::System.InvalidOperationException("No response received.");
                }

                using (__response)
                {

                ProcessResponse(
                    client: HttpClient,
                    response: __response);
                ProcessUpdateAgentResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::RetellAI.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::RetellAI.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "UpdateAgent",
                                methodName: "UpdateAgentAsync",
                                pathTemplate: "$\"/update-agent/{agentId}\"",
                                httpMethod: "PATCH",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                else
                {
                    await global::RetellAI.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::RetellAI.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "UpdateAgent",
                                methodName: "UpdateAgentAsync",
                                pathTemplate: "$\"/update-agent/{agentId}\"",
                                httpMethod: "PATCH",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                            // Bad Request
                            if ((int)__response.StatusCode == 400)
                            {
                                string? __content_400 = null;
                                global::System.Exception? __exception_400 = null;
                                global::RetellAI.UpdateAgentResponse? __value_400 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_400 = __content_400 is not { Length: > 0 } ? null : global::RetellAI.UpdateAgentResponse.FromJson(__content_400, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_400 = __content_400 is not { Length: > 0 } ? null : global::RetellAI.UpdateAgentResponse.FromJson(__content_400, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_400 = __ex;
                                }


                                throw global::RetellAI.ApiException<global::RetellAI.UpdateAgentResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_400 is { Length: > 0 } ? __content_400 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_400,
                                    responseBody: __content_400,
                                    responseObject: __value_400,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Unauthorized
                            if ((int)__response.StatusCode == 401)
                            {
                                string? __content_401 = null;
                                global::System.Exception? __exception_401 = null;
                                global::RetellAI.UpdateAgentResponse? __value_401 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_401 = __content_401 is not { Length: > 0 } ? null : global::RetellAI.UpdateAgentResponse.FromJson(__content_401, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_401 = __content_401 is not { Length: > 0 } ? null : global::RetellAI.UpdateAgentResponse.FromJson(__content_401, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_401 = __ex;
                                }


                                throw global::RetellAI.ApiException<global::RetellAI.UpdateAgentResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_401 is { Length: > 0 } ? __content_401 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_401,
                                    responseBody: __content_401,
                                    responseObject: __value_401,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Precondition Failed
                            if ((int)__response.StatusCode == 412)
                            {
                                string? __content_412 = null;
                                global::System.Exception? __exception_412 = null;
                                global::RetellAI.UpdateAgentResponse? __value_412 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_412 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_412 = __content_412 is not { Length: > 0 } ? null : global::RetellAI.UpdateAgentResponse.FromJson(__content_412, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_412 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_412 = __content_412 is not { Length: > 0 } ? null : global::RetellAI.UpdateAgentResponse.FromJson(__content_412, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_412 = __ex;
                                }


                                throw global::RetellAI.ApiException<global::RetellAI.UpdateAgentResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_412 is { Length: > 0 } ? __content_412 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_412,
                                    responseBody: __content_412,
                                    responseObject: __value_412,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Unprocessable Content
                            if ((int)__response.StatusCode == 422)
                            {
                                string? __content_422 = null;
                                global::System.Exception? __exception_422 = null;
                                global::RetellAI.UpdateAgentResponse? __value_422 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::RetellAI.UpdateAgentResponse.FromJson(__content_422, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::RetellAI.UpdateAgentResponse.FromJson(__content_422, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_422 = __ex;
                                }


                                throw global::RetellAI.ApiException<global::RetellAI.UpdateAgentResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_422 is { Length: > 0 } ? __content_422 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_422,
                                    responseBody: __content_422,
                                    responseObject: __value_422,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Internal Server Error
                            if ((int)__response.StatusCode == 500)
                            {
                                string? __content_500 = null;
                                global::System.Exception? __exception_500 = null;
                                global::RetellAI.UpdateAgentResponse? __value_500 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_500 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_500 = __content_500 is not { Length: > 0 } ? null : global::RetellAI.UpdateAgentResponse.FromJson(__content_500, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_500 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_500 = __content_500 is not { Length: > 0 } ? null : global::RetellAI.UpdateAgentResponse.FromJson(__content_500, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_500 = __ex;
                                }


                                throw global::RetellAI.ApiException<global::RetellAI.UpdateAgentResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_500 is { Length: > 0 } ? __content_500 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_500,
                                    responseBody: __content_500,
                                    responseObject: __value_500,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }

                            if (__effectiveReadResponseAsString)
                            {
                                var __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                ProcessResponseContent(
                                    client: HttpClient,
                                    response: __response,
                                    content: ref __content);
                                ProcessUpdateAgentResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::RetellAI.AgentResponse.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::RetellAI.AutoSDKHttpResponse<global::RetellAI.AgentResponse>(
                                        statusCode: __response.StatusCode,
                                        headers: global::RetellAI.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    throw global::RetellAI.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }
                            else
                            {
                                try
                                {
                                    __response.EnsureSuccessStatusCode();
                                    using var __content = await __response.Content.ReadAsStreamAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);

                                    var __value = await global::RetellAI.AgentResponse.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::RetellAI.AutoSDKHttpResponse<global::RetellAI.AgentResponse>(
                                        statusCode: __response.StatusCode,
                                        headers: global::RetellAI.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    string? __content = null;
                                    try
                                    {
                                        __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                            __effectiveCancellationToken
                #endif
                                        ).ConfigureAwait(false);
                                    }
                                    catch (global::System.Exception)
                                    {
                                    }

                                    throw global::RetellAI.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }

                }
            }
            finally
            {
                __httpRequest?.Dispose();
            }
        }
        /// <summary>
        /// Update a voice agent's own settings, such as voice, language and webhook; for chat agents use update-chat-agent. The prompt and the tools used during the conversation live on its response engine; change them with update-retell-llm or update-conversation-flow. Without `version` it edits the latest version. A published version cannot be edited, so create a new draft with create-agent-version first. New calls run the latest version unless the call or its number names an agent version, so they pick up the change; calls in progress keep the old settings.
        /// </summary>
        /// <param name="agentId">
        /// Example: 16b980523634a6dc504898cda492e939
        /// </param>
        /// <param name="version">
        /// Agent version reference. Supports a numeric version (for example 3) or a tag/environment name (for example "prod"). The string "latest" resolves to the most recently created version (the largest version number), and "latest_published" resolves to the most recently published version. When a tag is provided, resolution uses that exact tag assignment (including its dynamic variables). If the tag exists but is currently unassigned, it resolves to latest. When a numeric version, latest, or latest_published is provided, resolution applies dynamic variables from the preferred tag for that resolved version (most recently assigned), if any.
        /// </param>
        /// <param name="responseEngine"></param>
        /// <param name="agentName">
        /// The name of the agent. Only used for your own reference.<br/>
        /// Example: Jarvis
        /// </param>
        /// <param name="versionDescription">
        /// Optional description of the agent version. Used for your own reference and documentation.<br/>
        /// Example: Customer support agent for handling product inquiries
        /// </param>
        /// <param name="versionTitle">
        /// Optional title of the agent version. Used for your own reference.<br/>
        /// Example: Production hotfix
        /// </param>
        /// <param name="voiceId">
        /// Unique voice id used for the agent. Use a `voice_id` from list-voices, or one returned by clone-voice or add-community-voice.<br/>
        /// Example: retell-Cimo
        /// </param>
        /// <param name="voiceModel">
        /// Select the voice model used for the selected voice. Each provider has a set of available voice models. Set to null to remove voice model selection, and default ones will apply. Check out dashboard for more details of each voice model.
        /// </param>
        /// <param name="fallbackVoiceIds">
        /// When TTS provider for the selected voice is experiencing outages, we would use fallback voices listed here for the agent. Voice id and the fallback voice ids must be from different TTS providers. The system would go through the list in order, if the first one in the list is also having outage, it would use the next one. Set to null to remove voice fallback for the agent.<br/>
        /// Example: [cartesia-Cimo, minimax-Cimo]
        /// </param>
        /// <param name="voiceTemperature">
        /// Controls how stable the voice is. Value ranging from [0,2]. Lower value means more stable, and higher value means more variant speech generation. Check the dashboard to see what provider supports this feature. If unset, default value 1 will apply.<br/>
        /// Example: 1
        /// </param>
        /// <param name="voiceSpeed">
        /// Controls speed of voice. Value ranging from [0.5,2]. Lower value means slower speech, while higher value means faster speech rate. If unset, default value 1 will apply.<br/>
        /// Example: 1
        /// </param>
        /// <param name="enableDynamicVoiceSpeed">
        /// If set to true, will enable dynamic voice speed adjustment based on the user's speech rate and conversation context. If unset, default value false will apply.<br/>
        /// Example: true
        /// </param>
        /// <param name="enableDynamicResponsiveness">
        /// If set to true, the agent will dynamically adjust how quickly it responds based on the user's speech rate and past turn-taking behavior in the call. If unset, default value false will apply.<br/>
        /// Example: true
        /// </param>
        /// <param name="volume">
        /// If set, will control the volume of the agent. Value ranging from [0,2]. Lower value means quieter agent speech, while higher value means louder agent speech. If unset, default value 1 will apply.<br/>
        /// Example: 1
        /// </param>
        /// <param name="enableExpressiveMode">
        /// Master toggle for expressive mode. When true, the agent may add expressive voice tags to the audio it generates. Only applicable for platform voices. If unset, defaults to false.<br/>
        /// Example: true
        /// </param>
        /// <param name="expressiveEmotionTags">
        /// The expressive voice tags Retell pre-teaches the model to use when enable_expressive_mode is true. Custom tags defined in the system prompt are still allowed. If empty, the agent follows general expressive guidance without a fixed tag set.<br/>
        /// Example: [empathetic, excited, sigh, clear throat, emphasis]
        /// </param>
        /// <param name="expressiveModePrompt">
        /// Custom expressive voice guidance to use instead of the default Retell expressive prompt when enable_expressive_mode is true. If omitted or blank, the default expressive prompt will be used.<br/>
        /// Example: Use [sigh] for thoughtful pauses and [excited] for good news.
        /// </param>
        /// <param name="responsiveness">
        /// Controls how responsive is the agent. Value ranging from [0,1]. Lower value means less responsive agent (wait more, respond slower), while higher value means faster exchanges (respond when it can). If unset, default value 1 will apply.<br/>
        /// Example: 1
        /// </param>
        /// <param name="interruptionSensitivity">
        /// Controls how sensitive the agent is to user interruptions. Value ranging from [0,1]. Lower value means it will take longer / more words for user to interrupt agent, while higher value means it's easier for user to interrupt agent. If unset, default value 1 will apply. When this is set to 0, agent would never be interrupted.<br/>
        /// Example: 1
        /// </param>
        /// <param name="enableBackchannel">
        /// Controls whether the agent would backchannel (agent interjects the speaker with phrases like "yeah", "uh-huh" to signify interest and engagement). Backchannel when enabled tends to show up more in longer user utterances. If not set, agent will not backchannel.<br/>
        /// Example: true
        /// </param>
        /// <param name="backchannelFrequency">
        /// Only applicable when enable_backchannel is true. Controls how often the agent would backchannel when a backchannel is possible. Value ranging from [0,1]. Lower value means less frequent backchannel, while higher value means more frequent backchannel. If unset, default value 0.8 will apply.<br/>
        /// Example: 0.9
        /// </param>
        /// <param name="backchannelWords">
        /// Only applicable when enable_backchannel is true. A list of words that the agent would use as backchannel. If not set, default backchannel words will apply. Check out [backchannel default words](/agent/interaction-configuration#backchannel) for more details. Note that certain voices do not work too well with certain words, so it's recommended to experiment before adding any words.<br/>
        /// Example: [yeah, uh-huh]
        /// </param>
        /// <param name="reminderTriggerMs">
        /// If set (in milliseconds), will trigger a reminder to the agent to speak if the user has been silent for the specified duration after some agent speech. Must be a positive number. If unset, default value of 10000 ms (10 s) will apply.<br/>
        /// Example: 10000
        /// </param>
        /// <param name="reminderMaxCount">
        /// If set, controls how many times agent would remind user when user is unresponsive. Must be a non negative integer. If unset, default value of 1 will apply (remind once). Set to 0 to disable agent from reminding.<br/>
        /// Example: 2
        /// </param>
        /// <param name="ambientSound">
        /// If set, will add ambient environment sound to the call to make experience more realistic. Currently supports the following options:<br/>
        /// - `coffee-shop`: Coffee shop ambience with people chatting in background. [Listen to Ambience](https://retell-utils-public.s3.us-west-2.amazonaws.com/coffee-shop.wav)<br/>
        /// - `convention-hall`: Convention hall ambience, with some echo and people chatting in background. [Listen to Ambience](https://retell-utils-public.s3.us-west-2.amazonaws.com/convention-hall.wav)<br/>
        /// - `summer-outdoor`: Summer outdoor ambience with cicada chirping. [Listen to Ambience](https://retell-utils-public.s3.us-west-2.amazonaws.com/summer-outdoor.wav)<br/>
        /// - `mountain-outdoor`: Mountain outdoor ambience with birds singing. [Listen to Ambience](https://retell-utils-public.s3.us-west-2.amazonaws.com/mountain-outdoor.wav)<br/>
        /// - `static-noise`: Constant static noise. [Listen to Ambience](https://retell-utils-public.s3.us-west-2.amazonaws.com/static-noise.wav)<br/>
        /// - `call-center`: Call center work noise. [Listen to Ambience](https://retell-utils-public.s3.us-west-2.amazonaws.com/call-center.wav)<br/>
        /// - `custom`: Uploaded audio selected by `custom_ambient_sound_asset_id`, looped for the call.<br/>
        /// Set to `null` to remove ambient sound from this agent.
        /// </param>
        /// <param name="customAmbientSoundAssetId">
        /// Asset ID of the uploaded background audio. Required when `ambient_sound` is `custom`. Must reference an audio asset owned by the organization, uploaded through create-asset. Omitted fields preserve the existing selection. Switching to a preset or setting `ambient_sound` to null clears this reference.<br/>
        /// Example: asset_abc123def456
        /// </param>
        /// <param name="ambientSoundVolume">
        /// If set, will control the volume of the ambient sound. Value ranging from [0,2]. Lower value means quieter ambient sound, while higher value means louder ambient sound. If unset, default value 1 will apply.<br/>
        /// Example: 1
        /// </param>
        /// <param name="language">
        /// Specifies what language(s) the agent will operate in. Accepts either a single locale (e.g. `en-US`) or an array of locales for multilingual agents (e.g. `["en-US","es-ES"]`). If unset, defaults to `en-US`.
        /// </param>
        /// <param name="webhookUrl">
        /// The webhook for agent to listen to call events. See what events it would get at [webhook doc](/features/webhook). If set, will binds webhook events for this agent to the specified url, and will ignore the account level webhook for this agent. Set to `null` to remove webhook url from this agent.<br/>
        /// Example: https://webhook-url-here
        /// </param>
        /// <param name="webhookEvents">
        /// Which webhook events this agent should receive. If not set, defaults to call_started, call_ended, call_analyzed.
        /// </param>
        /// <param name="webhookTimeoutMs">
        /// The timeout for the webhook in milliseconds. If not set, default value of 10000 will apply.<br/>
        /// Example: 10000
        /// </param>
        /// <param name="boostedKeywords">
        /// Provide a customized list of keywords to bias the transcriber model, so that these words are more likely to get transcribed. Commonly used for names, brands, street, etc. Entries may reference dynamic variables with `{{variable}}` syntax.<br/>
        /// Example: [retell, kroger]
        /// </param>
        /// <param name="contactMemoryConfig">
        /// Contact memory settings for phone calls and SMS chats. Creating an agent defaults enable_update to false and enable_read to true. Updates only change the supplied flags; omitted flags stay unchanged and an empty object has no effect. Set a flag to false to disable it. The configuration cannot be cleared. Existing agents without this configuration have both disabled.
        /// </param>
        /// <param name="dataStorageSetting">
        /// Granular setting to manage how Retell stores sensitive data (transcripts, recordings, logs, etc.).<br/>
        /// This replaces the deprecated `opt_out_sensitive_data_storage` field.<br/>
        /// - `everything`: Store all data including transcripts, recordings, and logs.<br/>
        /// - `everything_except_pii`: Store data without PII when PII is detected.<br/>
        /// - `basic_attributes_only`: Store only basic attributes; no transcripts/recordings/logs.<br/>
        /// If not set, default value of "everything" will apply.<br/>
        /// Example: everything
        /// </param>
        /// <param name="dataStorageRetentionDays">
        /// Number of days to retain call/chat data before automatic deletion. Must be between 1 and 730 days. If not set, data is retained forever (no automatic deletion).<br/>
        /// Example: 30
        /// </param>
        /// <param name="optInSignedUrl">
        /// Whether this agent opts in for signed URLs for public logs and recordings. When enabled, the generated URLs will include security signatures that restrict access and automatically expire after 24 hours.<br/>
        /// Example: true
        /// </param>
        /// <param name="signedUrlExpirationMs">
        /// The expiration time for the signed url in milliseconds. Only applicable when opt_in_signed_url is true. If not set, default value of 86400000 (24 hours) will apply.<br/>
        /// Example: 86400000
        /// </param>
        /// <param name="pronunciationDictionary">
        /// A list of words / phrases and their pronunciation to be used to guide the audio synthesize for consistent pronunciation. Check the dashboard to see what provider supports this feature. Set to null to remove pronunciation dictionary from this agent.
        /// </param>
        /// <param name="enableDncDetection">
        /// If set to true, the agent recognizes requests to stop calling or contacting the user, confirms once, and on a clear yes ends the call with disconnection reason user_requested_dnc and sets do_not_call to true on the contact for the user's phone number. If unset, default value false will apply.<br/>
        /// Example: false
        /// </param>
        /// <param name="endCallAfterSilenceMs">
        /// If users stay silent for a period after agent speech, end the call. The minimum value allowed is 10,000 ms (10 s). By default, this is set to 600000 (10 min).<br/>
        /// Example: 600000
        /// </param>
        /// <param name="maxCallDurationMs">
        /// Maximum allowed length for the call, will force end the call if reached. The minimum value allowed is 60,000 ms (1 min), and maximum value allowed is 7,200,000 (2 hours). By default, this is set to 3,600,000 (1 hour).<br/>
        /// Example: 3600000
        /// </param>
        /// <param name="voicemailOption">
        /// If this option is set, the call will try to detect voicemail in the first 3 minutes of the call. Actions defined (hangup, or leave a message) will be applied when the voicemail is detected. Set this to null to disable voicemail detection.<br/>
        /// Example: {"action":{"type":"static_text","text":"Please give us a callback tomorrow at 10am."}}
        /// </param>
        /// <param name="ivrOption">
        /// If this option is set, the call will try to detect IVR in the first 3 minutes of the call. Actions defined will be applied when the IVR is detected. Set this to null to disable IVR detection.<br/>
        /// Example: {"action":{"type":"hangup"}}
        /// </param>
        /// <param name="callScreeningOption">
        /// If this option is set, the agent prompt will include call screen handling instructions for identity and call purpose questions. Set this to null to disable call screen prompt instructions.
        /// </param>
        /// <param name="postCallAnalysisData">
        /// Post call analysis data to extract from the call. This data will augment the pre-defined variables extracted in the call analysis. This will be available after the call ends.
        /// </param>
        /// <param name="postCallAnalysisModel">
        /// Available LLM models for agents.
        /// </param>
        /// <param name="beginMessageDelayMs">
        /// If set, will delay the first message by the specified amount of milliseconds, so that it gives user more time to prepare to take the call. Valid range is [0, 5000]. If not set or set to 0, agent will speak immediately. Only applicable when agent speaks first.<br/>
        /// Example: 1000
        /// </param>
        /// <param name="ringDurationMs">
        /// If set, the phone ringing will last for the specified amount of milliseconds. This applies for both outbound call ringtime, and call transfer ringtime. Default to 30000 (30 s). Valid range is [5000, 300000].<br/>
        /// Example: 30000
        /// </param>
        /// <param name="sttMode">
        /// If set, determines whether speech to text should focus on latency or accuracy. Default to fast mode. When set to custom, custom_stt_config must be provided.<br/>
        /// Example: fast
        /// </param>
        /// <param name="customSttConfig">
        /// Custom STT configuration. Only used when stt_mode is set to custom.
        /// </param>
        /// <param name="vocabSpecialization">
        /// If set, determines the vocabulary set to use for transcription. This setting only applies for English agents, for non English agent, this setting is a no-op. Default to general.<br/>
        /// Example: general
        /// </param>
        /// <param name="allowUserDtmf">
        /// If set to true, DTMF input will be accepted and processed. If false, any DTMF input will be ignored. Default to true.<br/>
        /// Example: true
        /// </param>
        /// <param name="allowDtmfInterruption">
        /// If set to true, DTMF input will interrupt the agent even when interruption_sensitivity is 0. Can be overridden per conversation or subagent node. Default to false.<br/>
        /// Example: false
        /// </param>
        /// <param name="userDtmfOptions"></param>
        /// <param name="denoisingMode">
        /// If set, determines what denoising mode to use. Use "no-denoise" to bypass all audio denoising. Default to noise-cancellation.<br/>
        /// Example: noise-cancellation
        /// </param>
        /// <param name="denoisingEnhancementLevel">
        /// Controls the enhancement level for background voice cancellation. Set to 0 to bypass background voice cancellation without BVC charges. Value ranging from [0,1]. Only applicable when denoising_mode is noise-and-background-speech-cancellation. Defaults to 0.8 if no value is configured. Set to null to clear the configured value. Omitting this field preserves the existing value.<br/>
        /// Example: 0.8
        /// </param>
        /// <param name="piiConfig"></param>
        /// <param name="guardrailConfig"></param>
        /// <param name="handbookConfig">
        /// Independently selectable handbook prompts for voice agents. An empty object enables the Retell-provided prompt. Set custom_prompt to use custom instructions, or omit a handbook to disable it.
        /// </param>
        /// <param name="enableColloquialModel">
        /// Whether to rewrite generated responses with the separately billed colloquial model. This setting is independent of handbook selection and is not supported for speech-to-speech response engines. Defaults to false.
        /// </param>
        /// <param name="timezone">
        /// IANA timezone for the agent (e.g. America/New_York). Defaults to America/Los_Angeles if not set.<br/>
        /// Example: America/New_York
        /// </param>
        /// <param name="preSessionTools">
        /// Integration (Agent Functions) tools run as a dependency graph during session setup, before the agent's first message. Outputs are injected as dynamic variables. On calls the graph gets one minute unless an outbound caller will be dialed after setup, in which case it gets five minutes. Past that session initialization continues and any remaining tools finish in the background, so their outputs no longer reach the agent's prompt. Set to null to clear.
        /// </param>
        /// <param name="postSessionTools">
        /// Integration (Agent Functions) tools run as a dependency graph during teardown, after post-call analysis. Each tool can be gated by a condition. On calls the graph is stopped after five minutes so teardown can finish. Set to null to clear.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        public async global::System.Threading.Tasks.Task<global::RetellAI.AgentResponse> UpdateAgentAsync(
            string agentId,
            global::RetellAI.AgentVersionReference? version = default,
            global::RetellAI.ResponseEngine? responseEngine = default,
            string? agentName = default,
            string? versionDescription = default,
            string? versionTitle = default,
            string? voiceId = default,
            global::RetellAI.AgentRequestVoiceModel? voiceModel = default,
            global::System.Collections.Generic.IList<string>? fallbackVoiceIds = default,
            double? voiceTemperature = default,
            double? voiceSpeed = default,
            bool? enableDynamicVoiceSpeed = default,
            bool? enableDynamicResponsiveness = default,
            double? volume = default,
            bool? enableExpressiveMode = default,
            global::System.Collections.Generic.IList<global::RetellAI.AgentRequestExpressiveEmotionTag>? expressiveEmotionTags = default,
            string? expressiveModePrompt = default,
            double? responsiveness = default,
            double? interruptionSensitivity = default,
            bool? enableBackchannel = default,
            double? backchannelFrequency = default,
            global::System.Collections.Generic.IList<string>? backchannelWords = default,
            double? reminderTriggerMs = default,
            int? reminderMaxCount = default,
            global::RetellAI.AgentRequestAmbientSound? ambientSound = default,
            string? customAmbientSoundAssetId = default,
            double? ambientSoundVolume = default,
            global::RetellAI.OneOf<global::RetellAI.Language?, global::System.Collections.Generic.IList<global::RetellAI.Language>>? language = default,
            string? webhookUrl = default,
            global::System.Collections.Generic.IList<global::RetellAI.AgentRequestWebhookEvent>? webhookEvents = default,
            int? webhookTimeoutMs = default,
            global::System.Collections.Generic.IList<string>? boostedKeywords = default,
            global::RetellAI.ContactMemoryConfig? contactMemoryConfig = default,
            global::RetellAI.AgentRequestDataStorageSetting? dataStorageSetting = default,
            int? dataStorageRetentionDays = default,
            bool? optInSignedUrl = default,
            int? signedUrlExpirationMs = default,
            global::System.Collections.Generic.IList<global::RetellAI.AgentRequestPronunciationDictionaryItem>? pronunciationDictionary = default,
            bool? enableDncDetection = default,
            int? endCallAfterSilenceMs = default,
            int? maxCallDurationMs = default,
            global::RetellAI.AgentRequestVoicemailOption? voicemailOption = default,
            global::RetellAI.AgentRequestIvrOption? ivrOption = default,
            global::RetellAI.CallScreeningOption? callScreeningOption = default,
            global::System.Collections.Generic.IList<global::RetellAI.PostCallAnalysisData>? postCallAnalysisData = default,
            global::RetellAI.NullableLLMModel? postCallAnalysisModel = default,
            int? beginMessageDelayMs = default,
            int? ringDurationMs = default,
            global::RetellAI.AgentRequestSttMode? sttMode = default,
            global::RetellAI.AgentRequestCustomSttConfig? customSttConfig = default,
            global::RetellAI.AgentRequestVocabSpecialization? vocabSpecialization = default,
            bool? allowUserDtmf = default,
            bool? allowDtmfInterruption = default,
            global::RetellAI.AgentRequestUserDtmfOptions? userDtmfOptions = default,
            global::RetellAI.AgentRequestDenoisingMode? denoisingMode = default,
            double? denoisingEnhancementLevel = default,
            global::RetellAI.PIIConfig? piiConfig = default,
            global::RetellAI.GuardrailConfig? guardrailConfig = default,
            global::RetellAI.VoiceHandbookConfig? handbookConfig = default,
            bool? enableColloquialModel = default,
            string? timezone = default,
            global::System.Collections.Generic.IList<global::RetellAI.PreSessionTool>? preSessionTools = default,
            global::System.Collections.Generic.IList<global::RetellAI.PostSessionTool>? postSessionTools = default,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __request = new global::RetellAI.AgentRequest
            {
                ResponseEngine = responseEngine,
                AgentName = agentName,
                VersionDescription = versionDescription,
                VersionTitle = versionTitle,
                VoiceId = voiceId,
                VoiceModel = voiceModel,
                FallbackVoiceIds = fallbackVoiceIds,
                VoiceTemperature = voiceTemperature,
                VoiceSpeed = voiceSpeed,
                EnableDynamicVoiceSpeed = enableDynamicVoiceSpeed,
                EnableDynamicResponsiveness = enableDynamicResponsiveness,
                Volume = volume,
                EnableExpressiveMode = enableExpressiveMode,
                ExpressiveEmotionTags = expressiveEmotionTags,
                ExpressiveModePrompt = expressiveModePrompt,
                Responsiveness = responsiveness,
                InterruptionSensitivity = interruptionSensitivity,
                EnableBackchannel = enableBackchannel,
                BackchannelFrequency = backchannelFrequency,
                BackchannelWords = backchannelWords,
                ReminderTriggerMs = reminderTriggerMs,
                ReminderMaxCount = reminderMaxCount,
                AmbientSound = ambientSound,
                CustomAmbientSoundAssetId = customAmbientSoundAssetId,
                AmbientSoundVolume = ambientSoundVolume,
                Language = language,
                WebhookUrl = webhookUrl,
                WebhookEvents = webhookEvents,
                WebhookTimeoutMs = webhookTimeoutMs,
                BoostedKeywords = boostedKeywords,
                ContactMemoryConfig = contactMemoryConfig,
                DataStorageSetting = dataStorageSetting,
                DataStorageRetentionDays = dataStorageRetentionDays,
                OptInSignedUrl = optInSignedUrl,
                SignedUrlExpirationMs = signedUrlExpirationMs,
                PronunciationDictionary = pronunciationDictionary,
                EnableDncDetection = enableDncDetection,
                EndCallAfterSilenceMs = endCallAfterSilenceMs,
                MaxCallDurationMs = maxCallDurationMs,
                VoicemailOption = voicemailOption,
                IvrOption = ivrOption,
                CallScreeningOption = callScreeningOption,
                PostCallAnalysisData = postCallAnalysisData,
                PostCallAnalysisModel = postCallAnalysisModel,
                BeginMessageDelayMs = beginMessageDelayMs,
                RingDurationMs = ringDurationMs,
                SttMode = sttMode,
                CustomSttConfig = customSttConfig,
                VocabSpecialization = vocabSpecialization,
                AllowUserDtmf = allowUserDtmf,
                AllowDtmfInterruption = allowDtmfInterruption,
                UserDtmfOptions = userDtmfOptions,
                DenoisingMode = denoisingMode,
                DenoisingEnhancementLevel = denoisingEnhancementLevel,
                PiiConfig = piiConfig,
                GuardrailConfig = guardrailConfig,
                HandbookConfig = handbookConfig,
                EnableColloquialModel = enableColloquialModel,
                Timezone = timezone,
                PreSessionTools = preSessionTools,
                PostSessionTools = postSessionTools,
            };

            return await UpdateAgentAsync(
                agentId: agentId,
                version: version,
                request: __request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken).ConfigureAwait(false);
        }
    }
}