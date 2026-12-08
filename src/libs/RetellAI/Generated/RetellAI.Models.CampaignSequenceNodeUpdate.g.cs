#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct CampaignSequenceNodeUpdate : global::System.IEquatable<CampaignSequenceNodeUpdate>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::RetellAI.CampaignSequenceNode? CampaignSequenceNode { get; init; }
#else
        public global::RetellAI.CampaignSequenceNode? CampaignSequenceNode { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CampaignSequenceNode))]
#endif
        public bool IsCampaignSequenceNode => CampaignSequenceNode != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCampaignSequenceNode(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::RetellAI.CampaignSequenceNode? value)
        {
            value = CampaignSequenceNode;
            return IsCampaignSequenceNode;
        }

        /// <summary>
        ///
        /// </summary>
        public global::RetellAI.CampaignSequenceNode PickCampaignSequenceNode() => CampaignSequenceNode is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CampaignSequenceNode' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public object? CampaignSequenceNodeUpdateVariant2 { get; init; }
#else
        public object? CampaignSequenceNodeUpdateVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CampaignSequenceNodeUpdateVariant2))]
#endif
        public bool IsCampaignSequenceNodeUpdateVariant2 => CampaignSequenceNodeUpdateVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCampaignSequenceNodeUpdateVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out object? value)
        {
            value = CampaignSequenceNodeUpdateVariant2;
            return IsCampaignSequenceNodeUpdateVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object PickCampaignSequenceNodeUpdateVariant2() => CampaignSequenceNodeUpdateVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CampaignSequenceNodeUpdateVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator CampaignSequenceNodeUpdate(global::RetellAI.CampaignSequenceNode value) => new CampaignSequenceNodeUpdate((global::RetellAI.CampaignSequenceNode?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::RetellAI.CampaignSequenceNode?(CampaignSequenceNodeUpdate @this) => @this.CampaignSequenceNode;

        /// <summary>
        ///
        /// </summary>
        public CampaignSequenceNodeUpdate(global::RetellAI.CampaignSequenceNode? value)
        {
            CampaignSequenceNode = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CampaignSequenceNodeUpdate FromCampaignSequenceNode(global::RetellAI.CampaignSequenceNode? value) => new CampaignSequenceNodeUpdate(value);

        /// <summary>
        ///
        /// </summary>
        public CampaignSequenceNodeUpdate(
            global::RetellAI.CampaignSequenceNode? campaignSequenceNode,
            object? campaignSequenceNodeUpdateVariant2
            )
        {
            CampaignSequenceNode = campaignSequenceNode;
            CampaignSequenceNodeUpdateVariant2 = campaignSequenceNodeUpdateVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            CampaignSequenceNodeUpdateVariant2 as object ??
            CampaignSequenceNode as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            CampaignSequenceNode?.ToString() ??
            CampaignSequenceNodeUpdateVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsCampaignSequenceNode && !IsCampaignSequenceNodeUpdateVariant2 || !IsCampaignSequenceNode && IsCampaignSequenceNodeUpdateVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::RetellAI.CampaignSequenceNode, TResult>? campaignSequenceNode = null,
            global::System.Func<object, TResult>? campaignSequenceNodeUpdateVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (CampaignSequenceNode is { } __value0 && campaignSequenceNode != null)
            {
                return campaignSequenceNode(__value0);
            }
            else if (CampaignSequenceNodeUpdateVariant2 is { } __value1 && campaignSequenceNodeUpdateVariant2 != null)
            {
                return campaignSequenceNodeUpdateVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::RetellAI.CampaignSequenceNode>? campaignSequenceNode = null,

            global::System.Action<object>? campaignSequenceNodeUpdateVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (CampaignSequenceNode is { } __value0)
            {
                campaignSequenceNode?.Invoke(__value0);
            }
            else if (CampaignSequenceNodeUpdateVariant2 is { } __value1)
            {
                campaignSequenceNodeUpdateVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::RetellAI.CampaignSequenceNode>? campaignSequenceNode = null,
            global::System.Action<object>? campaignSequenceNodeUpdateVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (CampaignSequenceNode is { } __value0)
            {
                campaignSequenceNode?.Invoke(__value0);
            }
            else if (CampaignSequenceNodeUpdateVariant2 is { } __value1)
            {
                campaignSequenceNodeUpdateVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                CampaignSequenceNode,
                typeof(global::RetellAI.CampaignSequenceNode),
                CampaignSequenceNodeUpdateVariant2,
                typeof(object),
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
        public bool Equals(CampaignSequenceNodeUpdate other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::RetellAI.CampaignSequenceNode?>.Default.Equals(CampaignSequenceNode, other.CampaignSequenceNode) &&
                global::System.Collections.Generic.EqualityComparer<object?>.Default.Equals(CampaignSequenceNodeUpdateVariant2, other.CampaignSequenceNodeUpdateVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(CampaignSequenceNodeUpdate obj1, CampaignSequenceNodeUpdate obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<CampaignSequenceNodeUpdate>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(CampaignSequenceNodeUpdate obj1, CampaignSequenceNodeUpdate obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is CampaignSequenceNodeUpdate o && Equals(o);
        }
    }
}
