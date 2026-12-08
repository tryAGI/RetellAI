#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace RetellAI
{
    /// <summary>
    /// A campaign with its sequence, as create-campaign, get-campaign and update-campaign return it. list-campaign returns CampaignResponse.
    /// </summary>
    public readonly partial struct CampaignWithSequenceResponse : global::System.IEquatable<CampaignWithSequenceResponse>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::RetellAI.CampaignResponse? CampaignResponse { get; init; }
#else
        public global::RetellAI.CampaignResponse? CampaignResponse { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CampaignResponse))]
#endif
        public bool IsCampaignResponse => CampaignResponse != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCampaignResponse(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::RetellAI.CampaignResponse? value)
        {
            value = CampaignResponse;
            return IsCampaignResponse;
        }

        /// <summary>
        ///
        /// </summary>
        public global::RetellAI.CampaignResponse PickCampaignResponse() => CampaignResponse is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CampaignResponse' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::RetellAI.CampaignWithSequenceResponseVariant2? CampaignWithSequenceResponseVariant2 { get; init; }
#else
        public global::RetellAI.CampaignWithSequenceResponseVariant2? CampaignWithSequenceResponseVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CampaignWithSequenceResponseVariant2))]
#endif
        public bool IsCampaignWithSequenceResponseVariant2 => CampaignWithSequenceResponseVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCampaignWithSequenceResponseVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::RetellAI.CampaignWithSequenceResponseVariant2? value)
        {
            value = CampaignWithSequenceResponseVariant2;
            return IsCampaignWithSequenceResponseVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::RetellAI.CampaignWithSequenceResponseVariant2 PickCampaignWithSequenceResponseVariant2() => CampaignWithSequenceResponseVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CampaignWithSequenceResponseVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator CampaignWithSequenceResponse(global::RetellAI.CampaignResponse value) => new CampaignWithSequenceResponse((global::RetellAI.CampaignResponse?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::RetellAI.CampaignResponse?(CampaignWithSequenceResponse @this) => @this.CampaignResponse;

        /// <summary>
        ///
        /// </summary>
        public CampaignWithSequenceResponse(global::RetellAI.CampaignResponse? value)
        {
            CampaignResponse = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CampaignWithSequenceResponse FromCampaignResponse(global::RetellAI.CampaignResponse? value) => new CampaignWithSequenceResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator CampaignWithSequenceResponse(global::RetellAI.CampaignWithSequenceResponseVariant2 value) => new CampaignWithSequenceResponse((global::RetellAI.CampaignWithSequenceResponseVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::RetellAI.CampaignWithSequenceResponseVariant2?(CampaignWithSequenceResponse @this) => @this.CampaignWithSequenceResponseVariant2;

        /// <summary>
        ///
        /// </summary>
        public CampaignWithSequenceResponse(global::RetellAI.CampaignWithSequenceResponseVariant2? value)
        {
            CampaignWithSequenceResponseVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CampaignWithSequenceResponse FromCampaignWithSequenceResponseVariant2(global::RetellAI.CampaignWithSequenceResponseVariant2? value) => new CampaignWithSequenceResponse(value);

        /// <summary>
        ///
        /// </summary>
        public CampaignWithSequenceResponse(
            global::RetellAI.CampaignResponse? campaignResponse,
            global::RetellAI.CampaignWithSequenceResponseVariant2? campaignWithSequenceResponseVariant2
            )
        {
            CampaignResponse = campaignResponse;
            CampaignWithSequenceResponseVariant2 = campaignWithSequenceResponseVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            CampaignWithSequenceResponseVariant2 as object ??
            CampaignResponse as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            CampaignResponse?.ToString() ??
            CampaignWithSequenceResponseVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsCampaignResponse && IsCampaignWithSequenceResponseVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::RetellAI.CampaignResponse, TResult>? campaignResponse = null,
            global::System.Func<global::RetellAI.CampaignWithSequenceResponseVariant2, TResult>? campaignWithSequenceResponseVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (CampaignResponse is { } __value0 && campaignResponse != null)
            {
                return campaignResponse(__value0);
            }
            else if (CampaignWithSequenceResponseVariant2 is { } __value1 && campaignWithSequenceResponseVariant2 != null)
            {
                return campaignWithSequenceResponseVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::RetellAI.CampaignResponse>? campaignResponse = null,

            global::System.Action<global::RetellAI.CampaignWithSequenceResponseVariant2>? campaignWithSequenceResponseVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (CampaignResponse is { } __value0)
            {
                campaignResponse?.Invoke(__value0);
            }
            else if (CampaignWithSequenceResponseVariant2 is { } __value1)
            {
                campaignWithSequenceResponseVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::RetellAI.CampaignResponse>? campaignResponse = null,
            global::System.Action<global::RetellAI.CampaignWithSequenceResponseVariant2>? campaignWithSequenceResponseVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (CampaignResponse is { } __value0)
            {
                campaignResponse?.Invoke(__value0);
            }
            else if (CampaignWithSequenceResponseVariant2 is { } __value1)
            {
                campaignWithSequenceResponseVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                CampaignResponse,
                typeof(global::RetellAI.CampaignResponse),
                CampaignWithSequenceResponseVariant2,
                typeof(global::RetellAI.CampaignWithSequenceResponseVariant2),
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
        public bool Equals(CampaignWithSequenceResponse other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::RetellAI.CampaignResponse?>.Default.Equals(CampaignResponse, other.CampaignResponse) &&
                global::System.Collections.Generic.EqualityComparer<global::RetellAI.CampaignWithSequenceResponseVariant2?>.Default.Equals(CampaignWithSequenceResponseVariant2, other.CampaignWithSequenceResponseVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(CampaignWithSequenceResponse obj1, CampaignWithSequenceResponse obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<CampaignWithSequenceResponse>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(CampaignWithSequenceResponse obj1, CampaignWithSequenceResponse obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is CampaignWithSequenceResponse o && Equals(o);
        }
    }
}
