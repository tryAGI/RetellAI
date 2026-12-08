#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct LegacyBooleanOrHandbookEntryConfig : global::System.IEquatable<LegacyBooleanOrHandbookEntryConfig>
    {
        /// <summary>
        /// Configuration for an enabled handbook. Omit custom_prompt or set it to null to use the Retell-provided prompt. An empty string intentionally injects no prompt for this handbook.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::RetellAI.HandbookEntryConfig? HandbookEntryConfig { get; init; }
#else
        public global::RetellAI.HandbookEntryConfig? HandbookEntryConfig { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(HandbookEntryConfig))]
#endif
        public bool IsHandbookEntryConfig => HandbookEntryConfig != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickHandbookEntryConfig(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::RetellAI.HandbookEntryConfig? value)
        {
            value = HandbookEntryConfig;
            return IsHandbookEntryConfig;
        }

        /// <summary>
        ///
        /// </summary>
        public global::RetellAI.HandbookEntryConfig PickHandbookEntryConfig() => HandbookEntryConfig is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'HandbookEntryConfig' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator LegacyBooleanOrHandbookEntryConfig(global::RetellAI.HandbookEntryConfig value) => new LegacyBooleanOrHandbookEntryConfig((global::RetellAI.HandbookEntryConfig?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::RetellAI.HandbookEntryConfig?(LegacyBooleanOrHandbookEntryConfig @this) => @this.HandbookEntryConfig;

        /// <summary>
        ///
        /// </summary>
        public LegacyBooleanOrHandbookEntryConfig(global::RetellAI.HandbookEntryConfig? value)
        {
            HandbookEntryConfig = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static LegacyBooleanOrHandbookEntryConfig FromHandbookEntryConfig(global::RetellAI.HandbookEntryConfig? value) => new LegacyBooleanOrHandbookEntryConfig(value);

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            HandbookEntryConfig as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            HandbookEntryConfig?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsHandbookEntryConfig;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::RetellAI.HandbookEntryConfig, TResult>? handbookEntryConfig = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (HandbookEntryConfig is { } __value0 && handbookEntryConfig != null)
            {
                return handbookEntryConfig(__value0);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::RetellAI.HandbookEntryConfig>? handbookEntryConfig = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (HandbookEntryConfig is { } __value0)
            {
                handbookEntryConfig?.Invoke(__value0);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::RetellAI.HandbookEntryConfig>? handbookEntryConfig = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (HandbookEntryConfig is { } __value0)
            {
                handbookEntryConfig?.Invoke(__value0);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                HandbookEntryConfig,
                typeof(global::RetellAI.HandbookEntryConfig),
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
        public bool Equals(LegacyBooleanOrHandbookEntryConfig other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::RetellAI.HandbookEntryConfig?>.Default.Equals(HandbookEntryConfig, other.HandbookEntryConfig)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(LegacyBooleanOrHandbookEntryConfig obj1, LegacyBooleanOrHandbookEntryConfig obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<LegacyBooleanOrHandbookEntryConfig>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(LegacyBooleanOrHandbookEntryConfig obj1, LegacyBooleanOrHandbookEntryConfig obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is LegacyBooleanOrHandbookEntryConfig o && Equals(o);
        }
    }
}
