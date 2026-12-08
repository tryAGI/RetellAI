#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace RetellAI.JsonConverters
{
    /// <inheritdoc />
    public class CampaignContactConversationRecordJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::RetellAI.CampaignContactConversationRecord>
    {
        /// <inheritdoc />
        public override global::RetellAI.CampaignContactConversationRecord Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::RetellAI.CampaignContactConversationRecordDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::RetellAI.CampaignContactConversationRecordDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::RetellAI.CampaignContactConversationRecordDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::RetellAI.CampaignContactCallRecord? call = default;
            if (discriminator?.Type == global::RetellAI.CampaignContactConversationRecordDiscriminatorType.Call)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::RetellAI.CampaignContactCallRecord), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::RetellAI.CampaignContactCallRecord> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::RetellAI.CampaignContactCallRecord)}");
                call = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::RetellAI.CampaignContactChatRecord? chat = default;
            if (discriminator?.Type == global::RetellAI.CampaignContactConversationRecordDiscriminatorType.Chat)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::RetellAI.CampaignContactChatRecord), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::RetellAI.CampaignContactChatRecord> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::RetellAI.CampaignContactChatRecord)}");
                chat = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::RetellAI.CampaignContactConversationRecord(
                discriminator?.Type,
                call,

                chat
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::RetellAI.CampaignContactConversationRecord value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsCall)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::RetellAI.CampaignContactCallRecord), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::RetellAI.CampaignContactCallRecord?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::RetellAI.CampaignContactCallRecord).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickCall(), typeInfo);
            }
            else if (value.IsChat)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::RetellAI.CampaignContactChatRecord), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::RetellAI.CampaignContactChatRecord?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::RetellAI.CampaignContactChatRecord).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickChat(), typeInfo);
            }
        }
    }
}