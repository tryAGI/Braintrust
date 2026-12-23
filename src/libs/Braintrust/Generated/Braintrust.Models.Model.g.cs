#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct Model : global::System.IEquatable<Model>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Braintrust.ModelSummary? Summary { get; init; }
#else
        public global::Braintrust.ModelSummary? Summary { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Summary))]
#endif
        public bool IsSummary => Summary != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSummary(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Braintrust.ModelSummary? value)
        {
            value = Summary;
            return IsSummary;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Braintrust.ModelSummary PickSummary() => Summary is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Summary' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Braintrust.ModelVariant2? ModelVariant2 { get; init; }
#else
        public global::Braintrust.ModelVariant2? ModelVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ModelVariant2))]
#endif
        public bool IsModelVariant2 => ModelVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickModelVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Braintrust.ModelVariant2? value)
        {
            value = ModelVariant2;
            return IsModelVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Braintrust.ModelVariant2 PickModelVariant2() => ModelVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ModelVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator Model(global::Braintrust.ModelSummary value) => new Model((global::Braintrust.ModelSummary?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Braintrust.ModelSummary?(Model @this) => @this.Summary;

        /// <summary>
        ///
        /// </summary>
        public Model(global::Braintrust.ModelSummary? value)
        {
            Summary = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Model FromSummary(global::Braintrust.ModelSummary? value) => new Model(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Model(global::Braintrust.ModelVariant2 value) => new Model((global::Braintrust.ModelVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Braintrust.ModelVariant2?(Model @this) => @this.ModelVariant2;

        /// <summary>
        ///
        /// </summary>
        public Model(global::Braintrust.ModelVariant2? value)
        {
            ModelVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Model FromModelVariant2(global::Braintrust.ModelVariant2? value) => new Model(value);

        /// <summary>
        ///
        /// </summary>
        public Model(
            global::Braintrust.ModelSummary? summary,
            global::Braintrust.ModelVariant2? modelVariant2
            )
        {
            Summary = summary;
            ModelVariant2 = modelVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            ModelVariant2 as object ??
            Summary as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Summary?.ToString() ??
            ModelVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsSummary && IsModelVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Braintrust.ModelSummary, TResult>? summary = null,
            global::System.Func<global::Braintrust.ModelVariant2, TResult>? modelVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Summary is { } __value0 && summary != null)
            {
                return summary(__value0);
            }
            else if (ModelVariant2 is { } __value1 && modelVariant2 != null)
            {
                return modelVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Braintrust.ModelSummary>? summary = null,

            global::System.Action<global::Braintrust.ModelVariant2>? modelVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Summary is { } __value0)
            {
                summary?.Invoke(__value0);
            }
            else if (ModelVariant2 is { } __value1)
            {
                modelVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Braintrust.ModelSummary>? summary = null,
            global::System.Action<global::Braintrust.ModelVariant2>? modelVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Summary is { } __value0)
            {
                summary?.Invoke(__value0);
            }
            else if (ModelVariant2 is { } __value1)
            {
                modelVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Summary,
                typeof(global::Braintrust.ModelSummary),
                ModelVariant2,
                typeof(global::Braintrust.ModelVariant2),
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
        public bool Equals(Model other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Braintrust.ModelSummary?>.Default.Equals(Summary, other.Summary) &&
                global::System.Collections.Generic.EqualityComparer<global::Braintrust.ModelVariant2?>.Default.Equals(ModelVariant2, other.ModelVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(Model obj1, Model obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<Model>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(Model obj1, Model obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Model o && Equals(o);
        }
    }
}
