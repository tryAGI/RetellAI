#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct CampaignSequenceElseOutcome : global::System.IEquatable<CampaignSequenceElseOutcome>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::RetellAI.CampaignSequenceOutcome? CampaignSequenceOutcome { get; init; }
#else
        public global::RetellAI.CampaignSequenceOutcome? CampaignSequenceOutcome { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CampaignSequenceOutcome))]
#endif
        public bool IsCampaignSequenceOutcome => CampaignSequenceOutcome != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCampaignSequenceOutcome(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::RetellAI.CampaignSequenceOutcome? value)
        {
            value = CampaignSequenceOutcome;
            return IsCampaignSequenceOutcome;
        }

        /// <summary>
        ///
        /// </summary>
        public global::RetellAI.CampaignSequenceOutcome PickCampaignSequenceOutcome() => CampaignSequenceOutcome is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CampaignSequenceOutcome' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::RetellAI.CampaignSequenceElseOutcomeVariant2? CampaignSequenceElseOutcomeVariant2 { get; init; }
#else
        public global::RetellAI.CampaignSequenceElseOutcomeVariant2? CampaignSequenceElseOutcomeVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CampaignSequenceElseOutcomeVariant2))]
#endif
        public bool IsCampaignSequenceElseOutcomeVariant2 => CampaignSequenceElseOutcomeVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCampaignSequenceElseOutcomeVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::RetellAI.CampaignSequenceElseOutcomeVariant2? value)
        {
            value = CampaignSequenceElseOutcomeVariant2;
            return IsCampaignSequenceElseOutcomeVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::RetellAI.CampaignSequenceElseOutcomeVariant2 PickCampaignSequenceElseOutcomeVariant2() => CampaignSequenceElseOutcomeVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CampaignSequenceElseOutcomeVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator CampaignSequenceElseOutcome(global::RetellAI.CampaignSequenceOutcome value) => new CampaignSequenceElseOutcome((global::RetellAI.CampaignSequenceOutcome?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::RetellAI.CampaignSequenceOutcome?(CampaignSequenceElseOutcome @this) => @this.CampaignSequenceOutcome;

        /// <summary>
        ///
        /// </summary>
        public CampaignSequenceElseOutcome(global::RetellAI.CampaignSequenceOutcome? value)
        {
            CampaignSequenceOutcome = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CampaignSequenceElseOutcome FromCampaignSequenceOutcome(global::RetellAI.CampaignSequenceOutcome? value) => new CampaignSequenceElseOutcome(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator CampaignSequenceElseOutcome(global::RetellAI.CampaignSequenceElseOutcomeVariant2 value) => new CampaignSequenceElseOutcome((global::RetellAI.CampaignSequenceElseOutcomeVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::RetellAI.CampaignSequenceElseOutcomeVariant2?(CampaignSequenceElseOutcome @this) => @this.CampaignSequenceElseOutcomeVariant2;

        /// <summary>
        ///
        /// </summary>
        public CampaignSequenceElseOutcome(global::RetellAI.CampaignSequenceElseOutcomeVariant2? value)
        {
            CampaignSequenceElseOutcomeVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CampaignSequenceElseOutcome FromCampaignSequenceElseOutcomeVariant2(global::RetellAI.CampaignSequenceElseOutcomeVariant2? value) => new CampaignSequenceElseOutcome(value);

        /// <summary>
        ///
        /// </summary>
        public CampaignSequenceElseOutcome(
            global::RetellAI.CampaignSequenceOutcome? campaignSequenceOutcome,
            global::RetellAI.CampaignSequenceElseOutcomeVariant2? campaignSequenceElseOutcomeVariant2
            )
        {
            CampaignSequenceOutcome = campaignSequenceOutcome;
            CampaignSequenceElseOutcomeVariant2 = campaignSequenceElseOutcomeVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            CampaignSequenceElseOutcomeVariant2 as object ??
            CampaignSequenceOutcome as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            CampaignSequenceOutcome?.ToString() ??
            CampaignSequenceElseOutcomeVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsCampaignSequenceOutcome && IsCampaignSequenceElseOutcomeVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::RetellAI.CampaignSequenceOutcome, TResult>? campaignSequenceOutcome = null,
            global::System.Func<global::RetellAI.CampaignSequenceElseOutcomeVariant2, TResult>? campaignSequenceElseOutcomeVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (CampaignSequenceOutcome is { } __value0 && campaignSequenceOutcome != null)
            {
                return campaignSequenceOutcome(__value0);
            }
            else if (CampaignSequenceElseOutcomeVariant2 is { } __value1 && campaignSequenceElseOutcomeVariant2 != null)
            {
                return campaignSequenceElseOutcomeVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::RetellAI.CampaignSequenceOutcome>? campaignSequenceOutcome = null,

            global::System.Action<global::RetellAI.CampaignSequenceElseOutcomeVariant2>? campaignSequenceElseOutcomeVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (CampaignSequenceOutcome is { } __value0)
            {
                campaignSequenceOutcome?.Invoke(__value0);
            }
            else if (CampaignSequenceElseOutcomeVariant2 is { } __value1)
            {
                campaignSequenceElseOutcomeVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::RetellAI.CampaignSequenceOutcome>? campaignSequenceOutcome = null,
            global::System.Action<global::RetellAI.CampaignSequenceElseOutcomeVariant2>? campaignSequenceElseOutcomeVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (CampaignSequenceOutcome is { } __value0)
            {
                campaignSequenceOutcome?.Invoke(__value0);
            }
            else if (CampaignSequenceElseOutcomeVariant2 is { } __value1)
            {
                campaignSequenceElseOutcomeVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                CampaignSequenceOutcome,
                typeof(global::RetellAI.CampaignSequenceOutcome),
                CampaignSequenceElseOutcomeVariant2,
                typeof(global::RetellAI.CampaignSequenceElseOutcomeVariant2),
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
        public bool Equals(CampaignSequenceElseOutcome other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::RetellAI.CampaignSequenceOutcome?>.Default.Equals(CampaignSequenceOutcome, other.CampaignSequenceOutcome) &&
                global::System.Collections.Generic.EqualityComparer<global::RetellAI.CampaignSequenceElseOutcomeVariant2?>.Default.Equals(CampaignSequenceElseOutcomeVariant2, other.CampaignSequenceElseOutcomeVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(CampaignSequenceElseOutcome obj1, CampaignSequenceElseOutcome obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<CampaignSequenceElseOutcome>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(CampaignSequenceElseOutcome obj1, CampaignSequenceElseOutcome obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is CampaignSequenceElseOutcome o && Equals(o);
        }
    }
}
