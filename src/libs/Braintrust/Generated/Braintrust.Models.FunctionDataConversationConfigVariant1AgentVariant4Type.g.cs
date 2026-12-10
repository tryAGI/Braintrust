
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum FunctionDataConversationConfigVariant1AgentVariant4Type
    {
        /// <summary>
        ///
        /// </summary>
        Sip,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class FunctionDataConversationConfigVariant1AgentVariant4TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this FunctionDataConversationConfigVariant1AgentVariant4Type value)
        {
            return value switch
            {
                FunctionDataConversationConfigVariant1AgentVariant4Type.Sip => "sip",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static FunctionDataConversationConfigVariant1AgentVariant4Type? ToEnum(string value)
        {
            return value switch
            {
                "sip" => FunctionDataConversationConfigVariant1AgentVariant4Type.Sip,
                _ => null,
            };
        }
    }
}