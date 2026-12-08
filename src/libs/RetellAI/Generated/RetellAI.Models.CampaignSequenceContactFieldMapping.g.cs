
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CampaignSequenceContactFieldMapping
    {
        /// <summary>
        /// Contact field to set. Any contact field except phone_number and contact_memory. do_not_call can only be set to true.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("contact_field_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ContactFieldName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.OneOfJsonConverter<string, double?, bool?>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::RetellAI.OneOf<string, double?, bool?> Value { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignSequenceContactFieldMapping" /> class.
        /// </summary>
        /// <param name="contactFieldName">
        /// Contact field to set. Any contact field except phone_number and contact_memory. do_not_call can only be set to true.
        /// </param>
        /// <param name="value"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignSequenceContactFieldMapping(
            string contactFieldName,
            global::RetellAI.OneOf<string, double?, bool?> value)
        {
            this.ContactFieldName = contactFieldName ?? throw new global::System.ArgumentNullException(nameof(contactFieldName));
            this.Value = value;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignSequenceContactFieldMapping" /> class.
        /// </summary>
        public CampaignSequenceContactFieldMapping()
        {
        }

    }
}