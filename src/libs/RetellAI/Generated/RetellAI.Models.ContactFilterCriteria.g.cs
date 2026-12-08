
#nullable enable

namespace RetellAI
{
    /// <summary>
    /// Contact filter, same shape as list-contacts filter_criteria. All keys optional and AND'd together.
    /// </summary>
    public sealed partial class ContactFilterCriteria
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("contact_id")]
        public global::RetellAI.StringFilter? ContactId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("phone_number")]
        public global::RetellAI.StringFilter? PhoneNumber { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("external_id")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.OneOfJsonConverter<global::RetellAI.StringFilter, global::RetellAI.PresentFilter>))]
        public global::RetellAI.OneOf<global::RetellAI.StringFilter, global::RetellAI.PresentFilter>? ExternalId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("do_not_call")]
        public global::RetellAI.BooleanFilter? DoNotCall { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("contact_tag_ids")]
        public global::RetellAI.EnumFilter? ContactTagIds { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("last_conversation_timestamp")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.OneOfJsonConverter<global::RetellAI.NumberFilter, global::RetellAI.RangeFilter>))]
        public global::RetellAI.OneOf<global::RetellAI.NumberFilter, global::RetellAI.RangeFilter>? LastConversationTimestamp { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("custom_fields")]
        public global::System.Collections.Generic.IList<global::RetellAI.CustomFieldFilter>? CustomFields { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ContactFilterCriteria" /> class.
        /// </summary>
        /// <param name="contactId"></param>
        /// <param name="phoneNumber"></param>
        /// <param name="externalId"></param>
        /// <param name="doNotCall"></param>
        /// <param name="contactTagIds"></param>
        /// <param name="lastConversationTimestamp"></param>
        /// <param name="customFields"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ContactFilterCriteria(
            global::RetellAI.StringFilter? contactId,
            global::RetellAI.StringFilter? phoneNumber,
            global::RetellAI.OneOf<global::RetellAI.StringFilter, global::RetellAI.PresentFilter>? externalId,
            global::RetellAI.BooleanFilter? doNotCall,
            global::RetellAI.EnumFilter? contactTagIds,
            global::RetellAI.OneOf<global::RetellAI.NumberFilter, global::RetellAI.RangeFilter>? lastConversationTimestamp,
            global::System.Collections.Generic.IList<global::RetellAI.CustomFieldFilter>? customFields)
        {
            this.ContactId = contactId;
            this.PhoneNumber = phoneNumber;
            this.ExternalId = externalId;
            this.DoNotCall = doNotCall;
            this.ContactTagIds = contactTagIds;
            this.LastConversationTimestamp = lastConversationTimestamp;
            this.CustomFields = customFields;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ContactFilterCriteria" /> class.
        /// </summary>
        public ContactFilterCriteria()
        {
        }

    }
}