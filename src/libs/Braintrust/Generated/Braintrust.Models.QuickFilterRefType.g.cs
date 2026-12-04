
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum QuickFilterRefType
    {
        /// <summary>
        ///
        /// </summary>
        QuickFilter,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class QuickFilterRefTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QuickFilterRefType value)
        {
            return value switch
            {
                QuickFilterRefType.QuickFilter => "quick_filter",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QuickFilterRefType? ToEnum(string value)
        {
            return value switch
            {
                "quick_filter" => QuickFilterRefType.QuickFilter,
                _ => null,
            };
        }
    }
}