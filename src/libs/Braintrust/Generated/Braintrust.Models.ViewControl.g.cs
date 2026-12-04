#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ViewControl : global::System.IEquatable<ViewControl>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Braintrust.ViewControlDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Braintrust.QuickFilterRef? QuickFilter { get; init; }
#else
        public global::Braintrust.QuickFilterRef? QuickFilter { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(QuickFilter))]
#endif
        public bool IsQuickFilter => QuickFilter != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickQuickFilter(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Braintrust.QuickFilterRef? value)
        {
            value = QuickFilter;
            return IsQuickFilter;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Braintrust.QuickFilterRef PickQuickFilter() => QuickFilter is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'QuickFilter' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ViewControl(global::Braintrust.QuickFilterRef value) => new ViewControl((global::Braintrust.QuickFilterRef?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Braintrust.QuickFilterRef?(ViewControl @this) => @this.QuickFilter;

        /// <summary>
        ///
        /// </summary>
        public ViewControl(global::Braintrust.QuickFilterRef? value)
        {
            QuickFilter = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ViewControl FromQuickFilter(global::Braintrust.QuickFilterRef? value) => new ViewControl(value);

        /// <summary>
        ///
        /// </summary>
        public ViewControl(
            global::Braintrust.ViewControlDiscriminatorType? type,
            global::Braintrust.QuickFilterRef? quickFilter
            )
        {
            Type = type;

            QuickFilter = quickFilter;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            QuickFilter as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            QuickFilter?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsQuickFilter;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Braintrust.QuickFilterRef, TResult>? quickFilter = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (QuickFilter is { } __value0 && quickFilter != null)
            {
                return quickFilter(__value0);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Braintrust.QuickFilterRef>? quickFilter = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (QuickFilter is { } __value0)
            {
                quickFilter?.Invoke(__value0);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Braintrust.QuickFilterRef>? quickFilter = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (QuickFilter is { } __value0)
            {
                quickFilter?.Invoke(__value0);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                QuickFilter,
                typeof(global::Braintrust.QuickFilterRef),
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
        public bool Equals(ViewControl other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Braintrust.QuickFilterRef?>.Default.Equals(QuickFilter, other.QuickFilter)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ViewControl obj1, ViewControl obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ViewControl>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ViewControl obj1, ViewControl obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ViewControl o && Equals(o);
        }
    }
}
