
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum ModelParamsGoogleModelParamsReasoningMode
    {
        /// <summary>
        ///
        /// </summary>
        BetweenTools,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ModelParamsGoogleModelParamsReasoningModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ModelParamsGoogleModelParamsReasoningMode value)
        {
            return value switch
            {
                ModelParamsGoogleModelParamsReasoningMode.BetweenTools => "between_tools",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ModelParamsGoogleModelParamsReasoningMode? ToEnum(string value)
        {
            return value switch
            {
                "between_tools" => ModelParamsGoogleModelParamsReasoningMode.BetweenTools,
                _ => null,
            };
        }
    }
}