#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct CampaignContactConversationRecord : global::System.IEquatable<CampaignContactConversationRecord>
    {
        /// <summary>
        ///
        /// </summary>
        public global::RetellAI.CampaignContactConversationRecordDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::RetellAI.CampaignContactCallRecord? Call { get; init; }
#else
        public global::RetellAI.CampaignContactCallRecord? Call { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Call))]
#endif
        public bool IsCall => Call != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::RetellAI.CampaignContactCallRecord? value)
        {
            value = Call;
            return IsCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::RetellAI.CampaignContactCallRecord PickCall() => Call is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Call' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::RetellAI.CampaignContactChatRecord? Chat { get; init; }
#else
        public global::RetellAI.CampaignContactChatRecord? Chat { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Chat))]
#endif
        public bool IsChat => Chat != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickChat(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::RetellAI.CampaignContactChatRecord? value)
        {
            value = Chat;
            return IsChat;
        }

        /// <summary>
        ///
        /// </summary>
        public global::RetellAI.CampaignContactChatRecord PickChat() => Chat is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Chat' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator CampaignContactConversationRecord(global::RetellAI.CampaignContactCallRecord value) => new CampaignContactConversationRecord((global::RetellAI.CampaignContactCallRecord?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::RetellAI.CampaignContactCallRecord?(CampaignContactConversationRecord @this) => @this.Call;

        /// <summary>
        ///
        /// </summary>
        public CampaignContactConversationRecord(global::RetellAI.CampaignContactCallRecord? value)
        {
            Call = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CampaignContactConversationRecord FromCall(global::RetellAI.CampaignContactCallRecord? value) => new CampaignContactConversationRecord(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator CampaignContactConversationRecord(global::RetellAI.CampaignContactChatRecord value) => new CampaignContactConversationRecord((global::RetellAI.CampaignContactChatRecord?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::RetellAI.CampaignContactChatRecord?(CampaignContactConversationRecord @this) => @this.Chat;

        /// <summary>
        ///
        /// </summary>
        public CampaignContactConversationRecord(global::RetellAI.CampaignContactChatRecord? value)
        {
            Chat = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CampaignContactConversationRecord FromChat(global::RetellAI.CampaignContactChatRecord? value) => new CampaignContactConversationRecord(value);

        /// <summary>
        ///
        /// </summary>
        public CampaignContactConversationRecord(
            global::RetellAI.CampaignContactConversationRecordDiscriminatorType? type,
            global::RetellAI.CampaignContactCallRecord? call,
            global::RetellAI.CampaignContactChatRecord? chat
            )
        {
            Type = type;

            Call = call;
            Chat = chat;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Chat as object ??
            Call as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Call?.ToString() ??
            Chat?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsCall && !IsChat || !IsCall && IsChat;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::RetellAI.CampaignContactCallRecord, TResult>? call = null,
            global::System.Func<global::RetellAI.CampaignContactChatRecord, TResult>? chat = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Call is { } __value0 && call != null)
            {
                return call(__value0);
            }
            else if (Chat is { } __value1 && chat != null)
            {
                return chat(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::RetellAI.CampaignContactCallRecord>? call = null,

            global::System.Action<global::RetellAI.CampaignContactChatRecord>? chat = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Call is { } __value0)
            {
                call?.Invoke(__value0);
            }
            else if (Chat is { } __value1)
            {
                chat?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::RetellAI.CampaignContactCallRecord>? call = null,
            global::System.Action<global::RetellAI.CampaignContactChatRecord>? chat = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Call is { } __value0)
            {
                call?.Invoke(__value0);
            }
            else if (Chat is { } __value1)
            {
                chat?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Call,
                typeof(global::RetellAI.CampaignContactCallRecord),
                Chat,
                typeof(global::RetellAI.CampaignContactChatRecord),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(CampaignContactConversationRecord other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::RetellAI.CampaignContactCallRecord?>.Default.Equals(Call, other.Call) &&
                global::System.Collections.Generic.EqualityComparer<global::RetellAI.CampaignContactChatRecord?>.Default.Equals(Chat, other.Chat)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(CampaignContactConversationRecord obj1, CampaignContactConversationRecord obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<CampaignContactConversationRecord>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(CampaignContactConversationRecord obj1, CampaignContactConversationRecord obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is CampaignContactConversationRecord o && Equals(o);
        }
    }
}
