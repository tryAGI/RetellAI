
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CRMContactTableMonday
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.CRMContactTableMondayTypeJsonConverter))]
        public global::RetellAI.CRMContactTableMondayType Type { get; set; }

        /// <summary>
        /// Monday.com board that holds the contacts.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("board_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string BoardId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CRMContactTableMonday" /> class.
        /// </summary>
        /// <param name="boardId">
        /// Monday.com board that holds the contacts.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CRMContactTableMonday(
            string boardId,
            global::RetellAI.CRMContactTableMondayType type)
        {
            this.Type = type;
            this.BoardId = boardId ?? throw new global::System.ArgumentNullException(nameof(boardId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CRMContactTableMonday" /> class.
        /// </summary>
        public CRMContactTableMonday()
        {
        }

    }
}