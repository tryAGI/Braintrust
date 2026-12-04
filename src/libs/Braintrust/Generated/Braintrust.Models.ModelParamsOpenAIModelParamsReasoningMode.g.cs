
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum ModelParamsOpenAIModelParamsReasoningMode
    {
        /// <summary>
        ///
        /// </summary>
        BetweenTools,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ModelParamsOpenAIModelParamsReasoningModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ModelParamsOpenAIModelParamsReasoningMode value)
        {
            return value switch
            {
                ModelParamsOpenAIModelParamsReasoningMode.BetweenTools => "between_tools",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ModelParamsOpenAIModelParamsReasoningMode? ToEnum(string value)
        {
            return value switch
            {
                "between_tools" => ModelParamsOpenAIModelParamsReasoningMode.BetweenTools,
                _ => null,
            };
        }
    }
}