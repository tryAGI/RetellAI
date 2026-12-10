#nullable enable

namespace RetellAI
{
    public partial interface IRetellAiClient
    {
        /// <summary>
        /// Add a voice found with search-community-voice to your voice library, passing the same `voice_provider` and the result's `provider_voice_id` (plus `public_user_id` for ElevenLabs). Returns the `voice_id` to set on an agent.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.VoiceResponse> AddCommunityVoiceAsync(

            global::RetellAI.AddCommunityVoiceRequest request,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Add a voice found with search-community-voice to your voice library, passing the same `voice_provider` and the result's `provider_voice_id` (plus `public_user_id` for ElevenLabs). Returns the `voice_id` to set on an agent.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.AutoSDKHttpResponse<global::RetellAI.VoiceResponse>> AddCommunityVoiceAsResponseAsync(

            global::RetellAI.AddCommunityVoiceRequest request,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Add a voice found with search-community-voice to your voice library, passing the same `voice_provider` and the result's `provider_voice_id` (plus `public_user_id` for ElevenLabs). Returns the `voice_id` to set on an agent.
        /// </summary>
        /// <param name="voiceProvider">
        /// Voice provider to add the voice from.
        /// </param>
        /// <param name="providerVoiceId">
        /// Voice id assigned by the provider.
        /// </param>
        /// <param name="voiceName">
        /// A custom name for the voice.
        /// </param>
        /// <param name="publicUserId">
        /// Required for ElevenLabs only. User id of the voice owner.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.VoiceResponse> AddCommunityVoiceAsync(
            string providerVoiceId,
            string voiceName,
            global::RetellAI.AddCommunityVoiceRequestVoiceProvider? voiceProvider = default,
            string? publicUserId = default,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}