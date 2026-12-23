
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum PutProtectedFieldPolicyResponseRuleVariant1EntityOperatorsVariant2Type
    {
        /// <summary>
        ///
        /// </summary>
        Hash,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PutProtectedFieldPolicyResponseRuleVariant1EntityOperatorsVariant2TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutProtectedFieldPolicyResponseRuleVariant1EntityOperatorsVariant2Type value)
        {
            return value switch
            {
                PutProtectedFieldPolicyResponseRuleVariant1EntityOperatorsVariant2Type.Hash => "hash",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutProtectedFieldPolicyResponseRuleVariant1EntityOperatorsVariant2Type? ToEnum(string value)
        {
            return value switch
            {
                "hash" => PutProtectedFieldPolicyResponseRuleVariant1EntityOperatorsVariant2Type.Hash,
                _ => null,
            };
        }
    }
}