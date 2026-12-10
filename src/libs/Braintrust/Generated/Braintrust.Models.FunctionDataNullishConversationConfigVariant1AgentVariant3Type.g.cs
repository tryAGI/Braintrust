
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum FunctionDataNullishConversationConfigVariant1AgentVariant3Type
    {
        /// <summary>
        ///
        /// </summary>
        Phone,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class FunctionDataNullishConversationConfigVariant1AgentVariant3TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this FunctionDataNullishConversationConfigVariant1AgentVariant3Type value)
        {
            return value switch
            {
                FunctionDataNullishConversationConfigVariant1AgentVariant3Type.Phone => "phone",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static FunctionDataNullishConversationConfigVariant1AgentVariant3Type? ToEnum(string value)
        {
            return value switch
            {
                "phone" => FunctionDataNullishConversationConfigVariant1AgentVariant3Type.Phone,
                _ => null,
            };
        }
    }
}