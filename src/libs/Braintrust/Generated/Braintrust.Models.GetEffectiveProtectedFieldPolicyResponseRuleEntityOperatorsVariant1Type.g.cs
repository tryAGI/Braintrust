
#nullable enable

namespace Braintrust
{
    /// <summary>
    ///
    /// </summary>
    public enum GetEffectiveProtectedFieldPolicyResponseRuleEntityOperatorsVariant1Type
    {
        /// <summary>
        ///
        /// </summary>
        Replace,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetEffectiveProtectedFieldPolicyResponseRuleEntityOperatorsVariant1TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetEffectiveProtectedFieldPolicyResponseRuleEntityOperatorsVariant1Type value)
        {
            return value switch
            {
                GetEffectiveProtectedFieldPolicyResponseRuleEntityOperatorsVariant1Type.Replace => "replace",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetEffectiveProtectedFieldPolicyResponseRuleEntityOperatorsVariant1Type? ToEnum(string value)
        {
            return value switch
            {
                "replace" => GetEffectiveProtectedFieldPolicyResponseRuleEntityOperatorsVariant1Type.Replace,
                _ => null,
            };
        }
    }
}