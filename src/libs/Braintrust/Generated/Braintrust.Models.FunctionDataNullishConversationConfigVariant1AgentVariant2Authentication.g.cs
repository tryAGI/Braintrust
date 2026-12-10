
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum FunctionDataNullishConversationConfigVariant1AgentVariant2Authentication
    {
        /// <summary>
        ///
        /// </summary>
        Basic,
        /// <summary>
        ///
        /// </summary>
        None,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class FunctionDataNullishConversationConfigVariant1AgentVariant2AuthenticationExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this FunctionDataNullishConversationConfigVariant1AgentVariant2Authentication value)
        {
            return value switch
            {
                FunctionDataNullishConversationConfigVariant1AgentVariant2Authentication.Basic => "basic",
                FunctionDataNullishConversationConfigVariant1AgentVariant2Authentication.None => "none",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static FunctionDataNullishConversationConfigVariant1AgentVariant2Authentication? ToEnum(string value)
        {
            return value switch
            {
                "basic" => FunctionDataNullishConversationConfigVariant1AgentVariant2Authentication.Basic,
                "none" => FunctionDataNullishConversationConfigVariant1AgentVariant2Authentication.None,
                _ => null,
            };
        }
    }
}