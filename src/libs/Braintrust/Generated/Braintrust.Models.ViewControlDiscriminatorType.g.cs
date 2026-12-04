
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum ViewControlDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        QuickFilter,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ViewControlDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ViewControlDiscriminatorType value)
        {
            return value switch
            {
                ViewControlDiscriminatorType.QuickFilter => "quick_filter",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ViewControlDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "quick_filter" => ViewControlDiscriminatorType.QuickFilter,
                _ => null,
            };
        }
    }
}