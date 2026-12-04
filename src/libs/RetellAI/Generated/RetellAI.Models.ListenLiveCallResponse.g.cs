
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListenLiveCallResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transport")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.ListenLiveCallResponseTransportJsonConverter))]
        public global::RetellAI.ListenLiveCallResponseTransport Transport { get; set; }

        /// <summary>
        /// Subscribe-only JWT scoped to the call's room. Cannot publish. Listener participant is hidden from other participants.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("access_token")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AccessToken { get; set; }

        /// <summary>
        /// Room name to join. Always the call's original room — does not follow warm transfers.<br/>
        /// Example: web_call_119c3f8e47135a29e65947eeb34cf12d
        /// </summary>
        /// <example>web_call_119c3f8e47135a29e65947eeb34cf12d</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("room_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string RoomName { get; set; }

        /// <summary>
        /// Public side of the gateway instance handling this call, for diagnostics only — the client's media address comes from the SDP answer's ICE candidates.<br/>
        /// Example: 54.183.22.7
        /// </summary>
        /// <example>54.183.22.7</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("gateway_ip")]
        public string? GatewayIp { get; set; }

        /// <summary>
        /// Identity this listener joins as, and the value to hand back to /v2/take-over-live-call.<br/>
        /// Example: listener_a1b2c3d4e5f6g7h8i9j0
        /// </summary>
        /// <example>listener_a1b2c3d4e5f6g7h8i9j0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("participant_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ParticipantId { get; set; }

        /// <summary>
        /// ICE servers the client must configure before creating its PeerConnection.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ice_servers")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::RetellAI.IceServer> IceServers { get; set; }

        /// <summary>
        /// Unix epoch ms when the access_token expires.<br/>
        /// Example: 1735689600000
        /// </summary>
        /// <example>1735689600000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("expires_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required long ExpiresAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListenLiveCallResponse" /> class.
        /// </summary>
        /// <param name="accessToken">
        /// Subscribe-only JWT scoped to the call's room. Cannot publish. Listener participant is hidden from other participants.
        /// </param>
        /// <param name="roomName">
        /// Room name to join. Always the call's original room — does not follow warm transfers.<br/>
        /// Example: web_call_119c3f8e47135a29e65947eeb34cf12d
        /// </param>
        /// <param name="participantId">
        /// Identity this listener joins as, and the value to hand back to /v2/take-over-live-call.<br/>
        /// Example: listener_a1b2c3d4e5f6g7h8i9j0
        /// </param>
        /// <param name="iceServers">
        /// ICE servers the client must configure before creating its PeerConnection.
        /// </param>
        /// <param name="expiresAt">
        /// Unix epoch ms when the access_token expires.<br/>
        /// Example: 1735689600000
        /// </param>
        /// <param name="transport"></param>
        /// <param name="gatewayIp">
        /// Public side of the gateway instance handling this call, for diagnostics only — the client's media address comes from the SDP answer's ICE candidates.<br/>
        /// Example: 54.183.22.7
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListenLiveCallResponse(
            string accessToken,
            string roomName,
            string participantId,
            global::System.Collections.Generic.IList<global::RetellAI.IceServer> iceServers,
            long expiresAt,
            global::RetellAI.ListenLiveCallResponseTransport transport,
            string? gatewayIp)
        {
            this.Transport = transport;
            this.AccessToken = accessToken ?? throw new global::System.ArgumentNullException(nameof(accessToken));
            this.RoomName = roomName ?? throw new global::System.ArgumentNullException(nameof(roomName));
            this.GatewayIp = gatewayIp;
            this.ParticipantId = participantId ?? throw new global::System.ArgumentNullException(nameof(participantId));
            this.IceServers = iceServers ?? throw new global::System.ArgumentNullException(nameof(iceServers));
            this.ExpiresAt = expiresAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListenLiveCallResponse" /> class.
        /// </summary>
        public ListenLiveCallResponse()
        {
        }

    }
}