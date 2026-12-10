#nullable enable

namespace RetellAI
{
    public partial interface IRetellAiClient
    {
        /// <summary>
        /// Build the `parameters` of an App tool, one round per call, after picking a tool from list-app-templates and an App of its provider from list-apps or create-app. Start with `parameters` empty. Fill each `input_schema` a response returns by giving every required property, and any optional one you want, either `const` (a fixed value or a {{variable}}) or a `description` the agent's LLM uses to infer the value; keep its `required` list and append it to `parameters`. Call again until a response has `complete` true; that response may also include a `response_schema` of the tool's output. Then save the tool with `type` integration_app, a `name`, `app_id`, `provider`, `app_tool_template_name` and these `parameters`, in `general_tools` (update-retell-llm), in a conversation flow's `tools` with a `tool_id` (update-conversation-flow), or in `pre_session_tools` / `post_session_tools` (update-agent or update-chat-agent). Saving replays these rounds and rejects parameters that do not match. Input-schema property descriptions provide the default text for LLM inference, and each property's default_input_mode ("const" or "description") is the input mode to preselect for it. A property may also carry extra_info ({ text?, link? }), guidance on how to fill it, e.g. a docs link on how to find an id. enum_labels maps enum values to display labels; forbid_literal_const allows only description or a {{variable}}.
        /// </summary>
        /// <param name="appId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.GetAppToolSchemaResponse> GetAppToolSchemaAsync(
            string appId,

            global::RetellAI.GetAppToolSchemaRequest request,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Build the `parameters` of an App tool, one round per call, after picking a tool from list-app-templates and an App of its provider from list-apps or create-app. Start with `parameters` empty. Fill each `input_schema` a response returns by giving every required property, and any optional one you want, either `const` (a fixed value or a {{variable}}) or a `description` the agent's LLM uses to infer the value; keep its `required` list and append it to `parameters`. Call again until a response has `complete` true; that response may also include a `response_schema` of the tool's output. Then save the tool with `type` integration_app, a `name`, `app_id`, `provider`, `app_tool_template_name` and these `parameters`, in `general_tools` (update-retell-llm), in a conversation flow's `tools` with a `tool_id` (update-conversation-flow), or in `pre_session_tools` / `post_session_tools` (update-agent or update-chat-agent). Saving replays these rounds and rejects parameters that do not match. Input-schema property descriptions provide the default text for LLM inference, and each property's default_input_mode ("const" or "description") is the input mode to preselect for it. A property may also carry extra_info ({ text?, link? }), guidance on how to fill it, e.g. a docs link on how to find an id. enum_labels maps enum values to display labels; forbid_literal_const allows only description or a {{variable}}.
        /// </summary>
        /// <param name="appId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.AutoSDKHttpResponse<global::RetellAI.GetAppToolSchemaResponse>> GetAppToolSchemaAsResponseAsync(
            string appId,

            global::RetellAI.GetAppToolSchemaRequest request,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Build the `parameters` of an App tool, one round per call, after picking a tool from list-app-templates and an App of its provider from list-apps or create-app. Start with `parameters` empty. Fill each `input_schema` a response returns by giving every required property, and any optional one you want, either `const` (a fixed value or a {{variable}}) or a `description` the agent's LLM uses to infer the value; keep its `required` list and append it to `parameters`. Call again until a response has `complete` true; that response may also include a `response_schema` of the tool's output. Then save the tool with `type` integration_app, a `name`, `app_id`, `provider`, `app_tool_template_name` and these `parameters`, in `general_tools` (update-retell-llm), in a conversation flow's `tools` with a `tool_id` (update-conversation-flow), or in `pre_session_tools` / `post_session_tools` (update-agent or update-chat-agent). Saving replays these rounds and rejects parameters that do not match. Input-schema property descriptions provide the default text for LLM inference, and each property's default_input_mode ("const" or "description") is the input mode to preselect for it. A property may also carry extra_info ({ text?, link? }), guidance on how to fill it, e.g. a docs link on how to find an id. enum_labels maps enum values to display labels; forbid_literal_const allows only description or a {{variable}}.
        /// </summary>
        /// <param name="appId"></param>
        /// <param name="appToolTemplateName">
        /// The app tool template name (the provider's catalog tool name).
        /// </param>
        /// <param name="parameters">
        /// The filled-in input schemas from earlier rounds, in order; empty on the first call.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.GetAppToolSchemaResponse> GetAppToolSchemaAsync(
            string appId,
            string appToolTemplateName,
            global::System.Collections.Generic.IList<global::RetellAI.ToolParameter>? parameters = default,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}