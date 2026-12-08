#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct CampaignContactListResponse : global::System.IEquatable<CampaignContactListResponse>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::RetellAI.PaginatedResponseBase? PaginatedBase { get; init; }
#else
        public global::RetellAI.PaginatedResponseBase? PaginatedBase { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(PaginatedBase))]
#endif
        public bool IsPaginatedBase => PaginatedBase != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickPaginatedBase(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::RetellAI.PaginatedResponseBase? value)
        {
            value = PaginatedBase;
            return IsPaginatedBase;
        }

        /// <summary>
        ///
        /// </summary>
        public global::RetellAI.PaginatedResponseBase PickPaginatedBase() => PaginatedBase is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'PaginatedBase' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::RetellAI.CampaignContactListResponseVariant2? CampaignContactListResponseVariant2 { get; init; }
#else
        public global::RetellAI.CampaignContactListResponseVariant2? CampaignContactListResponseVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CampaignContactListResponseVariant2))]
#endif
        public bool IsCampaignContactListResponseVariant2 => CampaignContactListResponseVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCampaignContactListResponseVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::RetellAI.CampaignContactListResponseVariant2? value)
        {
            value = CampaignContactListResponseVariant2;
            return IsCampaignContactListResponseVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::RetellAI.CampaignContactListResponseVariant2 PickCampaignContactListResponseVariant2() => CampaignContactListResponseVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CampaignContactListResponseVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator CampaignContactListResponse(global::RetellAI.PaginatedResponseBase value) => new CampaignContactListResponse((global::RetellAI.PaginatedResponseBase?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::RetellAI.PaginatedResponseBase?(CampaignContactListResponse @this) => @this.PaginatedBase;

        /// <summary>
        ///
        /// </summary>
        public CampaignContactListResponse(global::RetellAI.PaginatedResponseBase? value)
        {
            PaginatedBase = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CampaignContactListResponse FromPaginatedBase(global::RetellAI.PaginatedResponseBase? value) => new CampaignContactListResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator CampaignContactListResponse(global::RetellAI.CampaignContactListResponseVariant2 value) => new CampaignContactListResponse((global::RetellAI.CampaignContactListResponseVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::RetellAI.CampaignContactListResponseVariant2?(CampaignContactListResponse @this) => @this.CampaignContactListResponseVariant2;

        /// <summary>
        ///
        /// </summary>
        public CampaignContactListResponse(global::RetellAI.CampaignContactListResponseVariant2? value)
        {
            CampaignContactListResponseVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CampaignContactListResponse FromCampaignContactListResponseVariant2(global::RetellAI.CampaignContactListResponseVariant2? value) => new CampaignContactListResponse(value);

        /// <summary>
        ///
        /// </summary>
        public CampaignContactListResponse(
            global::RetellAI.PaginatedResponseBase? paginatedBase,
            global::RetellAI.CampaignContactListResponseVariant2? campaignContactListResponseVariant2
            )
        {
            PaginatedBase = paginatedBase;
            CampaignContactListResponseVariant2 = campaignContactListResponseVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            CampaignContactListResponseVariant2 as object ??
            PaginatedBase as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            PaginatedBase?.ToString() ??
            CampaignContactListResponseVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsPaginatedBase && IsCampaignContactListResponseVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::RetellAI.PaginatedResponseBase, TResult>? paginatedBase = null,
            global::System.Func<global::RetellAI.CampaignContactListResponseVariant2, TResult>? campaignContactListResponseVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (PaginatedBase is { } __value0 && paginatedBase != null)
            {
                return paginatedBase(__value0);
            }
            else if (CampaignContactListResponseVariant2 is { } __value1 && campaignContactListResponseVariant2 != null)
            {
                return campaignContactListResponseVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::RetellAI.PaginatedResponseBase>? paginatedBase = null,

            global::System.Action<global::RetellAI.CampaignContactListResponseVariant2>? campaignContactListResponseVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (PaginatedBase is { } __value0)
            {
                paginatedBase?.Invoke(__value0);
            }
            else if (CampaignContactListResponseVariant2 is { } __value1)
            {
                campaignContactListResponseVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::RetellAI.PaginatedResponseBase>? paginatedBase = null,
            global::System.Action<global::RetellAI.CampaignContactListResponseVariant2>? campaignContactListResponseVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (PaginatedBase is { } __value0)
            {
                paginatedBase?.Invoke(__value0);
            }
            else if (CampaignContactListResponseVariant2 is { } __value1)
            {
                campaignContactListResponseVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                PaginatedBase,
                typeof(global::RetellAI.PaginatedResponseBase),
                CampaignContactListResponseVariant2,
                typeof(global::RetellAI.CampaignContactListResponseVariant2),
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
        public bool Equals(CampaignContactListResponse other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::RetellAI.PaginatedResponseBase?>.Default.Equals(PaginatedBase, other.PaginatedBase) &&
                global::System.Collections.Generic.EqualityComparer<global::RetellAI.CampaignContactListResponseVariant2?>.Default.Equals(CampaignContactListResponseVariant2, other.CampaignContactListResponseVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(CampaignContactListResponse obj1, CampaignContactListResponse obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<CampaignContactListResponse>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(CampaignContactListResponse obj1, CampaignContactListResponse obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is CampaignContactListResponse o && Equals(o);
        }
    }
}
