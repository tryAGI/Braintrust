
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum ModelParamsAnthropicModelParamsReasoningMode
    {
        /// <summary>
        ///
        /// </summary>
        BetweenTools,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ModelParamsAnthropicModelParamsReasoningModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ModelParamsAnthropicModelParamsReasoningMode value)
        {
            return value switch
            {
                ModelParamsAnthropicModelParamsReasoningMode.BetweenTools => "between_tools",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ModelParamsAnthropicModelParamsReasoningMode? ToEnum(string value)
        {
            return value switch
            {
                "between_tools" => ModelParamsAnthropicModelParamsReasoningMode.BetweenTools,
                _ => null,
            };
        }
    }
}