
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum GetEffectiveProtectedFieldPolicyResponseRuleEntityOperatorsVariant2Type
    {
        /// <summary>
        ///
        /// </summary>
        Hash,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetEffectiveProtectedFieldPolicyResponseRuleEntityOperatorsVariant2TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetEffectiveProtectedFieldPolicyResponseRuleEntityOperatorsVariant2Type value)
        {
            return value switch
            {
                GetEffectiveProtectedFieldPolicyResponseRuleEntityOperatorsVariant2Type.Hash => "hash",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetEffectiveProtectedFieldPolicyResponseRuleEntityOperatorsVariant2Type? ToEnum(string value)
        {
            return value switch
            {
                "hash" => GetEffectiveProtectedFieldPolicyResponseRuleEntityOperatorsVariant2Type.Hash,
                _ => null,
            };
        }
    }
}