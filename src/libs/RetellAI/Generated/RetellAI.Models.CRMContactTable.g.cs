#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace RetellAI
{
    /// <summary>
    /// Table used for contact sync, for CRMs without a built-in contacts object. The type must match the app's provider. Configure after OAuth. Once phone mappings are saved, use a new connection to change the table or primary phone column.
    /// </summary>
    public readonly partial struct CRMContactTable : global::System.IEquatable<CRMContactTable>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::RetellAI.CRMContactTableMonday? Monday { get; init; }
#else
        public global::RetellAI.CRMContactTableMonday? Monday { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Monday))]
#endif
        public bool IsMonday => Monday != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMonday(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::RetellAI.CRMContactTableMonday? value)
        {
            value = Monday;
            return IsMonday;
        }

        /// <summary>
        ///
        /// </summary>
        public global::RetellAI.CRMContactTableMonday PickMonday() => Monday is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Monday' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator CRMContactTable(global::RetellAI.CRMContactTableMonday value) => new CRMContactTable((global::RetellAI.CRMContactTableMonday?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::RetellAI.CRMContactTableMonday?(CRMContactTable @this) => @this.Monday;

        /// <summary>
        ///
        /// </summary>
        public CRMContactTable(global::RetellAI.CRMContactTableMonday? value)
        {
            Monday = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CRMContactTable FromMonday(global::RetellAI.CRMContactTableMonday? value) => new CRMContactTable(value);

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Monday as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Monday?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsMonday;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::RetellAI.CRMContactTableMonday, TResult>? monday = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Monday is { } __value0 && monday != null)
            {
                return monday(__value0);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::RetellAI.CRMContactTableMonday>? monday = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Monday is { } __value0)
            {
                monday?.Invoke(__value0);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::RetellAI.CRMContactTableMonday>? monday = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Monday is { } __value0)
            {
                monday?.Invoke(__value0);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Monday,
                typeof(global::RetellAI.CRMContactTableMonday),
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
        public bool Equals(CRMContactTable other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::RetellAI.CRMContactTableMonday?>.Default.Equals(Monday, other.Monday)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(CRMContactTable obj1, CRMContactTable obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<CRMContactTable>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(CRMContactTable obj1, CRMContactTable obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is CRMContactTable o && Equals(o);
        }
    }
}
