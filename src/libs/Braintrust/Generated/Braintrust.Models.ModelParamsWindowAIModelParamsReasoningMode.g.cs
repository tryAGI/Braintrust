
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum ModelParamsWindowAIModelParamsReasoningMode
    {
        /// <summary>
        ///
        /// </summary>
        BetweenTools,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ModelParamsWindowAIModelParamsReasoningModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ModelParamsWindowAIModelParamsReasoningMode value)
        {
            return value switch
            {
                ModelParamsWindowAIModelParamsReasoningMode.BetweenTools => "between_tools",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ModelParamsWindowAIModelParamsReasoningMode? ToEnum(string value)
        {
            return value switch
            {
                "between_tools" => ModelParamsWindowAIModelParamsReasoningMode.BetweenTools,
                _ => null,
            };
        }
    }
}