#nullable enable

namespace RetellAI
{
    public partial interface IRetellAiClient
    {
        /// <summary>
        /// Clone a voice from audio files
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.VoiceResponse> CloneVoiceAsync(

            global::RetellAI.CloneVoiceRequest request,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Clone a voice from audio files
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.AutoSDKHttpResponse<global::RetellAI.VoiceResponse>> CloneVoiceAsResponseAsync(

            global::RetellAI.CloneVoiceRequest request,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Clone a voice from audio files
        /// </summary>
        /// <param name="files">
        /// Audio files to use for voice cloning. Up to 25 files allowed. For Cartesia, MiniMax, OpenAI and xAI, only 1 file is supported. For Inworld, up to 3 files are supported.
        /// </param>
        /// <param name="consentRecording">
        /// Required for OpenAI. A recording of the same speaker reading, word for word, "I am the owner of this voice and I consent to OpenAI using this voice to create a synthetic voice model."
        /// </param>
        /// <param name="consentRecordingname">
        /// Required for OpenAI. A recording of the same speaker reading, word for word, "I am the owner of this voice and I consent to OpenAI using this voice to create a synthetic voice model."
        /// </param>
        /// <param name="voiceName">
        /// Name for the cloned voice
        /// </param>
        /// <param name="voiceProvider">
        /// Voice provider to use for cloning. `openai` and `xai` are available to Enterprise customers; other customers can contact support to enable them. An `openai` clone works only with GPT Live models, and an `xai` clone only with Grok speech-to-speech models.
        /// </param>
        /// <param name="gender">
        /// Gender of voice.
        /// </param>
        /// <param name="accent">
        /// Accent of voice.
        /// </param>
        /// <param name="age">
        /// Age of voice.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.VoiceResponse> CloneVoiceAsync(
            global::System.Collections.Generic.IList<byte[]> files,
            string voiceName,
            global::RetellAI.CloneVoiceRequestVoiceProvider voiceProvider,
            byte[]? consentRecording = default,
            string? consentRecordingname = default,
            global::RetellAI.CloneVoiceRequestGender? gender = default,
            global::RetellAI.CloneVoiceRequestAccent? accent = default,
            global::RetellAI.CloneVoiceRequestAge? age = default,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Clone a voice from audio files
        /// </summary>
        /// <param name="files">
        /// Audio files to use for voice cloning. Up to 25 files allowed. For Cartesia, MiniMax, OpenAI and xAI, only 1 file is supported. For Inworld, up to 3 files are supported.
        /// </param>
        /// <param name="filesFileNames">
        /// Optional file names to use for the multipart 'files' file parts.
        /// </param>
        /// <param name="consentRecording">
        /// Required for OpenAI. A recording of the same speaker reading, word for word, "I am the owner of this voice and I consent to OpenAI using this voice to create a synthetic voice model."
        /// </param>
        /// <param name="consentRecordingname">
        /// Required for OpenAI. A recording of the same speaker reading, word for word, "I am the owner of this voice and I consent to OpenAI using this voice to create a synthetic voice model."
        /// </param>
        /// <param name="voiceName">
        /// Name for the cloned voice
        /// </param>
        /// <param name="voiceProvider">
        /// Voice provider to use for cloning. `openai` and `xai` are available to Enterprise customers; other customers can contact support to enable them. An `openai` clone works only with GPT Live models, and an `xai` clone only with Grok speech-to-speech models.
        /// </param>
        /// <param name="gender">
        /// Gender of voice.
        /// </param>
        /// <param name="accent">
        /// Accent of voice.
        /// </param>
        /// <param name="age">
        /// Age of voice.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.VoiceResponse> CloneVoiceAsync(
            global::System.Collections.Generic.IReadOnlyList<global::System.IO.Stream> files,
            string voiceName,
            global::RetellAI.CloneVoiceRequestVoiceProvider voiceProvider,
            global::System.Collections.Generic.IReadOnlyList<string>? filesFileNames = default,
            global::System.IO.Stream? consentRecording = default,
            string? consentRecordingname = default,
            global::RetellAI.CloneVoiceRequestGender? gender = default,
            global::RetellAI.CloneVoiceRequestAccent? accent = default,
            global::RetellAI.CloneVoiceRequestAge? age = default,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Clone a voice from audio files
        /// </summary>
        /// <param name="files">
        /// Audio files to use for voice cloning. Up to 25 files allowed. For Cartesia, MiniMax, OpenAI and xAI, only 1 file is supported. For Inworld, up to 3 files are supported.
        /// </param>
        /// <param name="filesFileNames">
        /// Optional file names to use for the multipart 'files' file parts.
        /// </param>
        /// <param name="consentRecording">
        /// Required for OpenAI. A recording of the same speaker reading, word for word, "I am the owner of this voice and I consent to OpenAI using this voice to create a synthetic voice model."
        /// </param>
        /// <param name="consentRecordingname">
        /// Required for OpenAI. A recording of the same speaker reading, word for word, "I am the owner of this voice and I consent to OpenAI using this voice to create a synthetic voice model."
        /// </param>
        /// <param name="voiceName">
        /// Name for the cloned voice
        /// </param>
        /// <param name="voiceProvider">
        /// Voice provider to use for cloning. `openai` and `xai` are available to Enterprise customers; other customers can contact support to enable them. An `openai` clone works only with GPT Live models, and an `xai` clone only with Grok speech-to-speech models.
        /// </param>
        /// <param name="gender">
        /// Gender of voice.
        /// </param>
        /// <param name="accent">
        /// Accent of voice.
        /// </param>
        /// <param name="age">
        /// Age of voice.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.AutoSDKHttpResponse<global::RetellAI.VoiceResponse>> CloneVoiceAsResponseAsync(
            global::System.Collections.Generic.IReadOnlyList<global::System.IO.Stream> files,
            string voiceName,
            global::RetellAI.CloneVoiceRequestVoiceProvider voiceProvider,
            global::System.Collections.Generic.IReadOnlyList<string>? filesFileNames = default,
            global::System.IO.Stream? consentRecording = default,
            string? consentRecordingname = default,
            global::RetellAI.CloneVoiceRequestGender? gender = default,
            global::RetellAI.CloneVoiceRequestAccent? accent = default,
            global::RetellAI.CloneVoiceRequestAge? age = default,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Clone a voice from audio files
        /// </summary>
        /// <param name="files">
        /// The memory parts to send as multipart 'files' file parts without copying them into arrays. Keep them valid and unmodified until the call completes, including retries; they are resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="filesFileNames">
        /// Optional file names to use for the multipart 'files' file parts.
        /// </param>
        /// <param name="consentRecording">
        /// The memory to send as the multipart 'consent_recording' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="consentRecordingname">
        /// Required for OpenAI. A recording of the same speaker reading, word for word, "I am the owner of this voice and I consent to OpenAI using this voice to create a synthetic voice model."
        /// </param>
        /// <param name="voiceName">
        /// Name for the cloned voice
        /// </param>
        /// <param name="voiceProvider">
        /// Voice provider to use for cloning. `openai` and `xai` are available to Enterprise customers; other customers can contact support to enable them. An `openai` clone works only with GPT Live models, and an `xai` clone only with Grok speech-to-speech models.
        /// </param>
        /// <param name="gender">
        /// Gender of voice.
        /// </param>
        /// <param name="accent">
        /// Accent of voice.
        /// </param>
        /// <param name="age">
        /// Age of voice.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.VoiceResponse> CloneVoiceAsync(
            global::System.Collections.Generic.IReadOnlyList<global::System.ReadOnlyMemory<byte>> files,
            string voiceName,
            global::RetellAI.CloneVoiceRequestVoiceProvider voiceProvider,
            global::System.Collections.Generic.IReadOnlyList<string>? filesFileNames = default,
            global::System.ReadOnlyMemory<byte>? consentRecording = default,
            string? consentRecordingname = default,
            global::RetellAI.CloneVoiceRequestGender? gender = default,
            global::RetellAI.CloneVoiceRequestAccent? accent = default,
            global::RetellAI.CloneVoiceRequestAge? age = default,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Clone a voice from audio files
        /// </summary>
        /// <param name="files">
        /// The sequence parts to send as multipart 'files' file parts without copying them into arrays. Keep them valid and unmodified until the call completes, including retries; they are resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="filesFileNames">
        /// Optional file names to use for the multipart 'files' file parts.
        /// </param>
        /// <param name="consentRecording">
        /// The sequence to send as the multipart 'consent_recording' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="consentRecordingname">
        /// Required for OpenAI. A recording of the same speaker reading, word for word, "I am the owner of this voice and I consent to OpenAI using this voice to create a synthetic voice model."
        /// </param>
        /// <param name="voiceName">
        /// Name for the cloned voice
        /// </param>
        /// <param name="voiceProvider">
        /// Voice provider to use for cloning. `openai` and `xai` are available to Enterprise customers; other customers can contact support to enable them. An `openai` clone works only with GPT Live models, and an `xai` clone only with Grok speech-to-speech models.
        /// </param>
        /// <param name="gender">
        /// Gender of voice.
        /// </param>
        /// <param name="accent">
        /// Accent of voice.
        /// </param>
        /// <param name="age">
        /// Age of voice.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::RetellAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::RetellAI.VoiceResponse> CloneVoiceAsync(
            global::System.Collections.Generic.IReadOnlyList<global::System.Buffers.ReadOnlySequence<byte>> files,
            string voiceName,
            global::RetellAI.CloneVoiceRequestVoiceProvider voiceProvider,
            global::System.Collections.Generic.IReadOnlyList<string>? filesFileNames = default,
            global::System.Buffers.ReadOnlySequence<byte>? consentRecording = default,
            string? consentRecordingname = default,
            global::RetellAI.CloneVoiceRequestGender? gender = default,
            global::RetellAI.CloneVoiceRequestAccent? accent = default,
            global::RetellAI.CloneVoiceRequestAge? age = default,
            global::RetellAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}