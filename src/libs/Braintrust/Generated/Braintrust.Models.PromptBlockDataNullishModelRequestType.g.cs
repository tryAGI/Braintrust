
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum PromptBlockDataNullishModelRequestType
    {
        /// <summary>
        ///
        /// </summary>
        ModelRequest,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PromptBlockDataNullishModelRequestTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PromptBlockDataNullishModelRequestType value)
        {
            return value switch
            {
                PromptBlockDataNullishModelRequestType.ModelRequest => "model_request",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PromptBlockDataNullishModelRequestType? ToEnum(string value)
        {
            return value switch
            {
                "model_request" => PromptBlockDataNullishModelRequestType.ModelRequest,
                _ => null,
            };
        }
    }
}