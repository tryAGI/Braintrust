
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum ModelParamsJsCompletionParamsReasoningMode
    {
        /// <summary>
        ///
        /// </summary>
        BetweenTools,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ModelParamsJsCompletionParamsReasoningModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ModelParamsJsCompletionParamsReasoningMode value)
        {
            return value switch
            {
                ModelParamsJsCompletionParamsReasoningMode.BetweenTools => "between_tools",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ModelParamsJsCompletionParamsReasoningMode? ToEnum(string value)
        {
            return value switch
            {
                "between_tools" => ModelParamsJsCompletionParamsReasoningMode.BetweenTools,
                _ => null,
            };
        }
    }
}