#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct CampaignContactDetail : global::System.IEquatable<CampaignContactDetail>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::RetellAI.CampaignContact? CampaignContact { get; init; }
#else
        public global::RetellAI.CampaignContact? CampaignContact { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CampaignContact))]
#endif
        public bool IsCampaignContact => CampaignContact != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCampaignContact(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::RetellAI.CampaignContact? value)
        {
            value = CampaignContact;
            return IsCampaignContact;
        }

        /// <summary>
        ///
        /// </summary>
        public global::RetellAI.CampaignContact PickCampaignContact() => CampaignContact is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CampaignContact' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::RetellAI.CampaignContactDetailVariant2? CampaignContactDetailVariant2 { get; init; }
#else
        public global::RetellAI.CampaignContactDetailVariant2? CampaignContactDetailVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CampaignContactDetailVariant2))]
#endif
        public bool IsCampaignContactDetailVariant2 => CampaignContactDetailVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCampaignContactDetailVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::RetellAI.CampaignContactDetailVariant2? value)
        {
            value = CampaignContactDetailVariant2;
            return IsCampaignContactDetailVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::RetellAI.CampaignContactDetailVariant2 PickCampaignContactDetailVariant2() => CampaignContactDetailVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CampaignContactDetailVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator CampaignContactDetail(global::RetellAI.CampaignContact value) => new CampaignContactDetail((global::RetellAI.CampaignContact?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::RetellAI.CampaignContact?(CampaignContactDetail @this) => @this.CampaignContact;

        /// <summary>
        ///
        /// </summary>
        public CampaignContactDetail(global::RetellAI.CampaignContact? value)
        {
            CampaignContact = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CampaignContactDetail FromCampaignContact(global::RetellAI.CampaignContact? value) => new CampaignContactDetail(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator CampaignContactDetail(global::RetellAI.CampaignContactDetailVariant2 value) => new CampaignContactDetail((global::RetellAI.CampaignContactDetailVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::RetellAI.CampaignContactDetailVariant2?(CampaignContactDetail @this) => @this.CampaignContactDetailVariant2;

        /// <summary>
        ///
        /// </summary>
        public CampaignContactDetail(global::RetellAI.CampaignContactDetailVariant2? value)
        {
            CampaignContactDetailVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CampaignContactDetail FromCampaignContactDetailVariant2(global::RetellAI.CampaignContactDetailVariant2? value) => new CampaignContactDetail(value);

        /// <summary>
        ///
        /// </summary>
        public CampaignContactDetail(
            global::RetellAI.CampaignContact? campaignContact,
            global::RetellAI.CampaignContactDetailVariant2? campaignContactDetailVariant2
            )
        {
            CampaignContact = campaignContact;
            CampaignContactDetailVariant2 = campaignContactDetailVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            CampaignContactDetailVariant2 as object ??
            CampaignContact as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            CampaignContact?.ToString() ??
            CampaignContactDetailVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsCampaignContact && IsCampaignContactDetailVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::RetellAI.CampaignContact, TResult>? campaignContact = null,
            global::System.Func<global::RetellAI.CampaignContactDetailVariant2, TResult>? campaignContactDetailVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (CampaignContact is { } __value0 && campaignContact != null)
            {
                return campaignContact(__value0);
            }
            else if (CampaignContactDetailVariant2 is { } __value1 && campaignContactDetailVariant2 != null)
            {
                return campaignContactDetailVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::RetellAI.CampaignContact>? campaignContact = null,

            global::System.Action<global::RetellAI.CampaignContactDetailVariant2>? campaignContactDetailVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (CampaignContact is { } __value0)
            {
                campaignContact?.Invoke(__value0);
            }
            else if (CampaignContactDetailVariant2 is { } __value1)
            {
                campaignContactDetailVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::RetellAI.CampaignContact>? campaignContact = null,
            global::System.Action<global::RetellAI.CampaignContactDetailVariant2>? campaignContactDetailVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (CampaignContact is { } __value0)
            {
                campaignContact?.Invoke(__value0);
            }
            else if (CampaignContactDetailVariant2 is { } __value1)
            {
                campaignContactDetailVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                CampaignContact,
                typeof(global::RetellAI.CampaignContact),
                CampaignContactDetailVariant2,
                typeof(global::RetellAI.CampaignContactDetailVariant2),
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
        public bool Equals(CampaignContactDetail other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::RetellAI.CampaignContact?>.Default.Equals(CampaignContact, other.CampaignContact) &&
                global::System.Collections.Generic.EqualityComparer<global::RetellAI.CampaignContactDetailVariant2?>.Default.Equals(CampaignContactDetailVariant2, other.CampaignContactDetailVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(CampaignContactDetail obj1, CampaignContactDetail obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<CampaignContactDetail>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(CampaignContactDetail obj1, CampaignContactDetail obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is CampaignContactDetail o && Equals(o);
        }
    }
}
