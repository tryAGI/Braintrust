
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum PromptBlockDataModelRequestType
    {
        /// <summary>
        ///
        /// </summary>
        ModelRequest,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PromptBlockDataModelRequestTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PromptBlockDataModelRequestType value)
        {
            return value switch
            {
                PromptBlockDataModelRequestType.ModelRequest => "model_request",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PromptBlockDataModelRequestType? ToEnum(string value)
        {
            return value switch
            {
                "model_request" => PromptBlockDataModelRequestType.ModelRequest,
                _ => null,
            };
        }
    }
}