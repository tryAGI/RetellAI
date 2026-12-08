#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct CampaignSequenceTimezoneSource : global::System.IEquatable<CampaignSequenceTimezoneSource>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::RetellAI.CampaignSequenceTimezoneSourceVariant1? CampaignSequenceTimezoneSourceVariant1 { get; init; }
#else
        public global::RetellAI.CampaignSequenceTimezoneSourceVariant1? CampaignSequenceTimezoneSourceVariant1 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CampaignSequenceTimezoneSourceVariant1))]
#endif
        public bool IsCampaignSequenceTimezoneSourceVariant1 => CampaignSequenceTimezoneSourceVariant1 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCampaignSequenceTimezoneSourceVariant1(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::RetellAI.CampaignSequenceTimezoneSourceVariant1? value)
        {
            value = CampaignSequenceTimezoneSourceVariant1;
            return IsCampaignSequenceTimezoneSourceVariant1;
        }

        /// <summary>
        ///
        /// </summary>
        public global::RetellAI.CampaignSequenceTimezoneSourceVariant1 PickCampaignSequenceTimezoneSourceVariant1() => CampaignSequenceTimezoneSourceVariant1 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CampaignSequenceTimezoneSourceVariant1' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::RetellAI.CampaignSequenceTimezoneSourceVariant2? CampaignSequenceTimezoneSourceVariant2 { get; init; }
#else
        public global::RetellAI.CampaignSequenceTimezoneSourceVariant2? CampaignSequenceTimezoneSourceVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CampaignSequenceTimezoneSourceVariant2))]
#endif
        public bool IsCampaignSequenceTimezoneSourceVariant2 => CampaignSequenceTimezoneSourceVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCampaignSequenceTimezoneSourceVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::RetellAI.CampaignSequenceTimezoneSourceVariant2? value)
        {
            value = CampaignSequenceTimezoneSourceVariant2;
            return IsCampaignSequenceTimezoneSourceVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::RetellAI.CampaignSequenceTimezoneSourceVariant2 PickCampaignSequenceTimezoneSourceVariant2() => CampaignSequenceTimezoneSourceVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CampaignSequenceTimezoneSourceVariant2' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::RetellAI.CampaignSequenceTimezoneSourceVariant3? CampaignSequenceTimezoneSourceVariant3 { get; init; }
#else
        public global::RetellAI.CampaignSequenceTimezoneSourceVariant3? CampaignSequenceTimezoneSourceVariant3 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CampaignSequenceTimezoneSourceVariant3))]
#endif
        public bool IsCampaignSequenceTimezoneSourceVariant3 => CampaignSequenceTimezoneSourceVariant3 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCampaignSequenceTimezoneSourceVariant3(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::RetellAI.CampaignSequenceTimezoneSourceVariant3? value)
        {
            value = CampaignSequenceTimezoneSourceVariant3;
            return IsCampaignSequenceTimezoneSourceVariant3;
        }

        /// <summary>
        ///
        /// </summary>
        public global::RetellAI.CampaignSequenceTimezoneSourceVariant3 PickCampaignSequenceTimezoneSourceVariant3() => CampaignSequenceTimezoneSourceVariant3 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CampaignSequenceTimezoneSourceVariant3' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator CampaignSequenceTimezoneSource(global::RetellAI.CampaignSequenceTimezoneSourceVariant1 value) => new CampaignSequenceTimezoneSource((global::RetellAI.CampaignSequenceTimezoneSourceVariant1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::RetellAI.CampaignSequenceTimezoneSourceVariant1?(CampaignSequenceTimezoneSource @this) => @this.CampaignSequenceTimezoneSourceVariant1;

        /// <summary>
        ///
        /// </summary>
        public CampaignSequenceTimezoneSource(global::RetellAI.CampaignSequenceTimezoneSourceVariant1? value)
        {
            CampaignSequenceTimezoneSourceVariant1 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CampaignSequenceTimezoneSource FromCampaignSequenceTimezoneSourceVariant1(global::RetellAI.CampaignSequenceTimezoneSourceVariant1? value) => new CampaignSequenceTimezoneSource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator CampaignSequenceTimezoneSource(global::RetellAI.CampaignSequenceTimezoneSourceVariant2 value) => new CampaignSequenceTimezoneSource((global::RetellAI.CampaignSequenceTimezoneSourceVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::RetellAI.CampaignSequenceTimezoneSourceVariant2?(CampaignSequenceTimezoneSource @this) => @this.CampaignSequenceTimezoneSourceVariant2;

        /// <summary>
        ///
        /// </summary>
        public CampaignSequenceTimezoneSource(global::RetellAI.CampaignSequenceTimezoneSourceVariant2? value)
        {
            CampaignSequenceTimezoneSourceVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CampaignSequenceTimezoneSource FromCampaignSequenceTimezoneSourceVariant2(global::RetellAI.CampaignSequenceTimezoneSourceVariant2? value) => new CampaignSequenceTimezoneSource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator CampaignSequenceTimezoneSource(global::RetellAI.CampaignSequenceTimezoneSourceVariant3 value) => new CampaignSequenceTimezoneSource((global::RetellAI.CampaignSequenceTimezoneSourceVariant3?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::RetellAI.CampaignSequenceTimezoneSourceVariant3?(CampaignSequenceTimezoneSource @this) => @this.CampaignSequenceTimezoneSourceVariant3;

        /// <summary>
        ///
        /// </summary>
        public CampaignSequenceTimezoneSource(global::RetellAI.CampaignSequenceTimezoneSourceVariant3? value)
        {
            CampaignSequenceTimezoneSourceVariant3 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CampaignSequenceTimezoneSource FromCampaignSequenceTimezoneSourceVariant3(global::RetellAI.CampaignSequenceTimezoneSourceVariant3? value) => new CampaignSequenceTimezoneSource(value);

        /// <summary>
        ///
        /// </summary>
        public CampaignSequenceTimezoneSource(
            global::RetellAI.CampaignSequenceTimezoneSourceVariant1? campaignSequenceTimezoneSourceVariant1,
            global::RetellAI.CampaignSequenceTimezoneSourceVariant2? campaignSequenceTimezoneSourceVariant2,
            global::RetellAI.CampaignSequenceTimezoneSourceVariant3? campaignSequenceTimezoneSourceVariant3
            )
        {
            CampaignSequenceTimezoneSourceVariant1 = campaignSequenceTimezoneSourceVariant1;
            CampaignSequenceTimezoneSourceVariant2 = campaignSequenceTimezoneSourceVariant2;
            CampaignSequenceTimezoneSourceVariant3 = campaignSequenceTimezoneSourceVariant3;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            CampaignSequenceTimezoneSourceVariant3 as object ??
            CampaignSequenceTimezoneSourceVariant2 as object ??
            CampaignSequenceTimezoneSourceVariant1 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            CampaignSequenceTimezoneSourceVariant1?.ToString() ??
            CampaignSequenceTimezoneSourceVariant2?.ToString() ??
            CampaignSequenceTimezoneSourceVariant3?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsCampaignSequenceTimezoneSourceVariant1 && !IsCampaignSequenceTimezoneSourceVariant2 && !IsCampaignSequenceTimezoneSourceVariant3 || !IsCampaignSequenceTimezoneSourceVariant1 && IsCampaignSequenceTimezoneSourceVariant2 && !IsCampaignSequenceTimezoneSourceVariant3 || !IsCampaignSequenceTimezoneSourceVariant1 && !IsCampaignSequenceTimezoneSourceVariant2 && IsCampaignSequenceTimezoneSourceVariant3;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::RetellAI.CampaignSequenceTimezoneSourceVariant1, TResult>? campaignSequenceTimezoneSourceVariant1 = null,
            global::System.Func<global::RetellAI.CampaignSequenceTimezoneSourceVariant2, TResult>? campaignSequenceTimezoneSourceVariant2 = null,
            global::System.Func<global::RetellAI.CampaignSequenceTimezoneSourceVariant3, TResult>? campaignSequenceTimezoneSourceVariant3 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (CampaignSequenceTimezoneSourceVariant1 is { } __value0 && campaignSequenceTimezoneSourceVariant1 != null)
            {
                return campaignSequenceTimezoneSourceVariant1(__value0);
            }
            else if (CampaignSequenceTimezoneSourceVariant2 is { } __value1 && campaignSequenceTimezoneSourceVariant2 != null)
            {
                return campaignSequenceTimezoneSourceVariant2(__value1);
            }
            else if (CampaignSequenceTimezoneSourceVariant3 is { } __value2 && campaignSequenceTimezoneSourceVariant3 != null)
            {
                return campaignSequenceTimezoneSourceVariant3(__value2);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::RetellAI.CampaignSequenceTimezoneSourceVariant1>? campaignSequenceTimezoneSourceVariant1 = null,

            global::System.Action<global::RetellAI.CampaignSequenceTimezoneSourceVariant2>? campaignSequenceTimezoneSourceVariant2 = null,

            global::System.Action<global::RetellAI.CampaignSequenceTimezoneSourceVariant3>? campaignSequenceTimezoneSourceVariant3 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (CampaignSequenceTimezoneSourceVariant1 is { } __value0)
            {
                campaignSequenceTimezoneSourceVariant1?.Invoke(__value0);
            }
            else if (CampaignSequenceTimezoneSourceVariant2 is { } __value1)
            {
                campaignSequenceTimezoneSourceVariant2?.Invoke(__value1);
            }
            else if (CampaignSequenceTimezoneSourceVariant3 is { } __value2)
            {
                campaignSequenceTimezoneSourceVariant3?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::RetellAI.CampaignSequenceTimezoneSourceVariant1>? campaignSequenceTimezoneSourceVariant1 = null,
            global::System.Action<global::RetellAI.CampaignSequenceTimezoneSourceVariant2>? campaignSequenceTimezoneSourceVariant2 = null,
            global::System.Action<global::RetellAI.CampaignSequenceTimezoneSourceVariant3>? campaignSequenceTimezoneSourceVariant3 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (CampaignSequenceTimezoneSourceVariant1 is { } __value0)
            {
                campaignSequenceTimezoneSourceVariant1?.Invoke(__value0);
            }
            else if (CampaignSequenceTimezoneSourceVariant2 is { } __value1)
            {
                campaignSequenceTimezoneSourceVariant2?.Invoke(__value1);
            }
            else if (CampaignSequenceTimezoneSourceVariant3 is { } __value2)
            {
                campaignSequenceTimezoneSourceVariant3?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                CampaignSequenceTimezoneSourceVariant1,
                typeof(global::RetellAI.CampaignSequenceTimezoneSourceVariant1),
                CampaignSequenceTimezoneSourceVariant2,
                typeof(global::RetellAI.CampaignSequenceTimezoneSourceVariant2),
                CampaignSequenceTimezoneSourceVariant3,
                typeof(global::RetellAI.CampaignSequenceTimezoneSourceVariant3),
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
        public bool Equals(CampaignSequenceTimezoneSource other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::RetellAI.CampaignSequenceTimezoneSourceVariant1?>.Default.Equals(CampaignSequenceTimezoneSourceVariant1, other.CampaignSequenceTimezoneSourceVariant1) &&
                global::System.Collections.Generic.EqualityComparer<global::RetellAI.CampaignSequenceTimezoneSourceVariant2?>.Default.Equals(CampaignSequenceTimezoneSourceVariant2, other.CampaignSequenceTimezoneSourceVariant2) &&
                global::System.Collections.Generic.EqualityComparer<global::RetellAI.CampaignSequenceTimezoneSourceVariant3?>.Default.Equals(CampaignSequenceTimezoneSourceVariant3, other.CampaignSequenceTimezoneSourceVariant3)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(CampaignSequenceTimezoneSource obj1, CampaignSequenceTimezoneSource obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<CampaignSequenceTimezoneSource>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(CampaignSequenceTimezoneSource obj1, CampaignSequenceTimezoneSource obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is CampaignSequenceTimezoneSource o && Equals(o);
        }
    }
}
