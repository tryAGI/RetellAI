#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct CampaignSequenceTransitionCondition : global::System.IEquatable<CampaignSequenceTransitionCondition>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::RetellAI.CampaignSequencePromptCondition? Prompt { get; init; }
#else
        public global::RetellAI.CampaignSequencePromptCondition? Prompt { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Prompt))]
#endif
        public bool IsPrompt => Prompt != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickPrompt(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::RetellAI.CampaignSequencePromptCondition? value)
        {
            value = Prompt;
            return IsPrompt;
        }

        /// <summary>
        ///
        /// </summary>
        public global::RetellAI.CampaignSequencePromptCondition PickPrompt() => Prompt is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Prompt' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::RetellAI.EquationCondition? Equation { get; init; }
#else
        public global::RetellAI.EquationCondition? Equation { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Equation))]
#endif
        public bool IsEquation => Equation != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickEquation(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::RetellAI.EquationCondition? value)
        {
            value = Equation;
            return IsEquation;
        }

        /// <summary>
        ///
        /// </summary>
        public global::RetellAI.EquationCondition PickEquation() => Equation is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Equation' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator CampaignSequenceTransitionCondition(global::RetellAI.CampaignSequencePromptCondition value) => new CampaignSequenceTransitionCondition((global::RetellAI.CampaignSequencePromptCondition?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::RetellAI.CampaignSequencePromptCondition?(CampaignSequenceTransitionCondition @this) => @this.Prompt;

        /// <summary>
        ///
        /// </summary>
        public CampaignSequenceTransitionCondition(global::RetellAI.CampaignSequencePromptCondition? value)
        {
            Prompt = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CampaignSequenceTransitionCondition FromPrompt(global::RetellAI.CampaignSequencePromptCondition? value) => new CampaignSequenceTransitionCondition(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator CampaignSequenceTransitionCondition(global::RetellAI.EquationCondition value) => new CampaignSequenceTransitionCondition((global::RetellAI.EquationCondition?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::RetellAI.EquationCondition?(CampaignSequenceTransitionCondition @this) => @this.Equation;

        /// <summary>
        ///
        /// </summary>
        public CampaignSequenceTransitionCondition(global::RetellAI.EquationCondition? value)
        {
            Equation = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CampaignSequenceTransitionCondition FromEquation(global::RetellAI.EquationCondition? value) => new CampaignSequenceTransitionCondition(value);

        /// <summary>
        ///
        /// </summary>
        public CampaignSequenceTransitionCondition(
            global::RetellAI.CampaignSequencePromptCondition? prompt,
            global::RetellAI.EquationCondition? equation
            )
        {
            Prompt = prompt;
            Equation = equation;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Equation as object ??
            Prompt as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Prompt?.ToString() ??
            Equation?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsPrompt && !IsEquation || !IsPrompt && IsEquation;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::RetellAI.CampaignSequencePromptCondition, TResult>? prompt = null,
            global::System.Func<global::RetellAI.EquationCondition, TResult>? equation = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Prompt is { } __value0 && prompt != null)
            {
                return prompt(__value0);
            }
            else if (Equation is { } __value1 && equation != null)
            {
                return equation(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::RetellAI.CampaignSequencePromptCondition>? prompt = null,

            global::System.Action<global::RetellAI.EquationCondition>? equation = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Prompt is { } __value0)
            {
                prompt?.Invoke(__value0);
            }
            else if (Equation is { } __value1)
            {
                equation?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::RetellAI.CampaignSequencePromptCondition>? prompt = null,
            global::System.Action<global::RetellAI.EquationCondition>? equation = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Prompt is { } __value0)
            {
                prompt?.Invoke(__value0);
            }
            else if (Equation is { } __value1)
            {
                equation?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Prompt,
                typeof(global::RetellAI.CampaignSequencePromptCondition),
                Equation,
                typeof(global::RetellAI.EquationCondition),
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
        public bool Equals(CampaignSequenceTransitionCondition other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::RetellAI.CampaignSequencePromptCondition?>.Default.Equals(Prompt, other.Prompt) &&
                global::System.Collections.Generic.EqualityComparer<global::RetellAI.EquationCondition?>.Default.Equals(Equation, other.Equation)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(CampaignSequenceTransitionCondition obj1, CampaignSequenceTransitionCondition obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<CampaignSequenceTransitionCondition>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(CampaignSequenceTransitionCondition obj1, CampaignSequenceTransitionCondition obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is CampaignSequenceTransitionCondition o && Equals(o);
        }
    }
}
